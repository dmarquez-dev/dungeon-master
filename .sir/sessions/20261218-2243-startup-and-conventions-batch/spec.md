# Startup and conventions batch

Clear six backlog rows: an asynchronous database startup with a visible loading and error state, refusal of an unknown migration history, three dotnet-format amendments in dm-conventions, and one App.Tests lock file for Visual Studio and the CLI.

## Context

- Base `main` at `60472ab`; session worktree `C:/dm-wt/20261218-2243-startup-and-conventions-batch` on `feat/startup-and-conventions-batch`; dm-conventions worktree `C:/dm-wt/20261218-2243-conventions` on `docs/format-layout-exemptions` at `6d61bd5` (origin/main).
- `src/DungeonMaster.App/MauiProgram.cs:189-224` creates the database folder and runs `MigrateDatabaseAsync(...).GetAwaiter().GetResult()` inside `BuildMauiApp` under a 30-second timeout; the five caught exception types end in `Debug.WriteLine`, so a failure leaves the app with no schema and the user is not told (backlog row 2026-08-18 "Move the startup EF migration off the synchronous `CreateMauiApp` construction path").
- Nothing reads `GetAppliedMigrations` outside tests, so a database carrying an id the app does not ship (the pre-squash `20260511004006_InitialCreate` of INFRA-020) is migrated blindly (backlog row 2026-08-18 "Make startup detect an unrecognised `__EFMigrationsHistory`").
- dm-conventions `backend/dotnet-format.md` states none of the three layouts this repository keeps: one-line attribute argument lists, a call wrapped inside a continued expression, a switch-expression arm with its value on the `=>` line (rows 2026-12-17 20261216-2320-call-argument-layout x2, 2026-12-17 20261217-1802-production-arrow-bodies).
- Visual Studio's restore writes `win-arm64`/`win-x64`/`win-x86` sections into `src/DungeonMaster.App.Tests/packages.lock.json` that `dotnet restore` does not (row 2026-12-18 20261217-1950-test-and-tooling-batch). Measured cause: `Microsoft.Windows.SDK.BuildTools.MSIX.MrtCore.PriGen.targets` sets `RuntimeIdentifiers` when it is empty, and `dotnet restore` evaluates without package imports (C3 section 1).

## Definition of done

1. `BuildMauiApp` creates no database folder, opens no database and applies no migration, and `MauiProgram.cs` holds no blocking wait (`GetAwaiter`, `GetResult`, `.Wait(` outside comments: 2 at `60472ab`, 0 after).
2. On launch the window shows a startup page in its loading state; when the database startup succeeds the window's page becomes the `AppShell` and the dungeon list shows.
3. An `IOException`, `UnauthorizedAccessException`, `SqliteException`, `DbUpdateException` or `OperationCanceledException` raised by the folder creation, the history check or the migration, and the 30-second timeout, each end the startup as `Failed` with a message naming the step, the database path and the cause, which the startup page shows in its error view; any other exception propagates; the process does not crash.
4. A database whose `__EFMigrationsHistory` lists an id the Infrastructure assembly does not ship is refused before any migration runs: the error view names each such id and the database path, says the database was not changed, and the file's bytes are unchanged.
5. A missing database file and a history that is a prefix of the shipped migrations both migrate to the 4 shipped ids and reach the dungeon list.
6. Every comment and doc comment that describes the old synchronous startup is rewritten (`MauiProgram.cs` `:140`, `:189`, `:204`; `DatabasePathSelection.cs:9`; `MauiHostFixture.cs:37`; the `AppFixture` remark; the `CreateWindow` summary), and every new public member carries XML docs per dotnet-format section 9.
7. `App`'s only public constructor takes the `IDatabaseStartup` the container registers.
8. INFRA-020 and UI-002 each carry an AMENDED block naming this session, its commits and the state of each remedy, inserted where no existing citation shifts.
9. dotnet-format section 3 permits an attribute argument list on one line whatever its argument count, and a wrapped one also conforms; the 94 one-line lists and the 5 wrapped lists at `60472ab` match.
10. dotnet-format section 3 states that a call wrapped inside a continued expression keeps its arguments one tab deeper than its `(` line, with one listed site as its example; every site in `sites-row37.txt` matches at `60472ab`.
11. dotnet-format section 7 states, as a rule, that a switch-expression arm whose value fits on one line keeps it on the `=>` line, and, as a permission, that an arm whose value spans several lines may start it on the next line, one tab deeper, or begin it on the `=>` line (Gate 2 D1, applied arm by arm); after DoD17 the 149 arms (131 inline, 18 wrapped, every wrapped one multi-line) match.
12. In dm-conventions only `backend/dotnet-format.md` changes, its line endings and BOM state preserved and no section outside 3 and 7 touched; it lands in one commit on `docs/format-layout-exemptions`, and Gate 3 opens its pull request under its approval.
13. `src/DungeonMaster.App.Tests/DungeonMaster.App.Tests.csproj` sets `RuntimeIdentifiers` `win-x64` with a comment saying why; a solution restore, plain or `--force`, writes the App.Tests lock file with sha256 `2ae9c36f143e8d8ea17be4c08fb7ec0868a183c74fe69f7f3831772e9fad2b90`; and after a Visual Studio restore and after a CLI restore `git diff -- src/DungeonMaster.App.Tests/packages.lock.json` prints nothing (H3).
14. `src/DungeonMaster.App/packages.lock.json` carries the restore's refresh (`net10.0-maccatalyst27.3`, ILLink `10.0.16`; sha256 `fe45e2d9a4c89d1fe7d05219002f86957e9849d62a30dbb73247a1f318214822`), so a build leaves the worktree clean.
15. `dotnet build src/DungeonMaster.sln` prints 0 warnings and 0 errors, `dotnet test src/DungeonMaster.sln --no-build` fails nothing, and `src/DungeonMaster.App.UiTests` builds with 0 warnings and 0 errors, at every task's commit and at the tip.
16. Gate 3 removes the six rows from `.sir/backlog.md` by their date-and-id opening (2026-08-18 x2, 2026-12-17 x2, 2026-12-17 20261217-1802, 2026-12-18 20261217-1950), except that a failed H3 trims the lock-file row to what was learned and keeps it open; the item bounds those removals and this spec's own carries, never the file's total.
17. The 13 switch-expression arms wrapped at `60472ab` whose value is one line (`FloorScopedRefreshTests.cs` 4, `DrawSessionResultGuard.cs` 3, `MutationOutcomeExtensions.cs` 1, `ResultMessage.cs` 5; C4 section 1) are joined onto their `=>` line, the four files then holding the bytes C4 section 3 predicts and nothing else changing (Gate 2 D1).

Human checks, each predicted:

- **H1, normal launch.** Build `dotnet build src/DungeonMaster.App/DungeonMaster.App.csproj -f net10.0-windows10.0.19041.0` in the worktree and start `src/DungeonMaster.App/bin/Debug/net10.0-windows10.0.19041.0/win-x64/DungeonMaster.App.exe --database-path <scratch>\h1\dungeon-master.db` with a folder that does not exist. Predicted: the window opens on the startup page's loading view (possibly for well under a second), then the empty dungeon list. The duration is not something the check measures.
- **H2, unknown migration.** Close the app, run the session's Python script that inserts `29991231000000_NotShipped` into that database's `__EFMigrationsHistory` and prints its sha256, and relaunch with the same switch. Predicted: the error view, with a sentence naming `29991231000000_NotShipped` and the database path and saying the database was not changed; no dungeon list; no crash; the sha256 the script prints afterwards equals the one before.
- **H3, the two restores.** Restore the solution in Visual Studio, then run `dotnet restore src/DungeonMaster.sln`; after each, `git diff -- src/DungeonMaster.App.Tests/packages.lock.json` prints nothing. If Visual Studio still writes `win-arm64` or `win-x86` sections, row 2026-12-18 20261217-1950 is trimmed and kept open (discussion D6).

## Scope

The six rows above, in the two worktrees named in Context.

### Not in scope

- `SyncOverAsyncIsAbsentTests` does not see a `.GetAwaiter()` and `.GetResult()` split across two lines (it passed `MauiProgram.cs:212-213` at `60472ab`); T2 removes the only instance. Route: Gate 3 carries a row (discussion D9).
- Running the Appium suite (`src/DungeonMaster.App.UiTests`, not in the solution); it is built, and H1 plus T3's host test cover the startup it waits on. Route: none needed, nothing is deferred; it is named here because no task runs it.
- A retry control on the error view; the user closes the app. Route: none; no row asks for it.
- Backlog rows 2026-09-16 x2, 2026-09-18, 2026-10-12, 2026-12-15 and the permanently deferred 2026-08-17 stay as they are (discussion, Context).

## Assumptions

| Question | Answer | Rung | Evidence |
|---|---|---|---|
| Can two tasks build at once in one worktree? | No: every builder (T7, T6, T1, T2, T3) is serialized through `dependsOn`, in that order; T4 and T5 build nothing, and T5 runs after T7, beside the rest of the chain | 1 | `.sir/lessons.md:29`, `:42`, `:74`; shared `obj/`, `bin/` and `packages.lock.json` |
| Does an injected defect reach a task running beside it? | No: only T5 runs beside an injector, and its inputs (`arms-files.txt`, `attr-files.txt`, `sites-row37.txt`, `dotnet-format.md`) intersect no owns set | 1 | `manifest.json` owns vs the three lists in `contracts/` |
| How does `App` get the startup service? | Constructor injection, `App(IDatabaseStartup)`; MAUI resolves `App` through `UseMauiApp<App>()`; T3's host test proves it works | 4 | `MauiProgram.cs:60`; backend discipline, Dependency injection; C1 section 5 |
| Does EF's `GetAppliedMigrationsAsync` create a missing file? | Not measured; C1 section 1 requires the method to leave no file either way, and T1 criterion 3 tests it | 4 | C1 section 1 |
| Is the state between T2's and T3's commits acceptable? | Yes: the app then migrates nothing and the dungeon list's load fails into its banner; both commits land in one pull request | 1 | C1 section 5; no App.Tests file reads the shell (`git grep -l -e AppShell -e Shell.Current -- src/DungeonMaster.App.Tests` prints nothing); `MauiHostFixture.cs:101-104` waits only for `Application.Current` |
| Does the async startup break the Appium suite? | Not predicted: each launching test waits up to 15 s for a list element; not run in this session | 4 | `src/DungeonMaster.App.UiTests/AppSession.cs:36` (`ElementTimeout` 15 s) |
| Where does the UI-002 AMENDED block go? | At the end of the Records of `03-app-shell-and-views.md`, before `## Layer verdict` (`:2675`), so no citation shifts; INFRA-020's goes in place after `02-infrastructure.md:1264` | 1 | `01-domain-application.md` cites `03...:171-266` 6 times, `02-infrastructure.md` cites `03...:1235` 6 times, `00-master-index.md:307` cites `03...:1393` (each counted with `grep -o ... \| wc -l`) |
| Which RID property makes both restores agree? | `RuntimeIdentifiers` `win-x64` (plural); never the singular, which moves `OutDir` | 1 | C3 sections 1-2; reproduced by the orchestrator on a `git archive` export of `60472ab`: lock sha256 `2ae9c36f...2b90` |
| How is the dm-conventions edit committed and published? | `sir-git` commits it in `C:/dm-wt/20261218-2243-conventions` as `docs(conventions) <Sentence>` with a wrapped body; Gate 3 pushes the branch and opens its pull request under its approval, beside this repository's | 1 | `git -C C:/dm-wt/20261218-2243-conventions log -3`; discussion D2, D5 |
| Does composing the disciplines from the stale dm-conventions checkout matter? | No: that checkout is at `55a193e`, and `backend/dotnet-format.md` is identical at `6d61bd5` | 1 | `git -C ../dm-conventions diff --stat 55a193e 6d61bd5` prints nothing |
| What does the timeout's message say when a test shortens it? | It names the configured length; production's is 30 seconds | 4 | C1 section 4; T2 criterion 13 |

## Contracts

- [C1-startup.md](contracts/C1-startup.md): `FindUnknownAppliedMigrationsAsync`, `DatabaseStartupStatus`, `DatabaseStartupOutcome`, `IDatabaseStartup`, the registration and `App`'s constructor.
- [C2-conventions.md](contracts/C2-conventions.md): what the three amendments must say, the sites and figures at `60472ab`, the file's bytes at `6d61bd5`.
- [C3-lock-files.md](contracts/C3-lock-files.md): the RID mechanism, the fix, the predicted lock bytes, the App lock refresh, H3.
- [C4-arm-unwrap.md](contracts/C4-arm-unwrap.md): the 13 one-line-value arms T7 joins, the byte transformation, and the predicted hashes.
- Instruments: [arms.pl](contracts/arms.pl), [eol.py](contracts/eol.py), [h2_unknown_migration.py](contracts/h2_unknown_migration.py); lists [arms-files.txt](contracts/arms-files.txt), [arms-expected.txt](contracts/arms-expected.txt) (at `60472ab`), [arms-expected-post.txt](contracts/arms-expected-post.txt) (after T7), [sites-row37.txt](contracts/sites-row37.txt), [attr-files.txt](contracts/attr-files.txt).

## Open questions

- Whether Visual Studio's restore honours the property: H3 at Gate 3, by the user; discussion D6 says what follows either way.
