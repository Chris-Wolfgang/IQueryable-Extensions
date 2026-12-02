# ADR 0001 — A null bound throws; an element with a null key is dropped

- **Status:** Accepted
- **Date:** 2026-12-01
- **Deciders:** Chris Wolfgang

## Context

A range filter has three places a null can appear: the lower bound, the upper bound and the key of an element. A
database and an in-memory query treat each differently unless the library decides otherwise. In SQL, a comparison with
`NULL` is never true, so a null bound matches nothing and a row with a null key is never returned. In memory,
`CompareTo(null)` is defined (null sorts first), so a null bound would match elements, and a null key would throw
`NullReferenceException` from the comparison. The same call would give different results depending on the provider
(#24).

## Decision

We will throw `ArgumentNullException` for a null bound, and we will never keep an element whose key is null.

A null bound is almost always a caller's bug, and no single result for it is right on both sides, so the call fails
before any query is built (#36). For a reference-type key the predicate is `key != null && (range)`. The check is a
reference comparison, so a key type's own `!=` operator is never called, and an in-memory query drops the element the
way a database does (#39).

## Alternatives considered

- **Leave null bounds to the provider.** The database would return nothing and an in-memory query would return
  elements; a query tested in memory would behave differently in production.
- **Treat a null bound as "no bound on that side".** Convenient for optional filters, but it gives `null` a meaning the
  database does not share, and an accidental null silently widens the query.
- **Let a null key throw in memory.** It matches plain LINQ-to-Objects, but then no test over in-memory data can stand
  in for the database.

## Consequences

- A call behaves the same in memory and in a database for nulls, so in-memory tests of a query are meaningful.
- Optional bounds have to be handled by the caller (skip the filter when the bound is absent).
- The in-memory counterparts in Wolfgang.Extensions.IComparable (`IsBetween` / `IsInRange`) still accept null bounds;
  that difference is documented there (IComparable-Extensions#491) and whether they should throw is left open
  (IComparable-Extensions#490).
- A reference-type key's selector is evaluated three times per element in memory (the null check and the two
  comparisons).
