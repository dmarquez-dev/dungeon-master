# Source-scan readers

Give the source-scanning tests a `RepoPaths` reader that fails when it reads nothing, route the named scans through it, and add a scan pinning every `PlaceVertex(` call in `DungeonMaster.App` to `.EnsurePlacementOutcome()`.

## Context

Two `.sir/backlog.md` rows, re-measured open at `381749d` by the discuss phase (`discussion.md`):

- **2026-09-18-result-value-nullability** -- `RepoPaths.AppSourceFiles` (`src/DungeonMaster.Tests/App/Theme/RepoPaths.cs:57`) returns an empty list on no match by design (`:52-56`). `ResultSentinelIsAbsentTests` guards with `HaveCount(4)` over its own fixed literal (`:82`, `:46`), which cannot fail, and reads with an unchecked `File.ReadAllText` (`:191`). The two `FailureIsSurfacedTests` facts fed by the `*ViewModel.cs` glob (`:145`, `:187`, glob at `:243`) assert only that findings are empty. A truncated or missing source passes all three.
- **2026-09-18-drawsessionresult-none-rejection** -- the one `PlaceVertex(` call in `DungeonMaster.App` (`DungeonDetailPage.xaml.cs:1631`) is guarded today, and nothing keeps the next one guarded.

## Definition of done

1. `RepoPaths` has a new reader, `ReadAppSources(string searchPattern)`, that throws `InvalidOperationException` on an empty glob or on a matched file that is zero bytes or whitespace only, per C1.
2. `AppSourceFiles` (doc comment through closing brace) is byte-identical to the base, and its 15 call lines outside `RepoPaths.cs` and `FailureIsSurfacedTests.cs` are untouched.
3. `ResultSentinelIsAbsentTests` and `FailureIsSurfacedTests`' dispatch-total fact (`:69`) read their four named files through a dedicated `RepoPaths` named-file member, with its own missing-file and whitespace checks, that fails on a missing or empty file (Gate 2 D1, D2); the `HaveCount(4)` guard and the direct `File.ReadAll*` reads are gone.
4. The two glob-fed `FailureIsSurfacedTests` facts read through `ReadAppSources("*ViewModel.cs")`.
5. An injected empty source (truncating `DungeonHeaderViewModel.cs`, and separately `DungeonDetailViewModel.cs`, to zero bytes) turns each routed scanning fact red, and each is green after the revert; an empty glob and a missing named file are proven red on constructed trees.
6. A new source scan in `DungeonMaster.Tests`, modelled on `ConfigureAwaitDisciplineTests`, scoped to `DungeonMaster.App`, reads through `ReadAppSources("*.cs")`, has must-fail and must-pass fixtures, adds no analyser project, and fails when no `PlaceVertex(` call is found at all.
7. Deleting `.EnsurePlacementOutcome()` at `DungeonDetailPage.xaml.cs:1631` turns the scan red; restoring it turns it green.
8. `dotnet build src/DungeonMaster.sln` reports 0 warnings and 0 errors, and `dotnet test src/DungeonMaster.sln --no-build` fails nothing, with App.UnitTests at 217 and App.Tests at 149.
9. The two backlog rows (2026-09-18-result-value-nullability shared source reader; 2026-09-18-drawsessionresult-none-rejection `PlaceVertex(` scan) are removed from `.sir/backlog.md` at Gate 3.
10. No production file is changed by the session: every path in the session's net diff is under `src/DungeonMaster.Tests/`.

## Scope

`RepoPaths.cs`, `ResultSentinelIsAbsentTests.cs`, `FailureIsSurfacedTests.cs`, one new reader test file, and one new scan test file, all in `DungeonMaster.Tests`. Two production files are owned only so that they can be injected, and each must end byte-identical to the base.

### Not in scope

- `AppSourceFiles` itself and its 15 other call lines (Gate 1).
- The other rows under the backlog's test heading: the Appium database redirect, the `MauiHostFixture` dispatcher exceptions, and the two Appium-only rows (Gate 1).
- An analyser project for `PlaceVertex(` (Gate 1; carried by T2's csproj-count criterion).
- A guard on `FailureIsSurfacedTests`' `ViewModels`-directory filter after the glob (`:245`), which the reader cannot see; it drops 0 of the 6 `*ViewModel.cs` matches at `381749d`, and no injection into code under test could demonstrate a guard there (Gate 2 D4).

## Assumptions

| Question | Answer | Rung | Evidence |
|---|---|---|---|
| Does a whitespace-only file count as empty? | Yes: `string.IsNullOrWhiteSpace` on the text | 4 (judgment), backed by repo | 0 of 74 App `*.cs` files are whitespace-only at `381749d` (architect's `find` + `grep -q '[^[:space:]]'` loop, zero-byte control flagged) |
| Which `FailureIsSurfacedTests` facts does the row mean? | The two glob-fed facts, `EveryViewModelWithADispatchHasAnErrorMessageChannel` and `EveryViewModelErrorAssignmentIsNullOrRoutesThroughResultMessage` | 1 | `FailureIsSurfacedTests.cs:145`, `:187` are their loops over `ViewModelSources()`, fed by the glob at `:243` |
| Can two tasks build or test concurrently? | No: both build `DungeonMaster.Tests` into one `obj`/`bin`, and T2 consumes C1, so T2 depends on T1 | 1 | `src/DungeonMaster.Tests/DungeonMaster.Tests.csproj` |
| Can a production file be injected without breaking the narrow test command? | Yes: `DungeonMaster.Tests` does not reference `DungeonMaster.App`, so a truncated or renamed App source still lets the narrow `dotnet test <Tests.csproj>` build; no solution-wide command runs while an injection is live | 1 | `DungeonMaster.Tests.csproj:21-24` (Domain, Application, Infrastructure, App.Core) |
| Where does the new scan live? | `src/DungeonMaster.Tests/App/Views/PlaceVertexOutcomeIsEnsuredTests.cs`, namespace `DungeonMaster.Tests.App.Views` | 1 | App source scans live under `Tests/App/*`; the consumer is under `App/Views/DungeonDetailPage` |
| How does the scan treat comments and line breaks? | It skips lines whose trimmed form starts with `//`, `/*` or `*`, and balances parentheses across lines | 1 | `ConfigureAwaitDisciplineTests.cs:90-97` (`IsComment`) |
| How are the reader's tests isolated? | Through an internal overload taking the root directory, the same seam shape as `FindRootFrom`, on temp directories each test deletes | 1 | `RepoPaths.cs:96-124` |
| What does the session start from? | `DungeonMaster.Tests` 1028, App.UnitTests 217, App.Tests 149, all passing; build 0 warnings | 1 | orchestrator's probe in the worktree, `state.json` `verification` |

## Contracts

- [C1 - RepoPaths glob source reader](contracts/C1-repo-paths-reader.md)

## Open questions

None after Gate 2. Gate 2 decided D1 (route the `:69` fact; T1 owns `DungeonDetailViewModel.cs` for data case D2), D2 (a dedicated named-file member), D3 (items 9 and 10 are the orchestrator's, from the evidence in `coverage.md`) and D4 (the `ViewModels` filter guard is not in scope), all as recommended.
