using System;
using System.Diagnostics.CodeAnalysis;

namespace Wolfgang.Extensions.IQueryable.Benchmarks;

/// <summary>
/// Implements <see cref="IComparable{T}"/> and defines no comparison operators, so the filter
/// compares it through the interface.
/// </summary>
[SuppressMessage
(
    "Design",
    "MA0097:A class that implements IComparable<T> or IComparable should override comparison operators",
    Justification = "The type exists to model a comparable type WITHOUT operators; defining them would send the filter down the operator path this benchmark is there to avoid."
)]
[SuppressMessage
(
    "Design",
    "MA0096:A class that implements IComparable<T> should also implement IEquatable<T>",
    Justification = "No benchmark compares two Tier instances for equality."
)]
[SuppressMessage
(
    "Major Code Smell",
    "S1210:\"Equals\" and the comparison operators should be overridden when implementing \"IComparable\"",
    Justification = "Same reason as MA0097: the type must have no comparison operators."
)]
public sealed class Tier : IComparable<Tier>
{
    /// <summary>Initializes a tier.</summary>
    public Tier(int value)
    {
        Value = value;
    }



    /// <summary>The tier's rank.</summary>
    public int Value { get; }



    /// <inheritdoc />
    public int CompareTo(Tier? other) => other is null ? 1 : Value.CompareTo(other.Value);
}
