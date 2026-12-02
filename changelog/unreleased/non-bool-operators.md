type: fix

`WhereInRangeExclusive` and `WhereInRangeInclusive` no longer throw `InvalidOperationException` for a key type whose comparison operators return something other than `bool`; such a type is compared through `CompareTo`.
