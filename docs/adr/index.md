# Architecture Decision Records

This folder records the design decisions behind this repository that the code cannot explain on its own. See
[ADR 0000](0000-record-architecture-decisions.md) for the practice, and copy [`TEMPLATE.md`](TEMPLATE.md) to add a
record.

A record is not rewritten once **Accepted**. A reversed decision gets a new record that supersedes the old one, and
the old one stays with its status updated. Numbers never change and are never reused; a retired number keeps its row
below.

| # | Title | Status |
|---|-------|--------|
| [0000](0000-record-architecture-decisions.md) | Record architecture decisions | Accepted |
| [0001](0001-null-bounds-throw-null-keys-are-dropped.md) | A null bound throws; an element with a null key is dropped | Accepted |
| [0002](0002-nullable-keys.md) | Nullable keys: non-nullable bounds, and a second overload for nullable value types | Accepted |
| [0003](0003-method-names.md) | One `WhereInRange` method with a `RangeBounds` argument, plus include-both and exclude-both shorthands | Accepted |
| [0004](0004-how-the-comparison-is-built.md) | Operators where the key type has them, `CompareTo` otherwise, decided per operator | Accepted |
| [0005](0005-key-type-constraint.md) | The key type must implement `IComparable<TKey>` | Accepted |

## Status legend

- **Accepted**: in force.
- **Superseded by NNNN**: replaced by a later record; kept for history.
- **Deprecated**: no longer applies, and nothing replaced it.
- **Retired**: the number was used and the record removed; the number is not reused.
