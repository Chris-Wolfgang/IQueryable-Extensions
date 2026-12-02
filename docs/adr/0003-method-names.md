# ADR 0003 — The methods are `WhereInRangeExclusive` and `WhereInRangeInclusive`

- **Status:** Accepted
- **Date:** 2026-12-01
- **Deciders:** Chris Wolfgang

## Context

The filters started as `WhereBetween` (both bounds exclusive) and `WhereInRange` (both inclusive), mirroring
`IsBetween` and `IsInRange` in Wolfgang.Extensions.IComparable. This library's callers write queries that become SQL,
and SQL's `BETWEEN` includes both ends. A method named `WhereBetween` that excludes them invites exactly the wrong
assumption, and neither name says how the bounds are treated (#43).

## Decision

We will name the methods `WhereInRangeExclusive` and `WhereInRangeInclusive` (#44). The name states the treatment of
the bounds, and nothing in it suggests SQL's `BETWEEN`. The rename was made before the first release, so no published
API changed.

## Alternatives considered

- **Keep `WhereBetween` / `WhereInRange`.** Consistent with the IComparable package, but misleading next to SQL.
- **One method with an inclusivity parameter** (a `bool` or an enum). The call site reads worse, and a `bool` argument
  hides which meaning `true` has.
- **Generate SQL `BETWEEN` for the inclusive form.** The library emits expression trees, not SQL; the provider chooses
  the SQL, and EF Core writes `>=` / `<=`.

## Consequences

- The names differ from their in-memory counterparts: `IsBetween` pairs with `WhereInRangeExclusive` and `IsInRange`
  with `WhereInRangeInclusive`. The README states the mapping.
- A half-open range (one bound inclusive, one exclusive) has no method. Adding one means a new name, not a parameter.
