type: feature

A key type with `bool` comparison operators is compared with `>` / `<` / `>=` / `<=`, each operator checked on its own; `string` keys call `string.CompareTo`, which EF Core translates; any other `IComparable<T>` key falls back to `CompareTo`.
