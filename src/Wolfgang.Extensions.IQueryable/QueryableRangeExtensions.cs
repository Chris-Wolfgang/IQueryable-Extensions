using System;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;

namespace Wolfgang.Extensions.IQueryable;

/// <summary>
/// Range filters for <see cref="IQueryable{T}"/> that a LINQ provider such as Entity Framework
/// Core can translate to a server-side comparison. They are the queryable
/// counterparts of <c>IsBetween</c> and <c>IsInRange</c> from <c>Wolfgang.Extensions.IComparable</c>,
/// which are opaque method calls to a provider and force client-side evaluation.
/// </summary>
/// <remarks>
/// <para>
/// The filter is built as an expression tree. When <c>TKey</c> defines a comparison operator
/// (numeric types, <see cref="decimal"/>, <see cref="DateTime"/>, <see cref="char"/>, ...) the
/// filter uses it, which providers translate to <c>&gt;</c>, <c>&lt;</c>, <c>&gt;=</c> and
/// <c>&lt;=</c>. Otherwise it uses <c>key.CompareTo(bound) &gt; 0</c> and the like. The choice
/// is made per operator: a type that defines <c>&gt;</c> and <c>&lt;</c> but not <c>&gt;=</c>
/// and <c>&lt;=</c> gets its operators in <c>WhereInRangeExclusive</c> and <c>CompareTo</c> in
/// <c>WhereInRangeInclusive</c>. For <see cref="string"/> the call is
/// <see cref="string.CompareTo(string)"/>, which EF Core translates to a SQL comparison. Other
/// types without operators compare through <see cref="IComparable{T}.CompareTo"/>, which works
/// in memory but EF Core does not translate.
/// </para>
/// <para>
/// Whether a comparison reaches the database is the provider's decision. EF Core's SQLite
/// provider, for example, does not translate comparisons on <see cref="DateTimeOffset"/> or
/// <see cref="TimeSpan"/>. <see cref="Guid"/> defines the comparison operators from .NET 7;
/// before that (.NET Framework, .NET Core 3.1, .NET 5 and .NET 6) it compares through
/// <c>CompareTo</c>.
/// </para>
/// <para>
/// Pass bounds of the key's own type. Bounds of a wider type (<see cref="long"/> bounds for an
/// <see cref="int"/> key, say) make <c>TKey</c> the wider type, so the key is converted and a
/// database casts the column, which can stop it using an index.
/// </para>
/// <para>
/// The bounds are captured as closure values, so providers send them as query parameters. EF
/// Core names the parameters after the bounds: <c>@lowerBound</c> and <c>@upperBound</c> from
/// EF Core 10, <c>@__lowerBound_0</c> and <c>@__upperBound_1</c> before it. If
/// the lower bound is above the upper bound, no element matches; the bounds are not swapped.
/// The key selector's body appears in each comparison, so an in-memory query evaluates it
/// twice per element, and a third time for a reference-type key, whose predicate checks the
/// key for <see langword="null"/> first.
/// </para>
/// <para>
/// For <see cref="string"/> keys an in-memory query compares with the current culture, while a
/// database compares with the column's collation, so the two can disagree on mixed-case or
/// accented text.
/// </para>
/// <para>
/// A bound is never <see langword="null"/>: a null bound throws
/// <see cref="ArgumentNullException"/>, because a database would compare against <c>NULL</c> and
/// match nothing while an in-memory query would not. An element whose key is
/// <see langword="null"/> (a null <see cref="string"/>, say) is never kept: a database does not
/// match <c>NULL</c>, and for a reference-type key the predicate checks for
/// <see langword="null"/> before it compares, so an in-memory query drops the element too.
/// </para>
/// <para>
/// <c>TKey</c> must implement <see cref="IComparable{T}"/> of itself. The key selector may return a
/// nullable reference type (a <c>string?</c> property, say) as it is; the bounds stay non-nullable.
/// A nullable value-type key
/// (<c>decimal?</c>, <c>DateTime?</c>, ...) is taken by a second overload of each method, whose
/// bounds are not nullable; an element whose key is <see langword="null"/> is never kept, in
/// memory or in the database. Enums implement only the non-generic <see cref="IComparable"/>,
/// so they cannot be keys: cast the enum to its underlying number.
/// </para>
/// </remarks>
public static class QueryableRangeExtensions
{
    private static readonly MethodInfo StringCompareTo =
        typeof(string).GetMethod(nameof(string.CompareTo), new[] { typeof(string) })!;



    /// <summary>
    /// Filters <paramref name="source"/> to the elements whose key is strictly between
    /// <paramref name="lowerBound"/> and <paramref name="upperBound"/>: the server-side
    /// equivalent of <c>IsBetween</c>.
    /// </summary>
    /// <typeparam name="TSource">The element type.</typeparam>
    /// <typeparam name="TKey">The type of the key being compared.</typeparam>
    /// <param name="source">The query to filter.</param>
    /// <param name="keySelector">Selects the key to compare, for example <c>p =&gt; p.Price</c>.</param>
    /// <param name="lowerBound">The exclusive lower bound.</param>
    /// <param name="upperBound">The exclusive upper bound.</param>
    /// <returns>A query that keeps the elements with <c>lowerBound &lt; key &lt; upperBound</c>.</returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="source"/>, <paramref name="keySelector"/>, <paramref name="lowerBound"/> or
    /// <paramref name="upperBound"/> is <see langword="null"/>.
    /// </exception>
    /// <example>
    /// <code>
    /// using System.Linq;
    /// using Wolfgang.Extensions.IQueryable;
    ///
    /// var prices = new[] { 5m, 10m, 50m, 100m, 150m }.AsQueryable();
    ///
    /// var midRange = prices.WhereInRangeExclusive(p =&gt; p, 10m, 100m);   // 50
    ///
    /// // On an EF Core query the same call is evaluated by the database:
    /// //   db.Products.WhereInRangeExclusive(p =&gt; p.Price, 10m, 100m)
    /// //   WHERE Price &gt; @lowerBound AND Price &lt; @upperBound
    /// </code>
    /// </example>
    public static IQueryable<TSource> WhereInRangeExclusive<TSource, [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicMethods)] TKey>
    (
        this IQueryable<TSource> source,
        Expression<Func<TSource, TKey?>> keySelector,
        TKey lowerBound,
        TKey upperBound
    ) where TKey : IComparable<TKey>
    {
        if (source is null)
        {
            throw new ArgumentNullException(nameof(source));
        }

        if (keySelector is null)
        {
            throw new ArgumentNullException(nameof(keySelector));
        }

        if (lowerBound is null)
        {
            throw new ArgumentNullException(nameof(lowerBound));
        }

        if (upperBound is null)
        {
            throw new ArgumentNullException(nameof(upperBound));
        }

        return source.Where
        (
            BuildNonNullableRangePredicate(keySelector, lowerBound, upperBound, inclusive: false)
        );
    }



    /// <summary>
    /// Filters <paramref name="source"/> to the elements whose nullable key has a value strictly between
    /// <paramref name="lowerBound"/> and <paramref name="upperBound"/>. An element whose key
    /// is <see langword="null"/> is not kept.
    /// </summary>
    /// <typeparam name="TSource">The element type.</typeparam>
    /// <typeparam name="TKey">The value type of the nullable key being compared.</typeparam>
    /// <param name="source">The query to filter.</param>
    /// <param name="keySelector">Selects the nullable key to compare, for example <c>p =&gt; p.Discount</c>.</param>
    /// <param name="lowerBound">The exclusive lower bound.</param>
    /// <param name="upperBound">The exclusive upper bound.</param>
    /// <returns>A query that keeps the elements with <c>lowerBound &lt; key &lt; upperBound</c>.</returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="source"/> or <paramref name="keySelector"/> is <see langword="null"/>.
    /// </exception>
    /// <example>
    /// <code>
    /// using System.Linq;
    /// using Wolfgang.Extensions.IQueryable;
    ///
    /// var discounts = new decimal?[] { null, 5m, 10m, 50m, 100m }.AsQueryable();
    ///
    /// var kept = discounts.WhereInRangeExclusive(d =&gt; d, 10m, 100m);   // 50
    ///
    /// // On an EF Core query the same call is evaluated by the database:
    /// //   db.Orders.WhereInRangeExclusive(o =&gt; o.Discount, 10m, 100m)
    /// //   WHERE Discount &gt; @lowerBound AND Discount &lt; @upperBound
    /// </code>
    /// </example>
    public static IQueryable<TSource> WhereInRangeExclusive<TSource, [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicMethods)] TKey>
    (
        this IQueryable<TSource> source,
        Expression<Func<TSource, TKey?>> keySelector,
        TKey lowerBound,
        TKey upperBound
    ) where TKey : struct, IComparable<TKey>
    {
        if (source is null)
        {
            throw new ArgumentNullException(nameof(source));
        }

        if (keySelector is null)
        {
            throw new ArgumentNullException(nameof(keySelector));
        }

        return source.Where
        (
            BuildNullableRangePredicate(keySelector, lowerBound, upperBound, inclusive: false)
        );
    }



    /// <summary>
    /// Filters <paramref name="source"/> to the elements whose key is within
    /// <paramref name="lowerBound"/> and <paramref name="upperBound"/>, both inclusive: the
    /// server-side equivalent of <c>IsInRange</c>.
    /// </summary>
    /// <typeparam name="TSource">The element type.</typeparam>
    /// <typeparam name="TKey">The type of the key being compared.</typeparam>
    /// <param name="source">The query to filter.</param>
    /// <param name="keySelector">Selects the key to compare, for example <c>o =&gt; o.OrderDate</c>.</param>
    /// <param name="lowerBound">The inclusive lower bound.</param>
    /// <param name="upperBound">The inclusive upper bound.</param>
    /// <returns>A query that keeps the elements with <c>lowerBound &lt;= key &lt;= upperBound</c>.</returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="source"/>, <paramref name="keySelector"/>, <paramref name="lowerBound"/> or
    /// <paramref name="upperBound"/> is <see langword="null"/>.
    /// </exception>
    /// <example>
    /// <code>
    /// using System;
    /// using System.Linq;
    /// using Wolfgang.Extensions.IQueryable;
    ///
    /// var orderDates = new[] { new DateTime(2026, 3, 31), new DateTime(2026, 4, 1), new DateTime(2026, 6, 30) }.AsQueryable();
    ///
    /// var q2 = orderDates.WhereInRangeInclusive(d =&gt; d, new DateTime(2026, 4, 1), new DateTime(2026, 6, 30));   // Apr 1, Jun 30
    ///
    /// // On an EF Core query the same call is evaluated by the database:
    /// //   db.Orders.WhereInRangeInclusive(o =&gt; o.OrderDate, start, end)
    /// //   WHERE OrderDate &gt;= @lowerBound AND OrderDate &lt;= @upperBound
    /// </code>
    /// </example>
    public static IQueryable<TSource> WhereInRangeInclusive<TSource, [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicMethods)] TKey>
    (
        this IQueryable<TSource> source,
        Expression<Func<TSource, TKey?>> keySelector,
        TKey lowerBound,
        TKey upperBound
    ) where TKey : IComparable<TKey>
    {
        if (source is null)
        {
            throw new ArgumentNullException(nameof(source));
        }

        if (keySelector is null)
        {
            throw new ArgumentNullException(nameof(keySelector));
        }

        if (lowerBound is null)
        {
            throw new ArgumentNullException(nameof(lowerBound));
        }

        if (upperBound is null)
        {
            throw new ArgumentNullException(nameof(upperBound));
        }

        return source.Where
        (
            BuildNonNullableRangePredicate(keySelector, lowerBound, upperBound, inclusive: true)
        );
    }



    /// <summary>
    /// Filters <paramref name="source"/> to the elements whose nullable key has a value within
    /// <paramref name="lowerBound"/> and <paramref name="upperBound"/>, both inclusive. An element whose key
    /// is <see langword="null"/> is not kept.
    /// </summary>
    /// <typeparam name="TSource">The element type.</typeparam>
    /// <typeparam name="TKey">The value type of the nullable key being compared.</typeparam>
    /// <param name="source">The query to filter.</param>
    /// <param name="keySelector">Selects the nullable key to compare, for example <c>p =&gt; p.Discount</c>.</param>
    /// <param name="lowerBound">The inclusive lower bound.</param>
    /// <param name="upperBound">The inclusive upper bound.</param>
    /// <returns>A query that keeps the elements with <c>lowerBound &lt;= key &lt;= upperBound</c>.</returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="source"/> or <paramref name="keySelector"/> is <see langword="null"/>.
    /// </exception>
    /// <example>
    /// <code>
    /// using System.Linq;
    /// using Wolfgang.Extensions.IQueryable;
    ///
    /// var discounts = new decimal?[] { null, 5m, 10m, 50m, 100m }.AsQueryable();
    ///
    /// var kept = discounts.WhereInRangeInclusive(d =&gt; d, 10m, 100m);   // 10, 50, 100
    ///
    /// // On an EF Core query the same call is evaluated by the database:
    /// //   db.Orders.WhereInRangeInclusive(o =&gt; o.Discount, 10m, 100m)
    /// //   WHERE Discount &gt;= @lowerBound AND Discount &lt;= @upperBound
    /// </code>
    /// </example>
    public static IQueryable<TSource> WhereInRangeInclusive<TSource, [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicMethods)] TKey>
    (
        this IQueryable<TSource> source,
        Expression<Func<TSource, TKey?>> keySelector,
        TKey lowerBound,
        TKey upperBound
    ) where TKey : struct, IComparable<TKey>
    {
        if (source is null)
        {
            throw new ArgumentNullException(nameof(source));
        }

        if (keySelector is null)
        {
            throw new ArgumentNullException(nameof(keySelector));
        }

        return source.Where
        (
            BuildNullableRangePredicate(keySelector, lowerBound, upperBound, inclusive: true)
        );
    }



    /// <summary>
    /// Builds <c>x =&gt; lower &lt; key(x) &amp;&amp; key(x) &lt; upper</c> (or the inclusive form)
    /// over the selector's own parameter, so the result is a plain predicate a provider can
    /// translate. For a reference-type key it is <c>x =&gt; key(x) != null &amp;&amp; (...)</c>.
    /// </summary>
    private static Expression<Func<TSource, bool>> BuildNonNullableRangePredicate<TSource, [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicMethods)] TKey>
    (
        Expression<Func<TSource, TKey?>> keySelector,
        TKey lowerBound,
        TKey upperBound,
        bool inclusive
    ) where TKey : IComparable<TKey>
    {
        var key = keySelector.Body;
        // A member access on a closure, exactly what the compiler emits for a captured local, so
        // providers parameterize the bound instead of inlining it as a SQL literal. The closure
        // members carry these parameters' names, which EF Core uses to name the SQL parameters.
        Expression<Func<TKey>> lowerAccess = () => lowerBound;
        Expression<Func<TKey>> upperAccess = () => upperBound;
        var lower = lowerAccess.Body;
        var upper = upperAccess.Body;

        var aboveLower = CompareNonNullable<TKey>(key, lower, inclusive ? ExpressionType.GreaterThanOrEqual : ExpressionType.GreaterThan);
        var belowUpper = CompareNonNullable<TKey>(key, upper, inclusive ? ExpressionType.LessThanOrEqual : ExpressionType.LessThan);
        var inRange = Expression.AndAlso(aboveLower, belowUpper);

        if (typeof(TKey).IsValueType)
        {
            return Expression.Lambda<Func<TSource, bool>>(inRange, keySelector.Parameters);
        }

        // A reference-type key can be null. A database never matches NULL, but in memory the
        // comparison would call CompareTo, or the type's own operator, on a null key. Checking
        // first makes an in-memory query drop the element as the database does. It is a
        // reference comparison, so the type's own != is never called.
        return Expression.Lambda<Func<TSource, bool>>
        (
            Expression.AndAlso
            (
                Expression.ReferenceNotEqual(key, Expression.Constant(null, typeof(TKey))),
                inRange
            ),
            keySelector.Parameters
        );
    }



    private static Expression CompareNonNullable<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicMethods)] TKey>(Expression key, Expression bound, ExpressionType comparison)
        where TKey : IComparable<TKey>
    {
        if (OperatorSupport<TKey>.Has(comparison))
        {
            return Expression.MakeBinary(comparison, key, bound);
        }

        // key.CompareTo(bound) <op> 0, the same call IsBetween / IsInRange make in memory. For
        // string it calls string.CompareTo(string) itself, the shape EF Core rewrites to a plain
        // SQL comparison; a call through the IComparable<string> interface (behind a Convert) is
        // not recognised and fails translation. Other types go through IComparable<TKey>.
        var compareToCall = typeof(TKey) == typeof(string)
            ? Expression.Call(key, StringCompareTo, bound)
            : Expression.Call
            (
                Expression.Convert(key, typeof(IComparable<TKey>)),
                OperatorSupport<TKey>.InterfaceCompareTo,
                bound
            );

        return Expression.MakeBinary
        (
            comparison,
            compareToCall,
            Expression.Constant(0)
        );
    }



    /// <summary>
    /// The nullable-key form of <c>BuildNonNullableRangePredicate</c>: the selector returns <c>TKey?</c> and
    /// the bounds are plain <c>TKey</c>.
    /// </summary>
    private static Expression<Func<TSource, bool>> BuildNullableRangePredicate<TSource, [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicMethods)] TKey>
    (
        Expression<Func<TSource, TKey?>> keySelector,
        TKey lowerBound,
        TKey upperBound,
        bool inclusive
    ) where TKey : struct, IComparable<TKey>
    {
        var key = keySelector.Body;
        // A member access on a closure, exactly what the compiler emits for a captured local, so
        // providers parameterize the bound instead of inlining it as a SQL literal. The closure
        // members carry these parameters' names, which EF Core uses to name the SQL parameters.
        Expression<Func<TKey>> lowerAccess = () => lowerBound;
        Expression<Func<TKey>> upperAccess = () => upperBound;
        var lower = lowerAccess.Body;
        var upper = upperAccess.Body;

        var aboveLower = CompareNullable<TKey>(key, lower, inclusive ? ExpressionType.GreaterThanOrEqual : ExpressionType.GreaterThan);
        var belowUpper = CompareNullable<TKey>(key, upper, inclusive ? ExpressionType.LessThanOrEqual : ExpressionType.LessThan);

        return Expression.Lambda<Func<TSource, bool>>
        (
            Expression.AndAlso(aboveLower, belowUpper),
            keySelector.Parameters
        );
    }



    // key is TKey?, bound is TKey.
    private static Expression CompareNullable<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicMethods)] TKey>(Expression key, Expression bound, ExpressionType comparison)
        where TKey : struct, IComparable<TKey>
    {
        if (OperatorSupport<TKey>.Has(comparison))
        {
            // key > (TKey?)bound: the lifted comparison the C# compiler emits for
            // `x.Price > lower` on a nullable column. It is false when the key is null, and
            // providers translate it like the non-nullable form.
            return Expression.MakeBinary
            (
                comparison,
                key,
                Expression.Convert(bound, typeof(TKey?))
            );
        }

        // key != null && ((TKey)key).CompareTo(bound) <op> 0
        return Expression.AndAlso
        (
            Expression.NotEqual(key, Expression.Constant(null, typeof(TKey?))),
            CompareNonNullable<TKey>(Expression.Convert(key, typeof(TKey)), bound, comparison)
        );
    }



    // What expression trees can do with TKey, worked out once per TKey.
    //
    // Each of > / < / >= / <= is probed on its own: C# only requires > together with < and >=
    // together with <=, so a type may define one pair and not the other. Expression.MakeBinary
    // finds a user-defined operator (decimal's op_GreaterThan, say) by reflection, so TKey keeps
    // its public methods under trimming; without that, Native AOT strips the operator metadata,
    // the probe fails and the predicate takes the CompareTo path the JIT never takes.
    //
    // The per-TKey static fields are the point: each closed type caches its own results.
    // ReSharper disable StaticMemberInGenericType
#pragma warning disable S2743 // Static fields should not be used in generic types
    private static class OperatorSupport<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicMethods)] TKey>
    {
        /// <summary><see cref="IComparable{T}.CompareTo"/> for <c>TKey</c>, the fallback when an operator is missing.</summary>
        public static readonly MethodInfo InterfaceCompareTo =
            typeof(IComparable<TKey>).GetMethod(nameof(IComparable<TKey>.CompareTo))!;



        private static readonly bool HasGreaterThan = Probe(ExpressionType.GreaterThan);



        private static readonly bool HasGreaterThanOrEqual = Probe(ExpressionType.GreaterThanOrEqual);



        private static readonly bool HasLessThan = Probe(ExpressionType.LessThan);



        private static readonly bool HasLessThanOrEqual = Probe(ExpressionType.LessThanOrEqual);
#pragma warning restore S2743
        // ReSharper restore StaticMemberInGenericType



        // Only ever called with the four comparisons BuildNonNullableRangePredicate and
        // BuildNullableRangePredicate use.
        public static bool Has(ExpressionType comparison) =>
            comparison switch
            {
                ExpressionType.GreaterThan => HasGreaterThan,
                ExpressionType.GreaterThanOrEqual => HasGreaterThanOrEqual,
                ExpressionType.LessThan => HasLessThan,
                _ => HasLessThanOrEqual,
            };



        private static bool Probe(ExpressionType comparison)
        {
            var operand = Expression.Default(typeof(TKey));
            try
            {
                // C# lets a comparison operator return something other than bool. Such an
                // operator cannot be combined with && into a predicate, so it does not count.
                return Expression.MakeBinary(comparison, operand, operand).Type == typeof(bool);
            }
            catch (InvalidOperationException)
            {
                return false;
            }
        }
    }
}
