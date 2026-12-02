# ADR 0005 — The key type must implement `IComparable<TKey>`

- **Status:** Accepted
- **Date:** 2026-12-01
- **Deciders:** Chris Wolfgang

## Context

The methods need a compile-time rule for which key types are allowed. The in-memory counterparts in
Wolfgang.Extensions.IComparable use `T : IComparable<T>`. A looser rule would accept more types, but the predicate
still has to be built from an operator or from `CompareTo` ([ADR 0004](0004-how-the-comparison-is-built.md)), and a
type with neither cannot be compared at all.

## Decision

We will constrain the key type to `IComparable<TKey>` of itself. It is the weakest constraint under which the fallback
comparison always exists, so every call that compiles can at least run in memory.

## Alternatives considered

- **No constraint, fail at run time** when a type has neither operators nor `CompareTo`. A mistake a compiler can
  catch would surface as an exception when the query is built.
- **Accept the non-generic `IComparable`.** It would admit enums, but `CompareTo(object)` boxes, and no provider
  translates it.
- **Take an `IComparer<TKey>` parameter.** A comparer is opaque to a provider; such a query could only run in memory,
  which is not what this library is for.

## Consequences

- Enums do not compile as keys, because they implement only the non-generic `IComparable`. The caller casts the enum
  to its underlying number, which is also what the database stores.
- A key type that a provider stores through a value converter is compared by its stored value, which may not match the
  type's own ordering (#41).
- Several members compared in order (last name, then first name) need a composite predicate this constraint does not
  express; that is tracked in #40.
