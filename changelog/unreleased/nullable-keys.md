type: feature

Add `WhereBetween` and `WhereInRange` overloads for nullable value-type keys (`decimal?`, `DateTime?`, `int?`, ...); the bounds stay non-nullable and an element whose key is null is never kept.
