type: feature

Add `WhereInRange` with a `RangeBounds` argument (`IncludeBoth`, `ExcludeLower`, `ExcludeUpper`, `ExcludeBoth`; the zero value is `IncludeBoth`), so a query can include one bound and exclude the other; `WhereInRangeExcludeBoth` and `WhereInRangeIncludeBoth` are shorthands for the two symmetric cases.
