sir-sdlc 1.0.62 — Gate 3 report — 20261207-1828-test-layer-follow-ups

**Decisions needed:** none — this gate's dispositions are answered: A1 fixed now (T1 revision round 1), both items `spec.md` routed carried to the backlog, and the fix commit's message amended.

## 2. Acceptance criteria

- **T1** · test · 17 criteria · 17 met; revision round 1 (the Gate 3 fix of A1) re-reviewed against 6 revision criteria, 6 met, all reviewer-reproduced
- **T2** · test · 11 criteria · 11 met

13 criteria rest on a demonstration, rendered as 12 rows (one row is shared by two criteria):

- **T1-2** Population · met · reviewer-reproduced: after a build, the `find` with the `obj` and `bin` exclusions printed 27; without them it printed 28; `git -C <wt> ls-files "src/*.xaml" | wc -l` printed 27.
- **T1-4** Production fact passes at the tip · met · reviewer-reproduced: the filtered command exited 0 with `Passed!  - Failed:     0, Passed:     5, Skipped:     0, Total:     5`, so N = 5.
- **T1-10** I1 · met · injected defect: site SpaceLedLineScanner.cs:73, the only `' '` site; the space was replaced with U+00A0. run-I1.txt shows `Failed: 2, Passed: 3`. The space-led fixture and the BOM-then-space fixture failed. The revert was verified with cmp = 0.
- **T1-11** I2 · met · injected defect: site :73, widened so a leading tab is also reported. run-I2.txt shows `Failed: 5, Passed: 0`. The production fact names `src\DungeonMaster.App\App.xaml:3` and others. The revert was cmp = 0, and run-filtered-postI2.txt shows `Passed: 5`.
- **T1-12** Line endings and indentation · met · reviewer-reproduced: the CRLF checks printed `14 14 14`, `74 74 74` and `208 208 208`, with the control printing `1 2 2`; the indentation checks printed `0 2`, `0 58` and `0 169`.
- **T1-13** XML documentation · met · reviewer-reproduced: the doc checker printed 0 for each file and 1 on the `///\tX` control.
- **T2-1** Scope · met · reviewer-reproduced: `git diff --name-only d9270ed` and `git status --short --untracked-files=all` each list only `src/DungeonMaster.App.Tests/Graphics/FloorMapDrawableAllocationTests.cs`; the doc-comment words are unchanged (588 = 588).
- **T2-2** Exact post-state · met · reviewer-reproduced: the criterion's sha256 command prints `041aeaeabb171771585a1ecdf55021d7ea063e8af319a50ecf1df60b5e660e01`; control: the original printed `ef7c7a8f…`, the manifest's figure.
- **T2-8** Loop braces · met · reviewer-reproduced: lines 53-56 match byte for byte; the row check prints `53:` then `54-^I^I^I{$`; control on the base blob: `58:` then `59-` with the loop body.
- **T2-9** Line endings · met · reviewer-reproduced: the check prints `169 169 169`, and the control on `a\r\nb\rc\n` prints `1 2 2`.
- **T2-10** The three facts still pass · met · reviewer-reproduced: the filtered run exited 0 with `Passed: 3, Failed: 0, Skipped: 0, Total: 3`.
- **T1-17, T2-11** Solution build and suites · met · reviewer-reproduced: the build exited 0 with `0 Warning(s)` and `0 Error(s)`; `dotnet test --no-build` exited 0, with full output saved before filtering: App.UnitTests 238, DungeonMaster.Tests 1053 (1048 + 5), App.Tests 150.

Every criterion's verdict and evidence: `.sir/sessions/20261207-1828-test-layer-follow-ups/reviews/T1.md` and `reviews/T2.md`.

**Coverage, as mapped at Gate 2 and checked at Gate 3:** DoD1-DoD9 met through their covering tasks (T1 17/17, T2 11/11). The three rows uncovered at Gate 2, owned by the orchestrator by Gate 2 D2:

- **DoD10** No production file changes · met: `git diff --name-only 2bd6752 75d5306 -- src` printed only `src/DungeonMaster.App.Tests/Graphics/FloorMapDrawableAllocationTests.cs` and the three files under `src/DungeonMaster.Tests/App/XamlIndentation/`.
- **DoD11** Row :45's own check · met: `git grep -c -E "^ " 75d5306 -- "src/*.xaml"` printed nothing, exit 1; the tab control printed 27; the same space-led predicate over `*.md` matched.
- **DoD12** The three backlog rows removed · applied after approval: its evidence is the backlog edit approval triggers.

No contract operations: `spec.md` declares no contracts.

**Limits:** none — every verification command ran in the worktree.

**Human checks:** this session asks none (Gate 1 listed none). Open in `.sir/backlog.md`, each made against the main checkout after the merge:

- **Visual Studio build and F5** (asked by 20261103-2239-app-follow-ups): 1. open `src/DungeonMaster.sln` in Visual Studio and build the solution; 2. with `DungeonMaster.App` as the startup project and no target framework chosen by hand, press F5. Pass: no MSB3270 error, and F5 opens the app window. Fail: an MSB3270 error, or a message that a library project cannot be started.
- **Floor-name column width in DIU** (asked by 2026-09-16-floor-sidebar-keyboard-route): 1. `dotnet build src/DungeonMaster.App/DungeonMaster.App.csproj -f net10.0-windows10.0.19041.0 -c Debug`, then launch `src/DungeonMaster.App/bin/Debug/net10.0-windows10.0.19041.0/win-x64/DungeonMaster.App.exe`; 2. open a dungeon whose sidebar shows a floor name ending in an ellipsis; 3. read the `FloorNameLabel`'s pixel width with Accessibility Insights or Inspect; 4. divide it by the display scale under Settings > System > Display. Pass: the DIU width, the scale, the floor name and its visible text are recorded.
- **UI stalls profiled in Release** (asked by 2026-09-18-drawsessionresult-none-rejection): 1. build the App with `-c Release` and launch its exe under `src/DungeonMaster.App/bin/Release/`; 2. with a profiler attached, close a polygon with the Draw tool; 3. rename a floor in its notebook and close it, timing the save and the close apart. Pass: each of the three actions has a Release duration recorded, with the tool that measured it.

## 3. What ran

- **T1** · sir-test-engineer, then sir-reviewer · test · opus / opus · 2 reviews · 1 round · 0 redispatches · d9270ed, then 75d5306 (revision round 1)
- **T2** · sir-test-engineer, then sir-reviewer · test · opus / opus · 1 review · 0 rounds · 0 redispatches · 3ed28d4

Also dispatched: sir-architect (decomposition, opus) and sir-git (init-session, commit-T1, commit-T2, commit-T1-r1, amend-T1-r1-message, haiku). The revision commit `1c7c8e6` was written with the literal U+FEFF in its message body where the escape was meant; at the user's word its message was amended to `75d5306`, tree unchanged (`157813277993`).

Change surface: `2bd6752..75d5306` (merge-base of `main` and `test/test-layer-follow-ups` to the branch tip), 3 commits, 4 files changed, 306 insertions, 16 deletions. The full diff is `git diff 2bd6752..75d5306`. Under PR mode GitHub performs the merge after this gate, so there is no local merged tree to compare.

## 4. Advisory findings

Correctness risks: 1

- `src/DungeonMaster.Tests/App/XamlIndentation/SpaceLedLineScanner.cs:12`: the `ByteOrderMark` constant holds the literal, invisible U+FEFF character instead of a Unicode escape, so on screen it reads as `''` (T1, A1). Re-measured at Gate 3: a byte read of the line shows one `EF BB BF` run. A tool that stripped it would leave `''`, which C# rejects at compile time, so the risk is a misleading line rather than a silent change. Fixed at this gate in T1 revision round 1 (`75d5306`).

## 5. Metrics

- userInteractions: 3 (Gate 1, Gate 2, and this Gate 3, which also carries the closeout question)
- escalationsRaised: 0
- reviewRounds: 1 (T1's revision round 1)
