type: docs

The documentation says that `Guid` keys compare through `CompareTo` on every runtime before .NET 7, and that bounds of a wider type than the key make the database cast the column.
