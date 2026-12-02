type: feature

A key selector may return a nullable reference type (a `string?` property, say) without a nullability warning; the bounds stay non-nullable, so a null bound is flagged at compile time.
