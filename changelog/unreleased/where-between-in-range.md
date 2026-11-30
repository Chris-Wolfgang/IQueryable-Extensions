type: feature

Add `WhereBetween` and `WhereInRange` for `IQueryable<T>`, which build provider-translatable expression trees (SQL `>` / `<` / `>=` / `<=` with parameterized bounds, `string.CompareTo` for string keys) instead of forcing client-side evaluation.
