sir-sdlc 1.0.60 — Gate 3 report — 20261201-1934-uitests-database-redirect

**Decisions needed:** none blocking. Gate 3 asks a disposition on 2 findings in section 4 and on 2 items found at this gate. E1 was resolved in the implement phase by amendment A1, and no deferred action came from it.

## 2. Acceptance criteria

- **T1** · backend · 24 criteria · 24 met
- **T2** · test · 23 criteria · 23 met

Demonstrations, in the review files' words:

- **T1 A4, A5, A20** · met · injected defect: D1. f1-D1.log:35 shows `Failed ... AnOverrideBesideAValidSwitchIsReturnedVerbatim`, and the A5 test also went red under D1 (f1-D1.log:66). D1 failed both override tests (16/2).
- **T1 A10, A20** · met · injected defect: D2. f1-D2.log:32 shows `Failed` (17/1).
- **T1 A9, A20** · met · injected defect: D3 (Ordinal). f1-D3.log:39 shows `Failed` (17/1).
- **T1 A7, A20** · met · injected defect: D4. f1-D4.log:30 shows `Failed` (17/1). Across D1-D4 the three A6 cases passed in every run, and the pre-injection copy's sha256 equals the current file's, measured by the reviewer.
- **T1 A2** · met, amended by A1 · reviewer-reproduced: the reviewer ran F1: `Total tests: 18`, `Passed: 18`, exit 0, and `grep -c "^  Passed "` printed 18.
- **T1 A21** · met · reviewer-reproduced: DatabasePathSelection.cs `139 139 139` / 0; DatabasePathSelectionTests.cs `207 207 207` / 0; MauiProgram.cs `230 230 230` / 0; LF fixture `0 2 0` / 1.
- **T1 A23** · met · reviewer-reproduced: the reviewer's own `dotnet build .../src/DungeonMaster.sln` (exit 0) ends `Build succeeded.` / `0 Warning(s)` / `0 Error(s)`.
- **T1 A24** · met · reviewer-reproduced: the reviewer's own `dotnet test .../DungeonMaster.sln --no-build` (exit 0): App.UnitTests 235 = 217 + 18, Tests 1047, App.Tests 150, all Failed 0.
- **T2 B6, B14** · met · injected defect: E1, AppSession.cs:113, failed the B6 test (Failed 1 / Passed 12).
- **T2 B9, B14** · met · injected defect: E2, :52, `-wal` dropped from SideFileSuffixes, failed the B9 test.
- **T2 B10, B14** · met · injected defect: E3, :160 and :164, failed the B10 test.
- **T2 B12, B14** · met · injected defect: E4, :148-149, root comparison removed and null check kept, failed the B12 test (f2-E4b). E4's first run was hidden by the test's own cleanup throwing; the implementer disclosed it, fixed only that test's finally, and re-ran. The B8 control passed in every run, and f2-postE and f2-final both end 13/13.
- **T2 B21** · met · injected defect: P1 (:43, value `--database-paths`) turned `TheHarnessDatabasePathSwitchLiteralEqualsTheAppSwitchName` red, Failed 1 / Passed 18, with the A8 control passing.
- **T2 B20, B21** · met · injected defect: P2 (:43, renamed to `DatabasePathSwitchRenamed`) turned the same fact red, Failed 1 / Passed 18, and its message names AppSession.cs (T2/f3-P2.log:35). f3-postP ends 19/19.
- **T2 B5** · met, amended by A1 · reviewer-reproduced: the reviewer's F2 run lists all 13 cases and ends `Test Run Successful.` / `Total tests: 13` / `Passed: 13`, with no line containing "Failed".
- **T2 B19** · met, amended by A1 · reviewer-reproduced: the reviewer's F3 run gives `Total tests: 19` / `Passed: 19` (1 parity, 18 DatabasePathSelectionTests) and no line containing "Failed".
- **T2 B16** · met · reviewer-reproduced: AppSession.cs 404 404 404 / 0; AppSessionDatabaseTests.cs 220 220 220 / 0; AppSessionSwitchParityTests.cs 100 100 100 / 0; README.md 190 190 190; LF fixture control `0 2 0` / `1`.
- **T2 B18** · met · reviewer-reproduced: the UiTests build after the last revert ends `Build succeeded.` / `0 Warning(s)` / `0 Error(s)`, and the reviewer's own build matches.
- **T2 B22** · met · reviewer-reproduced: the reviewer's solution build ends `Build succeeded.` / `0 Warning(s)` / `0 Error(s)`.
- **T2 B23** · met · reviewer-reproduced: App.UnitTests `Failed: 0, Passed: 236, Total: 236`, DungeonMaster.Tests Failed 0 / 1047, App.Tests Failed 0 / 150.

Amendment A1 (from E1) changed the pass evidence of A2, B5 and B19 from "Failed 0" to `Test Run Successful.` plus `Passed: N` equal to `Total tests: N`, with no line containing "Failed". All three were met on the existing logs, with no re-run.

Those 20 rows cover 23 criteria and 20 demonstrations: 10 injected defects and 10 reviewer-reproduced runs. Every row is in `reviews/T1.md` and `reviews/T2.md`.

**Coverage** (as mapped at Gate 2, amended where an amendment changed a contract, and checked at Gate 3): definition-of-done items 1-11 and 14 are met. Operation O1, the `--database-path` protocol, is `applied`: `AppSession.Open` writes it at `AppSession.cs:226` and `DatabasePathSelection.Select` reads it from `MauiProgram.cs:126`. Operation O2, `DatabasePathSelection.SwitchName`, is `called (test seam)` at `AppSessionSwitchParityTests.cs:64`, as Gate 2 mapped it. No row is `not called`. Two exceptions:

- **Item 12** · uncovered at Gate 2, the orchestrator's by D3 · decided by human check H1 below.
- **Item 13** · uncovered at Gate 2, the orchestrator's by D3 · applied after approval: removing the 2026-09-02-app-sub-suite-rebuild row "Give the out-of-process Appium layer a database redirect" from `.sir/backlog.md`. `grep -c -F "Give the out-of-process Appium layer a database redirect" .sir/backlog.md` prints 1 now and should print 0 after the edit, with the display-scale row and the drag-handle ratchet row still present.

**Limits:**

- `dotnet test src/DungeonMaster.App.UiTests/DungeonMaster.App.UiTests.csproj`, not runnable: re-probed at d89264b, `curl -s -m 3 http://127.0.0.1:4723/status` exit=7 (no Appium server listening); the suite needs one.

**Human checks.** Gate 1 listed one; H2 is added because T1's reviewer asked for it, and no test launches the built exe with a malformed switch. Both run from the session worktree, `C:\dm-wt\20261201-1934-uitests-database-redirect`, which stays until the pull request merges. After the merge, the same commands run from the main checkout with that path replaced. Neither check touches the real database: H1 runs against a temp database, and H2 never opens one.

H1, the real database stays untouched during an Appium run (item 12):

1. Build the app: `dotnet build C:\dm-wt\20261201-1934-uitests-database-redirect\src\DungeonMaster.App\DungeonMaster.App.csproj -f net10.0-windows10.0.19041.0 -c Debug`.
2. In a separate terminal, start Appium and leave it running: `appium --address 127.0.0.1 --port 4723`.
3. Record the real database in PowerShell: `Get-FileHash "$env:LOCALAPPDATA\DungeonMaster\dungeon-master.db"` and `(Get-Item "$env:LOCALAPPDATA\DungeonMaster\dungeon-master.db").LastWriteTime`.
4. Run one fact: `dotnet test C:\dm-wt\20261201-1934-uitests-database-redirect\src\DungeonMaster.App.UiTests\DungeonMaster.App.UiTests.csproj --filter "FullyQualifiedName~ASessionOpensAndTheDungeonListPageIsReachable" --logger "console;verbosity=detailed"`.
5. Repeat step 3, then run `Get-ChildItem "$env:TEMP\DungeonMaster.App.UiTests"`.
6. Pass: the fact passes; its `Describe()` line shows `database=...\Temp\DungeonMaster.App.UiTests\<guid>\dungeon-master.db`; the hash and LastWriteTime are unchanged; and no `<guid>` directory is left (the folder is empty or absent). Fail: any of those differs.
7. Optional, for item F1 below: run the same command with the filter `FullyQualifiedName~ControlASessionOpensAndTheFirstDungeonDetailPageShowsAtLeastOneFloorCard`. On an empty per-session database it is expected to fail before it reaches a floor card.

H2, a malformed switch stops startup instead of falling back:

1. `& "C:\dm-wt\20261201-1934-uitests-database-redirect\src\DungeonMaster.App\bin\Debug\net10.0-windows10.0.19041.0\win-x64\DungeonMaster.App.exe" --database-path relative.db`
2. Pass: no app window opens and `Get-Process DungeonMaster.App` finds nothing after a few seconds, and the real database's LastWriteTime matches step 3 of H1. Fail: the app opens normally.

Before you answer the approval, stop the Appium server and any `DungeonMaster.App.exe` left running (`Get-Process DungeonMaster.App`). The cleanup after the merge removes the worktree, and a running process would hold it open.

## 3. What ran

- **T1** · sir-backend-engineer, then sir-reviewer · backend · opus / opus · 1 review · 0 rounds · 0 redispatches · be32694
- **T2** · sir-test-engineer, then sir-reviewer · test · opus / opus · 1 review · 0 rounds · 0 redispatches · d89264b

Other dispatches: sir-architect (opus) for the decomposition, and sir-git (haiku) for init-session, commit-T1 and commit-T2.

Amendments: 1.

- **A1** · `manifest.json` · from E1 · before: T1 A2, T2 B5 and T2 B19 asked for the filtered run to print "Failed 0" with a stated total · after: the run lists every case and ends `Test Run Successful.` with `Passed: N` equal to `Total tests: N` and no line containing "Failed".

Change surface: `df6074b..d89264b`, 2 commits. 7 files changed, 877 insertions, 24 deletions. `git diff df6074b..d89264b` gives the full diff. This session runs in PR mode, so the merge happens on GitHub after this gate, and there is no local merged tree to compare.

## 4. Advisory findings

Contract gaps: 1

- `src/DungeonMaster.App/DatabasePathSelection.cs:79-89`: the R9 checks (repeated switch, prefix form) run during the scan, before R5-R8, while C1 section 2 says the rules are "applied in this order". So `[prog, --database-path, --database-paths]` reports R9 where the table's order would report R7. The exception type, ParamName and message contents are the same either way, and no criterion can observe the difference (T1 advisory 1). Re-measured: at d89264b the R9 throws sit at :81 and :88 inside the loop, and the R5 throw is at :101.

Session conduct: 1

- T2 advisory A-2: the E1-E3 injection runs used AppSessionDatabaseTests.cs before its B12 `finally` changed (:150-158). Only the B12 test changed, and none of E1-E3 reaches it, so those demonstrations stand. Not re-measured: it rests on the implementer's logs, which do not outlive the implement phase.

Test and CI concerns: 2, in `reviews/T1.md` (advisory 2) and `reviews/T2.md` (A-1).

Cosmetics: 2, in `reviews/T1.md` (the implementer-reported advisories).

**Found at this gate** (not review findings, asked with the dispositions):

- **F1** · caused by this session: the floor-sidebar Appium facts no longer have a dungeon to open. `FloorSidebarAutomationTests.OpenFirstDungeonDetailPage` clicks `FindAllElements(EditDungeonButtonId)[0]`, and with `--database-path` every session now starts on a new, empty database. Nothing in `src` seeds data: `git grep -i -n "seed\|HasData" d89264b -- src`, outside test files, prints one line, a doc comment at `NotebookView.xaml.cs:166` ("the text to seed the panes with"). At df6074b these facts ran against the real database and whatever dungeons it held. The backlog's display-scale, drag-handle ratchet and chevron-width rows all run these facts. This comes from reading the code: the Appium suite did not run in this session, and H1's optional step 7 observes it.
- **F2** · caused by this session: T2's README insertions moved two lines that the 20261112-0153-floor-name-tooltip backlog rows cite. The 55x55 baseline line moves from `src/DungeonMaster.App.UiTests/README.md:116` to `:123`, and "narrowed width has not been measured" moves from `:120` to `:127`, read with `git show` at df6074b and d89264b. Those two citations carry no ref, unlike the rows' other README citations, which are pinned `at 4d874be` and unchanged.

## 5. Metrics

- **userInteractions** · 4: Gate 1, Gate 2, the E1 escalation, and Gate 3, with the closeout question counted inside Gate 3.
- **escalationsRaised** · 1: E1, raised in the implement phase
- **reviewRounds** · 0
