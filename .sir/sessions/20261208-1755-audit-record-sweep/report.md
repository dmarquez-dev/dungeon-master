sir-sdlc 1.0.62 — Gate 3 report — 20261208-1755-audit-record-sweep

**Decisions needed:** none blocking — all four escalations were resolved during the session with no deferred action; Gate 3 asks a disposition on 5 findings in section 4.

## 2. Acceptance criteria

- **T1** · architecture · 14 criteria · 14 met
- **T2** · architecture · 22 criteria · 22 met
- **T3** · architecture · 7 criteria · 7 met
- **T4** · test · 23 criteria · 23 met

12 criteria rest on a demonstration, rendered as 11 rows (T2-5 and T2-6 share one):

- **T1-5** · met · reviewer-reproduced; the implementer also showed an injected defect: the reviewer's own `T1-review/rcheck.py` printed `criterion 5: 122 rows checked, 0 mismatches []`. Its perturbed copy (C005 window, C072 right-at, C044 fragment) printed 2 mismatches and 1 unresolved.
- **T1-6** · met · reviewer-reproduced: `121 rows checked, 1 unanchored ['C023'], 0 unresolved []`.
- **T1-9** · met · reviewer-reproduced: the reviewer's own `T1-review/inverse.py` reproduced the C1-base.sha256 hash for all 5 corrected files, and its one-byte must-fail control printed MISMATCH for every file. The writes were byte-level (`patch.py`, `wb`, argv paths).
- **T2-5, T2-6** · met · reviewer-reproduced: the reviewer's own `T2-review/check5.py` printed `rows checked 57 mismatches 0`. Its must-fail control (C125 W, C178 right-at, C160 fragment) reported all 3 defects; the same script printed `unanchored 0 unresolved 0`, and the injected C160 fragment came back unresolved.
- **T2-19** · met · reviewer-reproduced: bp.py hash `54522a2e...5168f`. After the repairs it prints odd 0 for 00, 03, 04, 05 and 06, and odd 1 for 01 (2270-2394) and for 02 (159-261); the base copies of 03 and 04 print odd 5 and odd 2.
- **T2-20** · met · reviewer-reproduced, on the substitution reading of C2 section 1, the reading amendment A2 later wrote into C2: the reviewer's own `T2-review/rbp.py` gives block counts 14/25/9/16/15/51/5. Before the repairs it flags exactly #3-#9, each by the paragraph C2 names; after them it flags 0. Fixtures F1, F4, F5 and F7 are flagged and F2, F3 and F6 are not.
- **T3-5** · met · reviewer-reproduced: the implementer's `t3_note.py check` printed CHECK PASS, and its one-byte control on line 10 printed CONTROL FAIL. The reviewer's own `T3-review/verify.py` turned the e637d34 blob (LF) into CRLF and got `318dd0f2...8549` (14213 bytes). Base head, the 666-byte C3 note and base tail together equal the target exactly. Both of the reviewer's must-fail controls failed as required.
- **T4-12** · met · amended (A2 added fixture F8) · injected defect: F8 (:262-280) is ``body *`a`*.]`` and is not flagged. The implementer's injection 3 at BoldParityScanner.cs:297 (placeholder changed to `string.Empty`) failed F8, and the revert read back `f7dde149...c9a78`.
- **T4-14** · met · injected defect: injection 1 at :214 restored per-line span removal and failed F3 plus the production fact, naming `01:2270` and `02:159` (the two instrument misses). No other fixture fact failed, and the read-back was `f7dde149...c9a78`.
- **T4-15** · met · injected defect: injection 2 at :192-193 (one parity per block) failed only F5, and the read-back was `f7dde149...c9a78`.
- **T4-16** · met · reviewer-reproduced: `inject450.py` appended `**` to 03:450 byte-level, keeping the CR. The filtered run printed `Failed: 1, Passed: 10`, and only the production fact failed, naming `...\docs\audit\03-app-shell-and-views.md:411`. sha256 was `8823efe9...395d` before, `347f793a...` injected, and `8823efe913d29991b361c983bce1f66125b1a908ea8873422137d855ab20395d` after the revert, read on its own.

Criteria an amendment changed, not tagged above:

- **T3-2** · met · amended (A1: `grep -c` became `grep -o 'note by' <file> | wc -l`): `grep -o 'note by' <target> | wc -l` printed 2.
- **T4-4** · met · amended (A2: at least 9 facts and cases, was 8): the reviewer's filtered run printed `Passed!  - Failed: 0, Passed: 11, ... Total: 11`.

Every criterion's verdict and evidence: `.sir/sessions/20261208-1755-audit-record-sweep/reviews/T1.md`, `T2.md`, `T3.md` and `T4.md`.

**Coverage, as mapped at Gate 2, amended where an amendment changed a contract, and checked at Gate 3:** DoD1-DoD9 met through their covering tasks (T1 14/14, T2 22/22, T3 7/7, T4 23/23). The two rows uncovered at Gate 2, owned by the orchestrator by Gate 2 D1:

- **DoD10** No production `src` change · met: `git diff --name-only e637d34..docs/audit-record-sweep -- src` at tip `a04686a` printed exactly the three `src/DungeonMaster.Tests/Docs/AuditBoldParity/` files and `src/DungeonMaster.Tests/README.md`.
- **DoD11** The three rows removed from `.sir/backlog.md` · applied after approval: its evidence is the backlog edit approval triggers.

All seven contract rows declare rules or data, not callable operations, and all are applied, each prediction confirmed; C2 section 4 (A2, fixture F8) and C3 section 3 (A1) are amended rows.

**Limits:** none — every verification command ran in the worktree.

**Human checks:** this session asks none (Gate 1 listed none). Open in `.sir/backlog.md`, each made against the main checkout after the merge:

- **Visual Studio build and F5** (asked by 20261103-2239-app-follow-ups): 1. open `src/DungeonMaster.sln` in Visual Studio and build the solution; 2. with `DungeonMaster.App` as the startup project and no target framework chosen by hand, press F5. Pass: no MSB3270 error, and F5 opens the app window. Fail: an MSB3270 error, or a message that a library project cannot be started.
- **Floor-name column width in DIU** (asked by 2026-09-16-floor-sidebar-keyboard-route): 1. `dotnet build src/DungeonMaster.App/DungeonMaster.App.csproj -f net10.0-windows10.0.19041.0 -c Debug`, then launch `src/DungeonMaster.App/bin/Debug/net10.0-windows10.0.19041.0/win-x64/DungeonMaster.App.exe`; 2. open a dungeon whose sidebar shows a floor name ending in an ellipsis; 3. read the `FloorNameLabel`'s pixel width with Accessibility Insights or Inspect; 4. divide it by the display scale under Settings > System > Display. Pass: the DIU width, the scale, the floor name and its visible text are recorded.
- **UI stalls profiled in Release** (asked by 2026-09-18-drawsessionresult-none-rejection): 1. build the App with `-c Release` and launch its exe under `src/DungeonMaster.App/bin/Release/`; 2. with a profiler attached, close a polygon with the Draw tool; 3. rename a floor in its notebook and close it, timing the save and the close apart. Pass: each of the three actions has a Release duration recorded, with the tool that measured it.

## 3. What ran

- **T1** · sir-architect, then sir-reviewer · architecture · opus / opus · 1 review · 0 rounds · 0 redispatches · 2a12399
- **T2** · sir-architect, then sir-reviewer · architecture · opus / opus · 1 review · 0 rounds · 0 redispatches · fc5fde0
- **T3** · sir-architect, then sir-reviewer · architecture · opus / opus · 1 review · 0 rounds · 0 redispatches · 089fcc2
- **T4** · sir-test-engineer, then sir-reviewer · test · opus / opus · 1 review · 0 rounds · 0 redispatches · a04686a

Also dispatched: sir-architect (decomposition, opus) and sir-git (init-session, commit-T1, amend-message-T1, commit-T2, commit-T3, commit-T4, haiku). T1's commit `27ba878` was re-made as `2a12399` with its message rewrapped and its tree unchanged.

Amendments: 2.

- **A1** (authorised by E2) · `manifest.json` T3 criterion 2 and C3 section 3: `grep -c 'note by'` prints 2 became `grep -o 'note by' | wc -l` prints 2, since both notes share line 39.
- **A2** (authorised by E3) · `contracts/C2-bold-parity.md` section 1 and section 4, and `manifest.json` T4: code spans removed became each code span replaced by one non-* character; fixture F8 (the `05-tests.md:264` shape, not flagged) added; at least 9 facts and cases.

Change surface: `e637d34..a04686a` (merge-base of `main` and `docs/audit-record-sweep` to the branch tip), 4 commits, 15 files changed, 1126 insertions, 14 deletions. The full diff is `git diff e637d34..a04686a`. Under PR mode GitHub performs the merge after this gate, so there is no local merged tree to compare.

## 4. Advisory findings

Contract gaps: 2

- `src/DungeonMaster.Tests/Docs/AuditBoldParity/AuditBoldParityTests.cs:87` (C2 section 4's F2, `contracts/C2-bold-parity.md:103`): F2's text holds an even count of `**` even when code spans are ignored, so F2 does not show that span handling works; F2b (:103-121) counts 7 when spans are ignored, but was shown able to fail only by reasoning, not by an injection (T4 A1, T2 A2). Re-measured at Gate 3: C2:103 holds that F2 text.
- `contracts/C1-citation-census.md:156`: C1 section 4.3's locator `^. NNN . MASTER-NNN ` cannot match two-digit ranks such as `| 79 |`; the census uses the rank as printed and says so in its header, and no drifted row criterion 8 binds is a register row (T2 A3). Re-measured at Gate 3: `grep -c '^. 079 . MASTER-079 '` over `docs/audit/00-master-index.md` prints 0, and line 267 reads `| 79 | MASTER-079 |`.

Correctness risks: 1

- `.dir-sdlc/sessions/2026-08-28-the-control-kit/state.json:274`: census row C023 is the closest call; it is unanchored under C1 section 3.3, while its sibling C022 at :217 cites :419 for the MASTER-039 precedent, and had C023 been anchored to that precedent it would be wrong-when-written (419 @ f5bee10); under E1 it stays uncorrected (T1 A2).

Session conduct: 2

- T1 implementer: from criterion 8 on, its report numbers criteria differently from the manifest (its 8 merges manifest 8 and 9, and its 14 is not a manifest criterion); `reviews/T1.md` keys on the manifest numbering (T1 A1).
- T1 implementer: twice ran `cd <scratch> && python - <<EOF`, inside its own scratch only; the deliverable is unaffected (T1 A3).

## 5. Metrics

- userInteractions: 4 (Gate 1 with E1 inside it, Gate 2, the batched E2-E4 escalation, and this Gate 3, which also carries the closeout question)
- escalationsRaised: 4
- reviewRounds: 0
