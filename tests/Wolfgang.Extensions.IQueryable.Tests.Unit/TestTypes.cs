using System;
using System.Diagnostics.CodeAnalysis;

namespace Wolfgang.Extensions.IQueryable.Tests.Unit;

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
[SuppressMessage
(
    "Design",
    "MA0097:A class that implements IComparable<T> or IComparable should override comparison operators",
    Justification = "The fixture exists to model a comparable type WITHOUT operators; defining them would send WhereInRangeExcludeBoth down the operator path this fixture is there to avoid."
)]
[SuppressMessage
(
    "Design",
    "MA0096:A class that implements IComparable<T> should also implement IEquatable<T>",
    Justification = "No test compares two Level instances for equality; an Equals the suite never calls would be dead test code."
)]
[SuppressMessage
(
    "Major Code Smell",
    "S1210:\"Equals\" and the comparison operators should be overridden when implementing \"IComparable\"",
    Justification = "Same reason as MA0097: the fixture must have no comparison operators."
)]
internal sealed class Level : IComparable<Level>
{
    public Level(int value)
    {
        Value = value;
    }



    public int Value { get; }



    int IComparable<Level>.CompareTo(Level? other) => other is null ? 1 : Value.CompareTo(other.Value);
}



/// <summary>
/// Defines <c>&gt;</c> and <c>&lt;</c> but not <c>&gt;=</c> and <c>&lt;=</c> (C# only requires
/// each pair together), so <c>WhereInRangeExcludeBoth</c> can use its operators while
/// <c>WhereInRangeIncludeBoth</c> has to fall back to <c>CompareTo</c>.
/// </summary>
[SuppressMessage
(
    "Design",
    "MA0097:A class that implements IComparable<T> or IComparable should override comparison operators",
    Justification = "The fixture exists to model a type with only one operator pair."
)]
[SuppressMessage
(
    "Major Code Smell",
    "S1210:\"Equals\" and the comparison operators should be overridden when implementing \"IComparable\"",
    Justification = "Same reason as MA0097: the fixture must define only > and <."
)]
[SuppressMessage
(
    "Design",
    "MA0096:A class that implements IComparable<T> should also implement IEquatable<T>",
    Justification = "No test compares two Grade instances for equality; an Equals the suite never calls would be dead test code."
)]
internal sealed class Grade : IComparable<Grade>
{
    public Grade(int value)
    {
        Value = value;
    }



    public int Value { get; }



    public static bool operator >(Grade left, Grade right) => left.Value > right.Value;



    public static bool operator <(Grade left, Grade right) => left.Value < right.Value;



    public int CompareTo(Grade? other) => other is null ? 1 : Value.CompareTo(other.Value);
}



/// <summary>
/// Defines <c>&gt;</c> and <c>&lt;</c> that return a <see cref="Verdict"/>, not a
/// <see cref="bool"/>, which C# allows. Such operators cannot form a predicate, so both filters
/// have to compare through <c>CompareTo</c>.
/// </summary>
[SuppressMessage
(
    "Design",
    "MA0097:A class that implements IComparable<T> or IComparable should override comparison operators",
    Justification = "The fixture exists to model comparison operators that do not return bool."
)]
[SuppressMessage
(
    "Major Code Smell",
    "S1210:\"Equals\" and the comparison operators should be overridden when implementing \"IComparable\"",
    Justification = "Same reason as MA0097: the fixture's operators must not return bool."
)]
[SuppressMessage
(
    "Design",
    "MA0096:A class that implements IComparable<T> should also implement IEquatable<T>",
    Justification = "No test compares two Verdict instances for equality; an Equals the suite never calls would be dead test code."
)]
internal sealed class Verdict : IComparable<Verdict>
{
    public Verdict(int value)
    {
        Value = value;
    }



    public int Value { get; }



    public static Verdict operator >(Verdict left, Verdict right) => left.Value > right.Value ? left : right;



    public static Verdict operator <(Verdict left, Verdict right) => left.Value < right.Value ? left : right;



    public int CompareTo(Verdict? other) => other is null ? 1 : Value.CompareTo(other.Value);
}
