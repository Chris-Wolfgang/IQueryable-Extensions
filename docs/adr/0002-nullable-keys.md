# ADR 0002 — Nullable keys: non-nullable bounds, and a second overload for nullable value types

- **Status:** Accepted
- **Date:** 2026-12-01
- **Deciders:** Chris Wolfgang

## Context

Database columns are often nullable. The key constraint is `TKey : IComparable<TKey>`, which `decimal?`, `DateTime?`
and the other `Nullable<T>` types do not satisfy, so a nullable value-type column did not compile as a key (#23). A
nullable reference-type key (a `string?` property) did compile, but with nullability warnings, so a project that treats
warnings as errors had to write `p => p.Code!` (#56).

## Decision

We will accept a nullable key and keep the bounds non-nullable.

- **Nullable value types** get a second overload of each method: the selector returns `TKey?` with `TKey : struct`,
  and the bounds are plain `TKey` (#35). When the type has comparison operators the predicate uses the lifted
  comparison the C# compiler emits for `x.Price > lower`, which is false for a null key.
- **Nullable reference types** use the first overload, whose selector is also declared as returning `TKey?`. For a
  reference type that only changes the annotation, so `string?` infers `TKey = string` and the bounds stay
  non-nullable (#56).

A bound is never null ([ADR 0001](0001-null-bounds-throw-null-keys-are-dropped.md)), so making the bounds non-nullable
puts that rule in the signature.

## Alternatives considered

- **Nullable bounds on the nullable overload.** It would compile `WhereInRangeIncludeBoth(x => x.Discount, null, 5m)`,
  which can only throw.
- **Tell callers to write `x => x.Discount.Value` or `x => x.Code!`.** It works, but every caller pays for it, and
  `.Value` changes the expression the provider sees.
- **Loosen the constraint to `IComparable<TKey>?`.** Tried for #56: it fixes `string?` but not a class declared as
  `IComparable<Level>`, which is how most user types are written.

## Consequences

- A nullable column works without a cast or a `!`.
- A null or maybe-null bound is a compile-time warning as well as a run-time exception.
- Both overloads of a method now print the same line in `PublicAPI.Unshipped.txt` (`Expression<Func<TSource, TKey?>>`
  for either), because the baseline format does not show the `struct` constraint. The file therefore lists each method
  once and cannot tell the analyzer when one of the two overloads is removed. Package validation against the released
  baseline still catches that as a binary break.
