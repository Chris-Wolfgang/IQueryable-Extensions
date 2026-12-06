using System;
using System.Collections.Generic;
using System.Linq;

namespace Wolfgang.Extensions.IQueryable.Tests.Unit;

/// <summary>
/// Runs the filters over LINQ-to-Objects (<see cref="Queryable.AsQueryable{TElement}(IEnumerable{TElement})"/>)
/// and checks the results against a reference written with plain <c>CompareTo</c>. Not linked
/// into the Native AOT suite: an in-memory <see cref="IQueryable{T}"/> needs dynamic code.
/// </summary>
public class QueryableRangeExtensionsInMemoryTests
{
    private static readonly Product[] Products =
    {
        new Product("pencil", 5m),
        new Product("ruler", 10m),
        new Product("stapler", 50m),
        new Product("lamp", 100m),
        new Product("chair", 150m),
    };



    [Fact]
    public void WhereInRangeExcludeBoth_when_called_on_decimals_keeps_the_strictly_inside_elements()
    {
        var names = Products
            .AsQueryable()
            .WhereInRangeExcludeBoth(p => p.Price, 10m, 100m)
            .Select(p => p.Name);

        Assert.Equal(new[] { "stapler" }, names.ToArray());
    }



    [Fact]
    public void WhereInRangeIncludeBoth_when_called_on_decimals_keeps_the_bounds_too()
    {
        var names = Products
            .AsQueryable()
            .WhereInRangeIncludeBoth(p => p.Price, 10m, 100m)
            .Select(p => p.Name);

        Assert.Equal(new[] { "ruler", "stapler", "lamp" }, names.ToArray());
    }



    [Theory]
    [InlineData(1, 10, new[] { 2, 3, 4, 5, 6, 7, 8, 9 })]
    [InlineData(5, 5, new int[0])]
    [InlineData(10, 1, new int[0])]
    public void WhereInRangeExcludeBoth_when_called_on_integers_keeps_the_strictly_inside_values(int lower, int upper, int[] expected)
    {
        var source = Enumerable.Range(0, 12).ToArray();

        Assert.Equal(expected, source.AsQueryable().WhereInRangeExcludeBoth(x => x, lower, upper).ToArray());
    }



    [Fact]
    public void WhereInRangeIncludeBoth_when_lower_bound_is_NaN_keeps_nothing()
    {
        var source = new[] { 1.0, double.NaN, 5.0, 10.0 };

        Assert.Empty(source.AsQueryable().WhereInRangeIncludeBoth(x => x, double.NaN, 6.0).ToArray());
    }



    [Fact]
    public void WhereInRangeIncludeBoth_when_key_is_NaN_does_not_keep_it()
    {
        var source = new[] { 1.0, double.NaN, 5.0, 10.0 };

        Assert.Equal(new[] { 1.0, 5.0 }, source.AsQueryable().WhereInRangeIncludeBoth(x => x, double.NegativeInfinity, 6.0).ToArray());
    }



    [Fact]
    public void WhereInRangeIncludeBoth_when_called_on_date_times_keeps_the_boundary_days()
    {
        var start = new DateTime(2026, 4, 1, 0, 0, 0, DateTimeKind.Utc);
        var end = new DateTime(2026, 6, 30, 0, 0, 0, DateTimeKind.Utc);
        var dates = new[] { start.AddDays(-1), start, start.AddDays(40), end, end.AddDays(1) };

        Assert.Equal(new[] { start, start.AddDays(40), end }, dates.AsQueryable().WhereInRangeIncludeBoth(d => d, start, end).ToArray());
    }



    [Fact]
    public void WhereInRangeExcludeBoth_when_called_on_strings_agrees_with_CompareTo()
    {
        var expected = Products
            .Where(p => IsBetween(p.Name, "d", "r"))
            .Select(p => p.Name)
            .ToArray();

        var actual = Products
            .AsQueryable()
            .WhereInRangeExcludeBoth(p => p.Name, "d", "r")
            .Select(p => p.Name)
            .ToArray();

        Assert.Equal(expected, actual);
    }



    [Fact]
    public void WhereInRangeIncludeBoth_when_called_on_strings_agrees_with_CompareTo()
    {
        var expected = Products
            .Where(p => IsInRange(p.Name, "lamp", "ruler"))
            .Select(p => p.Name)
            .ToArray();

        var actual = Products
            .AsQueryable()
            .WhereInRangeIncludeBoth(p => p.Name, "lamp", "ruler")
            .Select(p => p.Name)
            .ToArray();

        Assert.Equal(expected, actual);
    }



    [Fact]
    public void WhereInRangeExcludeBoth_when_key_has_no_operators_and_is_not_string_keeps_the_strictly_inside_elements()
    {
        var levels = new[] { new Level(1), new Level(2), new Level(3), new Level(4) }.AsQueryable();

        var values = levels
            .WhereInRangeExcludeBoth(l => l, new Level(1), new Level(4))
            .Select(l => l.Value);

        Assert.Equal(new[] { 2, 3 }, values.ToArray());
    }



    [Fact]
    public void WhereInRangeIncludeBoth_when_key_has_no_operators_and_is_not_string_keeps_the_bounds_too()
    {
        var levels = new[] { new Level(1), new Level(2), new Level(3), new Level(4) }.AsQueryable();

        var values = levels
            .WhereInRangeIncludeBoth(l => l, new Level(2), new Level(3))
            .Select(l => l.Value);

        Assert.Equal(new[] { 2, 3 }, values.ToArray());
    }



    [Fact]
    public void WhereInRangeExcludeBoth_when_key_defines_only_greater_and_less_than_keeps_the_strictly_inside_elements()
    {
        var grades = new[] { new Grade(1), new Grade(2), new Grade(3), new Grade(4) }.AsQueryable();

        var values = grades
            .WhereInRangeExcludeBoth(g => g, new Grade(1), new Grade(4))
            .Select(g => g.Value);

        Assert.Equal(new[] { 2, 3 }, values.ToArray());
    }



    [Fact]
    public void WhereInRangeIncludeBoth_when_key_defines_only_greater_and_less_than_keeps_the_bounds_too()
    {
        var grades = new[] { new Grade(1), new Grade(2), new Grade(3), new Grade(4) }.AsQueryable();

        var values = grades
            .WhereInRangeIncludeBoth(g => g, new Grade(2), new Grade(3))
            .Select(g => g.Value);

        Assert.Equal(new[] { 2, 3 }, values.ToArray());
    }



    [Fact]
    public void WhereInRangeExcludeBoth_when_key_is_nullable_keeps_the_strictly_inside_values_and_drops_nulls()
    {
        var discounts = new decimal?[] { null, 5m, 10m, 50m, 100m, null }.AsQueryable();

        Assert.Equal(new decimal?[] { 50m }, discounts.WhereInRangeExcludeBoth(d => d, 10m, 100m).ToArray());
    }



    [Fact]
    public void WhereInRangeIncludeBoth_when_key_is_nullable_keeps_the_bounds_too_and_drops_nulls()
    {
        var discounts = new decimal?[] { null, 5m, 10m, 50m, 100m, null }.AsQueryable();

        Assert.Equal(new decimal?[] { 10m, 50m, 100m }, discounts.WhereInRangeIncludeBoth(d => d, 10m, 100m).ToArray());
    }



    [Fact]
    public void WhereInRangeIncludeBoth_when_key_is_nullable_without_operators_keeps_matches_and_drops_nulls()
    {
        var flags = new bool?[] { null, false, true }.AsQueryable();

        Assert.Equal(new bool?[] { true }, flags.WhereInRangeIncludeBoth(f => f, true, true).ToArray());
    }



    [Fact]
    public void WhereInRangeExcludeBoth_when_key_is_nullable_without_operators_keeps_nothing_between_false_and_true()
    {
        var flags = new bool?[] { null, false, true }.AsQueryable();

        Assert.Empty(flags.WhereInRangeExcludeBoth(f => f, false, true));
    }



    [Fact]
    public void WhereInRangeExcludeBoth_when_a_string_key_is_null_drops_the_element()
    {
        var names = new[] { "apple", null, "mango", "zebra" }.AsQueryable();

        var kept = names.WhereInRangeExcludeBoth(n => n, "b", "y");

        Assert.Equal(new[] { "mango" }, kept.ToArray());
    }



    [Fact]
    public void WhereInRangeIncludeBoth_when_a_string_key_is_null_drops_the_element()
    {
        var names = new[] { "apple", null, "mango", "zebra" }.AsQueryable();

        var kept = names.WhereInRangeIncludeBoth(n => n, "apple", "mango");

        Assert.Equal(new[] { "apple", "mango" }, kept.ToArray());
    }



    [Fact]
    public void WhereInRangeIncludeBoth_when_a_key_compared_through_the_interface_is_null_drops_the_element()
    {
        var levels = new[] { new Level(1), null, new Level(2), new Level(5) }.AsQueryable();

        var values = levels
            .WhereInRangeIncludeBoth(l => l, new Level(1), new Level(2))
            .Select(l => l!.Value);

        Assert.Equal(new[] { 1, 2 }, values.ToArray());
    }



    [Fact]
    public void WhereInRangeExcludeBoth_when_a_key_compared_with_its_own_operators_is_null_drops_the_element()
    {
        // Grade's > and < read left.Value, so without the null check this would throw.
        var grades = new[] { new Grade(1), null, new Grade(2), new Grade(5) }.AsQueryable();

        var values = grades
            .WhereInRangeExcludeBoth(g => g, new Grade(1), new Grade(5))
            .Select(g => g!.Value);

        Assert.Equal(new[] { 2 }, values.ToArray());
    }



    [Fact]
    public void WhereInRangeExcludeBoth_when_key_operators_do_not_return_bool_keeps_the_strictly_inside_elements()
    {
        var verdicts = new[] { new Verdict(1), new Verdict(2), new Verdict(3), new Verdict(4) }.AsQueryable();

        var values = verdicts
            .WhereInRangeExcludeBoth(v => v, new Verdict(1), new Verdict(4))
            .Select(v => v.Value);

        Assert.Equal(new[] { 2, 3 }, values.ToArray());
    }



    [Fact]
    public void Verdict_operators_when_called_return_the_greater_and_the_lesser_operand()
    {
        var one = new Verdict(1);
        var two = new Verdict(2);

        Assert.Same(two, one > two);
        Assert.Same(two, two > one);
        Assert.Same(one, one < two);
        Assert.Same(one, two < one);
    }



    [Theory]
    [InlineData(RangeBounds.ExcludeBoth, new[] { 2, 3 })]
    [InlineData(RangeBounds.ExcludeUpper, new[] { 1, 2, 3 })]
    [InlineData(RangeBounds.ExcludeLower, new[] { 2, 3, 4 })]
    [InlineData(RangeBounds.IncludeBoth, new[] { 1, 2, 3, 4 })]
    public void WhereInRange_when_called_on_integers_keeps_the_bounds_the_flags_include(RangeBounds bounds, int[] expected)
    {
        var source = Enumerable.Range(0, 6).AsQueryable();

        Assert.Equal(expected, source.WhereInRange(x => x, 1, 4, bounds).ToArray());
    }



    [Fact]
    public void WhereInRange_when_called_on_date_times_with_ExcludeUpper_keeps_the_start_and_drops_the_end()
    {
        var start = new DateTime(2026, 4, 1, 0, 0, 0, DateTimeKind.Utc);
        var end = new DateTime(2026, 7, 1, 0, 0, 0, DateTimeKind.Utc);
        var dates = new[] { start.AddTicks(-1), start, end.AddTicks(-1), end };

        Assert.Equal(new[] { start, end.AddTicks(-1) }, dates.AsQueryable().WhereInRange(d => d, start, end, RangeBounds.ExcludeUpper).ToArray());
    }



    [Fact]
    public void WhereInRange_when_key_is_nullable_with_ExcludeLower_keeps_the_upper_bound_and_drops_nulls()
    {
        var discounts = new decimal?[] { null, 10m, 50m, 100m }.AsQueryable();

        Assert.Equal(new decimal?[] { 50m, 100m }, discounts.WhereInRange(d => d, 10m, 100m, RangeBounds.ExcludeLower).ToArray());
    }



    [Fact]
    public void WhereInRange_when_key_has_no_operators_and_bounds_is_ExcludeUpper_keeps_the_lower_bound_only()
    {
        var levels = new[] { new Level(1), null, new Level(2), new Level(3) }.AsQueryable();

        var values = levels
            .WhereInRange(l => l, new Level(1), new Level(3), RangeBounds.ExcludeUpper)
            .Select(l => l!.Value);

        Assert.Equal(new[] { 1, 2 }, values.ToArray());
    }



    // The reference the filters must agree with: the same CompareTo calls the in-memory
    // IsBetween / IsInRange of Wolfgang.Extensions.IComparable make.
    private static bool IsBetween<T>(T value, T lower, T upper) where T : IComparable<T> =>
        value.CompareTo(lower) > 0 && value.CompareTo(upper) < 0;



    private static bool IsInRange<T>(T value, T lower, T upper) where T : IComparable<T> =>
        value.CompareTo(lower) >= 0 && value.CompareTo(upper) <= 0;
}
