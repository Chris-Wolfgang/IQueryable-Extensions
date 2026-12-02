window.BENCHMARK_DATA = {
  "lastUpdate": 1796175964358,
  "repoUrl": "https://github.com/Chris-Wolfgang/IQueryable-Extensions",
  "entries": {
    "BenchmarkDotNet": [
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "noreply@github.com",
            "name": "GitHub",
            "username": "web-flow"
          },
          "distinct": false,
          "id": "c22a38a08705bc95a7ed141688b3b20c0d974051",
          "message": "docs: correct the review's documentation findings (#72)\n\nCopilot instructions (net11.0 target, 95 % src coverage gate, no .NET\nCore 3.1 leg), the Guid row (CompareTo on every runtime before .NET 7),\nthe docfx api README's template leftover, the test csproj comment, the\ndependencies fragment kind, fuzz.yaml in the solution, and a note that\nbounds of a wider type make the database cast the column.\n\nCloses #60\n\nCo-authored-by: Claude Fable 5.2 <noreply@anthropic.com>",
          "timestamp": "2026-12-01T20:44:35-05:00",
          "tree_id": "3d3d4dcc00be76b9e363106d9b2892e58ee9f50a",
          "url": "https://github.com/Chris-Wolfgang/IQueryable-Extensions/commit/c22a38a08705bc95a7ed141688b3b20c0d974051"
        },
        "date": 1796175963761,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Extensions.IQueryable.Benchmarks.RangePredicateBenchmarks.Manual_Where_Decimal",
            "value": 1310.114008585612,
            "unit": "ns",
            "range": "± 18.745824665502475"
          },
          {
            "name": "Wolfgang.Extensions.IQueryable.Benchmarks.RangePredicateBenchmarks.WhereInRangeExclusive_Decimal",
            "value": 1409.222203572591,
            "unit": "ns",
            "range": "± 11.288917539924396"
          },
          {
            "name": "Wolfgang.Extensions.IQueryable.Benchmarks.RangePredicateBenchmarks.WhereInRangeInclusive_NullableDecimal",
            "value": 3033.4964853922525,
            "unit": "ns",
            "range": "± 6.794644014503226"
          },
          {
            "name": "Wolfgang.Extensions.IQueryable.Benchmarks.RangePredicateBenchmarks.WhereInRangeInclusive_String",
            "value": 1380.7238210042317,
            "unit": "ns",
            "range": "± 10.378308730773007"
          },
          {
            "name": "Wolfgang.Extensions.IQueryable.Benchmarks.RangePredicateBenchmarks.WhereInRangeInclusive_InterfaceCompared",
            "value": 1493.3832206726074,
            "unit": "ns",
            "range": "± 4.6955203838888755"
          }
        ]
      }
    ]
  }
}