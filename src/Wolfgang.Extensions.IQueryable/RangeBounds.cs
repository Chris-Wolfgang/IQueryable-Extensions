using System;
using System.Diagnostics.CodeAnalysis;

namespace Wolfgang.Extensions.IQueryable;

/// <summary>
/// Which bounds of a range <c>QueryableRangeExtensions.WhereInRange</c> includes.
/// </summary>
/// <remarks>
/// The two flags combine into the four ways to treat a range's bounds, so every combination of
/// them is valid. Any other value makes <c>WhereInRange</c> throw
/// <see cref="ArgumentOutOfRangeException"/>.
/// </remarks>
/// <example>
/// <code>
/// // A half-open date range: from the start of April, up to but not including the start of July.
/// db.Orders.WhereInRange(o =&gt; o.Placed, new DateTime(2026, 4, 1), new DateTime(2026, 7, 1), RangeBounds.IncludeLower);
/// </code>
/// </example>
[Flags]
[SuppressMessage
(
    "Minor Code Smell",
    "S2346:Flags enumerations zero-value members should be named \"None\"",
    Justification = "Zero means neither bound is included, so Exclusive names the range it builds; None would read as no range at all. ADR 0003."
)]
public enum RangeBounds
{
    /// <summary>Neither bound is included: <c>lowerBound &lt; key &lt; upperBound</c>.</summary>
    Exclusive = 0,

    /// <summary>The lower bound is included: <c>lowerBound &lt;= key &lt; upperBound</c>.</summary>
    IncludeLower = 1,

    /// <summary>The upper bound is included: <c>lowerBound &lt; key &lt;= upperBound</c>.</summary>
    IncludeUpper = 2,

    /// <summary>Both bounds are included: <c>lowerBound &lt;= key &lt;= upperBound</c>.</summary>
    Inclusive = IncludeLower | IncludeUpper,
}
