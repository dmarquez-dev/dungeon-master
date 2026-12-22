# Final backlog rows

Work through all seven rows of `.sir/backlog.md` at `62adb4a` in one Standard session. Lines 34 and 33 close by changes. Lines 28 and 10 close as register closures. Lines 11 and 12 close on measurements the user takes at Gate 3. Line 32 stays as the post-merge release run. Line numbers are of `.sir/backlog.md` at `62adb4a`.

## Context

- Base: `main` at `62adb4a` (`62adb4abc97b3256247606c390c1caccfcb8e1fa`), the merge of PR #62 (parents `b02e2be` and `5c8e9cb`), fast-forwarded by `closeout.mjs preflight` at 2026-12-22T00:05Z. PR mode; `gh` ready.
- PR mode · gh ready. Preflight found no `CLAUDE.md` or auto-memory line overriding the closeout.
- `.sir/backlog.md` at `62adb4a` holds seven rows (`grep -c '^2026-'` prints 7), at lines 10, 11, 12, 28, 32, 33 and 34. Each was re-measured at `62adb4a` in this phase:
  - **Line 34** (release restore in locked mode): `.github/workflows/release.yml:57-60` is the comment explaining why the Publish step (`:61-76`) passes no `RestoreLockedMode`. The comment cites a measurement at `2487792`, and the row cites one at `e46dfa5`. Still true.
  - **Line 33** (palette comment): `src/DungeonMaster.App/Views/DungeonDetailPage/DungeonDetailPage.xaml.cs:1417` reads `// Main palette: 8px left margin + 216px wide = 224px right edge; 8px gap before secondary.` and `:1418` is `palette.Margin = new Thickness(` (Grep tool, pattern `216px|Main palette:|palette\.Margin = new Thickness\(`). Still true, at the row's own line numbers.
  - **Line 28** (MASTER-158): the register row is at `docs/audit/00-master-index.md:346` and its status cell is empty (`git grep -n MASTER-158 -- docs/audit`). Its entry is `UIKIT-027` at `docs/audit/04-app-controls-and-theme.md:1695`, whose Suggested direction (`:1726-1728`) reads "No action recommended today". The Grep tool, pattern `BindableProperty`, count mode over `src/DungeonMaster.App/Controls`, lists 9 files (71 occurrences). Neither `DmConfirmPopup` nor `NotebookView` is among them. Still true.
  - **Line 10** (drag handle as its own tab stop): the handle is the `Label` at `src/DungeonMaster.App/Controls/FloorSidebarItem/FloorSidebarItem.xaml:292-310`, carrying the `DragGestureRecognizer` at `:308`. `:109` records `IsTabStop`/`TabIndex`/`ITabStopElement` as absent from .NET MAUI 10's public API. `:257-279` records the 6b-vi `Button` handle that broke the pointer drag, and the keyboard route that gates on focus anywhere in the card. `MASTER-176` (`docs/audit/00-master-index.md:364`) is **done** (6b-vi, 2026-09-16), with keyboard reordering proven by observation. It records the handle not being a tab stop as "a disclosed, accepted cost", carried for whoever finds a way to make the handle focusable without consuming the pointer press. That carried item is this row.
  - **Line 11** (floor-name width in DIU): no code. The label is `x:Name="FloorNameLabel"` at `FloorSidebarItem.xaml:182`, with `LineBreakMode="TailTruncation"` at `:188`. The row's pass condition is a recorded reading.
  - **Line 12** (Release-build stalls): the row's citations have drifted. `DrawSessionResult.Closed` is now at `DungeonDetailPage.xaml.cs:1737`, not `:1649`, and `OnFloorNotebookRequested` at `:1077`, not `:1055`. The row's pass condition is a recorded Release-build duration per action, with the tool that measured it, plus a statement for each action of whether it warrants a register entry.
  - **Line 32** (first GitHub release run): `git ls-remote --tags origin` and `gh release list` both print nothing, so no tag and no release exist. `release.yml:8-11` runs on a pushed `v*` tag only. Still true.
- Precedent for a register closure without code: `MASTER-178`'s status cell at `docs/audit/00-master-index.md:366` opens `**DELIBERATELY UNCHANGED** (20261105-1907-core-heavy-rows, 2026-11-05) -- **closed with no code change: ...**` and keeps the previous wording below it.

## Decisions

- **D1 Track.** Standard, approved at Gate 1.
- **D2 Branch.** Type `chore`; proposed branch `chore/final-backlog-rows`.
- **D3 Scope (Gate 1 E1, answered "All of them").** Every row:
  - Line 34 and line 33 close by changes in this session.
  - Line 28 and line 10 close by register closures.
  - Line 11 and line 12 close by Gate 3 measurements the user takes.
  - Line 32 stays in the backlog.

  Each closed row is removed from `.sir/backlog.md` at Gate 3. Anything a check cannot reach inside the session is carried as a new row then.
- **D4 Line 34.** Find the restore input that pulls `maccatalyst-arm64` sections into a win-x64 Release publish of `src/DungeonMaster.App/DungeonMaster.App.csproj`, commit the lock file it settles on, pass `-p:RestoreLockedMode=true` to the Publish step of `.github/workflows/release.yml`, and drop the comment at `release.yml:57-60`.
  - The architect finds the input. A `RuntimeIdentifiers` setting, as `src/DungeonMaster.App.Tests/DungeonMaster.App.Tests.csproj` sets `win-x64`, is the row's first route to try. The App is multi-targeted, so any setting must leave the `net10.0`, Windows and Mac Catalyst targets' restores working.
  - **Evidence:** the workflow's Publish command, run with `-p:RestoreLockedMode=true` on a `git archive` export with no `obj/` or `bin/`, succeeds. Afterwards `git diff -- src/DungeonMaster.App/packages.lock.json` is empty. A must-fail run of the same command on an export of the unfixed tree reports NU1004 (2026-12-18 lessons in `.sir/lessons.md`).
  - The solution build and tests still pass. A lock-file diff from any other restore is read before it is discarded (2026-08-26 lesson).
- **D5 Line 33.** Reword the comment at `DungeonDetailPage.xaml.cs:1417` to the measured geometry: the main palette is 220 wide (`DmWidthPalette` in `Tokens.xaml`) with an 8px left margin, so its right edge is 228, and the secondary palette's left offset of 232 leaves a 4px gap. No pixel moves.
  - **Check:** `grep -n 216px` on that file prints nothing, while `grep -n "Main palette:"` on it still finds the comment.
  - The spec phase re-reads `DmWidthPalette`, the column's `Margin` in `DungeonDetailPage.xaml`, and the 232 offset at the base before freezing the wording.
- **D6 Line 28 (Gate 1 E2, answered "Close it").** Close `MASTER-158` as **DELIBERATELY UNCHANGED**, in three edits:
  - its status cell at `docs/audit/00-master-index.md:346`, in the shape of `MASTER-178`'s at `:366`: status word, this session's id and date, the reason, and a pointer to the AMENDED block;
  - an `AMENDED 20261222-0005-final-backlog-rows` block on `UIKIT-027` in `docs/audit/04-app-controls-and-theme.md`, with the re-measurement under Context (no `BindableProperty` on either control) and the entry's own "No action recommended today";
  - deletion of backlog line 28.

  The entry's existing text is not changed (2026-09-17 lesson: read the whole entry first, and re-measure any other entry citing the same files).
- **D7 Line 10 (Gate 1 E3, answered "Close it").** Close the carried follow-up in three edits:
  - an `AMENDED 20261222-0005-final-backlog-rows` note on `MASTER-176` at `docs/audit/00-master-index.md:364`, recording that the carried "make the handle focusable" item is closed as the accepted cost the row already discloses. Its evidence is `FloorSidebarItem.xaml:109` and `:257-279` at the base.
  - The row's status stays **done**, and no existing wording changes.
  - Backlog line 10 is deleted.

  No code changes.
- **D8 Line 11 (part of E1).** A Gate 3 human check, run against the session worktree build per the 2026-11-04 lesson:
  1. Open a dungeon whose sidebar shows a floor name ending in an ellipsis.
  2. In Inspect or Accessibility Insights, select the `FloorNameLabel` and confirm its ControlType is Text and its Name is the floor name. Only then read `BoundingRectangle` (2026-12-21 lesson, row 96).
  3. Read the display scale.

  Record the DIU width, the scale, the floor name and its visible truncated text. The spec phase states a plausible range beforehand, so a wrong element is caught at the answer. The 20261221-1903 reading of 50 px at 125% is not used. Where the reading is recorded is the spec phase's call, and it must name the file.
- **D9 Line 12 (part of E1).** A Gate 3 human check in a Release build: close a polygon with the Draw tool, save a floor rename in the floor notebook, and close that notebook. Time each under a profiler and record its elapsed time and hottest frames. The session states for each action whether it warrants a register entry.
  - The profiler (Visual Studio's Performance Profiler or `dotnet-trace`), the build and launch commands, and where the readings are recorded are the spec phase's calls.
  - An action that warrants a register entry becomes a new backlog row at Gate 3, with its measurement, rather than a fix in this session.
- **D10 Line 32.** Stays in the backlog. Gate 3 rewords it if D4 changes what its check reads. The user pushes the first `v*` tag after this session's PR merges, and the first `/sir:sir-tend` after that push closes the row once `gh release list` shows the release.
- **D11 Dispatch models.** sir-architect, implementers and reviewers on opus; sir-git on haiku.
- **D12 Escalations raised at Gate 1**, all `reason` `ambiguous` (each row left the choice to the user) and all resolved. The spec phase carries them into `state.json`'s `escalations` with these options, in the same write that carries the metrics block (2026-12-10 lesson, row 74):
  - **E1:** "Lines 11 and 12 can only close on measurements you take at Gate 3, and line 32 only after merge. Which rows does this session take?" Options, ranked:
    1. All of them: lines 34, 33, 28 and 10 here, lines 11 and 12 as Gate 3 measurements, line 32 after merge (judgment).
    2. Everything except line 12, which gets a profiling session of its own (judgment).
    3. Changes and record closures only (lines 34, 33, 28, 10), with lines 11 and 12 staying (judgment).

    Answer: option 1.
  - **E2:** "Line 28, MASTER-158 (DmConfirmPopup and NotebookView expose no bindable surface): close it permanently?" Options, ranked:
    1. Close it: DELIBERATELY UNCHANGED in the register, an AMENDED note on UIKIT-027, and the backlog row deleted (repo: `docs/audit/04-app-controls-and-theme.md`, `docs/audit/00-master-index.md`).
    2. Keep it under Permanently deferred (judgment).
    3. Do the work: a Target bindable property on NotebookView (repo: `docs/audit/04-app-controls-and-theme.md`).

    Answer: option 1.
  - **E3:** "Line 10, making the floor drag handle its own tab stop: close it as MASTER-176's accepted cost?" Options, ranked:
    1. Close it: an AMENDED note on MASTER-176 recording the follow-up closed, and the backlog row deleted (repo: `docs/audit/00-master-index.md`, `src/DungeonMaster.App/Controls/FloorSidebarItem/FloorSidebarItem.xaml`).
    2. Spike it first: an implementer tries a Windows-only route, with Tab and drag checks at Gate 3 (judgment).
    3. Keep it in the backlog (judgment).

    Answer: option 1.
- **D13 Out of scope, with routes.** Nothing selected is left without a route:
  - Line 32 has its route in D10.
  - A line-12 action that warrants a register entry gets a new row at Gate 3, per D9.
  - Any further drift D4's investigation finds in `src/DungeonMaster.App/packages.lock.json` is read and either settled in this session or carried as a Gate 3 row.
