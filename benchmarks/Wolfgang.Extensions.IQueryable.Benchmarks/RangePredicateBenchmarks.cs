using System;
using System.Linq;
using System.Linq.Expressions;
using BenchmarkDotNet.Attributes;

namespace Wolfgang.Extensions.IQueryable.Benchmarks;

/// <summary>
/// Measures what a call to <c>WhereInRangeExcludeBoth</c> / <c>WhereInRangeIncludeBoth</c> costs:
/// building the predicate and appending it to the query. Nothing is enumerated, because the
/// library's work ends when the query is composed; running it is the provider's cost. Each
/// benchmark returns the composed query's expression, since BenchmarkDotNet rejects a method
/// that returns an unexecuted query. The
/// baseline is the hand-written <c>Where</c> the methods replace, for which the compiler emits
/// the expression tree. One benchmark per path the predicate builder can take.
/// </summary>
[MemoryDiagnoser]
[RankColumn]
public class RangePredicateBenchmarks
{
    private readonly IQueryable<Row> _rows = Array.Empty<Row>().AsQueryable();

    private readonly decimal _lowerPrice = 10m;

    private readonly decimal _upperPrice = 100m;

    private readonly Tier _lowerTier = new(1);

    private readonly Tier _upperTier = new(4);



    [Benchmark(Baseline = true)]
    public Expression Manual_Where_Decimal()
    {
        var lowerBound = _lowerPrice;
        var upperBound = _upperPrice;

        return _rows.Where(r => r.Price > lowerBound && r.Price < upperBound).Expression;
    }



    /// <summary>A key with comparison operators: plain <c>&gt;</c> and <c>&lt;</c>.</summary>
    [Benchmark]
    public Expression WhereInRangeExcludeBoth_Decimal() =>
        _rows.WhereInRangeExcludeBoth(r => r.Price, _lowerPrice, _upperPrice).Expression;



    /// <summary>A nullable value-type key: lifted comparisons.</summary>
    [Benchmark]
    public Expression WhereInRangeIncludeBoth_NullableDecimal() =>
        _rows.WhereInRangeIncludeBoth(r => r.Discount, _lowerPrice, _upperPrice).Expression;



    /// <summary>A string key: a null check and <c>string.CompareTo</c>.</summary>
    [Benchmark]
    public Expression WhereInRangeIncludeBoth_String() =>
        _rows.WhereInRangeIncludeBoth(r => r.Name, "d", "r").Expression;



    /// <summary>A key without operators: a null check and <c>IComparable&lt;T&gt;.CompareTo</c>.</summary>
    [Benchmark]
    public Expression WhereInRangeIncludeBoth_InterfaceCompared() =>
        _rows.WhereInRangeIncludeBoth(r => r.Tier, _lowerTier, _upperTier).Expression;
}
