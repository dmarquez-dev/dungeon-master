# Coverage

| Item | Covering task | Gate 2 | End state |
|---|---|---|---|
| 1. `ReadAppSources` fails on an empty glob or an empty file, per C1 | T1 | covered | met (T1 24/24 met) |
| 2. `AppSourceFiles` byte-identical; its 15 other call lines untouched | T1 | covered | met (T1 24/24 met) |
| 3. `ResultSentinelIsAbsentTests` and the `:69` fact read through a dedicated failing named-file member; `HaveCount(4)` and `File.ReadAll*` gone | T1 | covered | met (T1 24/24 met) |
| 4. The two glob-fed `FailureIsSurfacedTests` facts read through `ReadAppSources("*ViewModel.cs")` | T1 | covered | met (T1 24/24 met) |
| 5. An injected empty source turns each routed scanning fact red, green after the revert | T1 | covered | met (T1 24/24 met; criterion 17 amended A1) |
| 6. `PlaceVertex(` scan: App scope, reads through `ReadAppSources("*.cs")`, fixtures, no analyser, no-call-site guard | T2 | covered | met (T2 16/16 met) |
| 7. Deleting `.EnsurePlacementOutcome()` at the consumer turns the scan red, green after the revert | T2 | covered | met (T2 16/16 met) |
| 8. Solution build 0 warnings; solution tests fail nothing | T2 | covered | met (T2 16/16 met) |
| 9. The two backlog rows removed from `.sir/backlog.md` | orchestrator | uncovered: orchestrator's (Gate 2 D3), at Gate 3 (no task may edit the backlog); evidence: `git diff 381749d -- .sir/backlog.md` in the records commit shows exactly those two rows removed | applied after approval, then met (orchestrator's row): after the Gate 3 edit, `git diff --stat -- .sir/backlog.md` in the main checkout prints `1 insertion(+), 2 deletions(-)`; the two removed lines are the 2026-09-18-result-value-nullability source-reader row and the 2026-09-18-drawsessionresult-none-rejection `PlaceVertex(` scan row, and the one added line is this session's carried contract-gap row |
| 10. No production file changed by the session | orchestrator, with T1 and T2 | uncovered: orchestrator's (Gate 2 D3; a task has no git); evidence: `git diff --name-only 381749d..<tip> -- src` lists only paths under `src/DungeonMaster.Tests/`, recorded in the report; T1 and T2 each also pin their injected file's end-state sha256 | met (orchestrator's row, run at Gate 3): `git diff --name-status 381749d..82418f1` lists 5 paths, all under `src/DungeonMaster.Tests/` (M RepoPaths.cs, A RepoPathsSourceReaderTests.cs, M FailureIsSurfacedTests.cs, M ResultSentinelIsAbsentTests.cs, A PlaceVertexOutcomeIsEnsuredTests.cs); T1 criteria 19-20 and T2 criterion 12 met on the sha256 pins |

| Operation | Implementing task | Consuming task | Gate 2 | End state |
|---|---|---|---|---|
| `RepoPaths.ReadAppSources(string)` | T1 | T2 (`PlaceVertex` scan); T1 also consumes it in `FailureIsSurfacedTests` | covered; predicted `called` | called (test seam): `PlaceVertexOutcomeIsEnsuredTests.cs:51`, T2's consuming test; both searches (touched files, then whole repo at `82418f1`) found no application call site, every hit is in `DungeonMaster.Tests`, so the plain-`called` prediction is refuted in its qualifier: the member is test-only by design (definition `RepoPaths.cs:94`) |
