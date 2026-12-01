type: fix

`WhereInRangeInclusive` no longer throws `InvalidOperationException` for a key type that defines `>` and `<` but not `>=` and `<=`; each operator is now checked on its own and a missing one falls back to `CompareTo`.
