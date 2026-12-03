sir-sdlc 1.0.62 — Gate 3 report — Small

**Decisions needed:** none. The in-thread review raised no blocking finding, and both dispositions asked at the first render are answered (see section 3).

## 2. Acceptance criteria

These are the verdicts from the review after revision round 1, in the reviewer's words. The first render's verdicts are kept in section 3.

- **C1** · met · reviewer-reproduced: `git diff -U0 afbe4eb -- src/DungeonMaster.Domain/Entities/Areas/Area.cs`, with its headers removed, has 43 `+`/`-` lines. `grep -cvE '^[+-][[:space:]]*//'` counts 0 non-comment lines and `grep -cE '^[+-][[:space:]]*//'` counts 43. Control: a printf fixture with two code lines and two comment lines gives 2.
- **C2** · met: the reviewer read the block (:12-51) once against the getter (:104-120), whose reads are at :108, :109 and :111 and whose writes are at :114 and :115. Every interleaving in the block holds: the non-unique wrapper (:32-33), the stale return after a replacement (:34-36) and the persistent mismatch from a straddling pair (:36-37). The old "avoids every stale return" claim is gone. Every guarantee now hangs on the single rule against concurrent reads (:22-25), EF's reads included. "EF reads it through the getter below outside entity construction" is supported by AreaConfiguration.cs:135-136 and by the EF Core 10 `PropertyAccessMode.PreferFieldDuringConstruction` docs. Outline has no setter, so EF's writes outside construction fall back to the field, which matches the block. No sentence still rests on the premise that EF only writes.
- **C3** · met: `grep -n "code above"` on Area.cs prints nothing (exit 1). :24 and :38 say "getter below", and :50 says "rule above", which refers to the rule. The getter is at :104.
- **C4** · met: build-post2.txt ends with "0 Warning(s) / 0 Error(s)". test-post2.txt shows 238/238, 1048/1048 and 150/150 passed, matching the 1048/238/150 baseline, and both files are newer than Area.cs. `git status --porcelain --untracked-files=all -- . ":(exclude).sir"` lists only ` M src/DungeonMaster.Domain/Entities/Areas/Area.cs`. `tr -cd '\r' | wc -c` = 121 and `tr -cd '\n' | wc -c` = 121.
- **C5** · applied after approval: the `.sir/backlog.md` row from 20261203-0111-area-outline-reload-guard that opens "Reconcile two sentences of the MASTER-114 comment" is removed, and no other backlog line changes.

**Human checks:** none for this session, because the change is comment-only.

Four human checks are still open in `.sir/backlog.md` from earlier sessions. This session makes none of them. Launch form, main checkout, read from `src/DungeonMaster.App.UiTests/README.md` and lesson `.sir/lessons.md` and not run here, because it opens a window on your desktop:

1. `dotnet build src/DungeonMaster.App/DungeonMaster.App.csproj -f net10.0-windows10.0.19041.0 -c Debug`.
2. Start `src/DungeonMaster.App/bin/Debug/net10.0-windows10.0.19041.0/win-x64/DungeonMaster.App.exe` directly.

The open checks:

- **Floor drag handle as a keyboard tab stop** (2026-09-16-floor-sidebar-keyboard-route). This applies only once a fix exists.
  1. Open a dungeon with two or more floors.
  2. Press Tab through a floor card.
  3. Press and hold the handle and drag it onto another card.

  Pass: Tab lands on the handle and the floor order changes.
- **Floor-name column width in DIU** (2026-09-16-floor-sidebar-keyboard-route).
  1. Open a dungeon whose sidebar floor name ends in an ellipsis.
  2. Read the pixel width of `FloorNameLabel` with Accessibility Insights or Inspect.
  3. Divide it by the display scale.

  Pass: the DIU width, the scale, the name and its truncated text are recorded.
- **Release-build UI stalls** (2026-09-18-drawsessionresult-none-rejection).
  1. Build with `-c Release` and attach a profiler.
  2. Time closing a polygon with the Draw tool.
  3. Time saving a floor rename in its notebook.
  4. Time closing that notebook.

  Pass: each of the three actions has a Release duration and its hottest frames recorded.
- **Visual Studio solution build and F5** (20261103-2239-app-follow-ups).
  1. Open `src/DungeonMaster.sln` in Visual Studio and build.
  2. With `DungeonMaster.App` as the startup project, press F5.

  Pass: there is no MSB3270 error, and the app window opens.

## 3. What ran

- **T1** · sir-backend-engineer (twice), then sir-reviewer (twice) · backend · opus / opus · 2 reviews · 1 round · 0 redispatches · uncommitted, committed by `commit-task` on approval

History of this render:

- **First render.** The review passed C1-C4 with no blocking finding and raised three advisories:
  - Contract gaps: `Area.cs:22-27` and `:44-46` treat EF's replacement of `_outline` as a write-only event. Under `PropertyAccessMode.PreferFieldDuringConstruction` (`AreaConfiguration.cs:135-136`), EF's non-construction uses go through the getter, so an app read that overlaps an EF operation can be one of "two reads at once".
  - Session conduct: the orchestrator's diff file was never written, because `--output` after `--` was taken as a pathspec.
  - Cosmetics: `Area.cs:26-27`, "the next read sees the new one", assumes a happens-before edge with EF's write.
- **Dispositions you chose.**
  - The contract gap: fix it now.
  - The session-conduct finding: carry, as a lesson.
- **Revision round 1.** The rule sentence now says that EF's own reads count, under PreferFieldDuringConstruction, and that the app must not read Outline while an EF operation on this entity runs on another thread. A new sentence limits the overlap account to the bare assignment. The pairing sentence ends with "EF's own included".
- **Superseded verdicts.** These are the first review's C1-C4, in its words:
  - C1: 0 of 38 lines were non-comment, with a control returning 1.
  - C2: the reviewer walked :12-46, where the rule at :22 was the only rule.
  - C3: `grep -n "code above"` printed nothing, with "getter below" at :33.
  - C4: tests were 1048/238/150, CR=LF=116.

  The revision moved the line numbers and the counts, which section 2 now gives.

Change surface: `git diff --stat HEAD -- src/DungeonMaster.Domain/Entities/Areas/Area.cs` shows 1 file changed, with 21 insertions and 22 deletions. `git status --short` over the same file lists only ` M` and no new file. The full diff is `git diff HEAD -- src/DungeonMaster.Domain/Entities/Areas/Area.cs`. The work is in the main checkout, on the branch `docs/area-outline-comment-reconcile`. Under PR mode there is no local merge: GitHub performs the merge after this gate.

## 4. Advisory findings

Session conduct: 1

- The reviewer's diff file was never written: `git diff afbe4eb -- <path> --output=<file>` took `--output` after `--` as a pathspec. Carried as a lesson.

Cosmetics: 2

- `src/DungeonMaster.Domain/Entities/Areas/Area.cs:29`, "the next read sees the new one", assumes a happens-before edge with EF's write. The previous comment made the same claim.
- `src/DungeonMaster.Domain/Entities/Areas/Area.cs:25-29`, from the re-review. "Under that rule…" describes a read overlapping EF's replacement that a caller who follows the rule can never make. So the account is true only as an isolated claim about the assignment, and :29-31 states that limit. It is not false.
