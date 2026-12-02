using System;
using System.Linq;
using System.Linq.Expressions;

namespace Wolfgang.Extensions.IQueryable.Tests.Unit;

/// <summary>
/// The predicate <see cref="QueryableRangeExtensions"/> builds, and its argument checks. These
/// tests only inspect expression trees (over <see cref="RecordingQueryable{T}"/>), so they also
/// run in the Native AOT suite; the ones that run a query are in
/// <c>QueryableRangeExtensionsInMemoryTests</c> (not linked into the AOT suite, so not a cref).
/// </summary>
public class QueryableRangeExtensionsTests
{
    [Fact]
    public void WhereInRangeExcludeBoth_when_key_has_operators_builds_plain_comparisons()
    {
        var predicate = PredicateOf(new RecordingQueryable<Product>().WhereInRangeExcludeBoth(p => p.Price, 10m, 100m));

        Assert.Equal(ExpressionType.GreaterThan, ((BinaryExpression)((BinaryExpression)predicate.Body).Left).NodeType);
        Assert.Equal(ExpressionType.LessThan, ((BinaryExpression)((BinaryExpression)predicate.Body).Right).NodeType);
    }



    [Fact]
    public void WhereInRangeIncludeBoth_when_key_has_operators_builds_inclusive_comparisons()
    {
        var predicate = PredicateOf(new RecordingQueryable<Product>().WhereInRangeIncludeBoth(p => p.Price, 10m, 100m));

        Assert.Equal(ExpressionType.GreaterThanOrEqual, ((BinaryExpression)((BinaryExpression)predicate.Body).Left).NodeType);
        Assert.Equal(ExpressionType.LessThanOrEqual, ((BinaryExpression)((BinaryExpression)predicate.Body).Right).NodeType);
    }



    [Fact]
    public void WhereInRangeExcludeBoth_when_key_is_string_calls_string_CompareTo_directly()
    {
        // EF Core rewrites string.CompareTo(string) to a SQL comparison; a call through the
        // IComparable<string> interface behind a Convert fails translation.
        var predicate = PredicateOf(new RecordingQueryable<Product>().WhereInRangeExcludeBoth(p => p.Name, "d", "r"));

        var lower = (BinaryExpression)RangeOf(predicate).Left;
        var call = (MethodCallExpression)lower.Left;

        Assert.Equal(nameof(string.CompareTo), call.Method.Name);
        Assert.Equal(typeof(string), call.Method.DeclaringType);
    }



    [Fact]
    public void WhereInRangeExcludeBoth_when_key_has_no_operators_and_is_not_string_compares_through_the_interface()
    {
        var predicate = PredicateOf(new RecordingQueryable<Level>().WhereInRangeExcludeBoth(l => l, new Level(1), new Level(4)));

        var call = (MethodCallExpression)((BinaryExpression)RangeOf(predicate).Left).Left;

        Assert.Equal(typeof(IComparable<Level>), call.Method.DeclaringType);
    }



    [Fact]
    public void WhereInRangeIncludeBoth_when_key_has_no_operators_and_is_not_string_compares_through_the_interface()
    {
        var predicate = PredicateOf(new RecordingQueryable<Level>().WhereInRangeIncludeBoth(l => l, new Level(1), new Level(4)));

        var lower = (BinaryExpression)RangeOf(predicate).Left;
        var upper = (BinaryExpression)RangeOf(predicate).Right;

        Assert.Equal(ExpressionType.GreaterThanOrEqual, lower.NodeType);
        Assert.Equal(typeof(IComparable<Level>), ((MethodCallExpression)lower.Left).Method.DeclaringType);
        Assert.Equal(ExpressionType.LessThanOrEqual, upper.NodeType);
        Assert.Equal(typeof(IComparable<Level>), ((MethodCallExpression)upper.Left).Method.DeclaringType);
    }



    [Fact]
    public void WhereInRangeExcludeBoth_when_key_defines_only_greater_and_less_than_uses_those_operators()
    {
        var predicate = PredicateOf(new RecordingQueryable<Grade>().WhereInRangeExcludeBoth(g => g, new Grade(1), new Grade(4)));

        var lower = (BinaryExpression)RangeOf(predicate).Left;
        var upper = (BinaryExpression)RangeOf(predicate).Right;

        Assert.Equal("op_GreaterThan", lower.Method?.Name);
        Assert.Equal("op_LessThan", upper.Method?.Name);
    }



    [Fact]
    public void WhereInRangeIncludeBoth_when_key_defines_only_greater_and_less_than_compares_through_CompareTo()
    {
        // Grade has no >= or <=; building them directly would throw InvalidOperationException.
        var predicate = PredicateOf(new RecordingQueryable<Grade>().WhereInRangeIncludeBoth(g => g, new Grade(1), new Grade(4)));

        var lower = (BinaryExpression)RangeOf(predicate).Left;
        var upper = (BinaryExpression)RangeOf(predicate).Right;

        Assert.Equal(ExpressionType.GreaterThanOrEqual, lower.NodeType);
        Assert.Equal(typeof(IComparable<Grade>), ((MethodCallExpression)lower.Left).Method.DeclaringType);
        Assert.Equal(ExpressionType.LessThanOrEqual, upper.NodeType);
        Assert.Equal(typeof(IComparable<Grade>), ((MethodCallExpression)upper.Left).Method.DeclaringType);
    }



    [Fact]
    public void WhereInRangeExcludeBoth_when_key_operators_do_not_return_bool_compares_through_CompareTo()
    {
        // Verdict's > and < return a Verdict; combining them with && would throw.
        var predicate = PredicateOf(new RecordingQueryable<Verdict>().WhereInRangeExcludeBoth(v => v, new Verdict(1), new Verdict(4)));

        var lower = (BinaryExpression)RangeOf(predicate).Left;
        var upper = (BinaryExpression)RangeOf(predicate).Right;

        Assert.Equal(typeof(IComparable<Verdict>), ((MethodCallExpression)lower.Left).Method.DeclaringType);
        Assert.Equal(typeof(IComparable<Verdict>), ((MethodCallExpression)upper.Left).Method.DeclaringType);
    }



    [Fact]
    public void WhereInRangeExcludeBoth_when_key_is_a_reference_type_checks_for_null_before_comparing()
    {
        var predicate = PredicateOf(new RecordingQueryable<Product>().WhereInRangeExcludeBoth(p => p.Name, "d", "r"));

        var body = (BinaryExpression)predicate.Body;
        var nullCheck = (BinaryExpression)body.Left;

        Assert.Equal(ExpressionType.AndAlso, body.NodeType);
        Assert.Equal(ExpressionType.NotEqual, nullCheck.NodeType);
        Assert.Null(((ConstantExpression)nullCheck.Right).Value);
    }



    [Fact]
    public void WhereInRangeIncludeBoth_when_key_is_a_reference_type_checks_for_null_by_reference()
    {
        // No Method: a reference comparison, so a key type's own != operator is never called.
        var predicate = PredicateOf(new RecordingQueryable<Product>().WhereInRangeIncludeBoth(p => p.Name, "d", "r"));

        var nullCheck = (BinaryExpression)((BinaryExpression)predicate.Body).Left;

        Assert.Equal(ExpressionType.NotEqual, nullCheck.NodeType);
        Assert.Null(nullCheck.Method);
    }



    [Fact]
    public void WhereInRangeExcludeBoth_when_key_is_a_value_type_adds_no_null_check()
    {
        var predicate = PredicateOf(new RecordingQueryable<Product>().WhereInRangeExcludeBoth(p => p.Price, 10m, 100m));

        Assert.Equal(ExpressionType.GreaterThan, ((BinaryExpression)predicate.Body).Left.NodeType);
    }



    [Fact]
    public void WhereInRangeExcludeBoth_when_called_captures_the_bounds_as_closure_members_not_constants()
    {
        // A member access on a closure is what providers turn into a query parameter; a
        // ConstantExpression would be inlined into the SQL text.
        var predicate = PredicateOf(new RecordingQueryable<Product>().WhereInRangeExcludeBoth(p => p.Price, 10m, 100m));

        var lower = (BinaryExpression)((BinaryExpression)predicate.Body).Left;
        var upper = (BinaryExpression)((BinaryExpression)predicate.Body).Right;

        Assert.Equal(ExpressionType.MemberAccess, lower.Right.NodeType);
        Assert.Equal(ExpressionType.MemberAccess, upper.Right.NodeType);
    }



    [Fact]
    public void WhereInRangeIncludeBoth_when_called_captures_the_bounds_as_closure_members_not_constants()
    {
        var predicate = PredicateOf(new RecordingQueryable<Product>().WhereInRangeIncludeBoth(p => p.Price, 10m, 100m));

        var lower = (BinaryExpression)((BinaryExpression)predicate.Body).Left;
        var upper = (BinaryExpression)((BinaryExpression)predicate.Body).Right;

        Assert.Equal(ExpressionType.MemberAccess, lower.Right.NodeType);
        Assert.Equal(ExpressionType.MemberAccess, upper.Right.NodeType);
    }



    [Fact]
    public void WhereInRangeExcludeBoth_when_called_names_the_captured_bounds_lowerBound_and_upperBound()
    {
        // EF Core names a SQL parameter after the closure member it reads the value from.
        var predicate = PredicateOf(new RecordingQueryable<Product>().WhereInRangeExcludeBoth(p => p.Price, 10m, 100m));

        var lower = (BinaryExpression)((BinaryExpression)predicate.Body).Left;
        var upper = (BinaryExpression)((BinaryExpression)predicate.Body).Right;

        Assert.Equal("lowerBound", ((MemberExpression)lower.Right).Member.Name);
        Assert.Equal("upperBound", ((MemberExpression)upper.Right).Member.Name);
    }



    [Fact]
    public void WhereInRangeIncludeBoth_when_key_is_nullable_names_the_captured_bounds_lowerBound_and_upperBound()
    {
        var predicate = PredicateOf(new RecordingQueryable<decimal?>().WhereInRangeIncludeBoth(d => d, 10m, 100m));

        var lower = (BinaryExpression)((BinaryExpression)predicate.Body).Left;
        var upper = (BinaryExpression)((BinaryExpression)predicate.Body).Right;

        Assert.Equal("lowerBound", ((MemberExpression)((UnaryExpression)lower.Right).Operand).Member.Name);
        Assert.Equal("upperBound", ((MemberExpression)((UnaryExpression)upper.Right).Operand).Member.Name);
    }



    [Fact]
    public void WhereInRangeExcludeBoth_when_called_reuses_the_selector_parameter()
    {
        Expression<Func<Product, decimal>> selector = p => p.Price;

        var predicate = PredicateOf(new RecordingQueryable<Product>().WhereInRangeExcludeBoth(selector, 10m, 100m));

        Assert.Same(selector.Parameters[0], predicate.Parameters[0]);
    }



    [Fact]
    public void WhereInRangeExcludeBoth_when_key_is_nullable_with_operators_builds_lifted_comparisons()
    {
        var predicate = PredicateOf(new RecordingQueryable<decimal?>().WhereInRangeExcludeBoth(d => d, 10m, 100m));

        var lower = (BinaryExpression)((BinaryExpression)predicate.Body).Left;
        var upper = (BinaryExpression)((BinaryExpression)predicate.Body).Right;

        Assert.Equal(ExpressionType.GreaterThan, lower.NodeType);
        Assert.True(lower.IsLifted);
        Assert.Equal(ExpressionType.LessThan, upper.NodeType);
        Assert.True(upper.IsLifted);
    }



    [Fact]
    public void WhereInRangeIncludeBoth_when_key_is_nullable_with_operators_builds_lifted_inclusive_comparisons()
    {
        var predicate = PredicateOf(new RecordingQueryable<decimal?>().WhereInRangeIncludeBoth(d => d, 10m, 100m));

        var lower = (BinaryExpression)((BinaryExpression)predicate.Body).Left;
        var upper = (BinaryExpression)((BinaryExpression)predicate.Body).Right;

        Assert.Equal(ExpressionType.GreaterThanOrEqual, lower.NodeType);
        Assert.True(lower.IsLifted);
        Assert.Equal(ExpressionType.LessThanOrEqual, upper.NodeType);
        Assert.True(upper.IsLifted);
    }



    [Fact]
    public void WhereInRangeExcludeBoth_when_key_is_nullable_captures_the_bounds_as_closure_members_not_constants()
    {
        var predicate = PredicateOf(new RecordingQueryable<decimal?>().WhereInRangeExcludeBoth(d => d, 10m, 100m));

        var lower = (BinaryExpression)((BinaryExpression)predicate.Body).Left;

        // (decimal?)closure.value: the conversion wraps the member access, not a constant.
        Assert.Equal(ExpressionType.MemberAccess, ((UnaryExpression)lower.Right).Operand.NodeType);
    }



    [Fact]
    public void WhereInRangeIncludeBoth_when_key_is_nullable_without_operators_checks_for_null_then_calls_CompareTo()
    {
        // bool implements IComparable<bool> but defines no comparison operators.
        var predicate = PredicateOf(new RecordingQueryable<bool?>().WhereInRangeIncludeBoth(b => b, false, true));

        var lower = (BinaryExpression)((BinaryExpression)predicate.Body).Left;
        var comparison = (BinaryExpression)lower.Right;

        Assert.Equal(ExpressionType.AndAlso, lower.NodeType);
        Assert.Equal(ExpressionType.NotEqual, lower.Left.NodeType);
        Assert.Equal(ExpressionType.GreaterThanOrEqual, comparison.NodeType);
        Assert.Equal(typeof(IComparable<bool>), ((MethodCallExpression)comparison.Left).Method.DeclaringType);
    }



    [Fact]
    public void WhereInRangeExcludeBoth_when_key_is_nullable_and_source_and_keySelector_are_both_null_reports_source()
    {
        // With only source null, Queryable.Where would throw for source anyway; with both
        // null, the source guard is the only thing that names source instead of keySelector.
        IQueryable<decimal?> source = null!;
        Expression<Func<decimal?, decimal?>> keySelector = null!;

        var exception = Assert.Throws<ArgumentNullException>(() => source.WhereInRangeExcludeBoth(keySelector, 1m, 2m));

        Assert.Equal("source", exception.ParamName);
    }



    [Fact]
    public void WhereInRangeExcludeBoth_when_key_is_nullable_and_source_is_null_throws_ArgumentNullException()
    {
        IQueryable<decimal?> source = null!;

        var exception = Assert.Throws<ArgumentNullException>(() => source.WhereInRangeExcludeBoth(d => d, 1m, 2m));

        Assert.Equal("source", exception.ParamName);
    }



    [Fact]
    public void WhereInRangeExcludeBoth_when_key_is_nullable_and_keySelector_is_null_throws_ArgumentNullException()
    {
        Expression<Func<decimal?, decimal?>> keySelector = null!;

        var exception = Assert.Throws<ArgumentNullException>(() => new RecordingQueryable<decimal?>().WhereInRangeExcludeBoth(keySelector, 1m, 2m));

        Assert.Equal("keySelector", exception.ParamName);
    }



    [Fact]
    public void WhereInRangeIncludeBoth_when_key_is_nullable_and_source_and_keySelector_are_both_null_reports_source()
    {
        // With only source null, Queryable.Where would throw for source anyway; with both
        // null, the source guard is the only thing that names source instead of keySelector.
        IQueryable<decimal?> source = null!;
        Expression<Func<decimal?, decimal?>> keySelector = null!;

        var exception = Assert.Throws<ArgumentNullException>(() => source.WhereInRangeIncludeBoth(keySelector, 1m, 2m));

        Assert.Equal("source", exception.ParamName);
    }



    [Fact]
    public void WhereInRangeIncludeBoth_when_key_is_nullable_and_source_is_null_throws_ArgumentNullException()
    {
        IQueryable<decimal?> source = null!;

        var exception = Assert.Throws<ArgumentNullException>(() => source.WhereInRangeIncludeBoth(d => d, 1m, 2m));

        Assert.Equal("source", exception.ParamName);
    }



    [Fact]
    public void WhereInRangeIncludeBoth_when_key_is_nullable_and_keySelector_is_null_throws_ArgumentNullException()
    {
        Expression<Func<decimal?, decimal?>> keySelector = null!;

        var exception = Assert.Throws<ArgumentNullException>(() => new RecordingQueryable<decimal?>().WhereInRangeIncludeBoth(keySelector, 1m, 2m));

        Assert.Equal("keySelector", exception.ParamName);
    }



    [Fact]
    public void WhereInRangeExcludeBoth_when_source_is_null_throws_ArgumentNullException()
    {
        IQueryable<Product> source = null!;

        var exception = Assert.Throws<ArgumentNullException>(() => source.WhereInRangeExcludeBoth(p => p.Price, 1m, 2m));

        Assert.Equal("source", exception.ParamName);
    }



    [Fact]
    public void WhereInRangeExcludeBoth_when_keySelector_is_null_throws_ArgumentNullException()
    {
        Expression<Func<Product, decimal>> keySelector = null!;

        var exception = Assert.Throws<ArgumentNullException>(() => new RecordingQueryable<Product>().WhereInRangeExcludeBoth(keySelector, 1m, 2m));

        Assert.Equal("keySelector", exception.ParamName);
    }



    [Fact]
    public void WhereInRangeExcludeBoth_when_source_and_keySelector_are_both_null_reports_source()
    {
        IQueryable<Product> source = null!;
        Expression<Func<Product, decimal>> keySelector = null!;

        var exception = Assert.Throws<ArgumentNullException>(() => source.WhereInRangeExcludeBoth(keySelector, 1m, 2m));

        Assert.Equal("source", exception.ParamName);
    }



    [Fact]
    public void WhereInRangeIncludeBoth_when_source_is_null_throws_ArgumentNullException()
    {
        IQueryable<Product> source = null!;

        var exception = Assert.Throws<ArgumentNullException>(() => source.WhereInRangeIncludeBoth(p => p.Price, 1m, 2m));

        Assert.Equal("source", exception.ParamName);
    }



    [Fact]
    public void WhereInRangeIncludeBoth_when_keySelector_is_null_throws_ArgumentNullException()
    {
        Expression<Func<Product, decimal>> keySelector = null!;

        var exception = Assert.Throws<ArgumentNullException>(() => new RecordingQueryable<Product>().WhereInRangeIncludeBoth(keySelector, 1m, 2m));

        Assert.Equal("keySelector", exception.ParamName);
    }



    [Fact]
    public void WhereInRangeIncludeBoth_when_source_and_keySelector_are_both_null_reports_source()
    {
        IQueryable<Product> source = null!;
        Expression<Func<Product, decimal>> keySelector = null!;

        var exception = Assert.Throws<ArgumentNullException>(() => source.WhereInRangeIncludeBoth(keySelector, 1m, 2m));

        Assert.Equal("source", exception.ParamName);
    }



    [Fact]
    public void WhereInRangeExcludeBoth_when_lowerBound_is_null_throws_ArgumentNullException()
    {
        var exception = Assert.Throws<ArgumentNullException>(() => new RecordingQueryable<Product>().WhereInRangeExcludeBoth(p => p.Name, null!, "r"));

        Assert.Equal("lowerBound", exception.ParamName);
    }



    [Fact]
    public void WhereInRangeExcludeBoth_when_upperBound_is_null_throws_ArgumentNullException()
    {
        var exception = Assert.Throws<ArgumentNullException>(() => new RecordingQueryable<Product>().WhereInRangeExcludeBoth(p => p.Name, "d", null!));

        Assert.Equal("upperBound", exception.ParamName);
    }



    [Fact]
    public void WhereInRangeIncludeBoth_when_lowerBound_is_null_throws_ArgumentNullException()
    {
        var exception = Assert.Throws<ArgumentNullException>(() => new RecordingQueryable<Product>().WhereInRangeIncludeBoth(p => p.Name, null!, "r"));

        Assert.Equal("lowerBound", exception.ParamName);
    }



    [Fact]
    public void WhereInRangeIncludeBoth_when_upperBound_is_null_throws_ArgumentNullException()
    {
        var exception = Assert.Throws<ArgumentNullException>(() => new RecordingQueryable<Product>().WhereInRangeIncludeBoth(p => p.Name, "d", null!));

        Assert.Equal("upperBound", exception.ParamName);
    }



    [Theory]
    [InlineData(RangeBounds.ExcludeBoth, ExpressionType.GreaterThan, ExpressionType.LessThan)]
    [InlineData(RangeBounds.ExcludeUpper, ExpressionType.GreaterThanOrEqual, ExpressionType.LessThan)]
    [InlineData(RangeBounds.ExcludeLower, ExpressionType.GreaterThan, ExpressionType.LessThanOrEqual)]
    [InlineData(RangeBounds.IncludeBoth, ExpressionType.GreaterThanOrEqual, ExpressionType.LessThanOrEqual)]
    public void WhereInRange_when_bounds_is_given_builds_the_matching_comparisons(RangeBounds bounds, ExpressionType lower, ExpressionType upper)
    {
        var predicate = PredicateOf(new RecordingQueryable<Product>().WhereInRange(p => p.Price, 10m, 100m, bounds));

        Assert.Equal(lower, ((BinaryExpression)predicate.Body).Left.NodeType);
        Assert.Equal(upper, ((BinaryExpression)predicate.Body).Right.NodeType);
    }



    [Theory]
    [InlineData(RangeBounds.ExcludeBoth, ExpressionType.GreaterThan, ExpressionType.LessThan)]
    [InlineData(RangeBounds.ExcludeUpper, ExpressionType.GreaterThanOrEqual, ExpressionType.LessThan)]
    [InlineData(RangeBounds.ExcludeLower, ExpressionType.GreaterThan, ExpressionType.LessThanOrEqual)]
    [InlineData(RangeBounds.IncludeBoth, ExpressionType.GreaterThanOrEqual, ExpressionType.LessThanOrEqual)]
    public void WhereInRange_when_key_is_nullable_builds_the_matching_lifted_comparisons(RangeBounds bounds, ExpressionType lower, ExpressionType upper)
    {
        var predicate = PredicateOf(new RecordingQueryable<decimal?>().WhereInRange(d => d, 10m, 100m, bounds));

        Assert.Equal(lower, ((BinaryExpression)predicate.Body).Left.NodeType);
        Assert.Equal(upper, ((BinaryExpression)predicate.Body).Right.NodeType);
    }



    [Fact]
    public void WhereInRange_when_bounds_is_the_default_value_includes_both_bounds()
    {
        // default(RangeBounds) is what an unset field or a missing deserialized value holds; it
        // must keep the endpoints, as SQL BETWEEN does.
        var predicate = PredicateOf(new RecordingQueryable<Product>().WhereInRange(p => p.Price, 10m, 100m, default));

        Assert.Equal(RangeBounds.IncludeBoth, default(RangeBounds));
        Assert.Equal(ExpressionType.GreaterThanOrEqual, ((BinaryExpression)predicate.Body).Left.NodeType);
        Assert.Equal(ExpressionType.LessThanOrEqual, ((BinaryExpression)predicate.Body).Right.NodeType);
    }



    [Fact]
    public void WhereInRange_when_key_is_a_string_and_bounds_is_ExcludeUpper_compares_through_string_CompareTo()
    {
        var predicate = PredicateOf(new RecordingQueryable<Product>().WhereInRange(p => p.Name, "d", "r", RangeBounds.ExcludeUpper));

        var lower = (BinaryExpression)RangeOf(predicate).Left;
        var upper = (BinaryExpression)RangeOf(predicate).Right;

        Assert.Equal(ExpressionType.GreaterThanOrEqual, lower.NodeType);
        Assert.Equal(ExpressionType.LessThan, upper.NodeType);
        Assert.Equal(typeof(string), ((MethodCallExpression)lower.Left).Method.DeclaringType);
    }



    [Theory]
    [InlineData(4)]
    [InlineData(7)]
    [InlineData(-1)]
    public void WhereInRange_when_bounds_is_not_a_defined_value_throws_ArgumentOutOfRangeException(int value)
    {
        var exception = Assert.Throws<ArgumentOutOfRangeException>(() => new RecordingQueryable<Product>().WhereInRange(p => p.Price, 1m, 2m, (RangeBounds)value));

        Assert.Equal("bounds", exception.ParamName);
        Assert.Equal((RangeBounds)value, exception.ActualValue);
        Assert.StartsWith("Must be RangeBounds.IncludeBoth, ExcludeLower, ExcludeUpper or ExcludeBoth.", exception.Message, StringComparison.Ordinal);
    }



    [Theory]
    [InlineData(4)]
    [InlineData(-1)]
    public void WhereInRange_when_key_is_nullable_and_bounds_is_not_a_defined_value_throws_ArgumentOutOfRangeException(int value)
    {
        var exception = Assert.Throws<ArgumentOutOfRangeException>(() => new RecordingQueryable<decimal?>().WhereInRange(d => d, 1m, 2m, (RangeBounds)value));

        Assert.Equal("bounds", exception.ParamName);
    }



    [Fact]
    public void WhereInRange_when_source_is_null_throws_ArgumentNullException()
    {
        IQueryable<Product> source = null!;

        var exception = Assert.Throws<ArgumentNullException>(() => source.WhereInRange(p => p.Price, 1m, 2m, RangeBounds.IncludeBoth));

        Assert.Equal("source", exception.ParamName);
    }



    [Fact]
    public void WhereInRange_when_key_is_nullable_and_keySelector_is_null_throws_ArgumentNullException()
    {
        Expression<Func<decimal?, decimal?>> keySelector = null!;

        var exception = Assert.Throws<ArgumentNullException>(() => new RecordingQueryable<decimal?>().WhereInRange(keySelector, 1m, 2m, RangeBounds.IncludeBoth));

        Assert.Equal("keySelector", exception.ParamName);
    }



    [Fact]
    public void WhereInRange_when_upperBound_is_null_and_bounds_is_undefined_reports_upperBound()
    {
        // The null checks come first, so an argument that is null is named before the enum.
        var exception = Assert.Throws<ArgumentNullException>(() => new RecordingQueryable<Product>().WhereInRange(p => p.Name, "d", null!, (RangeBounds)4));

        Assert.Equal("upperBound", exception.ParamName);
    }



    // A reference-type key's predicate is `key != null && (lower && upper)`; this is the range part.
    private static BinaryExpression RangeOf(LambdaExpression predicate) =>
        (BinaryExpression)((BinaryExpression)predicate.Body).Right;



    private static LambdaExpression PredicateOf<TSource>(IQueryable<TSource> query)
    {
        var where = (MethodCallExpression)query.Expression;
        return (LambdaExpression)((UnaryExpression)where.Arguments[1]).Operand;
    }
}
