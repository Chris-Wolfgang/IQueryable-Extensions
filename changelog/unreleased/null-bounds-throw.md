type: fix

`WhereInRangeExclusive` and `WhereInRangeInclusive` now throw `ArgumentNullException` for a null lower or upper bound instead of building a comparison against null, which matched nothing in a database but not in memory.
