# ADR 0004 — Operators where the key type has them, `CompareTo` otherwise, decided per operator

- **Status:** Accepted
- **Date:** 2026-12-01
- **Deciders:** Chris Wolfgang

## Context

The predicate has to be an expression tree a provider can translate. Providers translate the comparison operators
(`>`, `<`, `>=`, `<=`) for the types they support, but most do not translate a call to
`IComparable<T>.CompareTo`. `string` has no comparison operators at all; EF Core does translate a direct call to
`string.CompareTo(string)`, though not the same call made through the `IComparable<string>` interface. And C# only
requires `>` to be declared together with `<`, and `>=` together with `<=`, so a type can have one pair without the
other (#16). A comparison operator may also return a type other than `bool` (#57).

## Decision

We will build each comparison from the key type's own operator when it has a usable one, and from `CompareTo`
otherwise, deciding for each of the four operators separately.

- An operator is usable when `Expression.MakeBinary` accepts it for the key type and the result is `bool`. The four
  answers are worked out once per key type and cached in a generic static class.
- Without a usable operator the comparison is `key.CompareTo(bound) <op> 0`. For `string` it calls
  `string.CompareTo(string)` directly, the shape EF Core rewrites to a SQL comparison. For every other type it goes
  through `IComparable<TKey>`.
- The bounds are captured as members of a closure, as the compiler does for a local variable, so a provider sends them
  as parameters and not as literals. The members are named `lowerBound` and `upperBound`, which is where EF Core takes
  the parameter names from (#61).

## Alternatives considered

- **Always `CompareTo`.** One code path, but EF Core would translate only `string` keys.
- **Decide once per type, all four operators together.** That was the first implementation; it threw for a type that
  defines only `>` and `<` (#16).
- **A list of known types.** It would miss user-defined types with operators and every type added to the BCL later
  (`Guid` gained the operators in .NET 7).
- **`Expression.Constant` for the bounds.** Simpler, but providers inline a constant into the SQL text, which defeats
  query-plan caching and puts values in logs.

## Consequences

- Any type with `bool` comparison operators translates wherever the provider supports the type, with no change here.
- Finding an operator uses reflection, so the key type parameter carries
  `[DynamicallyAccessedMembers(PublicMethods)]`. Without it, Native AOT strips the operator metadata and the predicate
  silently takes the `CompareTo` path. The AOT test project guards this.
- A type without operators (other than `string`) works in memory but is not translated by EF Core, which throws
  rather than evaluating on the client. The documentation lists which key types translate.
- The same key type can use an operator in one method and `CompareTo` in the other.
