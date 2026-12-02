sir-sdlc 1.0.62 — Gate 3 report — 20261202-1852-appium-display-scale

**Decisions needed:** none blocking — every finding asked at this gate is disposed (four fixed in revision rounds, one carried), and no escalation was raised.

## 2. Acceptance criteria

- **T1** · test · 33 criteria · 33 met
- **T2** · test · 12 criteria · 12 met

Criteria resting on a demonstration (21 criteria, 12 demonstrations), from the first reviews; the Gate 3 revision rounds re-reproduced T1 3, 16, 18, 30, 32, 33 and T2 3, 4, 11, 12, all met:

- **T1 7, 8, 9, 10, 19** · met · injected defect I1: `\t\tpixels / Factor;` → `\t\tpixels;` at :81. Criteria 7-10 failed and 12 passed. The hash matched before and after, and the revert run passed 16/16.
- **T1 11, 20** · met · injected defect I2: the `if (dpi <= 0)` block removed. Both criterion-11 cases failed and the revert run passed 16/16.
- **T1 13, 21** · met · injected defect I3: the `if (value == 0)` block removed. Only the "0" and "0x0" cases failed, and the revert run passed 16/16.
- **T1 14, 22** · met · injected defect I4: the `if (dpi == 0)` block removed. Only the criterion-14 fact failed (AOORE where InvalidOperationException was expected), and the revert run passed 16/16.
- **T1 2** · met · reviewer-reproduced: `[DllImport("user32.dll")]` is at DisplayScale.cs:162. sha256 of the csproj and packages.lock.json printed 964d3910…ae57 and 84a285f5…8e28b.
- **T1 3** · met · reviewer-reproduced: the build printed "Build succeeded." / "0 Warning(s)" / "0 Error(s)"; revision round 2's review re-ran it with `--no-incremental`, same three lines.
- **T1 4** · met · reviewer-reproduced: the .xml was absent before the run. The `--no-incremental` doc build printed 0 Warning(s) 0 Error(s) and wrote it fresh (73584 bytes). The plain build re-ran clean.
- **T1 15** · met · reviewer-reproduced: :130-141 uses its own GetDesktopWindow DllImport and asserts Dpi > 0; it passed.
- **T1 16** · met · reviewer-reproduced: the filtered run gave Total tests 16, 16 passed, 0 failed, and all 16 named cases are present.
- **T1 17** · met · reviewer-reproduced: Passed 17, Total 17.
- **T1 18** · met · reviewer-reproduced: Passed 238, Total 238. The const strings are unchanged at FloorSidebarAutomationTests.cs:86, :92 and AppSession.cs:47.
- **T2 9** · met · reviewer-reproduced: the command at :77 is verbatim from C1 §4 and sits beside the AppSessionDatabaseTests command (:69). Lines :72-74 say these facts need no Appium server and no built app. Re-run, it gave Passed 16, Total 16.
- **T2 10** · met · revised at this gate: form (B). README.md:139-145 gives 2026-12-02, the whole class passing 10 of 10, `dpi=120` / `factor=1.25`, and the px = DIU form, from human check H1.

Every row: `.sir/sessions/20261202-1852-appium-display-scale/reviews/T1.md` and `reviews/T2.md`.

**Coverage, as mapped at Gate 2, amended where an amendment changed a contract, and checked at Gate 3:** 9 of 13 definition-of-done rows covered and met; rows 1 and 2 also met their runtime reading through human check H1. No contract operation is declared (Gate 2 D4). Exceptions:

- **Row 10** (no file outside `src/DungeonMaster.App.UiTests/` changes) · uncovered at Gate 2, the orchestrator's row (D2, accepted) · met: `git diff --name-only f7a9bed..370bfcc`, run from the main checkout, printed 5 paths, every one under `src/DungeonMaster.App.UiTests/`. The two revision commits touch only `README.md` and `FloorSidebarAutomationTests.cs` there.
- **Row 12** (the Gate 3 human run; README run status follows it) · uncovered at Gate 2, routed to the human check (D3) · met by human check H1: 10 of 10 passed at dpi=120 factor=1.25, against the worktree build with the step-5 command; README revised to form (B) in cfd424e.
- **Row 13** (the backlog row "Make the Appium size ratchets compare like units ..." removed) · uncovered at Gate 2, the orchestrator's row (D2, accepted) · applied after approval.

**Limits:** none — every verification command ran: the `FloorSidebarAutomationTests` filter ran at this gate, by the user, as human check H1.

**Human checks** (Gate 1 listed one; this is that one):

**H1. Run FloorSidebarAutomationTests against Appium on the session's build** · passed, as the user reported it: the scale line on each scale-reading fact read `dpi=120 factor=1.25`, every size line was in `<int> px = <decimal> DIU` form, and 10 of 10 facts passed. Instrument: `dotnet test C:\dm-wt\20261202-1852-appium-display-scale\src\DungeonMaster.App.UiTests\DungeonMaster.App.UiTests.csproj --no-build --filter "FullyQualifiedName~DungeonMaster.App.UiTests.FloorSidebarAutomationTests" --logger "console;verbosity=detailed"` against an Appium server, on the worktree build at 370bfcc. The commits after it change comments, an assertion message and the README only. Stop the Appium server and close the app before you answer the approval, so the worktree can be removed after the merge.

Still open in `.sir/backlog.md`:

- **From 2026-09-16-floor-sidebar-keyboard-route:** "Measure the floor-name column in DIU". On `main` after the merge: build with `dotnet build src/DungeonMaster.App/DungeonMaster.App.csproj -f net10.0-windows10.0.19041.0 -c Debug`, launch `src/DungeonMaster.App/bin/Debug/net10.0-windows10.0.19041.0/win-x64/DungeonMaster.App.exe`, open a dungeon whose sidebar floor name ends in an ellipsis, read the `FloorNameLabel` pixel width with Accessibility Insights or Inspect, and divide it by the display scale. The row holds the full steps. Not part of this gate's approval.

## 3. What ran

- **T1** · sir-test-engineer, then sir-reviewer · test · opus / opus · 3 reviews · 2 rounds · 0 redispatches · 85848b3
- **T2** · sir-test-engineer, then sir-reviewer · test · opus / opus · 2 reviews · 1 round · 0 redispatches · cfd424e

Revision rounds at this gate, all fix-now dispositions: T1 revision round 1 (`:205` fact count), T1 revision round 2 (`:218` because-text, raised by round 1's review), T2 revision round 1 (README run status to form B, and the fact count at `:150`, `:153`). Other dispatches: sir-architect (decomposition, opus); sir-git `init-session`, `commit-T1` twice, `commit-T2` twice (haiku).

**Change surface:** `f7a9bed..85848b3` (the merge-base of `main` and `test/appium-display-scale` to the branch tip), 4 commits, 5 files changed, 489 insertions, 55 deletions. `git diff f7a9bed..85848b3` shows it in full. Under PR mode GitHub performs the merge after this gate, so there is no local merged tree to compare.

## 4. Advisory findings

**Correctness risks: 4**, each fixed at this gate:

- `src/DungeonMaster.App.UiTests/FloorSidebarAutomationTests.cs:205`: the apparatus control's summary said "all four facts below" in a class of 10 `[Fact]`s. Fixed in 85848b3, T1 revision round 1. (T1 A1)
- `src/DungeonMaster.App.UiTests/README.md:148`, `:151`: said "all four" facts. Fixed in cfd424e, T2 revision round 1. (T2 A2)
- `src/DungeonMaster.App.UiTests/README.md:138-143`: the run status said the DIU facts were unrun. Revised to form (B) in cfd424e. (T2 A3)
- `src/DungeonMaster.App.UiTests/FloorSidebarAutomationTests.cs:218`: the apparatus control's because-text said every fact reads a floor card's contents. Fixed in 85848b3, T1 revision round 2. (T1 round-2 A4)

**Test and CI concerns: 2**, in `reviews/T1.md`.

**Cosmetics: 5**, in `reviews/T1.md` and `reviews/T2.md`.

## 5. Metrics

- **userInteractions:** 3 — Gates 1, 2 and 3; the closeout question is part of Gate 3
- **escalationsRaised:** 0
- **reviewRounds:** 3 — T1 2 and T2 1, all Gate 3 fix-now revisions
