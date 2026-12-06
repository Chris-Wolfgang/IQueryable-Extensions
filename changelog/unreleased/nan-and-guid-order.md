type: docs

The docs now state that `double` / `float` keys compare with the operators (a NaN key or a NaN bound keeps nothing, unlike `CompareTo`) and that a database can order `Guid` keys differently from .NET.
