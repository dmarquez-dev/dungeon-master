sir-sdlc 1.0.62 — Gate 3 report — 20261218-2243-startup-and-conventions-batch

**Decisions needed:** none blocking — all four escalations are resolved and none left a deferred action for the backlog (E1 at Gate 1, E2 and E3 in the implement phase, E4 at this gate). Gate 3 asks a disposition on 1 finding in section 4, raised by T3's re-review; the 7 asked earlier at this gate are answered.

## 2. Acceptance criteria

- **T1** · backend · 15 criteria · 15 met
- **T2** · backend · 29 criteria · 29 met
- **T3** · frontend · 23 criteria · 23 met
- **T4** · architecture · 15 criteria · 15 met
- **T5** · backend · 13 criteria · 13 met
- **T6** · backend · 10 criteria · 10 met
- **T7** · backend · 7 criteria · 7 met

112 criteria, 112 met (`validate.mjs criteria manifest.json`). Demonstrations, in the review files' own words: 49 tagged criteria across 24 rows. Where one demonstration covers several criteria, they share its row.

- **T1 2** · reviewer-reproduced: `head -n 60 …/InfrastructureServiceCollectionExtensions.cs | sha256sum` printed `6b90ffee9871accfbecbfb17c59ecfaabbd8825834771aadf834ba9b07c52ba0`
- **T1 3, 4, 6, 8** · injected defect: `final-c3-red.log`: a `MigrateAsync` inserted at :97 fails on "found True"; `final-c4-red.log`: `.Skip(1)` after `.GetMigrations()` fails with `{"20260805014736_InitialCreate"}`; `final-c6-red.log`: `return [];` fails with "found empty collection"; `final-c8-red.log`: `PRAGMA user_version = 1` injected after the read at :97 fails "differ at index 0"
- **T1 9** · injected defect: `final-c9-red.log`: the guard at :89 deleted fails with "found \"provider\"", settling the predicted name
- **T1 11** · reviewer-reproduced, injected defect: the reviewer's `ConfigureAwaitDisciplineTests` run printed `Failed:     0, Passed:     2`; `final-c11-red.log`: the guard names `InfrastructureServiceCollectionExtensions.cs:97` once it was removed there
- **T1 13, 14, 15** · reviewer-reproduced: `tasklist | grep -c` printed 0 and the `--no-incremental` build exited 0 with `0 Warning(s)` and `0 Error(s)`; `Failed:     0, … Total:  1076`; eol.py `CRLF=116` and `CRLF=416`, each `LONECR=0 BARELF=0 BOM=0 FINAL=CRLF`
- **T2 2** · reviewer-reproduced: the criterion's grep prints 0 now and 2 at 60472ab; the `DatabasePathSelection` control prints 3
- **T2 3, 4** · injected defect: D03 at the one occurrence of `MauiProgram.cs:149` fails on the folder assertion; D04 (`AddTransient` at `MauiProgram.cs:157`) fails at the `BeSameAs` line
- **T2 5, 6, 8, 9, 13, 15, 18, 19, 20** · injected defect: D05b, D06, D08, D09, D13, D15, D18, D19 and D20, one per criterion
- **T2 7** · injected defect: D07 (migrate before `UnknownMigrations(` at `DatabaseStartup.cs:190`) fails the hash assertion
- **T2 10, 11, 12** · injected defect: injections on the `SqliteException` arm at `:214`, the `DbUpdateException` arm at `:215` and the `OperationCanceledException` arm at `:213`
- **T2 16** · injected defect: D16 (`Task.Run(RunStepsAsync)` → `RunStepsAsync()` at `:135`) fails with "Did not expect seenByTheStep to refer to…"
- **T2 17** · injected defect: `ThrowExactly<ArgumentException>`, ParamName `databasePath`; D17 injected only at the Outcome-file site
- **T2 24-29** · reviewer-reproduced: `Failed: 0, … Total: 22` (test-async.log); `tasklist | grep -c` printed 0 and the build exited 0 with `0 Warning(s)` and `0 Error(s)`; `Total: 266`, `Total: 154` and `Total: 1076`, each `Failed: 0`; eol.py `LONECR=0 BARELF=0 BOM=0 FINAL=CRLF` for all 10 files
- **T3 2** · reviewer-reproduced: `return new Window(new AppShell())` made `StartupWindowTests.CreateWindow_ReturnsAWindowWhosePageIsAStartupPage` fail: "Expected type to be DungeonMaster.App.Views.StartupPage, but found DungeonMaster.App.AppShell"
- **T3 4** · red step, injected defect: red step log `02`; D4 (`IsVisible="False"` on the `StartupLoadingView` element) gave "LoadingView.IsVisible to be True, but found False"
- **T3 5, 6, 7** · red step: `StartupPageTests.cs:73`, `:108` and `:149`; red step log `02`
- **T3 8** · red step, injected defect: D8 (`catch (Exception exception)` → `catch (IOException exception)`) let the exception escape (log `18`)
- **T3 10** · injected defect: D10 (`await Task.Yield();` before the `try`) failed `AsyncVoidUnitsAreGuardedTests` naming `StartupPage.xaml.cs:55`
- **T3 12** · reviewer-reproduced: factory changed to `new ContentPage()`: `TheHostsWindow_AfterTheDatabaseStartup_ShowsTheAppShell` failed after 30 s, "found Microsoft.Maui.Controls.ContentPage", while the CreateWindow test still passed
- **T3 13** · reviewer-reproduced: `RunAsync` replaced by `Task.FromResult(DatabaseStartupOutcome.Ready())`: the history test failed with "SQLite Error 14: 'unable to open database file'"
- **T5 5** · reviewer-reproduced: `ctok.pl wrapind --root <dm worktree> sites-row37.txt | wc -l` prints 0; with one TAB added before `theme,` at line 134 of a scratch `App.xaml.cs` it prints `<copy>:133: TryGetValue args=2 wrapind`
- **T6 1, 2** · red step: `-getProperty:RuntimeIdentifiers` printed `win-x64`, plain and with `-p:ExcludeRestorePackageImports=true`; the red outputs were `win-x86;win-x64;win-arm64` and an empty line
- **T7 1, 2** · reviewer-reproduced, red step: the four worktree files hash to the C4 §3 hashes and their 60472ab blobs to the red-step hashes; the census diffed against arms-expected-post.txt prints nothing, `TOTAL FILES=13 ARMS=149 INLINE=131 LEAD=0 WRAPPED=18`, and over the 60472ab copy prints `62` with `WRAPPED=31`
- **T7 3** · reviewer-reproduced: eol.py `CRLF=535/40/83/79 LONECR=0 BARELF=0 BOM=0 FINAL=CRLF` for the four files

63 criteria are met without a demonstration tag, on the implementers' saved logs and the reviewers' own reads: T1 1, 5, 7, 10, 12; T2 1, 14, 21-23; T3 1, 3, 9, 11, 14-23; T4 1-15; T5 1-4, 6-13; T6 3-10; T7 4-7. Every row is in `reviews/T1.md` to `reviews/T7.md`.

Three criteria changed by amendment are marked `amended`:
- **T2 23** · amended by A1: the documentation check is the reviewer's layout read plus a scoped documentation-generating App build reporting no `CS15xx`, in place of a `GenerateDocumentationFile` setting no build file has.
- **T3 9** · amended by A3: on Windows the error heading and message are announced through `SemanticScreenReader.Default.Announce`, and on Mac Catalyst the message receives semantic focus, with H4 as the Windows observation. Met: `StartupPage.xaml.cs:112` on Windows, the guarded `SetSemanticFocus` in the `#else` branch, and H4 passed (`reviews/T3.md`, round 2).
- **T4 10** · amended by A2: UI-002's range is `:140-169`, not `:140-168`.

**Coverage**, as mapped at Gate 2, amended where an amendment changed a contract (none did), and checked at Gate 3: of the 17 definition-of-done rows, 15 are met (DoD2, DoD4 and DoD13 by human checks H1, H2 and H3, all passed) and 2 are applied after approval (DoD12, the dm-conventions pull request; DoD16, the backlog edit). DoD15's tip run is the orchestrator's, at `e8a04bf` and again at `239d0dc` in the worktree: the solution build `--no-incremental` gave 0 warnings and 0 errors, the suites passed 1076, 271 and 157 with 0 failed, the UiTests project built with 0 warnings and 0 errors, and the tree stayed clean. DoD12's orchestrator half ran here, since the implement phase recorded it nowhere: the dm-conventions worktree is clean, and `f2f4b7a` is one commit touching only `backend/dotnet-format.md`. All seven contract rows are `called` or `applied`, and every prediction is confirmed.

**Limits:** none — every verification command ran in the worktree.

**Human checks:** five, all passed. Gate 1 listed three (discussion.md D8). Two were added: H4, because T3's reviewer raised the screen-reader focus (`reviews/T3.md`, H-T3-2), which no test can see; and H5, because T3's re-review found that `Announce` could throw on the error path (`reviews/T3.md` A5), which only a launch can exercise. Every launch used `--database-path` on a new file under `C:\dm-gate3`, never your real database; you can delete that folder.

- **H1 · normal launch** (DoD2) · passed, against `e8a04bf`'s build
  1. In PowerShell: `& C:\dm-wt\20261218-2243-startup-and-conventions-batch\src\DungeonMaster.App\bin\Debug\net10.0-windows10.0.19041.0\win-x64\DungeonMaster.App.exe --database-path C:\dm-gate3\h1\dungeon-master.db`
  2. Pass: the window opens on a spinner reading "Preparing your dungeons." (it may last well under a second), then the empty dungeon list, with the title still the app's name and no crash. Fail: an error view, a blank window, or no window.
  3. Close the app.
- **H2 · unknown migration refused** (DoD4) · passed, against `e8a04bf`'s build
  1. `python -I C:\Users\dmarq\Development\Repos\dungeon-master\.sir\sessions\20261218-2243-startup-and-conventions-batch\contracts\h2_unknown_migration.py add C:\dm-gate3\h1\dungeon-master.db` and note its `AFTER` line.
  2. Relaunch with H1's command.
  3. Pass: the error view, with a message naming `29991231000000_NotShipped` and `C:\dm-gate3\h1\dungeon-master.db` and saying the database was not changed; no dungeon list; no crash.
  4. Close the app, then run the script with `hash` in place of `add`. Pass: its `SHA256` equals step 1's `AFTER`.
- **H3 · the two restores** (DoD13) · passed
  1. Open the worktree solution with its path as the argument: `"C:\Program Files\Microsoft Visual Studio\18\Community\Common7\IDE\devenv.exe" C:\dm-wt\20261218-2243-startup-and-conventions-batch\src\DungeonMaster.sln`, and restore it (right-click the solution, Restore NuGet Packages).
  2. `git -C C:\dm-wt\20261218-2243-startup-and-conventions-batch diff -- src/DungeonMaster.App.Tests/packages.lock.json`. Pass: no output.
  3. `dotnet restore C:\dm-wt\20261218-2243-startup-and-conventions-batch\src\DungeonMaster.sln`, then step 2's diff again. Pass: no output.
  4. Close the solution in Visual Studio.
  The Visual Studio restore also rewrote `src/DungeonMaster.App/packages.lock.json` (the maccatalyst key, `27.3` to `26.0`); sir-git restored it to HEAD, and you chose to carry a backlog row for that drift.
- **H4 · Narrator reads the error** (added; T3 criterion 9) · failed at `e8a04bf`, passed after T3 revision round 1
  1. Turn Narrator on (Ctrl+Win+Enter), then relaunch with H1's command while the H2 row is still in the database. Do not touch the keyboard or mouse.
  2. Pass: without any navigation, Narrator says "The database could not be prepared." and then the message. Fail: Narrator says only the heading, or nothing.
  3. Close the app and turn Narrator off.
  At `e8a04bf` it failed: Narrator stayed on the heading. MAUI 10.0.41's Windows `SetSemanticFocus` makes no focus call, so the fix announces the text instead; the re-observation passed against the build of the tree committed as `239d0dc`.
- **H5 · no crash with Narrator off** (added after T3's re-review) · passed, against the same build as H4's re-observation
  1. With Narrator off, relaunch with H1's command while the H2 row is still in the database.
  2. Pass: the error view appears and the app stays open. Fail: the app closes or crashes.

Close the app and Visual Studio before you answer the approval: a running `DungeonMaster.App.exe` locks the worktree's `bin`, and an open solution holds the worktree folder that the closeout removes after the merge. After the merge, the same commands run from `C:\Users\dmarq\Development\Repos\dungeon-master` once it is built.

Two human checks are still open in `.sir/backlog.md` from earlier sessions. Each row carries its full steps, and each runs against the main checkout once this merges:

- **Floor-name column width in DIU** (asked by 2026-09-16-floor-sidebar-keyboard-route): (1) build `src/DungeonMaster.App/DungeonMaster.App.csproj` with `-f net10.0-windows10.0.19041.0 -c Debug` and launch the built `win-x64/DungeonMaster.App.exe`; (2) open a dungeon whose floor name ends in an ellipsis; (3) read the `FloorNameLabel` pixel width with Accessibility Insights or Inspect; (4) divide by the display scale. Pass: the DIU width, the scale, the name and its truncated text are recorded.
- **Release-build UI stalls profile** (asked by 2026-09-18-drawsessionresult-none-rejection): (1) build with `-c Release` and launch the Release exe; (2) with a profiler attached, close a polygon with the Draw tool; (3) rename a floor in its notebook and close it, timing the save and the close separately; (4) record each duration and its hottest frames. Pass: all three actions have a Release-build duration recorded with the tool that measured it.

## 3. What ran

- **T7** · sir-backend-engineer, then sir-reviewer · backend · opus / opus · 1 review · 0 rounds · 0 redispatches · f9ea38b
- **T6** · sir-backend-engineer, then sir-reviewer · backend · opus / opus · 1 review · 0 rounds · 0 redispatches · 63e6af4
- **T5** · sir-backend-engineer, then sir-reviewer · backend · opus / opus · 1 review · 0 rounds · 0 redispatches · f2f4b7a (in dm-conventions, on `docs/format-layout-exemptions`)
- **T1** · sir-backend-engineer, then sir-reviewer · backend · opus / opus · 1 review · 0 rounds · 0 redispatches · b740095
- **T2** · sir-backend-engineer, then sir-reviewer · backend · opus / opus · 2 reviews · 1 round · 0 redispatches · aa414af
- **T3** · sir-frontend-engineer, then sir-reviewer · frontend · opus / opus · 2 reviews · 1 round · 0 redispatches · 239d0dc
- **T4** · sir-architect, then sir-reviewer · architecture · opus / opus · 1 review · 0 rounds · 0 redispatches · e8a04bf

The builders ran one at a time, T7, T6, T1, T2, T3, as `dependsOn` serialised them; T5 ran beside T6 in the dm-conventions worktree and built nothing; T4 ran last and built nothing. sir-git made the 7 task commits on haiku, in review-pass order. At spec, sir-architect decomposed the work on opus and sir-git cut both worktrees on haiku.

Two Gate 3 revisions, each your *fix it now*:
- **T2 revision round 1** (`reviews/T2.md` A1, the false single-writer remark at `MauiProgram.cs:26`): two doc-comment lines rewritten, committed `aa414af`. Its re-review, that file's round 2, ran no build because T3 was building in the same worktree; it read the implementer's logs and checked them against the file's time.
- **T3 revision round 1** (failed human check H4): on Windows `ShowError` announces the heading and the message, the heading is named `ErrorHeadingLabel`, and the comments are rewritten, committed `239d0dc`. Its re-review, that file's round 2, rebuilt and re-ran every suite.

Three amendments, each from an escalation:

- **A1** · `manifest.json`, authorised by E2. Before: T2 criterion 23 said the build's `GenerateDocumentationFile` catches a missing doc comment. After: the reviewer reads the layout, and `dotnet build …/DungeonMaster.App.csproj -f net10.0 -p:GenerateDocumentationFile=true -p:TreatWarningsAsErrors=false --no-incremental` reports no `CS15xx` in any App file the task creates or edits.
- **A2** · `manifest.json`, authorised by E3. Before: T4 criterion 10 named UI-002's range `:140-168`. After: `:140-169`, UI-002's last text line.
- **A3** · `manifest.json`, authorised by E4. Before: T3 criterion 9 said the error message receives semantic focus. After: on Windows the heading and message are announced through `SemanticScreenReader.Default.Announce`, on Mac Catalyst the message receives semantic focus, and H4 is the Windows observation.

**Change surface:** `60472ab..239d0dc` on `feat/startup-and-conventions-batch`, from `git diff --stat 60472ab..239d0dc` in the main checkout:
- 8 commits
- 30 files changed
- 2546 insertions and 82 deletions

`git diff 60472ab..239d0dc` shows the full diff. In dm-conventions, `git -C C:/dm-wt/20261218-2243-conventions diff --stat 6d61bd5..f2f4b7a` gives 1 commit, 1 file, 79 insertions. Under PR mode, GitHub performs the merge after this gate, so there is no local merged tree to compare.

## 4. Advisory findings

**Correctness risks: 3**

- `src/DungeonMaster.App/Views/StartupPage/StartupPage.xaml.cs:73-77`: in `OnAppearing`'s `catch`, the error view is shown through `Dispatcher.Dispatch(() => ShowError(...))`, outside the `async void` body's `try`; if `ShowError` throws there, the exception reaches the UI dispatcher unobserved and ends the process (`reviews/T3.md` A1). Your answer: carry.
- `src/DungeonMaster.App/MauiProgram.cs:26`: "Single-writer: the test host fixture sets it before `Application.Start` and nothing writes it afterwards" was false: `DatabaseStartupRegistrationTests.cs:39` and `:48` write `DatabasePathOverride` after the host has started (`reviews/T2.md` A1). Your answer: fix it now; fixed in `aa414af`.
- `src/DungeonMaster.App/Views/StartupPage/StartupPage.xaml.cs:112`: Essentials' Windows `Announce` calls `RaiseNotificationEvent` on `FindAutomationPeer`'s result with no null check, so a window whose content yields no automation peer throws `NullReferenceException` inside `ShowError`, and the catch's dispatched `ShowError` would rethrow on the UI thread. H5 saw no crash (`reviews/T3.md` A5). Asked now.

Withdrawn after re-measuring: `reviews/T3.md` A6, that `Announce` speaks through whichever window is active. `App.xaml.cs:51` `CreateWindow` is the app's only window factory and no file under `src/DungeonMaster.App` calls `OpenWindow`, so no second window exists to be active.

**Session conduct: 3**, all three answered drop

- T2: until T3 landed nothing called `RunAsync`, so a build at T2's commit alone applies no migration at startup (`reviews/T2.md` A4); the spec accepted that state for one pull request, and `StartupPage.xaml.cs:68` calls it at `f092862`
- T2's implementer relayed that the `MauiHostFixture.cs:37` remarks were false after T2 (`reviews/T2.md` A5); T3 criterion 14 rewrote them
- T3's implementer logs for D2, D12 and D13 and its App.Tests doc build predate the last edit to `StartupWindowTests.cs`; the reviewer re-demonstrated all three on the final file (`reviews/T3.md` A2)

**Test and CI concerns: 6**, in `reviews/T1.md` (A1, A2), `reviews/T2.md` (A3) and `reviews/T3.md` (A3, A4, A8).

**Cosmetics: 3**, in `reviews/T2.md` (A2, A6) and `reviews/T3.md` (A7).

## 5. Metrics

- **userInteractions:** 6: Gate 1 (with E1), Gate 2, the E2 ask, the E3 ask, this Gate 3 (the closeout question is inside it), and the E4 ask inside this gate, which carried the H4 and H5 re-observations.
- **escalationsRaised:** 4: E1 at Gate 1; E2 and E3 in the implement phase, each from a reviewer's criterion question; E4 at this gate, because the fix for the failed H4 could not keep frozen T3 criterion 9 true as written.
- **reviewRounds:** 2: T2 revision round 1 and T3 revision round 1, one each.
