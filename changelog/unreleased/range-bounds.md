type: feature

Add `WhereInRange` with a `RangeBounds` argument (`Inclusive`, `ExcludeLower`, `ExcludeUpper`, `Exclusive`; the zero value is `Inclusive`), so a query can include one bound and exclude the other; `WhereInRangeExclusive` and `WhereInRangeInclusive` are shorthands for the two symmetric cases.
