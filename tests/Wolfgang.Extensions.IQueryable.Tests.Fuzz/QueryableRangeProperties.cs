using System;
using System.Linq;
using FsCheck;
using FsCheck.Fluent;

namespace Wolfgang.Extensions.IQueryable.Tests.Fuzz;

/// <summary>
/// Property-based tests for <c>WhereInRangeExcludeBoth</c> / <c>WhereInRangeIncludeBoth</c>. Each property runs the
/// filter over LINQ-to-Objects and checks it against a reference written with plain
/// <c>CompareTo</c> (the calls <c>IsBetween</c> / <c>IsInRange</c> of
/// <c>Wolfgang.Extensions.IComparable</c> make), so any added or lost semantic shows up as a
/// counter-example. The bounds are not put in order: an inverted range must keep nothing.
/// <c>double</c> is the exception: its operators and <c>CompareTo</c> disagree on NaN, and the
/// filters use the operators, so its properties check against the operators and compare with
/// <c>CompareTo</c> only for NaN-free values.
/// </summary>
public class QueryableRangeProperties
{
    [FuzzProperty]
    public Property WhereInRangeExcludeBoth_on_int_matches_CompareTo() =>
        Prop.ForAll<NonEmptyArray<int>, int, int>((values, lower, upper) =>
            values.Get
                .AsQueryable()
                .WhereInRangeExcludeBoth(x => x, lower, upper)
                .SequenceEqual(values.Get.Where(x => IsBetween(x, lower, upper))));



    [FuzzProperty]
    public Property WhereInRangeIncludeBoth_on_int_matches_CompareTo() =>
        Prop.ForAll<NonEmptyArray<int>, int, int>((values, lower, upper) =>
            values.Get
                .AsQueryable()
                .WhereInRangeIncludeBoth(x => x, lower, upper)
                .SequenceEqual(values.Get.Where(x => IsInRange(x, lower, upper))));



    [FuzzProperty]
    public Property WhereInRangeExcludeBoth_on_decimal_matches_CompareTo() =>
        Prop.ForAll<NonEmptyArray<decimal>, decimal, decimal>((values, lower, upper) =>
            values.Get
                .AsQueryable()
                .WhereInRangeExcludeBoth(x => x, lower, upper)
                .SequenceEqual(values.Get.Where(x => IsBetween(x, lower, upper))));



    [FuzzProperty]
    public Property WhereInRangeIncludeBoth_on_DateTime_matches_CompareTo() =>
        Prop.ForAll<NonEmptyArray<DateTime>, DateTime, DateTime>((values, lower, upper) =>
            values.Get
                .AsQueryable()
                .WhereInRangeIncludeBoth(x => x, lower, upper)
                .SequenceEqual(values.Get.Where(x => IsInRange(x, lower, upper))));



    [FuzzProperty]
    public Property WhereInRangeIncludeBoth_on_nullable_int_matches_CompareTo_and_drops_nulls() =>
        Prop.ForAll<NonEmptyArray<int?>, int, int>((values, lower, upper) =>
            values.Get
                .AsQueryable()
                .WhereInRangeIncludeBoth(x => x, lower, upper)
                .SequenceEqual(values.Get.Where(x => x.HasValue && IsInRange(x.Value, lower, upper))));



    [FuzzProperty]
    public Property WhereInRangeExcludeBoth_on_string_matches_CompareTo() =>
        Prop.ForAll<NonEmptyArray<NonNull<string>>, NonNull<string>, NonNull<string>>((values, lower, upper) =>
        {
            var strings = values.Get
                .Select(s => s.Get)
                .ToArray();

            return strings
                .AsQueryable()
                .WhereInRangeExcludeBoth(s => s, lower.Get, upper.Get)
                .SequenceEqual(strings.Where(s => IsBetween(s, lower.Get, upper.Get)));
        });



    [FuzzProperty]
    public Property WhereInRangeIncludeBoth_on_string_matches_CompareTo() =>
        Prop.ForAll<NonEmptyArray<NonNull<string>>, NonNull<string>, NonNull<string>>((values, lower, upper) =>
        {
            var strings = values.Get
                .Select(s => s.Get)
                .ToArray();

            return strings
                .AsQueryable()
                .WhereInRangeIncludeBoth(s => s, lower.Get, upper.Get)
                .SequenceEqual(strings.Where(s => IsInRange(s, lower.Get, upper.Get)));
        });



    [FuzzProperty]
    public Property WhereInRangeIncludeBoth_on_string_with_nulls_matches_CompareTo_and_drops_nulls() =>
        Prop.ForAll<NonEmptyArray<string?>, NonNull<string>, NonNull<string>>((values, lower, upper) =>
            values.Get
                .AsQueryable()
                .WhereInRangeIncludeBoth(s => s, lower.Get, upper.Get)
                .SequenceEqual(values.Get.Where(s => s is not null && IsInRange(s, lower.Get, upper.Get))));



    [FuzzProperty]
    public Property WhereInRangeIncludeBoth_on_double_matches_the_operators() =>
        Prop.ForAll<NonEmptyArray<double>, double, double>((values, lower, upper) =>
            values.Get
                .AsQueryable()
                .WhereInRangeIncludeBoth(x => x, lower, upper)
                .SequenceEqual(values.Get.Where(x => x >= lower && x <= upper)));



    [FuzzProperty]
    public Property WhereInRangeExcludeBoth_on_double_matches_the_operators() =>
        Prop.ForAll<NonEmptyArray<double>, double, double>((values, lower, upper) =>
            values.Get
                .AsQueryable()
                .WhereInRangeExcludeBoth(x => x, lower, upper)
                .SequenceEqual(values.Get.Where(x => x > lower && x < upper)));



    [FuzzProperty]
    public Property WhereInRangeIncludeBoth_on_double_without_NaN_matches_CompareTo() =>
        Prop.ForAll<NonEmptyArray<NormalFloat>, NormalFloat, NormalFloat>((values, lower, upper) =>
        {
            var doubles = values.Get
                .Select(d => d.Get)
                .ToArray();

            return doubles
                .AsQueryable()
                .WhereInRangeIncludeBoth(x => x, lower.Get, upper.Get)
                .SequenceEqual(doubles.Where(x => IsInRange(x, lower.Get, upper.Get)));
        });



    [FuzzProperty]
    public Property WhereInRange_on_int_matches_CompareTo_for_every_RangeBounds() =>
        Prop.ForAll<NonEmptyArray<int>, int, int>((values, lower, upper) =>
            new[] { RangeBounds.ExcludeBoth, RangeBounds.ExcludeUpper, RangeBounds.ExcludeLower, RangeBounds.IncludeBoth }
                .All(bounds => values.Get
                    .AsQueryable()
                    .WhereInRange(x => x, lower, upper, bounds)
                    .SequenceEqual(values.Get.Where(x => IsWithin(x, lower, upper, bounds)))));



    private static bool IsWithin<T>(T value, T lower, T upper, RangeBounds bounds) where T : IComparable<T>
    {
        var lowerComparison = value.CompareTo(lower);
        var upperComparison = value.CompareTo(upper);

        var aboveLower = bounds.HasFlag(RangeBounds.ExcludeLower) ? lowerComparison > 0 : lowerComparison >= 0;
        var belowUpper = bounds.HasFlag(RangeBounds.ExcludeUpper) ? upperComparison < 0 : upperComparison <= 0;

        return aboveLower && belowUpper;
    }



    private static bool IsBetween<T>(T value, T lower, T upper) where T : IComparable<T> =>
        value.CompareTo(lower) > 0 && value.CompareTo(upper) < 0;



    private static bool IsInRange<T>(T value, T lower, T upper) where T : IComparable<T> =>
        value.CompareTo(lower) >= 0 && value.CompareTo(upper) <= 0;
}
