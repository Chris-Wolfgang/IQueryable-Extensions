using System;

namespace Wolfgang.Extensions.IQueryable.Benchmarks;

/// <summary>The element type the benchmarks filter.</summary>
public sealed class Row
{
    /// <summary>A key with comparison operators.</summary>
    public decimal Price { get; } = 50m;



    /// <summary>A nullable value-type key.</summary>
    public decimal? Discount { get; } = 50m;



    /// <summary>A string key.</summary>
    public string? Name { get; } = "m";



    /// <summary>A key that is only comparable through <see cref="IComparable{T}"/>.</summary>
    public Tier? Tier { get; } = new(2);
}
