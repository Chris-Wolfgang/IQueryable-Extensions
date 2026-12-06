# Wolfgang.Extensions.IQueryable

Extension methods for IQueryable<T> that LINQ providers such as EF Core translate to server-side SQL

[![NuGet](https://img.shields.io/nuget/v/Wolfgang.Extensions.IQueryable.svg?logo=nuget&label=NuGet)](https://www.nuget.org/packages/Wolfgang.Extensions.IQueryable/)
[![Downloads](https://img.shields.io/nuget/dt/Wolfgang.Extensions.IQueryable.svg?logo=nuget&label=downloads)](https://www.nuget.org/packages/Wolfgang.Extensions.IQueryable/)
[![PR build](https://img.shields.io/github/actions/workflow/status/Chris-Wolfgang/IQueryable-Extensions/pr.yaml?event=pull_request&label=PR%20build&logo=github)](https://github.com/Chris-Wolfgang/IQueryable-Extensions/actions/workflows/pr.yaml)
[![release](https://img.shields.io/github/actions/workflow/status/Chris-Wolfgang/IQueryable-Extensions/release.yaml?event=release&label=release&logo=github)](https://github.com/Chris-Wolfgang/IQueryable-Extensions/actions/workflows/release.yaml)
[![Reproducible build](https://img.shields.io/github/actions/workflow/status/Chris-Wolfgang/IQueryable-Extensions/reproducible-build.yaml?event=pull_request&label=reproducible%20build&logo=github)](https://github.com/Chris-Wolfgang/IQueryable-Extensions/blob/main/docs/REPRODUCIBLE-BUILD.md)
[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](https://github.com/Chris-Wolfgang/IQueryable-Extensions/blob/main/LICENSE)
[![.NET](https://img.shields.io/badge/.NET-Multi--Targeted-purple.svg)](https://dotnet.microsoft.com/)
[![GitHub](https://img.shields.io/badge/GitHub-Repository-181717?logo=github)](https://github.com/Chris-Wolfgang/IQueryable-Extensions)
[![OpenSSF Scorecard](https://api.scorecard.dev/projects/github.com/Chris-Wolfgang/IQueryable-Extensions/badge)](https://scorecard.dev/viewer/?uri=github.com/Chris-Wolfgang/IQueryable-Extensions)
[![Coverage](https://img.shields.io/endpoint?url=https://Chris-Wolfgang.github.io/IQueryable-Extensions/versions/latest/coverage/badge.json&logo=github)](https://Chris-Wolfgang.github.io/IQueryable-Extensions/versions/latest/coverage/)

---

## 📦 Installation

```bash
dotnet add package Wolfgang.Extensions.IQueryable
```

**NuGet Package:** [Wolfgang.Extensions.IQueryable](https://www.nuget.org/packages/Wolfgang.Extensions.IQueryable/)

---

## 📄 License

This project is licensed under the **MIT License**. See the [LICENSE](https://github.com/Chris-Wolfgang/IQueryable-Extensions/blob/main/LICENSE) file for details.

---

## 📚 Documentation

- **GitHub Repository:** [https://github.com/Chris-Wolfgang/IQueryable-Extensions](https://github.com/Chris-Wolfgang/IQueryable-Extensions)
- **API Documentation:** https://Chris-Wolfgang.github.io/IQueryable-Extensions/
- **Formatting Guide:** [docs/README-FORMATTING.md](https://github.com/Chris-Wolfgang/IQueryable-Extensions/blob/main/docs/README-FORMATTING.md)
- **Contributing Guide:** [CONTRIBUTING.md](https://github.com/Chris-Wolfgang/IQueryable-Extensions/blob/main/CONTRIBUTING.md)

---

## 🚀 Quick Start

```csharp
using Wolfgang.Extensions.IQueryable;

// EF Core sends this to the database as
//   WHERE "o"."Total" >= @lowerBound AND "o"."Total" <= @upperBound
var orders = await db.Orders
    .WhereInRangeIncludeBoth(o => o.Total, 100m, 500m)
    .ToListAsync();
```

---

## ✨ Features

| Method | Bounds | Translates to |
|---|---|---|
| `query.WhereInRange(x => x.Key, lowerBound, upperBound, RangeBounds.IncludeBoth)` | Both inclusive | `WHERE Key >= @lowerBound AND Key <= @upperBound` |
| `query.WhereInRange(x => x.Key, lowerBound, upperBound, RangeBounds.ExcludeLower)` | Lower exclusive, upper inclusive | `WHERE Key > @lowerBound AND Key <= @upperBound` |
| `query.WhereInRange(x => x.Key, lowerBound, upperBound, RangeBounds.ExcludeUpper)` | Lower inclusive, upper exclusive | `WHERE Key >= @lowerBound AND Key < @upperBound` |
| `query.WhereInRange(x => x.Key, lowerBound, upperBound, RangeBounds.ExcludeBoth)` | Both exclusive | `WHERE Key > @lowerBound AND Key < @upperBound` |
| `query.WhereInRangeExcludeBoth(x => x.Key, lowerBound, upperBound)` | Shorthand for `RangeBounds.ExcludeBoth` | |
| `query.WhereInRangeIncludeBoth(x => x.Key, lowerBound, upperBound)` | Shorthand for `RangeBounds.IncludeBoth` | |

`RangeBounds` is a `[Flags]` enum whose flags exclude a bound: `ExcludeBoth` is `ExcludeLower | ExcludeUpper`, and the zero value is `IncludeBoth`. The half-open forms suit date ranges, such as everything from the start of April up to, but not including, the start of July.

SQL's `BETWEEN` includes both ends, so it matches `RangeBounds.IncludeBoth` / `WhereInRangeIncludeBoth`, not the exclusive form. The in-memory counterparts in Wolfgang.Extensions.IComparable are `IsInRange` (inclusive) and `IsBetween` (exclusive).

They are the `IQueryable<T>` counterparts of `IsBetween` / `IsInRange` from
[Wolfgang.Extensions.IComparable](https://github.com/Chris-Wolfgang/IComparable-Extensions). Calling
those inside a `Where` lambda gives the provider an opaque method call it cannot translate; these
methods build the comparison as an expression tree instead:

| Key type | Comparison built | Translation |
|---|---|---|
| Numbers, `decimal`, `DateTime`, `DateOnly`, `char` and other types with comparison operators | `>` / `<` / `>=` / `<=` | Translated by providers that support the type |
| `string` | `string.CompareTo(string)` | EF Core rewrites it to a SQL comparison |
| `Guid` | Operators on .NET 7 and later; `IComparable<Guid>.CompareTo` before .NET 7 (.NET Framework, .NET Core 3.1, .NET 5 and .NET 6) | Depends on the provider |
| Any other `IComparable<T>` type (for example `bool`, or your own type without operators) | `IComparable<T>.CompareTo` | Works in memory; EF Core does not translate it |

- The bounds are captured like local variables, so providers send them as query parameters, not SQL literals. EF Core 10 names them `@lowerBound` and `@upperBound`; EF Core 8 and 9 name them `@__lowerBound_0` and `@__upperBound_1`.
- Whether a comparison reaches the database is the provider's decision. For example, EF Core's SQLite provider does not translate comparisons on `DateTimeOffset` or `TimeSpan`.
- Nullable value-type keys (`decimal?`, `DateTime?`, `int?`, ...) work through a second overload of each method. The bounds stay non-nullable, and an element whose key is null is never kept.
- Enums implement only the non-generic `IComparable`, so they do not compile as keys. Cast the enum to its number.
- If the lower bound is above the upper bound, the query returns nothing.
- Pass bounds of the key's own type. Bounds of a wider type (`long` bounds for an `int` column, say) make the key the wider type, and the database then casts the column (`CAST("Qty" AS INTEGER) >= @lowerBound`), which can stop it using an index.
- A null bound throws `ArgumentNullException`. An element whose key is null (a null `string`, say) is never kept, in memory or in the database.
- In memory, `string` keys compare with the current culture; in the database, the column's collation decides.
- `double` and `float` keys compare with the `>` / `<` / `>=` / `<=` operators, as a hand-written `Where` would, so a NaN key is never kept and a NaN bound keeps nothing. This differs from `CompareTo` (and `IsBetween` / `IsInRange`), which orders NaN below every other value.
- A database can order `Guid` values differently from .NET: SQL Server sorts `uniqueidentifier` by a different byte order than `Guid.CompareTo`, so a translated `Guid` range can return different rows than the same query in memory.

**Examples:**
```csharp
var prices = new[] { 5m, 10m, 50m, 100m, 150m }.AsQueryable();

prices.WhereInRangeExcludeBoth(p => p, 10m, 100m);                         // 50
prices.WhereInRangeIncludeBoth(p => p, 10m, 100m);                         // 10, 50, 100
prices.WhereInRange(p => p, 10m, 100m, RangeBounds.ExcludeUpper);        // 10, 50
```

---

## 🎯 Supported Frameworks

| Target framework | Notes |
|---|---|
| .NET Framework 4.6.2+ | `net462` |
| .NET Standard 2.0 | `netstandard2.0` |
| .NET 8.0 | `net8.0`, trim- and Native-AOT-compatible |
| .NET 10.0 | `net10.0`, trim- and Native-AOT-compatible |
| .NET 11.0 | `net11.0`, trim- and Native-AOT-compatible |

See the [NuGet package page](https://www.nuget.org/packages/Wolfgang.Extensions.IQueryable/) for the authoritative per-TFM compatibility matrix.

**Test matrix.** Every pull request runs the test suite on five legs and all five must pass: Linux x64, Linux ARM64, Windows x64, Windows ARM64 and macOS ARM64. Windows x64 runs every target framework (the only leg with .NET Framework); Linux x64 runs .NET 5.0 and later; the three ARM64 legs run .NET 6.0 and later.

---

## 🔍 Code Quality & Static Analysis

This project enforces **strict code quality standards** through **7 specialized analyzers**, ReSharper InspectCode on every PR, and custom async-first rules:

### Analyzers in Use

1. **Microsoft.CodeAnalysis.NetAnalyzers** - Built-in .NET analyzers for correctness and performance
2. **Roslynator.Analyzers** - Advanced refactoring and code quality rules
3. **AsyncFixer** - Async/await best practices and anti-pattern detection
4. **Microsoft.VisualStudio.Threading.Analyzers** - Thread safety and async patterns
5. **Microsoft.CodeAnalysis.BannedApiAnalyzers** - Prevents usage of banned synchronous APIs
6. **Meziantou.Analyzer** - Comprehensive code quality rules
7. **SonarAnalyzer.CSharp** - Industry-standard code analysis

### Async-First Enforcement

This library uses **`BannedSymbols.txt`** to prohibit synchronous APIs and enforce async-first patterns:

**Blocked APIs Include:**
- ❌ `Task.Wait()`, `Task.Result` - Use `await` instead
- ❌ `Thread.Sleep()` - Use `await Task.Delay()` instead
- ❌ Synchronous file I/O (`File.ReadAllText`) - Use async versions
- ❌ Synchronous stream operations - Use `ReadAsync()`, `WriteAsync()`
- ❌ `Parallel.For/ForEach` - Use `Task.WhenAll()` or `Parallel.ForEachAsync()`
- ❌ Obsolete APIs (`WebClient`, `BinaryFormatter`)

**Why?** To ensure all code is **truly async** and **non-blocking** for optimal performance in async contexts.

---

## 🛠️ Building from Source

### Prerequisites
- [.NET SDK](https://dotnet.microsoft.com/download) - the current release (11.0); see *Supported Frameworks* for the targets that are built
- [PowerShell 7](https://github.com/PowerShell/PowerShell) (`pwsh`) for the scripts under `scripts/`

### Build Steps

```bash
# Clone the repository
git clone https://github.com/Chris-Wolfgang/IQueryable-Extensions.git
cd IQueryable-Extensions

# Restore dependencies
dotnet restore

# Build the solution
dotnet build --configuration Release

# Run tests
dotnet test --configuration Release

# Run code formatting
pwsh ./scripts/format.ps1

# Run the PR workflow's Windows stage locally (build, tests on every TFM, coverage gates, DevSkim, gitleaks)
pwsh ./scripts/build-pr.ps1
```

### Code Formatting

This project uses `.editorconfig` and `dotnet format`:

```bash
# Format code
dotnet format

# Verify formatting without changing files
dotnet format --verify-no-changes
```

See [docs/README-FORMATTING.md](https://github.com/Chris-Wolfgang/IQueryable-Extensions/blob/main/docs/README-FORMATTING.md) for detailed formatting guidelines.

### Building Documentation

This project uses [DocFX](https://dotnet.github.io/docfx/) to generate API documentation:

```bash
# Restore the pinned tools from .config/dotnet-tools.json (one-time setup)
dotnet tool restore

# Generate API metadata and build documentation
dotnet docfx metadata docfx_project/docfx.json  # Extract API metadata from source code
dotnet docfx build docfx_project/docfx.json     # Build HTML documentation into docfx_project/_site/
```

The documentation is built and deployed to GitHub Pages by the release workflow: each release lands under `versions/<tag>/` (plus `versions/latest/`) with a version picker on every page, so earlier versions stay online.

**Local Preview:**
```bash
# Serve documentation locally (with live reload)
dotnet docfx build docfx_project/docfx.json --serve

# Open http://localhost:8080 in your browser
```

**Documentation Structure:**
- `docfx_project/` - DocFX configuration and source files (`_site/` is the local build output, not committed)
- `docs/` - Repository guides (workflow security, release setup, stacked PRs, ...) - not the generated site, which lives on the `gh-pages` branch
- `docfx_project/index.md` - Main landing page content
- `docfx_project/docs/` - Additional documentation articles
- `docfx_project/api/` - Auto-generated API reference YAML files

---

## 🔐 Verify a Release

Every package published from this repository carries a [SLSA build-provenance attestation](https://docs.github.com/en/actions/security-for-github-actions/using-artifact-attestations/using-artifact-attestations-to-establish-provenance-for-builds): a signed statement, recorded on GitHub, that the exact `.nupkg` bytes were produced by this repository's release workflow at a given commit. Verify a downloaded package with the GitHub CLI:

```bash
gh attestation verify Wolfgang.Extensions.IQueryable.X.Y.Z.nupkg \
  --repo Chris-Wolfgang/IQueryable-Extensions \
  --signer-workflow Chris-Wolfgang/IQueryable-Extensions/.github/workflows/release.yaml
```

`--repo` restricts the lookup to this repository's attestations and `--signer-workflow` requires that the signing workflow was this repository's `release.yaml`; with both, the command fails if the package was built anywhere else or was modified after the build. A CycloneDX SBOM (`*.bom.json`) listing the package's full dependency closure is attached to each GitHub Release alongside the package.

---

## 🔄 Keeping Up With the Template

This repository was generated from [Chris-Wolfgang/repo-template](https://github.com/Chris-Wolfgang/repo-template); `.template-version` records the template commit it was set up from. To pull later template fixes (workflows, analyzer rules, tool pins):

```powershell
pwsh ./scripts/upgrade.ps1          # dry run: safe / review / in-sync / removed per file
pwsh ./scripts/upgrade.ps1 -Apply   # take the safe files, sidecar the rest, re-stamp
```

Files never touched here come across as-is; files customised here get a `<file>.template` sidecar to merge by hand. Workflow and `Directory.Build.props` changes must travel in a configuration-only PR (the guard passes it on review); mixed with code they fail the guard.

## 🤝 Contributing

Contributions are welcome! Please see [CONTRIBUTING.md](https://github.com/Chris-Wolfgang/IQueryable-Extensions/blob/main/CONTRIBUTING.md) for:
- Code quality standards
- Build and test instructions
- Pull request guidelines
- Analyzer configuration details

