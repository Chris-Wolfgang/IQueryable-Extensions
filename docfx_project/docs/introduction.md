# Introduction

Welcome to Wolfgang.Extensions.IQueryable!

## Overview

Extension methods for `IQueryable<T>` that LINQ providers such as EF Core translate to server-side SQL.

The package adds two range filters, `WhereInRangeExclusive` and `WhereInRangeInclusive`. They are the `IQueryable<T>` counterparts of `IsBetween` and `IsInRange` from [Wolfgang.Extensions.IComparable](https://github.com/Chris-Wolfgang/IComparable-Extensions). Calling those inside a `Where` lambda gives the provider an opaque method call that it cannot translate, so the filter either fails or runs on the client. These methods build the comparison as an expression tree instead, so the database does the filtering.

## Key Features

- **`WhereInRangeExclusive`**: keeps the elements whose key is strictly between the two bounds.
- **`WhereInRangeInclusive`**: keeps the elements whose key is within the two bounds, both inclusive.
- **Server-side evaluation**: key types with comparison operators become plain `>` / `<` / `>=` / `<=`, and `string` keys become a SQL comparison under EF Core.
- **Parameterized bounds**: the bounds are sent as query parameters, not as SQL literals.
- **Trim- and Native-AOT-compatible** on .NET 8.0 and later.

## Getting Help

If you need help with Wolfgang.Extensions.IQueryable, please:

- Check the [Getting Started](getting-started.md) guide
- Review the [API Reference](../api/index.md)
- Visit the [GitHub repository](https://github.com/Chris-Wolfgang/IQueryable-Extensions)
- Open an issue on [GitHub Issues](https://github.com/Chris-Wolfgang/IQueryable-Extensions/issues)
