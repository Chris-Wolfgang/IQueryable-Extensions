# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]
## [0.1.0] - 2026-12-07

### Added

- Add `WhereInRangeExcludeBoth` and `WhereInRangeIncludeBoth` for `IQueryable<T>`, which build the range comparison as an expression tree that LINQ providers such as EF Core evaluate in SQL, with the bounds sent as parameters (`@lowerBound` and `@upperBound` from EF Core 10). (#75)
- A key type with `bool` comparison operators is compared with `>` / `<` / `>=` / `<=`, each operator checked on its own; `string` keys call `string.CompareTo`, which EF Core translates; any other `IComparable<T>` key falls back to `CompareTo`. (#75)
- A null bound throws `ArgumentNullException`, and an element whose key is null is never kept, in memory or in the database. (#75)
- Nullable keys are accepted with non-nullable bounds: nullable value types (`decimal?`, `DateTime?`, `int?`, ...) through a second overload of each method, and nullable reference types (`string?`) as they are. (#35)
- Add `WhereInRange` with a `RangeBounds` argument (`IncludeBoth`, `ExcludeLower`, `ExcludeUpper`, `ExcludeBoth`; the zero value is `IncludeBoth`), so a query can include one bound and exclude the other; `WhereInRangeExcludeBoth` and `WhereInRangeIncludeBoth` are shorthands for the two symmetric cases. (#76)
- Targets `net462`, `netstandard2.0`, `net8.0`, `net10.0` and `net11.0`; trim- and Native-AOT-compatible on `net8.0` and later. (#75)

### Documentation

- The docs now state that `double` / `float` keys compare with the operators (a NaN key or a NaN bound keeps nothing, unlike `CompareTo`) and that a database can order `Guid` keys differently from .NET. (#85)
- The XML remarks on `QueryableRangeExtensions` now say the key selector is evaluated up to four times per element in memory for a nullable value-type key without comparison operators. (#84)

[Unreleased]: https://github.com/Chris-Wolfgang/IQueryable-Extensions/compare/v0.1.0...HEAD
[0.1.0]: https://github.com/Chris-Wolfgang/IQueryable-Extensions/compare/7f0a79dc7688ae2370bf047b6664c664d2cab163...v0.1.0
