type: feature

Add `WhereInRange` with a `RangeBounds` argument (`Exclusive`, `IncludeLower`, `IncludeUpper`, `Inclusive`), so a query can include one bound and exclude the other; `WhereInRangeExclusive` and `WhereInRangeInclusive` are shorthands for the two symmetric cases.
