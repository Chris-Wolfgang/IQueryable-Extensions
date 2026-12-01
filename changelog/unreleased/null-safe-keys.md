type: fix

`WhereInRangeExclusive` and `WhereInRangeInclusive` no longer throw `NullReferenceException` in an in-memory query when a reference-type key (a `string`, say) is null; the element is dropped, as a database drops it.
