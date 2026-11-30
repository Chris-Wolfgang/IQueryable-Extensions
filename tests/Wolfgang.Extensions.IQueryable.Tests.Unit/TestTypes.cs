using System;
using System.Diagnostics.CodeAnalysis;

namespace Wolfgang.Extensions.IQueryable.Tests.Unit;

[ExcludeFromCodeCoverage]
internal sealed class Product
{
    public Product(string name, decimal price)
    {
        Name = name;
        Price = price;
    }



    public string Name { get; }



    public decimal Price { get; }
}



/// <summary>
/// Implements <see cref="IComparable{T}"/> explicitly and defines no comparison operators, so
/// the filter has to compare through the interface.
/// </summary>
[ExcludeFromCodeCoverage]
[SuppressMessage
(
    "Design",
    "MA0097:A class that implements IComparable<T> or IComparable should override comparison operators",
    Justification = "The fixture exists to model a comparable type WITHOUT operators; defining them would send WhereBetween down the operator path this fixture is there to avoid."
)]
[SuppressMessage
(
    "Major Code Smell",
    "S1210:\"Equals\" and the comparison operators should be overridden when implementing \"IComparable\"",
    Justification = "Same reason as MA0097: the fixture must have no comparison operators."
)]
internal sealed class Level : IComparable<Level>, IEquatable<Level>
{
    public Level(int value)
    {
        Value = value;
    }



    public int Value { get; }



    int IComparable<Level>.CompareTo(Level? other) => other is null ? 1 : Value.CompareTo(other.Value);



    public bool Equals(Level? other) => other is not null && Value == other.Value;



    public override bool Equals(object? obj) => Equals(obj as Level);



    public override int GetHashCode() => Value;
}
