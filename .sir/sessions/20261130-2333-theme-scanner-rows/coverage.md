# Coverage

<!-- Definition of done: one row per spec.md item. `Item`, `Covering task`, and
     `Gate 2` are written at Gate 2; `End state` is written at Gate 3. -->

| Item | Covering task | Gate 2 | End state |
|---|---|---|---|
| 1 Probe reads the `Setter.Value` element form; forms 1-2 unchanged | T1 (c1, c3, c5, c8) | covered | met (T1 c1, c3, c5, c8 met, reviews/T1.md) |
| 2 Positive control S1/S2 reported, red step against the base probe | T1 (c3, c6) | covered | met (T1 c3, c6 met; c6 red step) |
| 3 StaticResource negative control S3/S4 not reported, discrimination by injection | T1 (c4, c7) | covered | met (T1 c4, c7 met; c7 injected defect) |
| 4 Doc comments name all three forms; RepoPathsSourceReaderTests class summary true | T1 (c10), T2 (c2) | covered | met (T1 c10, T2 c2 met) |
| 5 Equality Theory for `"*.cs"` and `"*ViewModel.cs"` | T2 (c1, c3) | covered | met (T2 c1, c3 met, reviews/T2.md) |
| 6 `bin`-exclusion injection red, green after revert | T2 (c4, c5, c8) | covered | met (T2 c4, c5, c8 met; c5 injected defect) |
| 7 Ordinal-ordering injection red, green after revert | T2 (c6, c8) | covered | met (T2 c6, c8 met; c6 injected defect, reviewer-reproduced) |
| 8 `RepoPaths.cs` byte-identical; no production file in the diff | T2 (c9) for `RepoPaths.cs`; orchestrator for the production-file half | covered (RepoPaths.cs half); production-file half uncovered -> orchestrator (Gate 2 D2): evidence `git diff --name-only 695bab2..<tip>`, every path under `src/DungeonMaster.Tests/` or `.sir/`, recorded here | met: T2 c9 met; orchestrator row, `git diff --name-only 695bab2..c50d12d` printed 2 paths, `src/DungeonMaster.Tests/App/Theme/RepoPathsSourceReaderTests.cs` and `src/DungeonMaster.Tests/App/Theme/ThemeHygieneTests.cs`, both under `src/DungeonMaster.Tests/`; `git diff --quiet 695bab2 c50d12d -- src/DungeonMaster.Tests/App/Theme/RepoPaths.cs` exit 0 |
| 9 Build 0 warnings, full suite passes | T1 (c13, c14), T2 (c12, c13) | covered | met (T1 c13, c14 and T2 c12, c13 met) |
| 10 Gate 3 removes the two closed backlog rows | orchestrator | uncovered -> orchestrator (Gate 2 D2): evidence the records commit's `.sir/backlog.md` diff removing exactly the 20261118-2110-decided-test-rows and 20261130-2035-source-scan-readers rows named here, recorded here | met (applied after approval): `git diff --numstat -- .sir/backlog.md` in the main checkout printed `0 2`, the two removed lines being the 2026-11-18 20261118-2110-decided-test-rows typography-probe row and the 2026-11-30 20261130-2035-source-scan-readers ReadAppSources row; the records commit carries the edit |
| 11 Pattern injection turns the `"*ViewModel.cs"` row red, green after revert | T2 (c7, c8) | covered | met (T2 c7, c8 met; c7 injected defect) |

<!-- Contract operations: C1 declares none. Every member involved is private to
     T1's own file or an unchanged existing RepoPaths member, so there is no row. -->

| Operation | Implementing task | Consuming task | Gate 2 | End state |
|---|---|---|---|---|
