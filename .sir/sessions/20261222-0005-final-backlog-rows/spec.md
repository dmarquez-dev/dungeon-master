# Final backlog rows

Work through all seven rows of `.sir/backlog.md` at `62adb4a`: four close by changes in this session, two by readings the user takes at Gate 3, and one stays for the first release run after the merge.

## Context

Base `main` at `62adb4a`. The rows, by their line in `.sir/backlog.md` at `62adb4a`, each re-measured in `discussion.md` and again by the architect:

- Line 34: the release workflow restores unlocked.
- Line 33: a stale palette comment.
- Line 28: `MASTER-158`, the permanent deferral of `DmConfirmPopup` and `NotebookView`'s non-bindable surfaces.
- Line 10: the drag handle as its own tab stop, `MASTER-176`'s carried item.
- Line 11: the floor-name width in DIU.
- Line 12: three Release-build stalls.
- Line 32: the first GitHub release run.

Gate 1 took all seven (E1), closed line 28 as DELIBERATELY UNCHANGED (E2), and closed line 10 as `MASTER-176`'s accepted cost (E3).

The line 34 input is found, in `contracts/C1-release-restore.md` section 1. With no runtime identifier set by the project, the Mac Catalyst SDK sets `RuntimeIdentifiers` `maccatalyst-x64;maccatalyst-arm64` in Release only (`Xamarin.Shared.Sdk.props:162`, `:192`). NuGet restores one runtime set per project, so a `-c Release` restore of any target adds `maccatalyst-arm64` sections under every target-framework key, and locked mode fails with NU1004.

## Definition of done

1. **Line 34, csproj.** `src/DungeonMaster.App/DungeonMaster.App.csproj` sets `RuntimeIdentifiers` `maccatalyst-x64;maccatalyst-arm64` on the Mac Catalyst target only, in every configuration (edit E5, replacing the template note at `:16-21`). The Debug solution build then compiles both Mac Catalyst architectures. The Windows and `net10.0` targets' runtime identifiers are unchanged.
2. **Line 34, lock file.** `src/DungeonMaster.App/packages.lock.json` is written by `dotnet restore src/DungeonMaster.sln` and by no edit. It becomes the 1404-line file in C1 section 4: sha256 `d8cb0354...`, with `contracts/lock.diff` showing 48 lines added and 0 removed. Afterwards it stays unchanged through the Debug solution build, the tests and a Release build of the App, and the eight other tracked lock files keep their `62adb4a` hashes.
3. **Line 34, workflow.** The Publish step of `.github/workflows/release.yml` passes `-p:RestoreLockedMode=true` (E7). The comment at `:56-60` is gone (E6). Nothing else in the file changes.
4. **Line 34, red and green in the worktree.** `dotnet restore` of the App with `-p:Configuration=Release -p:RestoreLockedMode=true` fails with exactly one `error NU1004` before E5, and succeeds with none after the lock file settles.
5. **Line 34, local proof on exports.** The workflow's `Validate the tag`, `Publish` and `Zip` steps run on a `git archive` export of the branch after T3, with no `bin/` or `obj/` and with tag `v0.2.0`, run number 7:
   - every step exits 0 and the log holds no `NU1004`;
   - the lock file stays at `d8cb0354...`;
   - `DungeonMaster-0.2.0-win-x64.zip` holds `DungeonMaster.App.exe` at its root.

   The same steps on an export of `62adb4a` fail at `Publish` with one `error NU1004`.
6. **Whole tree.** After T3, `dotnet build src/DungeonMaster.sln --no-incremental` reports 0 warnings and 0 errors, and `dotnet test --no-build` passes 1085, 281 and 157, the counts at `62adb4a`.
7. **Line 33.** The comment at `DungeonDetailPage.xaml.cs:1417` reads `// Main palette: 8px left margin + 220px wide (DmWidthPalette) = 228px right edge; 4px gap before secondary.` (E1).
   - `grep -n 216px` on that file prints nothing, while `grep -n "Main palette:"` still finds line 1417.
   - No other byte of the file changes, so the `232` offset and every pixel stay where they are.
8. **Line 28, register row.** `MASTER-158`'s empty status cell at `docs/audit/00-master-index.md:346` reads **DELIBERATELY UNCHANGED**, in `MASTER-178`'s shape (E2). The row keeps its 11 cell separators.
9. **Line 28, entry.** `UIKIT-027` in `docs/audit/04-app-controls-and-theme.md` gains an `AMENDED 20261222-0005-final-backlog-rows` block after its Suggested direction (E4), with the re-measurement and "No action recommended today". No existing wording changes. The bold-parity guard passes 10 of 10, and fails when the two asterisks that close the block's opening bold clause are removed.
10. **Line 10.** `MASTER-176`'s status cell at `:364` gains an `AMENDED 20261222-0005-final-backlog-rows` note recording the carried item closed as the accepted cost (E3). The cell still classifies **done**, and no existing wording changes.
11. **Line 11, human check H1.** The user reads `FloorNameLabel`'s width on a floor whose name ends in an ellipsis, having first confirmed the selected element's ControlType is Text and its Name is the floor name. The prediction is about 93 DIU: the 99-DIU column `FloorSidebarItem.xaml:172-174` measures, less the label's 6-DIU right margin at `:187`. A reading outside 80 to 105 DIU is re-checked for a wrong element before it is recorded. The DIU width, pixel width, display scale, floor name and visible truncated text go into this session's `measurements.md`.
12. **Line 12, human check H2.** In the Release build, under Visual Studio's Performance Profiler (CPU Usage), the user times three actions:
    - closing a polygon with the Draw tool;
    - saving a floor rename in the floor notebook;
    - closing that notebook.

    Each action's elapsed time, its hottest frames and the tool go into `measurements.md`, with a statement of whether it warrants a register entry. One taking 500 ms or more does, and Gate 3 carries it as a new backlog row with its measurement rather than fixing it here.
13. **Backlog edit.** At Gate 3, `.sir/backlog.md` changes as follows, each row named by its session and words, never its line:
    - The rows at lines 34, 33, 28 and 10 of `62adb4a` are removed once their items above hold.
    - Line 11's row is removed once H1's reading is recorded, and line 12's once H2's three readings are.
    - Line 32's row stays, reworded so its check includes the Publish step's locked restore on the runner (C1 section 7).
    - A row is appended for each check that could not close and for each action H2 finds warrants an entry.
14. **Clean trees.** At Gate 3, `git status --short` is clean in the worktree and, after the merge, in the main checkout. Any lock-file drift is settled or carried as a row.

## Scope

The tasks:

- T1 (line 33) and T2 (lines 28 and 10) run in parallel.
- T3 (line 34's change) follows both.
- T4 (line 34's proof on exports) follows T3.

The orchestrator owns three things:

- the two `git archive` exports T4 runs on, made after T3's commit;
- the git reads the scope criteria quote;
- items 11 to 14 at Gate 3.

### Not in scope

- Line 32's GitHub run is the user's first `v*` tag push after the merge (D10). Its row stays and is reworded at Gate 3 (item 13).
- Option B of C1 section 2, a singular `maccatalyst-x64` `RuntimeIdentifier`, would make the Release Mac Catalyst build x64-only.
- The runner's SDK may be newer than this machine's 10.0.405, through `global.json`'s `latestPatch`. Its version is not pinned here: line 32's reworded row carries the check and the remedy (C1 section 7).
- A fix for any stall H2 measures goes to a new backlog row at Gate 3 (item 12).

## Assumptions

| Question | Answer | Rung | Evidence |
|---|---|---|---|
| What pulls `maccatalyst-arm64` into a win-x64 Release restore? | The Mac Catalyst SDK's Release default `RuntimeIdentifiers` `maccatalyst-x64;maccatalyst-arm64`, applied when the project sets neither property. NuGet restores the union for the whole project | 1 | `Xamarin.Shared.Sdk.props:162`, `:189-192` in the installed 27.3.10074 pack; C1 section 1's `-getProperty` table and run R1's error text |
| Which fix? | Option A: `RuntimeIdentifiers` on the Mac Catalyst target in every configuration. Nothing shipped changes, and the Debug Mac Catalyst build takes about 2 s more (both architectures). Option B, a singular x64 identifier, needs no lock change but narrows Release Mac output to x64 | 1 | C1 section 2: runs R6 to R12, and `--no-incremental` timings of 14.23 s and 15.33 s against 16.87 s and 16.97 s |
| Is the settled lock file the one every restore agrees on? | Yes. The unlocked Release publish (R2), a Release build (R4) and the fixed Debug restore (R6) write the same bytes, and locked and forced restores leave them | 1 | C1 section 3, `cmp` and `sha256sum` on the architect's exports |
| Can tasks build concurrently? | No, and none needs to. Only T3 builds in the worktree. T1 builds nothing. T2 runs one `--no-build` test. T4 builds only inside its own exports | 1 | One `obj/`, `bin/` and lock file per worktree; a running exe locks `bin` (`.sir/lessons.md` 2026-11-04 line) |
| Which task injects a defect? | T2 only, into its own `04-app-controls-and-theme.md` (the block's `CONFIRMED.**` at after-file `:1732`). T1 reads no doc, and T3 runs after T2 | 1 | C2 section 6: the architect's injection printed `Failed: 1, Passed: 9` naming `:1730` |
| Who makes T4's exports? | The orchestrator, before dispatching T4: `git archive` of the branch after T3's commit into T4's `x`, and of `62adb4a` into `b`, with both commit ids in `exports.txt` | 1 | Tasks run no git (`.sir/lessons.md` 2026-09-16 git-evidence line); C1 sections 1 and 6 |
| Does `release.yml` get a new comment? | No. E5's csproj comment carries the reason | 4 | Judgment: the cause lives in the csproj, and the workflow line names the flag |
| What date do the register blocks carry? | `2026-12-22`, the date in the session id | 1 | C2 section 1, U5; `MASTER-178`'s cell dates its blocks the same way |
| Which build do H1 and H2 use? | The Release build T3's criterion 12 leaves in the worktree, `src/DungeonMaster.App/bin/Release/net10.0-windows10.0.19041.0/win-x64/DungeonMaster.App.exe`. The orchestrator launches it as a background command for H1 and checks `tasklist` before and after | 1 | C1 section 8; `.sir/lessons.md` 2026-11-04 line |
| Which profiler for H2? | Visual Studio's Performance Profiler, CPU Usage tool, targeting that executable. Each action is timed from its timeline selection, and its hottest frames are read from Hot Path | 1 | Visual Studio `18/Community` is installed; `dotnet tool list -g` lists no `dotnet-trace` |
| What width should H1 read? | About 93 DIU; 80 to 105 is plausible. The sidebar is a fixed 300, so the window size does not move it | 1 | `FloorSidebarItem.xaml:172-174` (column 129 to 99), `:187` (`Margin="0,0,6,0"`); `Tokens.xaml:732` (`DmWidthSidebar` 300) |
| When does a stall warrant a register entry? | When its Release-build elapsed time is 500 ms or more. The row reports 1 to 2 seconds | 4 | Judgment: a threshold well below the reported stall and well above a frame |
| Where are H1's and H2's readings recorded? | `.sir/sessions/20261222-0005-final-backlog-rows/measurements.md`, written at Gate 3 before the records commit; `coverage.md`'s End states cite it | 4 | `discussion.md` D8 and D9 leave the file to this phase, and `log.md` can hold no figures |
| Does a discipline rule bind any task? | No. The changes are a comment, a csproj property, YAML and markdown. E5's tab-then-space comment layout matches the 59 such lines already in the App csproj | 1 | `grep -c` of tab-then-five-spaces lines over the tracked build files |

## Contracts

- `contracts/C1-release-restore.md`: line 34. Covers the cause, the options, the measured runs, the settled lock file, the workflow change, T4's local proof, what it cannot prove, and the facts for H2.
- `contracts/C2-record-edits.md`: lines 33, 28 and 10. Covers the rules U1 to U5, the geometry, the anchors, the re-measured figures and the rendering guard.
- `contracts/edits.md`: the exact `old_string` and `new_string` of E1 to E7.
- `contracts/fbr_check.py`: the byte-level checker. sha256 `e41ea1e5...`; `selftest` prints `SELFTEST PASS=14 FAIL=0`.
- `contracts/runsteps.py`: runs the workflow's `run:` steps locally. sha256 `aeb93bed...`; `selftest` prints `SELFTEST PASS=5 FAIL=0`.
- `contracts/lock.diff`: the lock file's content change.

## Open questions

- **Will the runner's locked restore pass?** The lock file pins ILLink at `[10.0.16, )`, from this machine's 10.0.405 SDK. A newer 10.0.4xx on the runner would fail the Publish with NU1004. The user's first tag push settles it, under line 32's reworded row.
- **H1 and H2.** The user takes both readings at Gate 3.
