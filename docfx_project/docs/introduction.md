# Introduction

Welcome to Wolfgang.Extensions.IQueryable!

## Overview

Extension methods for `IQueryable<T>` that LINQ providers such as EF Core translate to server-side SQL.

The package adds a range filter, `WhereInRange`, whose `RangeBounds` argument says which bounds are included, and two shorthands, `WhereInRangeExcludeBoth` and `WhereInRangeIncludeBoth`. They are the `IQueryable<T>` counterparts of `IsBetween` and `IsInRange` from [Wolfgang.Extensions.IComparable](https://github.com/Chris-Wolfgang/IComparable-Extensions). Calling those inside a `Where` lambda gives the provider an opaque method call that it cannot translate, so the filter either fails or runs on the client. These methods build the comparison as an expression tree instead, so the database does the filtering.

## Key Features

- **`WhereInRange`**: keeps the elements whose key is between the two bounds, each bound included or not as the `RangeBounds` argument says, including half-open ranges such as a date range that includes its start and excludes its end.
- **`WhereInRangeExcludeBoth`**: shorthand for `RangeBounds.ExcludeBoth`, the elements strictly between the two bounds.
- **`WhereInRangeIncludeBoth`**: shorthand for `RangeBounds.IncludeBoth`, the elements within the two bounds, both inclusive.
- **Server-side evaluation**: key types with comparison operators become plain `>` / `<` / `>=` / `<=`, and `string` keys become a SQL comparison under EF Core.
- **Parameterized bounds**: the bounds are sent as query parameters, not as SQL literals.
- **Trim- and Native-AOT-compatible** on .NET 8.0 and later.

## Getting Help

If you need help with Wolfgang.Extensions.IQueryable, please:

- Check the [Getting Started](getting-started.md) guide
- Review the [API Reference](../api/index.md)
- Visit the [GitHub repository](https://github.com/Chris-Wolfgang/IQueryable-Extensions)
- Open an issue on [GitHub Issues](https://github.com/Chris-Wolfgang/IQueryable-Extensions/issues)
