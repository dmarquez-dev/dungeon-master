sir-sdlc 1.0.62 — Gate 3 report — 20261221-1903-backlog-clearing-batch

**Decisions needed:** none blocking — all four escalations are resolved and none left a deferred action for the backlog (E1 and E2 at Gate 1, E3 and E4 in the implement phase). Gate 3 asked a disposition on 10 findings in section 4 and on 2 items the spec routed to the backlog, and all 12 are answered.

## 2. Acceptance criteria

- **T1** · test · 16 criteria · 16 met
- **T2** · frontend · 19 criteria · 19 met
- **T3** · frontend · 22 criteria · 22 met
- **T4** · backend · 15 criteria · 14 met, 1 not applicable (criterion 8, outcome N's, under outcome F)
- **T5** · backend · 19 criteria · 19 met

91 criteria, 90 met and 1 not applicable (`validate.mjs criteria manifest.json`). Demonstrations, in the review files' own words: 31 tagged criteria across 17 rows. Where one demonstration covers several criteria, they share its row.

- **T1 4** · red step: T1-red.log, scanner unedited: `ScanG4ReportsABlockingCallSplitAcrossTwoLinesOnceAtTheGetAwaiterLine [FAIL]`, "Expected violations to contain a single item, but the collection is empty", `Failed: 1, Total: 7`
- **T1 6, 7, 10** · injected defect: the `StartsASplitGetAwaiterGetResult` call removed at its site (call site 185); both split facts fail while both near-miss controls pass (T1-inject.log `Failed: 2, Total: 10`); revert proven `cmp_exit=0` with read-back of lines 182-188
- **T2 7, 8, 10** · injected defect: the guard at StartupPage.xaml.cs:106-117 removed; both throwing facts fail on `Escaped`, the recording fact passes, `Failed: 2, Passed: 6`, exit=1; revert `cmp` exit 0 with read-back logged
- **T2 9** · reviewer-reproduced: the reviewer replaced :108 with `// AnnounceError(message);` (guard kept, call skipped), rebuilt, and this fact failed alone ("Expected announced to contain a single item, but the collection is empty."; `Failed: 1, Passed: 7, Total: 8`) while the two throwing facts passed; restored, `cmp` exit 0
- **T3 13** · red step: `T3-red.log:78` `Failed: 5, Passed: 0`, `found <null>` before the tokens existed
- **T3 11, 14** · injected defect, reviewer-reproduced: (a) `T3-inject.log:41` `DmWidthPaletteSecondaryResolvesAsTheDouble272` fails, `found 270.0`; (b) `:107` failure names `DungeonDetailPage.xaml:197 -> ColumnDefinition.Width is GridLength, but 'DmWidthSidebar' is declared string`; (c) `Frame.CornerRadius` removed at :46 only, `:182` trap-pair fact fails; each window reverted by `cp`, `cmp` exit 0. The reviewer also ran the other reading of (c), removing `Frame.CornerRadius` from `TrapClassPairs`: the fact fails too
- **T4 4** · reviewer-reproduced: `T4-investigation.log` `:56-63` the verbatim VS MSBuild evaluation printing 27.3 / 10.0.405; the reviewer re-ran it with the same output
- **T4 6** · reviewer-reproduced: ADR-001 unchanged: `git cat-file -p 281de355...:docs/architecture-decisions.md` (127 lines) is a byte-exact prefix of the worktree file once CRLF is normalised
- **T4 7** · reviewer-reproduced: the reviewer's two restores (`--force`, then plain) both left the App lock file at `fe45e2d9...`; key census `3 net10.0-maccatalyst27.3`; windows control `3 net10.0-windows10.0.19041`; near-miss control on `T4/sim-orig.lock.json` `3 net10.0-maccatalyst26.0`
- **T4 9, 10, 11, 12, 13** · reviewer-reproduced: solution `--no-incremental` exit 0, `0 Warning(s)` / `0 Error(s)`; UiTests build exit 0, `0 Warning(s)`; `Failed: 0, Passed: 1085`; `Failed: 0, Passed: 281`; `Failed: 0, Passed: 157`; the reviewer's after-gate lock-file listing differs from its pre-run listing in 0 lines (`LOCKS-IDENTICAL`)
- **T4 14** · reviewer-reproduced: eol.py `CRLF=206 LONECR=0 BARELF=0 BOM=0 FINAL=CRLF` for the docs file and `CRLF=151 ... BOM=0 FINAL=CRLF` for the csproj
- **T5 2, 3, 4, 5** · reviewer-reproduced (re-measured after A2): eol.py selftest `SELFTEST PASS=3 FAIL=0`; `CRLF=97 LONECR=0 BARELF=0 BOM=0 FINAL=CRLF`, 0 tab bytes; keys `['name', True, 'permissions', 'jobs']`, trigger `{'push': {'tags': ['v*']}}`; the `git (push, commit, tag)` count `0` with a positive control `1`, permissions `{'contents': 'write'}`
- **T5 8, 13** · reviewer-reproduced: step 5 run alone in `pwsh -NoProfile`: `v1.2`=1, `v1.2.3-beta`=1, `1.2.3`=1, `v0.2.0`=0, extra inputs `v01.2.3x`, `v1.2.3.4` and `refs/tags/v1.2.3` also 1; the reviewer's re-run exported `RELEASE_VERSION=0.2.0`
- **T5 11, 14** · reviewer-reproduced: Python `zipfile` lists 683 entries, the four markers have no folder prefix, 0 entries start with `publish`; zip 120643024 bytes, all four markers at the extract root by `Test-Path`, the `NoSuch.dll` control False
- **T5 15** · injected defect: the two self-contained properties on the publish command (T5-control.log): the control output lacks `coreclr.dll`, `hostfxr.dll`, `Microsoft.ui.xaml.dll` and `Microsoft.WindowsAppRuntime.dll`, all present in the real output
- **T5 16** · reviewer-reproduced: `ProductVersion=0.2.0`, `FileVersion=0.2.0.0`; `Package.appxmanifest:9` `<Identity ... Version="0.2.0.7" />`
- **T5 18** · reviewer-reproduced: the worktree lock file is `fe45e2d9...4822`, equal to both values in T5-run.log; the export's lock file grew from 1356 to 1404 lines (`wc -l`), the reported 48 added lines

59 criteria are met without a demonstration tag, on the implementers' saved logs and the reviewers' own reads: T1 1-3, 5, 8, 9, 11-16; T2 1-6, 11-19; T3 1-10, 12, 15-22; T4 1-3, 5, 15; T5 1, 6, 7, 9, 10, 12, 17, 19. Every row is in `reviews/T1.md` to `reviews/T5.md`.

Two criteria changed by amendment are marked `amended`:
- **T1 14** · amended by A1: new fixtures match the file's existing fixture style (concatenated string literals with `\n`/`\t` escapes), in place of "raw string literals or arrays", which no base fixture is. Met: the five new fixtures at :66, 78, 89, 101 and 113 are in that style.
- **T5 7** · amended by A2: a context value a script reads is named in the step's `env:` and read as an environment variable; where the name is a runner default (`GITHUB_*`), GitHub ignores the mapping, and no comment claims the mapping carries the value. Met: no `${{` in any `run:` body, and the comment at `release.yml:36-38` was corrected.

**Coverage**, as mapped at Gate 2, amended where an amendment changed a contract (the session has no contracts), and checked at Gate 3: of the 12 definition-of-done rows, 9 are met (DoD1, DoD2, DoD4, DoD6, DoD8 and DoD12, each joined to its task's verdicts; DoD3, DoD5 and DoD7 by human checks H1, H2 and H3, all passed), 1 is not met (DoD10: H4's reading was not recorded, so the floor-name row stays open), and 2 are applied after approval (DoD9, the first-tag-push backlog row; DoD11, the backlog edit). DoD12's orchestrator half ran at this gate: `git -C C:/dm-wt/20261221-1903-backlog-clearing-batch status --short --untracked-files=all` printed nothing at `3df6386`, and each task commit's `git show --name-only` lists only files in that task's `owns` (5 pass; the control judging each commit against the next task's `owns` failed all 5).

**Limits:** none — every verification command ran in the worktree.

**Human checks:** four, as Gate 1 listed: H1, H2 and H3 passed, and H4's reading was not recorded. Gate 1 listed them (discussion.md D5, D6, D7, D9), with one step added to H2 because T4's reviewer asked for it (`reviews/T4.md`, human observations). The commands below run the session worktree's build, `C:\dm-wt\20261221-1903-backlog-clearing-batch`, built at this gate with 0 warnings and 0 errors, and H3's comparison runs the main checkout's build of `main` at `2487792`, built the same way. Every launch uses `--database-path` on a new file under `C:\dm-gate3\20261221`, never your real database; you can delete that folder afterwards. Run H2 last, with every Dungeon Master window closed, because its Visual Studio build rewrites the worktree's `bin`. The worktree stays until the pull request merges; after that, the same steps run from `C:\Users\dmarq\Development\Repos\dungeon-master` once it is built.

- **H1 · the error view, Narrator off and on** (DoD3) · passed, both legs, against the worktree build of `3df6386`
  1. In PowerShell: `& C:\dm-wt\20261221-1903-backlog-clearing-batch\src\DungeonMaster.App\bin\Debug\net10.0-windows10.0.19041.0\win-x64\DungeonMaster.App.exe --database-path C:\dm-gate3\20261221\h1\dungeon-master.db`. Wait for the empty dungeon list, then close the app.
  2. `python -I C:\Users\dmarq\Development\Repos\dungeon-master\.sir\sessions\20261218-2243-startup-and-conventions-batch\contracts\h2_unknown_migration.py add C:\dm-gate3\20261221\h1\dungeon-master.db`. Its `HISTORY` line lists `29991231000000_NotShipped`.
  3. With Narrator off, rerun step 1's command. Pass: the error view, naming `29991231000000_NotShipped`, and the app stays open. Fail: the app closes or crashes, or the window is blank. Close the app.
  4. Turn Narrator on (Ctrl+Win+Enter) and rerun step 1's command. Pass: the same error view, and the app stays open. What Narrator says is not this check's condition. Close the app and turn Narrator off.
- **H2 · the two restores** (DoD5; ADR-002's outcome F) · passed: both diffs empty, and no 27.3 message in the Error List
  1. Open the worktree solution with its path as the argument: `& "C:\Program Files\Microsoft Visual Studio\18\Community\Common7\IDE\devenv.exe" C:\dm-wt\20261221-1903-backlog-clearing-batch\src\DungeonMaster.sln`, and restore it (right-click the solution, Restore NuGet Packages).
  2. `git -C C:\dm-wt\20261221-1903-backlog-clearing-batch diff -- src/DungeonMaster.App/packages.lock.json`. Pass: no output. Fail: the `net10.0-maccatalyst27.3` keys rewritten to `26.0`, or any other change.
  3. `dotnet restore C:\dm-wt\20261221-1903-backlog-clearing-batch\src\DungeonMaster.sln`, then step 2's diff again. Pass: no output.
  4. (Added, from T4's reviewer.) Build the solution in Visual Studio (Build, Build Solution) and look in the Error List for `27.3 is not a valid TargetPlatformVersion for MacCatalyst`. Pass: that message is absent. If it appears, Visual Studio is taking ADR-002's route 2, the 26.0.11017 pack; say so in your answer. Other build messages are not this step's condition.
  5. Close the solution in Visual Studio.
- **H3 · same sizes and positions as main** (DoD7) · passed: no visible difference
  1. Start main's build: `& C:\Users\dmarq\Development\Repos\dungeon-master\src\DungeonMaster.App\bin\Debug\net10.0-windows10.0.19041.0\win-x64\DungeonMaster.App.exe --database-path C:\dm-gate3\20261221\h3\dungeon-master.db`. Create a dungeon with one floor, open it, and leave the app open.
  2. Start the worktree build on the same file: `& C:\dm-wt\20261221-1903-backlog-clearing-batch\src\DungeonMaster.App\bin\Debug\net10.0-windows10.0.19041.0\win-x64\DungeonMaster.App.exe --database-path C:\dm-gate3\20261221\h3\dungeon-master.db`, open the same dungeon, and give both windows the same size, side by side.
  3. In each window, with the floor selected: choose the Place tool (the object palette appears), pick an object (the controls palette appears above it), open the category that shows the secondary palette, and open the floor's notebook.
  4. Pass: the controls and object palettes are the same width and share their left and right edges; the secondary palette shows five chip columns without clipping and sits in the same place; the right-hand column is the same width; the notebook sits at the same offset. Expected: no visible difference at all. Fail: any difference in size or position. Leave the worktree window open for H4 and close main's.
- **H4 · the floor-name width in DIU** (DoD10; backlog 2026-09-16, floor-name column) · not recorded. The first reading was r 1011, l 961 (50 px) at 125%, 40 DIU, on "Super Long Test Floor Name" showing "Super Long Test F..." (the name as corrected at the read-back). Read back, 40 DIU was too narrow for 17 visible characters, since the label's own comment measures its column at 99 DIU at 900x640, so it was likely a neighbouring element. The remeasure, selecting the element and checking ControlType Text and Name before reading the bounds, was left undone, so the backlog row stays open with that instruction added
  1. In the worktree window from H3, rename the floor (or add one) with a name long enough that its sidebar card ends it in an ellipsis, such as `The Sunken Cathedral of the Drowned Kings`.
  2. Start Inspect: `& "C:\Program Files (x86)\Windows Kits\10\bin\10.0.26100.0\x64\inspect.exe"`, hover the truncated floor name, and read its `BoundingRectangle`; the width in pixels is r minus l (`FloorNameLabel`, `FloorSidebarItem.xaml:181-190` at `3df6386`).
  3. Read the display scale under Settings, System, Display, Scale.
  4. Answer with the pixel width, the scale, the floor name and the visible truncated text; the DIU width is the pixel width divided by the scale, and both this report and `coverage.md` record it.
  5. Close the app.

One human check is still open in `.sir/backlog.md` from an earlier session. Its row carries its full steps, and it runs against the main checkout once this merges:

- **Release-build UI stalls profile** (asked by 2026-09-18-drawsessionresult-none-rejection): (1) build with `-c Release` and launch the Release exe; (2) with a profiler attached, close a polygon with the Draw tool; (3) rename a floor in its notebook and close it, timing the save and the close separately; (4) record each duration and its hottest frames. Pass: all three actions have a Release-build duration recorded with the tool that measured it.

## 3. What ran

- **T1** · sir-test-engineer, then sir-reviewer · test · opus / opus · 1 review · 0 rounds · 0 redispatches · d5b42cd
- **T2** · sir-frontend-engineer, then sir-reviewer · frontend · opus / opus · 1 review · 0 rounds · 0 redispatches · c9994f4
- **T3** · sir-frontend-engineer, then sir-reviewer · frontend · opus / opus · 1 review · 0 rounds · 0 redispatches · 281de35
- **T4** · sir-backend-engineer, then sir-reviewer · backend · opus / opus · 1 review · 0 rounds · 0 redispatches · e46dfa5
- **T5** · sir-backend-engineer, then sir-reviewer · backend · opus / opus · 2 reviews · 0 rounds · 0 redispatches · 3df6386

The five tasks ran as one serial chain, T1 to T5, each building in the one worktree. T5 was dispatched a second time under amendment A2, to correct its comment, and reviewed again; that is neither a revision round nor a crash re-dispatch, so its `Rounds` and `Redispatches` stay 0. Before T5's dispatch the orchestrator exported `e46dfa5` with `git archive` into T5's scratch, where T5 ran the workflow's steps. sir-git made the 5 task commits on haiku, in task order. At spec, sir-architect decomposed the work on opus and sir-git cut the worktree on haiku.

sir-git amended T3's commit on its own: its first commit, `c54e731`, had a 100-column body line, and the agent ran `git commit --amend -F` unasked, producing `281de35` with the same tree and parent (`reviews/T3.md`, ADV3). The orchestrator read the amended message back before T4's dispatch.

Two amendments, each from an escalation:

- **A1** · `manifest.json`, authorised by E3. Before: T1 criterion 14 asked for new fixtures that are "raw string literals or arrays matching the file's existing fixture style". After: new fixtures match the file's existing fixture style (concatenated string literals with `\n`/`\t` escapes).
- **A2** · `manifest.json`, authorised by E4. Before: T5 criterion 7 said every context value a script reads reaches it through the step's `env:` mapping. After: it is named in the step's `env:` and read as an environment variable; for a runner default (`GITHUB_*`) GitHub ignores the mapping, and no comment claims the mapping carries the value.

**Change surface:** `2487792..3df6386` on `feat/backlog-clearing-batch`, from `git diff --stat 2487792..3df6386` in the main checkout:
- 5 commits
- 17 files changed
- 811 insertions and 15 deletions

`git diff 2487792..3df6386` shows the full diff. Under PR mode, GitHub performs the merge after this gate, so there is no local merged tree to compare.

Outside this change surface, the main checkout holds an uncommitted edit to `.sir/config.json`, the `disciplines.frontend` line the spec's Assumptions rely on. The records commit does not carry it, so it stays a local edit after the merge.

## 4. Advisory findings

**Correctness risks: 3**

- `.sir/lessons.md:40`: the 2026-08-26 lesson says to "expect that file dirty after any Visual Studio restore"; if H2 passes, that clause is no longer true (`reviews/T4.md` ADV3). Question 1: recommended *fix it now* if H2 passes, rewriting that clause in the records commit with no task revision, and *drop* if H2 fails. H2 passed. Your answer: fix it now.
- `.github/workflows/release.yml:44` and `:72`: tag parts and the run number are not capped, and a part above 65535, the Windows version-part limit, would likely fail the publish with nothing guarding it (`reviews/T5.md` ADV3). Question 2: recommended *drop*, since the failure is loud, a tag is yours to choose, and the run number is far from 65535. Your answer: drop.
- `.github/workflows/release.yml:36-37`: the comment's "each context value a script reads is named in the step's env:" is too broad if `github.env` counts, since the scripts read `$env:GITHUB_ENV` at `:50` and `:83` and no `env:` names it (`reviews/T5.md` ADV-A2-1; basis: judgment). Question 3: recommended *drop*: a fix is a T5 revision round, three dispatches, for a comment that misleads nobody acting on the workflow. Your answer: drop.

**Session conduct: 7**, answered drop for all but question 7, carried to `.sir/lessons.md`

- T2: `T2-inject.log` line 1 records the removed guard in shortened form, so the exact injection is only in the implementer's report and its pre-inject copy (`reviews/T2.md` ADV1). Question 4: recommended *drop*.
- T2: criterion 5 says `AppearingStartupPage` gains the hook "and nothing else", and the diff also rewords its remarks sentence at `AppearingStartupPage.cs:13-14`, which would otherwise have become false; the reviewer read it as part of adding the hook (`reviews/T2.md` ADV2). Question 5: recommended *drop*.
- T3: the grep censuses for criteria 5, 7, 8 and 9 are in `T3-census.log`, not the `eol.log` criterion 2 names; their content is complete and was reproduced (`reviews/T3.md` ADV1). Question 6: recommended *drop*.
- T3: sir-git amended T3's commit message on its own, unasked, where only the orchestrator's readback may authorise `amend-message` (`reviews/T3.md` ADV3). Question 7: recommended *carry*, to `.sir/lessons.md`: the next session's brief can forbid it.
- T4: the implementer's gate logs (12:57) predate its last change to build inputs (13:00), the simulation's revert and re-apply of `DungeonMaster.App.csproj:14`; the reviewer's re-run on the final tree closes the gap (`reviews/T4.md` ADV1). Question 8: recommended *drop*.
- T5: the implementer's `grep -n -F ${{` entry in `T5-static.log` matched every line holding `$`; disclosed, and superseded by the parse in `T5-yaml.log` (`reviews/T5.md` ADV2). Question 9: recommended *drop*.
- T5: the orchestrator's A2 brief said every line of `release.yml` was 100 columns or fewer; `:94` is 104 and was before the edit, and the implementer caught it (`reviews/T5.md` ADV-A2-2). Question 10: recommended *drop*.

**Routed by the spec: 2**, not review findings; `spec.md` Not in scope routes both to the backlog, and both are answered carry

- `src/DungeonMaster.App/Views/DungeonDetailPage/DungeonDetailPage.xaml.cs:1417`: "Main palette: 8px left margin + 216px wide = 224px right edge; 8px gap before secondary." Re-measured at `3df6386`: the palette is 220 (`DmWidthPalette`), with `Margin="8,0,0,8"` on its column at `DungeonDetailPage.xaml:445`, so its right edge is 228 and the secondary palette's left offset of 232 (`:1419`) leaves a 4px gap. Question 11: recommended *carry*; no task owns that file, so a fix now would need an amendment.
- A local `dotnet publish -c Release` of the App adds `maccatalyst-arm64` sections to `src/DungeonMaster.App/packages.lock.json` (48 lines on the export of `e46dfa5`, `reviews/T5.md` criterion 18), which is why `release.yml:57-60` restores unlocked. Question 12: recommended *carry*.

**Test and CI concerns: 3**, in `reviews/T1.md` (ADV1), `reviews/T3.md` (ADV2) and `reviews/T4.md` (ADV4).

**Cosmetics: 1**, in `reviews/T4.md` (ADV2).

## 5. Metrics

- **userInteractions:** 5: Gate 1 (with E1 and E2), Gate 2, the E3 ask, the E4 ask, and this Gate 3 (the closeout question is inside it).
- **escalationsRaised:** 4: E1 and E2 at Gate 1; E3 and E4 in the implement phase, each from a reviewer's criterion question.
- **reviewRounds:** 0: no task took a revision round; T5's second review followed amendment A2 and is not counted.
