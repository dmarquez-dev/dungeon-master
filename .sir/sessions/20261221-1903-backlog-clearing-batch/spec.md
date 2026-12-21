# Backlog clearing batch

Close six `.sir/backlog.md` rows in one session: five by code, test, configuration and workflow changes, and one by a reading the user takes at Gate 3.

## Context

Base `main` at `2487792`. The rows, by their line in `.sir/backlog.md` at `2487792` and each re-measured at that ref in `discussion.md`: line 34 (the G4 sync-over-async scan matches one line at a time, so a `.GetAwaiter()` / `.GetResult()` split passes), line 35 (an exception inside `StartupPage.ShowError`, such as from `SemanticScreenReader.Default.Announce` at `StartupPage.xaml.cs:112`, escapes the dispatched call at `:75` and ends the process), line 36 (Visual Studio's restore keys the App lock file's Mac Catalyst target `net10.0-maccatalyst26.0` where `dotnet restore` writes `27.3`), line 13 (six panel-geometry literals under `src/DungeonMaster.App/Views/DungeonDetailPage/` with no token family), line 33 (no release workflow; Gate 1 E1 chose a tag-driven, Windows-only, zipped self-contained win-x64 release) and line 11 (the floor-name label's width has never been measured in DIU; Gate 1 E2 made it a Gate 3 reading).

## Definition of done

1. **Line 34.** `AsyncDisciplineScanner.ScanG4` reports a blocking call split as `.GetAwaiter()` ending one line and `.GetResult()` opening the next, once, at the `.GetAwaiter()` line; a fixture fact of that form fails against the base scanner (red step logged) and passes after; near-miss fixtures (a different second line, a commented line of the pair) report nothing; the six existing `SyncOverAsyncIsAbsentTests` facts are unchanged and pass, `NoAppSourceLineStatesASyncOverAsyncCall` included.
2. **Line 35, code.** `StartupPage.ShowError` shows the error view (loading view hidden, message set, `ErrorView.IsVisible` true) before any screen-reader or focus call, and runs those calls inside one guard; App.UnitTests facts drive the outcome path and the faulted path with the announcement made to throw, and find the error view visible, the message text that of the path taken, and nothing escaped; a recording fact shows the announcement is still made once.
3. **Line 35, human check H1.** Launched from the session build against a database whose `__EFMigrationsHistory` holds a migration id the build does not ship, the app shows the error view and keeps running, with Narrator off and with Narrator on. What Narrator says is not this check's condition.
4. **Line 36, investigation and record.** `docs/architecture-decisions.md` gains ADR-002, recording the two keys, the measured toolchain facts, the cause found or each candidate ruled out with its evidence, and one outcome: F (a repository-owned setting applied, the CLI restore stable and keying one target) or N (none found; the settings files unchanged).
5. **Line 36, human check H2.** In the session worktree, a Visual Studio restore of the solution and then `dotnet restore src/DungeonMaster.sln` each leave `git diff -- src/DungeonMaster.App/packages.lock.json` printing nothing. The row closes only on this check passing; under outcome N, or a failed H2, Gate 3 carries the row with ADR-002's measurement. No command result stands in for this check.
6. **Line 13, code.** `Tokens.xaml` gains a commented panel-and-container geometry section; the six literals (`WidthRequest="220"` twice, `WidthRequest="272"`, `HeightRequest="280"`, `ColumnDefinitions="*,300"`, `Margin="32,158,0,0"`) are replaced by `StaticResource` references to it; App.UnitTests facts assert each token resolves to the base value (220, 272, 280, `GridLength` 300 absolute, `Thickness` 32,158,0,0); the type guards in both test projects admit `GridLength` and map `ColumnDefinition.Width`.
7. **Line 13, human check H3.** Side by side with a build of `main` at the same window size, the controls and object palettes, the secondary palette, the detail page's right-hand column and the notebook's position look the same size and sit in the same place. Expected: no visible difference at all.
8. **Line 33, workflow and local proof.** `.github/workflows/release.yml` is triggered only by a pushed `v*` tag, runs one Windows job, never pushes or commits, validates the tag as `vX.Y.Z`, publishes a self-contained unpackaged win-x64 build with `ApplicationDisplayVersion` `X.Y.Z` and `ApplicationVersion` the run number, zips it as `DungeonMaster-X.Y.Z-win-x64.zip` and creates a GitHub Release with it. Run locally in order on a `git archive` export of the branch (no `bin/` or `obj/`), with tag `v0.2.0` and run number 7, it produces the zip; the extracted `DungeonMaster.App.exe` reports ProductVersion `0.2.0`, the generated identity version is `0.2.0.7`, and the exe starts and stays running against a scratch database; malformed tags fail validation; a framework-dependent control publish lacks `coreclr.dll`.
9. **Line 33, the GitHub run.** Gate 3 appends a backlog row for the user's first tag push: a Release whose asset downloads, unpacks and launches on a Windows machine with no .NET SDK, and a second release whose two versions are both higher.
10. **Line 11, human check H4.** At Gate 3 the user reads the floor-name label's pixel width (Accessibility Insights or Inspect) on a floor whose name ends in an ellipsis, and the display scale; the DIU width, the scale, the floor name and its visible truncated text are recorded in this session's `report.md` and in `coverage.md`'s End state for this item.
11. **Backlog edit.** At Gate 3 the rows this session closes are removed from `.sir/backlog.md` (lines 34, 35, 13, 33 and 11 at `2487792`, and line 36 only if H2 passes), each named by its session and words, not its line; the row of item 9 is appended, together with any row a check could not close. Lines 10, 12 and 29 are untouched.
12. **Whole tree.** After the last task that writes under `src/`, the solution builds `--no-incremental` with 0 warnings and 0 errors, App.UiTests builds with 0 warnings, all three solution test projects pass, and no `packages.lock.json` changes except under outcome F.

## Scope

The six rows above, through tasks T1 (line 34), T2 (line 35), T3 (line 13), T4 (line 36) and T5 (line 33), run as one serial chain, plus the orchestrator's Gate 3 rows for items 3, 5, 7, 9, 10 and 11.

### Not in scope

- Backlog lines 10, 12 and 29 at `2487792` stay as they are.
- `Padding="16,12,16,0"` at `DungeonDetailPage.xaml:71`, which `MASTER-141` also cites, stays a literal; the register row holds it and no new row is filed.
- `MinimumWidthRequest="204"` at `ObjectPaletteView.xaml:17`, derived from the 220 palette width, stays a literal; T3's section comment names it and no new row is filed.
- The architect reported a stale comment at `DungeonDetailPage.xaml.cs:1417-1421` describing a 216-wide palette, where the palette is 220. Gate 3 re-measures it and carries a row.
- A local `dotnet publish -c Release` of the App adds `maccatalyst-arm64` sections to `src/DungeonMaster.App/packages.lock.json` (measured by the architect on a copy at `2487792`). Gate 3 carries a row.

## Assumptions

| Question | Answer | Rung | Evidence |
|---|---|---|---|
| Can tasks build concurrently? | No. T1 to T5 run as one serial chain | 1 | Every task builds or tests projects that share `obj/` and `bin/` under `src/` (Tests, App.UnitTests and App all build Domain, Application, Infrastructure and App.Core); a running `DungeonMaster.App.exe` locks `src/DungeonMaster.App/bin` (`.sir/lessons.md`, 2026-11-04 line) |
| How does a test make the announcement throw? | A `protected virtual` method of `StartupPage` holds the platform-split screen-reader and focus code, called by `ShowError` inside the guard; `AppearingStartupPage` gains the hook to replace it, tested in App.UnitTests with no MAUI host. The real Windows `Announce` call is exercised only by H1 | 1 | `StartupPage.xaml.cs:99-124`; `AppearingStartupPage.cs:21-33`; on plain `net10.0` `Announce` throws `NotImplementedInReferenceAssemblyException` (`.sir/lessons.md`, 2026-12-21 [project] line) |
| What type does the sidebar column token have? | `<GridLength x:Key="DmWidthSidebar">300</GridLength>`, referenced from a `ColumnDefinition Width` element | 1 | An App build (`-f net10.0-windows10.0.19041.0`) of a `git archive` copy at `2487792` with exactly that resource and reference exited 0 with `0 Warning(s)` and `0 Error(s)` (orchestrator scratch build, this phase) |
| Is the notebook margin tokenised? | Yes, as a `Thickness` token. This departs from audit entry UI-032's suggestion to replace the offset with a layout relationship, and the token's comment says so | 2 | `discussion.md` D7 names the six literals, `Margin="32,158,0,0"` among them |
| Where does the line 36 investigation live? | ADR-002 in `docs/architecture-decisions.md`, after ADR-001, in its headings | 1 | `grep -c '^## ADR-' docs/architecture-decisions.md` prints 1 at `2487792`; ADR-001 concerns the same target |
| What if no repository setting fixes line 36? | Every T4 criterion holds under outcome F and under N; the row closes only on H2 | 1 | `.sir/lessons.md`, 2026-12-18 line on C3's three foreseen outcomes |
| Where does `ApplicationVersion` come from? | `github.run_number`, passed as `-p:ApplicationVersion`; it lands as the fourth part of the package identity version | 1 | Architect's trial publish with `ApplicationDisplayVersion=0.2.0`, `ApplicationVersion=7`: Identity `Version="0.2.0.7"`, ProductVersion `0.2.0` |
| Does the publish restore in locked mode? | No. A Release restore adds `maccatalyst-arm64` sections, so locked mode fails with NU1004; the runner's checkout is discarded | 1 | Architect's `publish-locked.log` (`error NU1004`, exit 1) and `publish-unlocked.log` (exit 0, 48 lines added) |
| How does the runner get the MAUI workloads? | `dotnet workload restore src/DungeonMaster.App/DungeonMaster.App.csproj`, not run locally (it writes under `C:/Program Files/dotnet`) | 4 | Unproven until the first tag push, item 9 |
| Does the Windows job keep the autocrlf step? | Yes, as house style | 1 | `.github/workflows/ef-model-check.yml:13` |
| Does a self-contained publish need a csproj change? | No; the default runtime identifier gives win-x64 | 1 | Architect's trial output under `bin/Release/net10.0-windows10.0.19041.0/win-x64` |
| Where does T5's local proof run? | In a `git archive` export of the branch after T4's commit, made by the orchestrator in the implement phase into T5's scratch `export` directory | 1 | Tasks run no git (`.sir/lessons.md`, 2026-09-16 git-evidence line); the architect's trial publish at a scratch path of the same depth succeeded |
| How does H1 plant a foreign migration id? | Launch once with `--database-path <file>`, close, insert `29991231000000_NotShipped` into `__EFMigrationsHistory` with Python's `sqlite3`, relaunch with the same switch | 1 | `DatabasePathSelection.cs:22` (`SwitchName = "--database-path"`) |
| Where is the line 11 reading recorded? | `report.md` and `coverage.md` of this session; no audit record says "visibly longer" | 1 | `git grep -n -e "visibly longer" -e "Visibly longer"` at `2487792` matches only `.dir-sdlc/` and `.sir/` records, none under `docs/` |
| Do frontend tasks get the C# formatting rules? | Yes. `.sir/config.json` now lists `../dm-conventions/backend/dotnet-format.md` for `frontend`, as it does for `backend` and `test` | 1 | `.sir/config.json` `disciplines.frontend`; T2 and T3 write C# |

## Contracts

None. Every boundary sits inside one task; T2's announcement hook is a test seam its own tests consume. The criteria use the frozen line-ending instrument `C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261218-2243-startup-and-conventions-batch/contracts/eol.py` (`selftest` prints `SELFTEST PASS=3 FAIL=0`).

## Open questions

- Whether a repository-owned setting makes Visual Studio and the CLI agree (item 5): T4 reports F or N, and the user settles it with H2 at Gate 3.
- Whether `dotnet workload restore` provisions the runner: settled by the first tag push, item 9's row.
