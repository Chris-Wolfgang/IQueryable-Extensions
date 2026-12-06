using System;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;

namespace Wolfgang.Extensions.IQueryable;

/// <summary>
/// Range filters for <see cref="IQueryable{T}"/> that a LINQ provider such as Entity Framework
/// Core can translate to a server-side comparison. <c>WhereInRange</c> takes a
/// <see cref="RangeBounds"/> value that says which bounds are included;
/// <c>WhereInRangeExcludeBoth</c> and <c>WhereInRangeIncludeBoth</c> are shorthands for the two
/// symmetric cases. They are the queryable counterparts of <c>IsBetween</c> and
/// <c>IsInRange</c> from <c>Wolfgang.Extensions.IComparable</c>, which are opaque method calls to
/// a provider and force client-side evaluation.
/// </summary>
/// <remarks>
/// <para>
/// The filter is built as an expression tree. When <c>TKey</c> defines a comparison operator
/// (numeric types, <see cref="decimal"/>, <see cref="DateTime"/>, <see cref="char"/>, ...) the
/// filter uses it, which providers translate to <c>&gt;</c>, <c>&lt;</c>, <c>&gt;=</c> and
/// <c>&lt;=</c>. Otherwise it uses <c>key.CompareTo(bound) &gt; 0</c> and the like. The choice
/// is made per operator: a type that defines <c>&gt;</c> and <c>&lt;</c> but not <c>&gt;=</c>
/// and <c>&lt;=</c> gets its operators for an exclusive bound and <c>CompareTo</c> for an
/// inclusive one. For <see cref="string"/> the call is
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
/// at least twice per element: a third time for a reference-type key, whose predicate checks
/// the key for <see langword="null"/> first, and up to four times for a nullable value-type
/// key without comparison operators, whose predicate checks it for <see langword="null"/>
/// before each bound.
/// </para>
/// <para>
/// For <see cref="string"/> keys an in-memory query compares with the current culture, while a
/// database compares with the column's collation, so the two can disagree on mixed-case or
/// accented text.
/// </para>
/// <para>
/// <see cref="double"/> and <see cref="float"/> keys compare with the operators, so an
/// element whose key is NaN is never kept and a NaN bound keeps nothing, unlike
/// <c>CompareTo</c>, which orders NaN below every other value. A database can also order
/// <see cref="Guid"/> values differently from <c>Guid.CompareTo</c> (SQL Server sorts
/// <c>uniqueidentifier</c> by a different byte order), so a translated <see cref="Guid"/>
/// range can return different rows than the same query in memory.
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
    /// Filters <paramref name="source"/> to the elements whose key lies between
    /// <paramref name="lowerBound"/> and <paramref name="upperBound"/>, each bound included or
    /// not as <paramref name="bounds"/> says.
    /// </summary>
    /// <typeparam name="TSource">The element type.</typeparam>
    /// <typeparam name="TKey">The type of the key being compared.</typeparam>
    /// <param name="source">The query to filter.</param>
    /// <param name="keySelector">Selects the key to compare, for example <c>o =&gt; o.Placed</c>.</param>
    /// <param name="lowerBound">The lower bound.</param>
    /// <param name="upperBound">The upper bound.</param>
    /// <param name="bounds">
    /// Which bounds the range excludes: <see cref="RangeBounds.IncludeBoth"/> (neither),
    /// <see cref="RangeBounds.ExcludeLower"/>, <see cref="RangeBounds.ExcludeUpper"/> or
    /// <see cref="RangeBounds.ExcludeBoth"/> (both).
    /// </param>
    /// <returns>
    /// A query that keeps the elements whose key is at or above <paramref name="lowerBound"/>
    /// (strictly above it, with <see cref="RangeBounds.ExcludeLower"/>) and at or below
    /// <paramref name="upperBound"/> (strictly below it, with <see cref="RangeBounds.ExcludeUpper"/>).
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="source"/>, <paramref name="keySelector"/>, <paramref name="lowerBound"/> or
    /// <paramref name="upperBound"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="bounds"/> is not one of the four <see cref="RangeBounds"/> values.
    /// </exception>
    /// <example>
    /// <code>
    /// using System;
    /// using System.Linq;
    /// using Wolfgang.Extensions.IQueryable;
    ///
    /// var days = new[] { new DateTime(2026, 3, 31), new DateTime(2026, 4, 1), new DateTime(2026, 7, 1) }.AsQueryable();
    ///
    /// // A half-open range: the start is included, the end is not.
    /// var q2 = days.WhereInRange(d =&gt; d, new DateTime(2026, 4, 1), new DateTime(2026, 7, 1), RangeBounds.ExcludeUpper);   // Apr 1
    ///
    /// // On an EF Core query the same call is evaluated by the database:
    /// //   db.Orders.WhereInRange(o =&gt; o.Placed, start, end, RangeBounds.ExcludeUpper)
    /// //   WHERE Placed &gt;= @lowerBound AND Placed &lt; @upperBound
    /// </code>
    /// </example>
    public static IQueryable<TSource> WhereInRange<TSource, [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicMethods)] TKey>
    (
        this IQueryable<TSource> source,
        Expression<Func<TSource, TKey?>> keySelector,
        TKey lowerBound,
        TKey upperBound,
        RangeBounds bounds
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

        ThrowIfUndefined(bounds);

        return source.Where
        (
            BuildNonNullableRangePredicate(keySelector, lowerBound, upperBound, bounds)
        );
    }



    /// <summary>
    /// Filters <paramref name="source"/> to the elements whose nullable key has a value between
    /// <paramref name="lowerBound"/> and <paramref name="upperBound"/>, each bound included or
    /// not as <paramref name="bounds"/> says. An element whose key is <see langword="null"/> is
    /// not kept.
    /// </summary>
    /// <typeparam name="TSource">The element type.</typeparam>
    /// <typeparam name="TKey">The value type of the nullable key being compared.</typeparam>
    /// <param name="source">The query to filter.</param>
    /// <param name="keySelector">Selects the nullable key to compare, for example <c>p =&gt; p.Discount</c>.</param>
    /// <param name="lowerBound">The lower bound.</param>
    /// <param name="upperBound">The upper bound.</param>
    /// <param name="bounds">
    /// Which bounds the range excludes: <see cref="RangeBounds.IncludeBoth"/> (neither),
    /// <see cref="RangeBounds.ExcludeLower"/>, <see cref="RangeBounds.ExcludeUpper"/> or
    /// <see cref="RangeBounds.ExcludeBoth"/> (both).
    /// </param>
    /// <returns>
    /// A query that keeps the elements whose key has a value at or above
    /// <paramref name="lowerBound"/> (strictly above it, with <see cref="RangeBounds.ExcludeLower"/>)
    /// and at or below <paramref name="upperBound"/> (strictly below it, with
    /// <see cref="RangeBounds.ExcludeUpper"/>).
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="source"/> or <paramref name="keySelector"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="bounds"/> is not one of the four <see cref="RangeBounds"/> values.
    /// </exception>
    /// <example>
    /// <code>
    /// using System.Linq;
    /// using Wolfgang.Extensions.IQueryable;
    ///
    /// var discounts = new decimal?[] { null, 5m, 10m, 50m, 100m }.AsQueryable();
    ///
    /// var kept = discounts.WhereInRange(d =&gt; d, 10m, 100m, RangeBounds.ExcludeLower);   // 50, 100
    ///
    /// // On an EF Core query the same call is evaluated by the database:
    /// //   db.Orders.WhereInRange(o =&gt; o.Discount, 10m, 100m, RangeBounds.ExcludeLower)
    /// //   WHERE Discount &gt; @lowerBound AND Discount &lt;= @upperBound
    /// </code>
    /// </example>
    public static IQueryable<TSource> WhereInRange<TSource, [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicMethods)] TKey>
    (
        this IQueryable<TSource> source,
        Expression<Func<TSource, TKey?>> keySelector,
        TKey lowerBound,
        TKey upperBound,
        RangeBounds bounds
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

        ThrowIfUndefined(bounds);

        return source.Where
        (
            BuildNullableRangePredicate(keySelector, lowerBound, upperBound, bounds)
        );
    }



    /// <summary>
    /// Filters <paramref name="source"/> to the elements whose key is strictly between
    /// <paramref name="lowerBound"/> and <paramref name="upperBound"/>: the server-side
    /// equivalent of <c>IsBetween</c>. Shorthand for <c>WhereInRange</c> with
    /// <see cref="RangeBounds.ExcludeBoth"/>.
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
    /// var midRange = prices.WhereInRangeExcludeBoth(p =&gt; p, 10m, 100m);   // 50
    ///
    /// // On an EF Core query the same call is evaluated by the database:
    /// //   db.Products.WhereInRangeExcludeBoth(p =&gt; p.Price, 10m, 100m)
    /// //   WHERE Price &gt; @lowerBound AND Price &lt; @upperBound
    /// </code>
    /// </example>
    public static IQueryable<TSource> WhereInRangeExcludeBoth<TSource, [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicMethods)] TKey>
    (
        this IQueryable<TSource> source,
        Expression<Func<TSource, TKey?>> keySelector,
        TKey lowerBound,
        TKey upperBound
    ) where TKey : IComparable<TKey>
        => source.WhereInRange(keySelector, lowerBound, upperBound, RangeBounds.ExcludeBoth);



    /// <summary>
    /// Filters <paramref name="source"/> to the elements whose nullable key has a value strictly between
    /// <paramref name="lowerBound"/> and <paramref name="upperBound"/>. An element whose key
    /// is <see langword="null"/> is not kept. Shorthand for <c>WhereInRange</c> with
    /// <see cref="RangeBounds.ExcludeBoth"/>.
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
    /// var kept = discounts.WhereInRangeExcludeBoth(d =&gt; d, 10m, 100m);   // 50
    ///
    /// // On an EF Core query the same call is evaluated by the database:
    /// //   db.Orders.WhereInRangeExcludeBoth(o =&gt; o.Discount, 10m, 100m)
    /// //   WHERE Discount &gt; @lowerBound AND Discount &lt; @upperBound
    /// </code>
    /// </example>
    public static IQueryable<TSource> WhereInRangeExcludeBoth<TSource, [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicMethods)] TKey>
    (
        this IQueryable<TSource> source,
        Expression<Func<TSource, TKey?>> keySelector,
        TKey lowerBound,
        TKey upperBound
    ) where TKey : struct, IComparable<TKey>
        => source.WhereInRange(keySelector, lowerBound, upperBound, RangeBounds.ExcludeBoth);



    /// <summary>
    /// Filters <paramref name="source"/> to the elements whose key is within
    /// <paramref name="lowerBound"/> and <paramref name="upperBound"/>, both inclusive: the
    /// server-side equivalent of <c>IsInRange</c>. Shorthand for <c>WhereInRange</c> with
    /// <see cref="RangeBounds.IncludeBoth"/>.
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
    /// var q2 = orderDates.WhereInRangeIncludeBoth(d =&gt; d, new DateTime(2026, 4, 1), new DateTime(2026, 6, 30));   // Apr 1, Jun 30
    ///
    /// // On an EF Core query the same call is evaluated by the database:
    /// //   db.Orders.WhereInRangeIncludeBoth(o =&gt; o.OrderDate, start, end)
    /// //   WHERE OrderDate &gt;= @lowerBound AND OrderDate &lt;= @upperBound
    /// </code>
    /// </example>
    public static IQueryable<TSource> WhereInRangeIncludeBoth<TSource, [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicMethods)] TKey>
    (
        this IQueryable<TSource> source,
        Expression<Func<TSource, TKey?>> keySelector,
        TKey lowerBound,
        TKey upperBound
    ) where TKey : IComparable<TKey>
        => source.WhereInRange(keySelector, lowerBound, upperBound, RangeBounds.IncludeBoth);



    /// <summary>
    /// Filters <paramref name="source"/> to the elements whose nullable key has a value within
    /// <paramref name="lowerBound"/> and <paramref name="upperBound"/>, both inclusive. An element whose key
    /// is <see langword="null"/> is not kept. Shorthand for <c>WhereInRange</c> with
    /// <see cref="RangeBounds.IncludeBoth"/>.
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
    /// var kept = discounts.WhereInRangeIncludeBoth(d =&gt; d, 10m, 100m);   // 10, 50, 100
    ///
    /// // On an EF Core query the same call is evaluated by the database:
    /// //   db.Orders.WhereInRangeIncludeBoth(o =&gt; o.Discount, 10m, 100m)
    /// //   WHERE Discount &gt;= @lowerBound AND Discount &lt;= @upperBound
    /// </code>
    /// </example>
    public static IQueryable<TSource> WhereInRangeIncludeBoth<TSource, [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicMethods)] TKey>
    (
        this IQueryable<TSource> source,
        Expression<Func<TSource, TKey?>> keySelector,
        TKey lowerBound,
        TKey upperBound
    ) where TKey : struct, IComparable<TKey>
        => source.WhereInRange(keySelector, lowerBound, upperBound, RangeBounds.IncludeBoth);



    /// <summary>
    /// Builds <c>x =&gt; lower &lt; key(x) &amp;&amp; key(x) &lt; upper</c> (with <c>&lt;=</c> for an included bound)
    /// over the selector's own parameter, so the result is a plain predicate a provider can
    /// translate. For a reference-type key it is <c>x =&gt; key(x) != null &amp;&amp; (...)</c>.
    /// </summary>
    private static Expression<Func<TSource, bool>> BuildNonNullableRangePredicate<TSource, [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicMethods)] TKey>
    (
        Expression<Func<TSource, TKey?>> keySelector,
        TKey lowerBound,
        TKey upperBound,
        RangeBounds bounds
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

        var aboveLower = CompareNonNullable<TKey>(key, lower, LowerComparison(bounds));
        var belowUpper = CompareNonNullable<TKey>(key, upper, UpperComparison(bounds));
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



    private static void ThrowIfUndefined(RangeBounds bounds)
    {
        // The defined values are exactly 0 to 3: every combination of the two flags is a valid
        // range, and anything outside that (a higher bit, or a negative value) is not.
        if (bounds < RangeBounds.IncludeBoth || bounds > RangeBounds.ExcludeBoth)
        {
            throw new ArgumentOutOfRangeException
            (
                nameof(bounds),
                bounds,
                "Must be RangeBounds.IncludeBoth, ExcludeLower, ExcludeUpper or ExcludeBoth."
            );
        }
    }



    private static ExpressionType LowerComparison(RangeBounds bounds) =>
        bounds.HasFlag(RangeBounds.ExcludeLower) ? ExpressionType.GreaterThan : ExpressionType.GreaterThanOrEqual;



    private static ExpressionType UpperComparison(RangeBounds bounds) =>
        bounds.HasFlag(RangeBounds.ExcludeUpper) ? ExpressionType.LessThan : ExpressionType.LessThanOrEqual;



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
        RangeBounds bounds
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

        var aboveLower = CompareNullable<TKey>(key, lower, LowerComparison(bounds));
        var belowUpper = CompareNullable<TKey>(key, upper, UpperComparison(bounds));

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
