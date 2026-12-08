sir-sdlc 1.0.62 — Gate 3 report — Small

**Decisions needed:** none blocking — Gate 3 asks a disposition on 1 finding in section 4.

## 2. Acceptance criteria

These are the verdicts of the one review, in the reviewer's words.

- **C1** · met · injected defect: The saved `inject-pre.txt` from the run before the edit shows `Total tests: 11`, 9 passed and 2 failed. It names all 11 facts with their outcomes: the odd-count fact FAILED, `ScanDoesNotFlagABlockWhoseCodeSpanHoldsBoldMarkers` passed, and the production fact also failed. The injection site, `BoldParityScanner.cs:214`, is the only call to `WithCodeSpansReplaced` (Grep found it at :214 and the definition at :261). After the revert, `sha256sum` prints f7dde149…3c9a78, `git hash-object` equals `git rev-parse c271f6d:<path>` (595d3ffc…), and `git status --porcelain` shows no scanner entry.
- **C2** · met: `grep -c 'ScanDoesNotFlagABlockWhoseCodeSpanHoldsBoldMarkers'` on the file prints 0. `git diff -U0 c271f6d` shows one hunk, `@@ -81,21 +80,0 @@`, with no added lines (the `[Fact]`, the method and the trailing blank line). `cmp` of `AuditBoldParityTests.pre.cs:103-121` against working-tree `:82-100` prints identical, so the odd-count fact is byte-identical.
- **C3** · met · injected defect: The saved `inject-post.txt` from the run after the edit shows `Total tests: 10`, 8 passed and 2 failed. The odd-count fact fails at `AuditBoldParityTests.cs(89,0)`, which is its new location, so the run used the edited file. The scanner sha256, blob hash and porcelain checks are the same as under C1.
- **C4** · met: `build-post.txt` prints `0 Warning(s)` and `0 Error(s)`. `test-pre.txt`/`test-post.txt` show 238/1066/150 becoming 238/1065/150 with 0 failed (1454 to 1453). Porcelain lists only the test file and `.sir/sessions/...`. My `perl` count gives crlf=324, cr=324 on the working-tree file and crlf=345, cr=345, lf=345 on `pre.cs`, so there is no lone CR.
- **C5** · applied after approval: the `.sir/backlog.md` row from 20261208-1755-audit-record-sweep that opens "Make the C2 F2 fixture" is removed, and no other backlog line changes.

Under both injections the production fact `NoAmendedBlockInTheAuditRecordHasAParagraphWithAnUnpairedBoldMarker` also failed, flagging `docs/audit/05-tests.md:2163` and `docs/audit/06-cross-cutting.md:851`, real audit blocks whose code spans hold `**`, as the implementer reported. No criterion predicted it and none is contradicted by it.

**Human checks:** none for this session, because the change only removes a test.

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

- **T1** · sir-test-engineer, then sir-reviewer · test · opus / opus · 1 review · 0 rounds · 0 redispatches · uncommitted, committed by `commit-task` on approval

The implementer's agent definition forbids any git command, so it ran none; the orchestrator ran the three git reads its criteria name (`git status --porcelain`, `git diff -U0 c271f6d -- <file>`, and the scanner's porcelain via the full listing) before the review, and the reviewer re-ran them.

Change surface: `git diff --stat HEAD -- src/DungeonMaster.Tests/Docs/AuditBoldParity/AuditBoldParityTests.cs` shows 1 file changed, with 21 deletions. `git status --short` over the same file lists only ` M` and no new file. The full diff is `git diff HEAD -- src/DungeonMaster.Tests/Docs/AuditBoldParity/AuditBoldParityTests.cs`. The work is in the main checkout, on the branch `test/bold-parity-span-fixture`. Under PR mode there is no local merge: GitHub performs the merge after this gate.

## 4. Advisory findings

Correctness risks: 1

- `src/DungeonMaster.Tests/Docs/AuditBoldParity/AuditBoldParityTests.cs:7-11`, `:99`: the fold is sound, checked by reasoning, not by running anything. A backtick is never an asterisk, so no `**` can straddle a span boundary; without replacement the count is the outside count plus the inside count, and with replacement it is the outside count alone, so parity changes only when the inside count is odd. The class summary and the odd-count because-text say nothing that the deletion makes false, and a Grep for the deleted name outside `.sir/**` finds no file.

Test and CI concerns: 1

- `src/DungeonMaster.Tests/Docs/AuditBoldParity/AuditBoldParityTests.cs:103`, `:241`: two other code-span facts cannot fail under this injection (both pass in `inject-pre.txt` and `inject-post.txt`); neither claims to test span removal, and each targets a different defect class, traced by reasoning and not run. `ScanDoesNotFlagABlockWhoseCodeSpanOpensOnOneLineAndClosesOnTheNext` targets per-line span resolution: if `ParagraphBoldMarkerCount` (`BoldParityScanner.cs:208-214`) ran `WithCodeSpansReplaced` per line before joining, the count would be 5 and the fact would fail. `ScanDoesNotFlagABlockWithAnItalicMarkerOnEachSideOfACodeSpan` targets span deletion: if `WithCodeSpansReplaced` dropped spans instead of appending `CodeSpanPlaceholder` (`:297`), the markers would fuse and the fact would fail. No session has demonstrated either injection.
