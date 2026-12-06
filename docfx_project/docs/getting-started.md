# Getting Started

This guide shows how to install Wolfgang.Extensions.IQueryable and filter a query by a range.

## Prerequisites

- A project that targets .NET Framework 4.6.2 or later, .NET Standard 2.0, or .NET 8.0 or later.
- A LINQ provider that exposes `IQueryable<T>`, such as Entity Framework Core. The methods also work on in-memory data through `AsQueryable()`.

## Installation

### Via the .NET CLI

```bash
dotnet add package Wolfgang.Extensions.IQueryable
```

### Via Package Manager Console

```powershell
Install-Package Wolfgang.Extensions.IQueryable
```

## Quick Start

Add the namespace, then call `WhereInRange`, `WhereInRangeExcludeBoth` or `WhereInRangeIncludeBoth` on any `IQueryable<T>`:

```csharp
using Microsoft.EntityFrameworkCore;
using Wolfgang.Extensions.IQueryable;

// Both bounds inclusive. EF Core sends this to the database as
//   WHERE "o"."Total" >= @lowerBound AND "o"."Total" <= @upperBound
var midSizedOrders = await db.Orders
    .WhereInRangeIncludeBoth(o => o.Total, 100m, 500m)
    .ToListAsync();

// Half-open: the first day of the quarter is included, the first day of the next is not.
//   WHERE "o"."Placed" >= @lowerBound AND "o"."Placed" < @upperBound
var duringQ2 = await db.Orders
    .WhereInRange(o => o.Placed, new DateTime(2026, 4, 1), new DateTime(2026, 7, 1), RangeBounds.ExcludeUpper)
    .ToListAsync();
```

| Call | Comparison |
|---|---|
| `WhereInRange(keySelector, lowerBound, upperBound, RangeBounds.IncludeBoth)` | `lowerBound <= key <= upperBound` |
| `WhereInRange(keySelector, lowerBound, upperBound, RangeBounds.ExcludeLower)` | `lowerBound < key <= upperBound` |
| `WhereInRange(keySelector, lowerBound, upperBound, RangeBounds.ExcludeUpper)` | `lowerBound <= key < upperBound` |
| `WhereInRange(keySelector, lowerBound, upperBound, RangeBounds.ExcludeBoth)` | `lowerBound < key < upperBound` |
| `WhereInRangeExcludeBoth(keySelector, lowerBound, upperBound)` | Shorthand for `RangeBounds.ExcludeBoth` |
| `WhereInRangeIncludeBoth(keySelector, lowerBound, upperBound)` | Shorthand for `RangeBounds.IncludeBoth` |

`RangeBounds` is a `[Flags]` enum whose flags exclude a bound, so `ExcludeBoth` is `ExcludeLower | ExcludeUpper` and the zero value is `IncludeBoth`. The argument has no default, so the call always says which bounds are excluded; any value other than the four throws `ArgumentOutOfRangeException`.

SQL's `BETWEEN` includes both ends, so it matches `RangeBounds.IncludeBoth`, not the exclusive form.

The bounds are captured the way a local variable is, so the provider sends them as query parameters and not as SQL literals. EF Core 10 names them `@lowerBound` and `@upperBound`; EF Core 8 and 9 name them `@__lowerBound_0` and `@__upperBound_1`.

## Which key types work

The key type must implement `IComparable<T>` of itself. How the comparison is built depends on the type:

| Key type | Comparison built | Translation |
|---|---|---|
| Numbers, `decimal`, `DateTime`, `DateOnly`, `char` and other types with comparison operators | `>` / `<` / `>=` / `<=` | Translated by providers that support the type |
| `string` | `string.CompareTo(string)` | EF Core rewrites it to a SQL comparison |
| `Guid` | Operators on .NET 7 and later; `IComparable<Guid>.CompareTo` before .NET 7 (.NET Framework, .NET Core 3.1, .NET 5 and .NET 6) | Depends on the provider |
| Any other `IComparable<T>` type (for example `bool`, or your own type without operators) | `IComparable<T>.CompareTo` | Works in memory; EF Core does not translate it |

Whether a comparison reaches the database is the provider's decision. For example, EF Core's SQLite provider does not translate comparisons on `DateTimeOffset` or `TimeSpan`.

## Common Issues

### Nullable columns

A nullable value-type key (`decimal?`, `DateTime?`, `int?`, ...) is handled by a second overload of each method. The bounds are not nullable, and a row whose key is null is never kept:

```csharp
// WHERE "o"."Discount" >= @lowerBound AND "o"."Discount" <= @upperBound
var discounted = db.Orders.WhereInRangeIncludeBoth(o => o.Discount, 1m, 5m);
```

### An enum key does not compile

Enums implement only the non-generic `IComparable`, so they fail with CS0315. Compare the underlying number instead:

```csharp
var open = db.Orders.WhereInRangeIncludeBoth(o => (int)o.Status, (int)Status.New, (int)Status.Shipped);
```

### "The LINQ expression could not be translated"

The provider cannot translate the comparison for that key type. See [Which key types work](#which-key-types-work).

### The lower bound is above the upper bound

No element can satisfy both comparisons, so the query returns nothing. The bounds are not swapped.

### The query casts the column

Pass bounds of the key's own type. Bounds of a wider type (`long` bounds for an `int` column, say) make the key the wider type, and the database then casts the column (`CAST("Qty" AS INTEGER) >= @lowerBound`), which can stop it using an index.

### Null bounds and null keys

A null bound throws `ArgumentNullException`. An element whose key is null (a null `string`, say) is never kept: the database does not match `NULL`, and the filter checks a reference-type key for null before comparing it, so an in-memory query drops the element too.

### String results differ between memory and the database

In memory, strings are compared with `string.CompareTo`, which uses the current culture. In the database, the column's collation decides. Results can differ for mixed case or accented text.

### Floating-point keys and NaN

`double` and `float` keys are compared with the `>` / `<` / `>=` / `<=` operators, the same as a hand-written `Where`. Every comparison with NaN is false, so an element whose key is NaN is never kept, and a NaN bound keeps nothing. `CompareTo` (and `IsBetween` / `IsInRange`) orders NaN below every other value instead.

### Guid order in the database

A database can order `Guid` values differently from .NET. SQL Server sorts `uniqueidentifier` by a different byte order than `Guid.CompareTo`, so a translated `Guid` range can return different rows than the same query in memory.

## Next Steps

- Explore the [API Reference](../api/index.md) for detailed documentation
- Read the [Introduction](introduction.md) to learn more about Wolfgang.Extensions.IQueryable

## Additional Resources

- [GitHub Repository](https://github.com/Chris-Wolfgang/IQueryable-Extensions)
- [Contributing Guidelines](https://github.com/Chris-Wolfgang/IQueryable-Extensions/blob/main/CONTRIBUTING.md)
- [Report an Issue](https://github.com/Chris-Wolfgang/IQueryable-Extensions/issues)
