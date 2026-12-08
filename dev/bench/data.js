window.BENCHMARK_DATA = {
  "lastUpdate": 1796700819938,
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
      },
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
          "distinct": true,
          "id": "8c352b17d944a133149b2329cdefa151ad22c93d",
          "message": "feat: add WhereInRange with a RangeBounds argument for half-open ranges (#76)\n\n* feat: add WhereInRange with a RangeBounds argument for half-open ranges\n\nRangeBounds is a [Flags] enum: Exclusive, IncludeLower, IncludeUpper,\nand Inclusive = IncludeLower | IncludeUpper. WhereInRange takes it as\na required argument (plain and nullable value-type overloads) and\nthrows ArgumentOutOfRangeException for any other value.\nWhereInRangeExclusive and WhereInRangeInclusive are now one-line\nshorthands for it. Implements the design recorded in ADR 0003 (#73).\n\nCo-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>\n\n* feat: flip RangeBounds so its flags exclude a bound and zero is Inclusive\n\nInclusive = 0, ExcludeLower = 1, ExcludeUpper = 2,\nExclusive = ExcludeLower | ExcludeUpper. default(RangeBounds) is the\nvalue an unset field or a missing deserialized property holds, and it\nnow keeps both endpoints, as SQL BETWEEN does, instead of silently\ndropping them. The predicates for each shape are unchanged; only the\nnames and values move (IncludeLower is now ExcludeUpper, IncludeUpper\nis now ExcludeLower). Review of #76; ADR 0003 updated in #73.\n\nCo-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>\n\n---------\n\nCo-authored-by: Claude Opus 5.5 <noreply@anthropic.com>",
          "timestamp": "2026-12-02T11:46:49-05:00",
          "tree_id": "3e8b962ebf5a5e17487b2d63c1f08d4e4f7e2142",
          "url": "https://github.com/Chris-Wolfgang/IQueryable-Extensions/commit/8c352b17d944a133149b2329cdefa151ad22c93d"
        },
        "date": 1796230095088,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Extensions.IQueryable.Benchmarks.RangePredicateBenchmarks.Manual_Where_Decimal",
            "value": 2287.957504272461,
            "unit": "ns",
            "range": "± 6.619223357812949"
          },
          {
            "name": "Wolfgang.Extensions.IQueryable.Benchmarks.RangePredicateBenchmarks.WhereInRangeExclusive_Decimal",
            "value": 2714.444407145182,
            "unit": "ns",
            "range": "± 39.14577883604684"
          },
          {
            "name": "Wolfgang.Extensions.IQueryable.Benchmarks.RangePredicateBenchmarks.WhereInRangeInclusive_NullableDecimal",
            "value": 5109.915944417317,
            "unit": "ns",
            "range": "± 37.134007016022395"
          },
          {
            "name": "Wolfgang.Extensions.IQueryable.Benchmarks.RangePredicateBenchmarks.WhereInRangeInclusive_String",
            "value": 2783.580032348633,
            "unit": "ns",
            "range": "± 46.227159950662276"
          },
          {
            "name": "Wolfgang.Extensions.IQueryable.Benchmarks.RangePredicateBenchmarks.WhereInRangeInclusive_InterfaceCompared",
            "value": 2923.9700063069663,
            "unit": "ns",
            "range": "± 11.882779132837369"
          }
        ]
      },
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
          "distinct": true,
          "id": "2e62d43ab0cf761d094bca273cfa66dbad6e9612",
          "message": "refactor!: rename Inclusive/Exclusive to IncludeBoth/ExcludeBoth (#78)\n\n* refactor!: rename Inclusive/Exclusive to IncludeBoth/ExcludeBoth\n\nRangeBounds.Inclusive and Exclusive become IncludeBoth and ExcludeBoth, and\nthe shorthands WhereInRangeInclusive/WhereInRangeExclusive become\nWhereInRangeIncludeBoth/WhereInRangeExcludeBoth, so every value names which\nbounds it includes or excludes and pairs with ExcludeLower/ExcludeUpper.\nValues are unchanged. Nothing has shipped, so tests, docs, changelog\nfragments and ADR 0003 are renamed in place; ADR 0003 records the\nrejected alternatives.\n\nCo-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>\n\n* ci: re-run checks with the no-changelog label\n\nThe rename only edits the unreleased fragments, which already describe the\nfirst release with the final names, so it adds no fragment of its own.\n\nCo-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>\n\n---------\n\nCo-authored-by: Claude Opus 5.5 <noreply@anthropic.com>",
          "timestamp": "2026-12-02T20:40:34-05:00",
          "tree_id": "ce8a2dfb4b9997b6ddc5d62c741e838821369991",
          "url": "https://github.com/Chris-Wolfgang/IQueryable-Extensions/commit/2e62d43ab0cf761d094bca273cfa66dbad6e9612"
        },
        "date": 1796262097150,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Extensions.IQueryable.Benchmarks.RangePredicateBenchmarks.Manual_Where_Decimal",
            "value": 1708.9611943562825,
            "unit": "ns",
            "range": "± 29.81577238342873"
          },
          {
            "name": "Wolfgang.Extensions.IQueryable.Benchmarks.RangePredicateBenchmarks.WhereInRangeExcludeBoth_Decimal",
            "value": 1972.6912460327148,
            "unit": "ns",
            "range": "± 32.97904088916091"
          },
          {
            "name": "Wolfgang.Extensions.IQueryable.Benchmarks.RangePredicateBenchmarks.WhereInRangeIncludeBoth_NullableDecimal",
            "value": 3467.895462036133,
            "unit": "ns",
            "range": "± 140.18251329736248"
          },
          {
            "name": "Wolfgang.Extensions.IQueryable.Benchmarks.RangePredicateBenchmarks.WhereInRangeIncludeBoth_String",
            "value": 1812.9174880981445,
            "unit": "ns",
            "range": "± 24.830988628019398"
          },
          {
            "name": "Wolfgang.Extensions.IQueryable.Benchmarks.RangePredicateBenchmarks.WhereInRangeIncludeBoth_InterfaceCompared",
            "value": 2093.4206466674805,
            "unit": "ns",
            "range": "± 20.819822998169464"
          }
        ]
      },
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
          "distinct": true,
          "id": "48e06ade3e7e073a76f3e44e457c129c05866a9f",
          "message": "docs: document NaN bounds and database Guid order, add double fuzz properties (#85)\n\nCloses #82\n\nCo-authored-by: Claude Opus 5.5 <noreply@anthropic.com>",
          "timestamp": "2026-12-05T22:50:24-05:00",
          "tree_id": "d6c5cf33ba3aeb783a47990bff4be2f109eae5fd",
          "url": "https://github.com/Chris-Wolfgang/IQueryable-Extensions/commit/48e06ade3e7e073a76f3e44e457c129c05866a9f"
        },
        "date": 1796529470505,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Extensions.IQueryable.Benchmarks.RangePredicateBenchmarks.Manual_Where_Decimal",
            "value": 1243.870834350586,
            "unit": "ns",
            "range": "± 10.233698294817446"
          },
          {
            "name": "Wolfgang.Extensions.IQueryable.Benchmarks.RangePredicateBenchmarks.WhereInRangeExcludeBoth_Decimal",
            "value": 1394.8360748291016,
            "unit": "ns",
            "range": "± 19.529244999214175"
          },
          {
            "name": "Wolfgang.Extensions.IQueryable.Benchmarks.RangePredicateBenchmarks.WhereInRangeIncludeBoth_NullableDecimal",
            "value": 2737.104288736979,
            "unit": "ns",
            "range": "± 248.89001821625388"
          },
          {
            "name": "Wolfgang.Extensions.IQueryable.Benchmarks.RangePredicateBenchmarks.WhereInRangeIncludeBoth_String",
            "value": 1274.1350529988606,
            "unit": "ns",
            "range": "± 20.49268526562559"
          },
          {
            "name": "Wolfgang.Extensions.IQueryable.Benchmarks.RangePredicateBenchmarks.WhereInRangeIncludeBoth_InterfaceCompared",
            "value": 1479.3813044230144,
            "unit": "ns",
            "range": "± 27.078100296462722"
          }
        ]
      },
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
          "distinct": true,
          "id": "12f23d5d3939c7562ce051216342e172be31d32a",
          "message": "Release v0.1.0 — first release: IQueryable range filters (#94)\n\n* release: v0.1.0\n\nFirst release of Wolfgang.Extensions.IQueryable. No previous tag, so the\nversion is the initial 0.1.0 already set in the csproj (unchanged).\nAssembles the 8 changelog fragments into the [0.1.0] section, adds the\ncompare-link footer from the initial commit, and folds\nPublicAPI.Unshipped.txt into PublicAPI.Shipped.txt.\n\nCo-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>\n\n* ci: re-run checks with the no-changelog label\n\nCo-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>\n\n---------\n\nCo-authored-by: Claude Opus 5.5 <noreply@anthropic.com>",
          "timestamp": "2026-12-07T12:59:20-05:00",
          "tree_id": "4e1589c8319da77e377d321bfc8bdba856772d2f",
          "url": "https://github.com/Chris-Wolfgang/IQueryable-Extensions/commit/12f23d5d3939c7562ce051216342e172be31d32a"
        },
        "date": 1796666608246,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Extensions.IQueryable.Benchmarks.RangePredicateBenchmarks.Manual_Where_Decimal",
            "value": 2130.8049825032554,
            "unit": "ns",
            "range": "± 13.15373177771358"
          },
          {
            "name": "Wolfgang.Extensions.IQueryable.Benchmarks.RangePredicateBenchmarks.WhereInRangeExcludeBoth_Decimal",
            "value": 2509.733957926432,
            "unit": "ns",
            "range": "± 245.00910553419362"
          },
          {
            "name": "Wolfgang.Extensions.IQueryable.Benchmarks.RangePredicateBenchmarks.WhereInRangeIncludeBoth_NullableDecimal",
            "value": 4498.757802327474,
            "unit": "ns",
            "range": "± 48.006918382840446"
          },
          {
            "name": "Wolfgang.Extensions.IQueryable.Benchmarks.RangePredicateBenchmarks.WhereInRangeIncludeBoth_String",
            "value": 2245.594568888346,
            "unit": "ns",
            "range": "± 13.981482894460981"
          },
          {
            "name": "Wolfgang.Extensions.IQueryable.Benchmarks.RangePredicateBenchmarks.WhereInRangeIncludeBoth_InterfaceCompared",
            "value": 2393.1214803059897,
            "unit": "ns",
            "range": "± 24.41525277292938"
          }
        ]
      },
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
          "distinct": true,
          "id": "e67740d5c4da0402aeffd4c21087aecbd218b02f",
          "message": "chore(pack): advance PackageValidation baseline to 0.1.0 (#95)\n\nThe release is on nuget.org, so the next release validates its API surface\nagainst what actually shipped.\n\nCo-authored-by: Claude Opus 5.5 <noreply@anthropic.com>",
          "timestamp": "2026-12-07T22:24:14-05:00",
          "tree_id": "60905c3c2ffb22d21c1afed8debb8952be92bd2b",
          "url": "https://github.com/Chris-Wolfgang/IQueryable-Extensions/commit/e67740d5c4da0402aeffd4c21087aecbd218b02f"
        },
        "date": 1796700818641,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Extensions.IQueryable.Benchmarks.RangePredicateBenchmarks.Manual_Where_Decimal",
            "value": 2112.4761377970376,
            "unit": "ns",
            "range": "± 20.568143092427224"
          },
          {
            "name": "Wolfgang.Extensions.IQueryable.Benchmarks.RangePredicateBenchmarks.WhereInRangeExcludeBoth_Decimal",
            "value": 2435.0912005106607,
            "unit": "ns",
            "range": "± 43.42852336488078"
          },
          {
            "name": "Wolfgang.Extensions.IQueryable.Benchmarks.RangePredicateBenchmarks.WhereInRangeIncludeBoth_NullableDecimal",
            "value": 4416.271725972493,
            "unit": "ns",
            "range": "± 190.00164767307254"
          },
          {
            "name": "Wolfgang.Extensions.IQueryable.Benchmarks.RangePredicateBenchmarks.WhereInRangeIncludeBoth_String",
            "value": 2647.9025344848633,
            "unit": "ns",
            "range": "± 228.18879229379402"
          },
          {
            "name": "Wolfgang.Extensions.IQueryable.Benchmarks.RangePredicateBenchmarks.WhereInRangeIncludeBoth_InterfaceCompared",
            "value": 2478.9098052978516,
            "unit": "ns",
            "range": "± 155.36278885545454"
          }
        ]
      }
    ]
  }
}