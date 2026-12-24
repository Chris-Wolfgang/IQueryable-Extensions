# Review flow map — IQueryable-Extensions

The thorough code review (`claude-sessions/standards/code-review.md`) uses this map. A **file pass** reads every file. A **flow pass** traces each flow below end to end, through every file it crosses, and checks the invariants listed against it. When a reviewer finds a flow that is missing, they add it here in the ledger PR.

IQueryable-Extensions is one library, `Wolfgang.Extensions.IQueryable`: `QueryableRangeExtensions.WhereInRange` (with `WhereInRangeIncludeBoth` / `WhereInRangeExcludeBoth` shorthands) and the `[Flags]` enum `RangeBounds`. Each call builds an expression-tree range predicate over a key selector and hands it to `Queryable.Where`, so the result stays a deferred `IQueryable<T>` that a LINQ provider (EF Core, or LINQ to Objects) translates. There are two overload families: reference or non-nullable keys (`TKey : IComparable<TKey>`) and nullable value-type keys (`TKey : struct, IComparable<TKey>`). The comparison uses the key type's operators where usable and `CompareTo` otherwise (ADR 0004). The map describes `main` as it is now. Skipped as binary: `assets/icon.png`, `docfx_project/apple-touch-icon.png`, `docfx_project/favicon.ico` (image files, counted in area 1 with 0 lines).

## Areas

A file belongs to the first area whose pattern it matches.

| # | Area | Paths | Files | Lines (approx.) |
|---|---|---|---|---|
| 1 | src-docs | `src/`, `examples/`, `samples/`, `benchmarks/`, `docs/`, `docfx_project/`, `changelog/`, `assets/`, root `*.md`, `LICENSE` | 52 | 3.9k |
| 2 | tests | `tests/` (unit incl. EF Core translation tests, `Tests.Aot`, `Tests.Fuzz`) | 14 | 2.3k |
| 3 | scripts | `scripts/` | 17 | 6.6k |
| 4 | ci-build | `.github/`, `.githooks/`, `.config/`, and the root build and config files (`Directory.Build.*`, `.editorconfig`, `.globalconfig`, `BannedSymbols.txt`, `global.json`, `*.slnx`, `coverlet.runsettings`, `.gitleaks*`, `.gitattributes`, `.gitignore`, `.template-version`) | 52 | 11.3k (about 1.2k of it is the uv-compiled lock files in `.github/requirements/`) |

## Invariants

| Id | Name | Meaning |
|---|---|---|
| I1 | arg-validation | A null `source`, `keySelector` or (for the reference-key overload) bound throws `ArgumentNullException` with the right parameter name, and an undefined `RangeBounds` value throws `ArgumentOutOfRangeException`, before any expression is built (ADR 0001). |
| I2 | bounds-semantics | `RangeBounds` maps exactly to the four predicates in ADR 0003 (`IncludeBoth` `lower <= key <= upper`, `ExcludeLower`, `ExcludeUpper`, `ExcludeBoth`), and the shorthands pass the matching value. `lower > upper` gives an empty result, not an exception. |
| I3 | null-keys-dropped | An element whose key is null is never kept: reference keys get `key != null &&` as a reference comparison (the key type's own `!=` is never called); nullable value keys use the lifted comparison or a `HasValue`-style guard. In-memory results equal database results for null keys (ADR 0001, ADR 0002). |
| I4 | comparison-shape | Each of the four comparisons uses the key type's operator when `Expression.MakeBinary` accepts it and returns `bool`, else `CompareTo(bound) <op> 0`, with `string.CompareTo(string)` called directly for `string` (ADR 0004). The probe runs once per key type (cached in `OperatorSupport<TKey>`) and the generic type constraint guarantees the fallback exists (ADR 0005). |
| I5 | translatable | The predicate is a pure expression tree that EF Core translates to SQL: bounds are captured as closure member accesses (parameterised, not inlined constants), no client-side delegates, no method a provider cannot translate. The result is deferred; nothing enumerates `source`. |
| I6 | provider-parity | The same call gives the same rows through EF Core and through LINQ to Objects (`AsQueryable`), including string ordering, null keys and operator-less key types. |
| I7 | api-stability | Every public-surface change is tracked in `PublicAPI.Shipped.txt` / `PublicAPI.Unshipped.txt` and stays compatible with the package-validation baseline (`PackageValidationBaselineVersion`). Method names follow ADR 0003. |
| I8 | tfm-aot-parity | Behaviour is the same on every target framework (net462 through net11.0). The `DynamicallyAccessedMembers` polyfill (`DynamicallyAccessedMemberTypes.cs`, `DynamicallyAccessedMembersAttribute.cs`, below net5.0) matches the BCL attribute, the `[DynamicallyAccessedMembers(PublicMethods)]` annotations on `TKey` are truthful, and `Tests.Aot` proves the package is `IsAotCompatible` / `IsTrimmable`. Banned symbols hold. |
| I9 | docs-match | XML doc examples, README, ADRs and docfx pages describe current behaviour. |
| I10 | fail-closed | A CI or release gate that cannot evaluate fails instead of passing. Floors (coverage, mutation, benchmark baselines) read real results. |

## Flows

| Id | Flow | Path | Invariants |
|---|---|---|---|
| F1 | Range filter, reference or non-nullable key | `QueryableRangeExtensions.WhereInRange` (`TKey : IComparable<TKey>`) → null checks → `ThrowIfUndefined` → `BuildNonNullableRangePredicate` (closure bound access, `LowerComparison` / `UpperComparison`, `CompareNonNullable` ×2, `ReferenceNotEqual` null guard for reference keys) → `Queryable.Where` → provider | I1 I2 I3 I4 I5 I6 |
| F2 | Range filter, nullable value key | `WhereInRange` (`TKey : struct`) → null checks → `ThrowIfUndefined` → `BuildNullableRangePredicate` → `CompareNullable` (lifted operator with `Convert` to `TKey?`, or `NotEqual(null)` + `CompareNonNullable` on the converted key) → `Queryable.Where` | I1 I2 I3 I4 I5 I6 |
| F3 | Shorthands | `WhereInRangeIncludeBoth` / `WhereInRangeExcludeBoth` (both overload families) → `WhereInRange` with `RangeBounds.IncludeBoth` / `ExcludeBoth` → F1 or F2 | I2 I7 |
| F4 | Comparison selection | `OperatorSupport<TKey>` static init → `Probe` per operator (`Expression.MakeBinary` on `Expression.Default`, `InvalidOperationException` → false) → `Has` → operator path, or `StringCompareTo` / `InterfaceCompareTo` fallback | I4 I5 I8 |
| F5 | Provider translation | built predicate → EF Core SQL translation (`QueryableRangeEfCoreTranslationTests`) and LINQ to Objects (`QueryableRangeExtensionsInMemoryTests`), with `RecordingQueryable` capturing the expression shape (also used by the Native AOT suite), and `Tests.Fuzz` (`QueryableRangeProperties`) checking LINQ to Objects results against a plain reference filter | I5 I6 I3 |
| F6 | Packaging and release | `Directory.Build.*` → `Wolfgang.Extensions.IQueryable.csproj` (TFMs, PublicAPI analyzers, package validation baseline, AOT/trim flags, polyfills) → SourceLink / reproducible build → `changelog/unreleased` fragments (`scripts/changelog.ps1`) → `release.yaml`, `sbom.yaml`, `sourcelink.yaml`, `reproducible-build.yaml`, `docfx.yaml` | I7 I8 I9 I10 |
| F7 | CI gates | `pr.yaml` stages and `scripts/build-pr.ps1` (incl. `tfm-parity.ps1`), coverage (`coverlet.runsettings`), `stryker.yaml`, `fuzz.yaml`, `aot-smoke.yaml`, `build-all-versions.yaml`, `benchmarks.yaml`, security scans (CodeQL, semgrep + `semgrep-lock-refresh.yaml`, scorecard, gitleaks, license audit, actions audit, `security-alerts.yml`), `protected-files.yaml`, `copilot-code-review.yml`, `template-deps.yaml` | I10 I8 |
