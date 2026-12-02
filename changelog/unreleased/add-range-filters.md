type: feature

Add `WhereInRangeExclusive` and `WhereInRangeInclusive` for `IQueryable<T>`, which build the range comparison as an expression tree that LINQ providers such as EF Core evaluate in SQL, with the bounds sent as parameters (`@lowerBound` and `@upperBound` from EF Core 10).
