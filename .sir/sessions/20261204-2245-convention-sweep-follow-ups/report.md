sir-sdlc 1.0.62 — Gate 3 report — 20261204-2245-convention-sweep-follow-ups

**Decisions needed:** none blocking — every review passed with no blocking finding; the dispositions on 3 findings in section 4 and 3 items `spec.md`'s *Not in scope* routed are answered (fix T3 A2, now done; carry the `///` sentence breaks and the braceless `for` loop; drop the two session-conduct findings and the xUnit `Assert` item), and `spec.md`'s fourth item, `PlatformCanvasCursor.Unsupported.cs`, names a file left unedited and is no work.

## 2. Acceptance criteria

- **T1** · backend · 17 criteria · 17 met
- **T2** · test · 12 criteria · 12 met
- **T3** · test · 20 criteria · 20 met

37 of the 49 criteria carry a demonstration tag, rendered below from the review files' own words:

- **T1-1** · met · reviewer-reproduced: Reviewer re-ran 2, 3, 5-7, 9, 10 and 12-17 verbatim in /c/dm-wt/20261204-2245-convention-sweep-follow-ups.
- **T1-2** · met · reviewer-reproduced: `grep -c -F 'Both target frameworks'` printed 0.
- **T1-3** · met · reviewer-reproduced: `grep -c -F 'a third target framework'` printed 0.
- **T1-5** · met · reviewer-reproduced: `grep -c -F 'PlatformCanvasCursor.Windows.cs'` printed 1.
- **T1-6** · met · reviewer-reproduced: `grep -c -F 'PlatformCanvasCursor.MacCatalyst.cs'` printed 1.
- **T1-7** · met · reviewer-reproduced: `grep -c -F 'PlatformCanvasCursor.Unsupported.cs'` printed 2.
- **T1-9** · met · reviewer-reproduced: `grep -c -F 'CS8795'` printed 1, control on Unsupported.cs printed 1; line 14 gives it as the reason and "the point of the pattern", so Unsupported.cs:12-15 stays true.
- **T1-10** · met · reviewer-reproduced: Claim kept and re-measured: `grep -c 'PlatformCanvasCursor' …/MauiProgram.cs` printed 0, control `grep -c 'MauiProgram'` printed 1.
- **T1-12** · met · reviewer-reproduced: Perl census printed `LINES=10 NOTSENTENCEEND=0 BADINDENT=0`; must-fail control printed `LINES=5 NOTSENTENCEEND=1 BADINDENT=2`.
- **T1-13** · met · reviewer-reproduced: head-5 sha256 a2d4bb84…49f7 and tail-15 sha256 8f3befb8…55f9, both as the criterion states.
- **T1-14** · met · reviewer-reproduced: `CR=32 LF=32 CRLF=32`.
- **T1-15** · met · reviewer-reproduced: `grep -c '^ '` printed 0.
- **T1-16** · met · reviewer-reproduced: `dotnet build …/DungeonMaster.sln --no-restore` ended `Build succeeded.` / `0 Warning(s)` / `0 Error(s)`.
- **T1-17** · met · reviewer-reproduced: `Passed!  - Failed:     0, Passed:  1048, Skipped:     0, Total:  1048, Duration: 1 s - DungeonMaster.Tests.dll (net10.0)`.
- **T2-1** · met · reviewer-reproduced: Reviewer ran every command in Git Bash with absolute paths, exactly as written.
- **T2-2** · met · reviewer-reproduced: `grep -c -F 'FloorMapDrawable.cs'` printed 0.
- **T2-3** · met · reviewer-reproduced: `grep -c -E '[A-Za-z]\.cs\b'` printed 0; near-miss control `grep -c -F 'AppSourceFiles("*.cs")'` printed 1.
- **T2-4** · met · reviewer-reproduced: `grep -c -E 'line [0-9]+'` printed 0.
- **T2-6** · met · reviewer-reproduced: Perl check printed `LINES=1 NOTSENTENCEEND=0 BADINDENT=0`; must-fail control printed `LINES=3 NOTSENTENCEEND=1 BADINDENT=1`.
- **T2-7** · met · reviewer-reproduced: head-129 sha256 3bab768e…1f97 and tail-56 sha256 9a691d70…d4af, both as the manifest states; the diff is one hunk replacing 2 summary lines with 1.
- **T2-8** · met · reviewer-reproduced: `CR=188 LF=188 CRLF=188`; control `CR=3 LF=3 CRLF=2`.
- **T2-9** · met · reviewer-reproduced: `grep -c '^ '` printed 0; the criterion's literal control `printf 'a\r\n x\r\n' | grep -c '^ '` printed 1.
- **T2-10** · met · reviewer-reproduced: `dotnet build …/DungeonMaster.sln --no-restore` ended `Build succeeded.` / `    0 Warning(s)` / `    0 Error(s)`.
- **T2-11** · met · reviewer-reproduced: `Passed!  - Failed:     0, Passed:     6, Skipped:     0, Total:     6, Duration: 49 ms - DungeonMaster.Tests.dll (net10.0)`.
- **T2-12** · met · reviewer-reproduced: `Passed!  - Failed:     0, Passed:  1048, Skipped:     0, Total:  1048, Duration: 1 s - DungeonMaster.Tests.dll (net10.0)`.
- **T3-2** · met · reviewer-reproduced: Name unchanged at FloorMapDrawableAllocationTests.cs:106; every filtered run printed `Total:     1`.
- **T3-4** · met · injected defect: Injection A at :543 on the startRef form failed, 23545 against 17208; the message is the startRef wording, so the startRef form was compiled. The Edit and first build were issued in parallel, but the implementer rebuilt in sequence before the run.
- **T3-5** · met · injected defect, reviewer-reproduced: Reviewer injected the same text at :543: rewritten test printed `minimum over 3 rounds … was 23544 bytes against a minimum of 17208`, `Failed:     1`.
- **T3-6** · met · injected defect: StartRef-wording message, 17217 against 17209, failing; call 400 falls in the startRef moved measured window, calls 201-700.
- **T3-7** · met · injected defect, reviewer-reproduced: With the injection at call 400 only the rewritten test passed for the reviewer; must-fail control with the same injection on calls 400, 1800 and 3200 (one per moved round) failed, 17217 against 17208, confirming the 1400-call round period and that call 400 is in round 1's moved measured window only.
- **T3-8** · met · injected defect: The report's every-`Draw` run passed; `grep -c -F 'lands on both sides of the comparison'` printed 1 (reviewer's run).
- **T3-9** · met · reviewer-reproduced: Reviewer's 20-run loop printed `     20 1`; controls as stated. Solution build's three summary lines taken from the report (`Build succeeded.` / `0 Warning(s)` / `0 Error(s)`).
- **T3-11** · met · reviewer-reproduced: `grep -c -F` printed 1 each for `24,664`, `17,848`, `6,816`, `2026-09-01`.
- **T3-12** · met · reviewer-reproduced: Perl printed `LINES=8 NOTSENTENCEEND=0 BADINDENT=0`; control `LINES=3 NOTSENTENCEEND=1 BADINDENT=2`.
- **T3-17** · met · reviewer-reproduced: After the reviewer's last revert, `sha256sum` printed 666fb2b36997b1de1516f935ba65ed0f8ad29dad2eb5421b3fa68c94d8969f62.
- **T3-18** · met · reviewer-reproduced: `CR=175 LF=175 CRLF=175`; control `CR=3 LF=3 CRLF=2`.
- **T3-19** · met · reviewer-reproduced: `grep -c '^ '` printed 0; control printed 1.
- **T3 revision round 1** (the Gate 3 fix of advisory A2, its review headed Round 2 in `reviews/T3.md`) · R1-R9 met; R2 and R4-R9 reviewer-reproduced: line 100 now says what allocated the byte "was never captured" and names the once-only allocation "the likely cause"; one hunk, one line; remarks.pl printed `LINES=8 NOTSENTENCEEND=0 BADINDENT=0`; `CR=175 LF=175 CRLF=175`; FloorMapDrawable.cs sha256 666fb2b3…62; solution build 0 warnings, 0 errors; filtered run passed; full suite 238 / 1048 / 150 passed in the implementer's saved output.

Every criterion and its evidence: `reviews/T1.md`, `reviews/T2.md`, `reviews/T3.md`.

**Coverage** (as mapped at Gate 2, amended where an amendment changed a contract, and checked at Gate 3): D1-D11 met, each joined to its covering task's verdicts; no contract operations, since the session froze no contract. One exception:

- **D12** · uncovered at Gate 2, the orchestrator's by Gate 2 D1 · applied after approval: the three 20261204-2106-app-convention-sweep rows leave `.sir/backlog.md` in this gate's backlog edit, evidenced by `git diff --minimal fd0565c <records commit> -- .sir/backlog.md`.

**Limits:** none — every verification command ran in the worktree.

**Human checks:** this session has none (Gate 1 listed none). Three checks are still open in `.sir/backlog.md`, each run from the main checkout after the merge:

- **20261103-2239-app-follow-ups — Visual Studio build and F5 launch.**
  1. Open `src/DungeonMaster.sln` in Visual Studio and build the solution.
  2. With `DungeonMaster.App` as the startup project and no target framework chosen by hand, press F5.
  3. Pass: the build lists no MSB3270 error and F5 opens the app window. Fail: MSB3270 appears, or VS reports that a library project cannot be started.
- **2026-09-16-floor-sidebar-keyboard-route — floor-name column width in DIU.**
  1. `dotnet build src/DungeonMaster.App/DungeonMaster.App.csproj -f net10.0-windows10.0.19041.0 -c Debug`, then start `src/DungeonMaster.App/bin/Debug/net10.0-windows10.0.19041.0/win-x64/DungeonMaster.App.exe`. It opens your real app database.
  2. Open a dungeon whose sidebar shows a floor name that ends in an ellipsis.
  3. With Accessibility Insights for Windows or Inspect, read the pixel width of that floor's `FloorNameLabel`.
  4. Divide that width by the display scale under Settings > System > Display. Pass: the DIU width, the scale, the floor name and its visible truncated text are recorded.
- **2026-09-18-drawsessionresult-none-rejection — profile the 1-2 second UI stalls.**
  1. `dotnet build src/DungeonMaster.App/DungeonMaster.App.csproj -f net10.0-windows10.0.19041.0 -c Release` and start the `DungeonMaster.App.exe` it writes under `src/DungeonMaster.App/bin/Release/`. It opens your real app database.
  2. With Visual Studio's Performance Profiler or `dotnet-trace` attached, close a polygon with the Draw tool.
  3. Open a floor's notebook, rename the floor, and close it, timing the save and the close separately.
  4. Pass: each of the three actions has a Release-build duration and its hottest frames recorded, with the tool that measured it.

## 3. What ran

- **T1** · sir-backend-engineer, then sir-reviewer · backend · opus / opus · 1 review · 0 rounds · 0 redispatches · 38c515d
- **T2** · sir-test-engineer, then sir-reviewer · test · opus / opus · 1 review · 0 rounds · 0 redispatches · 0c034ea
- **T3** · sir-test-engineer, then sir-reviewer · test · opus / opus · 2 reviews · 1 round · 0 redispatches · f7e14d2 (4d97862, then revision round 1 at Gate 3)

Also dispatched: `sir-git` (haiku) for `init-session` and the four task commits, and `sir-architect` (opus) for the decomposition. The tasks ran as a chain, T1 → T2 → T3.

**Change surface:** `fd0565c..f7e14d2` (`git merge-base main chore/convention-sweep-follow-ups` to the branch tip), 4 commits, 3 files changed, 49 insertions, 26 deletions. The full diff is `git diff fd0565c..f7e14d2`. Under PR mode GitHub performs the merge after this gate, so there is no local merged tree to compare with the branch tip.

## 4. Advisory findings

- **Correctness risks: 1**
  - `src/DungeonMaster.App.Tests/Graphics/FloorMapDrawableAllocationTests.cs:100`: states the cause of the historical 17,209/17,208 failure ("because an allocation that happens once…") as fact; the cause is inferred, not observed (T3 A2). Fixed at this gate in revision round 1, `f7e14d2`.
- **Session conduct: 2**
  - T2's implementer report gives criterion 9's must-fail control as `printf 'a\r\nb\r\n x\r\n'`, not the criterion's literal `printf 'a\r\n x\r\n'`; the reviewer ran the literal control and it printed 1 (T2 A1).
  - T3's implementer report never says when the criterion 6 run happened relative to the first edit to the test file; the quoted message uses the startRef wording, but "BEFORE the task's first edit" is not shown in so many words (T3 A1).
- **Cosmetics: 4**, in `reviews/T1.md` (A1) and `reviews/T3.md` (A3, A4, and A5 from the revision's review).

## 5. Metrics

- **userInteractions:** 3, this gate included, the closeout question inside it
- **escalationsRaised:** 0
- **reviewRounds:** 1, T3's revision round at this gate
