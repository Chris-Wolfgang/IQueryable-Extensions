window.BENCHMARK_DATA = {
  "lastUpdate": 1798351672376,
  "repoUrl": "https://github.com/Chris-Wolfgang/IQueryable-Extensions",
  "entries": {
    "Mutation score": [
      {
        "commit": {
          "author": {
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang",
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com"
          },
          "committer": {
            "name": "GitHub",
            "username": "web-flow",
            "email": "noreply@github.com"
          },
          "id": "cd9fdc7844f88e98c5305e352f70eac1264374b5",
          "message": "deps(semgrep): refresh the hash-pinned lock (#55)\n\nuvicorn 0.54.0 -> 0.55.0 and wcmatch 12.0.4 -> 13.0 (wcmatch is held\nabove semgrep's own ~=8.3 pin by semgrep-overrides.txt for\nGHSA-53pm-wgxf-c6qf). semgrep stays at 1.187.0.\n\nCo-authored-by: Claude Opus 5.5 <noreply@anthropic.com>",
          "timestamp": "2026-12-01T20:11:19Z",
          "url": "https://github.com/Chris-Wolfgang/IQueryable-Extensions/commit/cd9fdc7844f88e98c5305e352f70eac1264374b5"
        },
        "date": 1796170744216,
        "tool": "customBiggerIsBetter",
        "benches": [
          {
            "name": "Mutation score (tests/Wolfgang.Extensions.IQueryable.Tests.Unit)",
            "value": 100,
            "unit": "%"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang",
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com"
          },
          "committer": {
            "name": "GitHub",
            "username": "web-flow",
            "email": "noreply@github.com"
          },
          "id": "48e06ade3e7e073a76f3e44e457c129c05866a9f",
          "message": "docs: document NaN bounds and database Guid order, add double fuzz properties (#85)\n\nCloses #82\n\nCo-authored-by: Claude Opus 5.5 <noreply@anthropic.com>",
          "timestamp": "2026-12-06T03:50:24Z",
          "url": "https://github.com/Chris-Wolfgang/IQueryable-Extensions/commit/48e06ade3e7e073a76f3e44e457c129c05866a9f"
        },
        "date": 1796537288641,
        "tool": "customBiggerIsBetter",
        "benches": [
          {
            "name": "Mutation score (tests/Wolfgang.Extensions.IQueryable.Tests.Unit)",
            "value": 100,
            "unit": "%"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang",
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com"
          },
          "committer": {
            "name": "GitHub",
            "username": "web-flow",
            "email": "noreply@github.com"
          },
          "id": "d724e6a1de52a419b17d20bc6d5538a8097acea5",
          "message": "deps(semgrep): refresh the hash-pinned lock (semgrep 1.187.0 -> 1.188.0) (#97)\n\nRe-ran the header command with --upgrade. semgrep 1.188.0 now allows\nopentelemetry-api 1.45.3 (>= 1.45.1, the GHSA-xcq7-p3pf-p88h fix), so the\nOpenTelemetry override block is dropped: keeping it pinned the family at\n0.66b2 while the new opentelemetry-instrumentation-logging 0.67b1 needs\n0.67b1. The mcp and wcmatch overrides stay.\n\nCloses #96\n\nCo-authored-by: Claude Opus 5.5 <noreply@anthropic.com>",
          "timestamp": "2026-12-09T03:08:27Z",
          "url": "https://github.com/Chris-Wolfgang/IQueryable-Extensions/commit/d724e6a1de52a419b17d20bc6d5538a8097acea5"
        },
        "date": 1797142132665,
        "tool": "customBiggerIsBetter",
        "benches": [
          {
            "name": "Mutation score (tests/Wolfgang.Extensions.IQueryable.Tests.Unit)",
            "value": 100,
            "unit": "%"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang",
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com"
          },
          "committer": {
            "name": "GitHub",
            "username": "web-flow",
            "email": "noreply@github.com"
          },
          "id": "10785d2505b032109df42d05a05b1c585456112a",
          "message": "deps(semgrep): refresh the hash-pinned lock (semgrep 1.188.0 -> 1.189.0) (#102)\n\nRecompiled .github/requirements/semgrep.txt with the command in its\nheader plus --upgrade (uv 0.12.5). The mcp and wcmatch overrides are\nstill needed: semgrep 1.189.0 still declares mcp==1.29.0 and\nwcmatch~=8.3 (PyPI requires_dist); their comments now say so.\n\nCloses #101\n\nCo-authored-by: Claude Opus 5.5 <noreply@anthropic.com>",
          "timestamp": "2026-12-16T13:51:04Z",
          "url": "https://github.com/Chris-Wolfgang/IQueryable-Extensions/commit/10785d2505b032109df42d05a05b1c585456112a"
        },
        "date": 1797746874168,
        "tool": "customBiggerIsBetter",
        "benches": [
          {
            "name": "Mutation score (tests/Wolfgang.Extensions.IQueryable.Tests.Unit)",
            "value": 100,
            "unit": "%"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang",
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com"
          },
          "committer": {
            "name": "GitHub",
            "username": "web-flow",
            "email": "noreply@github.com"
          },
          "id": "d737bbb6766f52de4c591518caa07f4b4b214aa0",
          "message": "docs(review): add the review flow map (#105)\n\nAdds docs/review/flows.md: four review areas covering every tracked\nfile, ten invariants and seven flows (both WhereInRange overload\nfamilies, the shorthands, comparison selection, provider translation,\npackaging/release and CI gates), for the thorough code review.\n\nCo-authored-by: Claude Opus 5.5 <noreply@anthropic.com>",
          "timestamp": "2026-12-24T23:56:58Z",
          "url": "https://github.com/Chris-Wolfgang/IQueryable-Extensions/commit/d737bbb6766f52de4c591518caa07f4b4b214aa0"
        },
        "date": 1798351671004,
        "tool": "customBiggerIsBetter",
        "benches": [
          {
            "name": "Mutation score (tests/Wolfgang.Extensions.IQueryable.Tests.Unit)",
            "value": 100,
            "unit": "%"
          }
        ]
      }
    ]
  }
}