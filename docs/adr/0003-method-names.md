# ADR 0003 — One `WhereInRange` method with a `RangeBounds` argument, plus include-both and exclude-both shorthands

- **Status:** Accepted
- **Date:** 2026-12-02
- **Deciders:** Chris Wolfgang

## Context

The filters started as `WhereBetween` (both bounds exclusive) and `WhereInRange` (both inclusive), mirroring
`IsBetween` and `IsInRange` in Wolfgang.Extensions.IComparable. This library's callers write queries that become SQL,
and SQL's `BETWEEN` includes both ends. A method named `WhereBetween` that excludes them invites exactly the wrong
assumption, and neither name says how the bounds are treated (#43). They were renamed `WhereInRangeExclusive` and
`WhereInRangeInclusive` (#44), and later `WhereInRangeExcludeBoth` and `WhereInRangeIncludeBoth` (below).

That left no way to write a half-open range, one bound included and the other not. It is the most common range in
practice: a date range `start <= date < nextDay`, a weekly window, a page of keys. Callers had to chain two filters or
write the `Where` by hand (review of #73).

## Decision

We will have one method, `WhereInRange`, that takes the bounds' treatment as a required `[Flags]` enum:

| `RangeBounds` | Value | Predicate |
|---|---|---|
| `IncludeBoth` | 0 | `lower <= key <= upper` |
| `ExcludeLower` | 1 | `lower < key <= upper` |
| `ExcludeUpper` | 2 | `lower <= key < upper` |
| `ExcludeBoth` | `ExcludeLower \| ExcludeUpper` (3) | `lower < key < upper` |

`WhereInRangeExcludeBoth` and `WhereInRangeIncludeBoth` stay as shorthands that call it with `ExcludeBoth` and
`IncludeBoth`,
so the two most common shapes keep a short call site.

- Every combination of the two flags is a meaningful range, so a flags enum has no invalid combination of defined
  values. Any other value (`(RangeBounds)4`, a negative number) throws `ArgumentOutOfRangeException`.
- The argument has no default value. A default would hide the treatment of the bounds at the call site, which is the
  problem the rename in #44 fixed.
- The flags exclude a bound, so the zero value is `IncludeBoth`. Zero is what `default(RangeBounds)` is, and what an
  enum field, a deserialized property or a database column holds when nothing set it. If that happens, the query
  keeps the endpoints, as SQL `BETWEEN` and `IsInRange` do, rather than silently dropping them (review of #76).
- The enum only decides which comparison operators the predicate is built from (`>` or `>=`, `<` or `<=`), so a
  provider sees the same expression tree it would see for a hand-written range.
- The name avoids "between" for the reason above, and says nothing about the bounds because the argument does.
- Every enum value names which bounds it includes or excludes: `IncludeBoth`, `ExcludeLower`, `ExcludeUpper`,
  `ExcludeBoth`. The shorthands take the same words, so `WhereInRangeIncludeBoth` is `RangeBounds.IncludeBoth`. They
  reuse Lower and Upper from the single-bound flags rather than adding another word for the bounds. Nothing had
  shipped, so the methods were renamed with the enum (review after #76).

## Alternatives considered

- **Only the two fixed methods.** Leaves half-open ranges unsupported.
- **A `bool` per bound (`includeLower`, `includeUpper`).** Two positional `bool` arguments read as
  `WhereInRange(x => x.Day, start, end, true, false)`, which hides which bound is which.
- **Flags that include a bound** (`Exclusive = 0`, `IncludeLower`, `IncludeUpper`, `Inclusive = 3`). The first
  version of #76. It reads as well at a call site, but it makes the zero value `Exclusive`, so an unset value silently
  drops both endpoints.
- **Four named methods** (`WhereInRangeIncludeLower`, ...). Doubles the method count again for the nullable overloads,
  and a caller who computes the treatment at run time has to branch between methods.
- **`Inclusive` and `Exclusive`** for the zero and all-flags values, with the shorthands `WhereInRangeInclusive` and
  `WhereInRangeExclusive`. The familiar terms, and the names #76 merged with, but they mix two adjectives with the two
  verb flags, and "inclusive" alone is sometimes read as including only the lower bound.
- **`IncludeEnds` and `ExcludeEnds`.** Same shape as the chosen names, but "ends" is a third word for what the type
  and the parameters already call bounds, and it doesn't pair with Lower and Upper.
- **All adjectives** (`Inclusive`, `LowerExclusive`, `UpperExclusive`, `Exclusive`). Consistent, but the zero value
  doesn't read as "nothing excluded" the way `IncludeBoth` does.
- **One method only, dropping the shorthands.** One way to write each query, but the two most common shapes would
  always need the enum argument.
- **Generate SQL `BETWEEN` for the inclusive form.** The library emits expression trees, not SQL; the provider chooses
  the SQL, and EF Core writes `>=` / `<=`.

## Consequences

- Each method name has two overloads (plain and nullable value-type key), so the public surface is six methods and one
  enum.
- The names differ from the in-memory counterparts in Wolfgang.Extensions.IComparable: `IsBetween` pairs with
  `WhereInRangeExcludeBoth` and `IsInRange` with `WhereInRangeIncludeBoth`, and IComparable has no half-open method. The
  README states the mapping.
- A new treatment of the bounds would need a new enum value, and every combination of the two existing flags is
  already taken, so the enum is complete for a range with two bounds.
- The zero member is `IncludeBoth`, not `None`, so Sonar's S2346 ("zero-value members should be named None") is
  suppressed on the enum with this record as the reason.
