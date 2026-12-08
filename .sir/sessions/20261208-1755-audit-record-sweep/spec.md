# audit-record-sweep

Close the three open `.sir/backlog.md` rows that correct the audit and session record, documentation only: the `00-master-index.md:NNN` citation census, BP over the audit files, and the dated note on `app-core-presentation.cs`.

## Context

- Base: `main` at `e637d34`; worktree `C:/dm-wt/20261208-1755-audit-record-sweep`, branch `docs/audit-record-sweep`.
- The rows, by session and subject:
  - **2026-09-11-measure-then-close-the-test-gaps**: sweep for `00-master-index.md:NNN` citations made stale by later insertions. Gate 1's E1 settled the scope. Only a citation that was wrong when written is corrected, in place, with `[corrected from <old> by 20261208-1755-audit-record-sweep, 2026-12-08]`. Drift is left. The full census closes the row.
  - **20261110-1857-tests-audit-corrections**: run BP over audit files 01-04, classify each flag as a rendering defect or an instrument miss, repair the defective blocks, and carry BP outside `.sir/sessions/`.
  - **20261203-2349-record-correction-notes**: a dated same-line note on `.dir-sdlc/sessions/2026-08-26-settle-the-app-boundaries/contracts/app-core-presentation.cs:35-39`, written byte-level, keeping CRLF and 232 lines.
- Population, measured at `e637d34`: `git grep -o -E "00-master-index\.md:[0-9]+" e637d34 -- docs/audit .dir-sdlc/sessions | wc -l` prints 179 occurrences; the `-n` line form prints 178.
  - `.dir-sdlc/sessions`: 122 occurrences in 63 files.
  - `docs/audit`: 57 occurrences in 5 files.
  - All 68 citing files are CRLF with 0 lone CR (`contracts/C1-files.md`).
- BP at `e637d34`: the row's own `bp.py` flags 9 blocks, three more than the row's six. Two of the row's openers moved: `03:2314` is now `:2369` and `04:1366` is now `:1435`. Three blocks were added since `4d874be`, two by `5a623dd` and one by `9b6ff35`.
  - The architect read 2 of the 9 as instrument misses: a code span that crosses a line break.
  - It read 7 as rendering defects: an unmatched trailing `**` on the closer line (`contracts/C2-bold-parity.md` section 2).

## Definition of done

1. All 179 citations are recorded in the census, each with:
   - its `file:line`;
   - the cited number;
   - its writing commit `W` and reading window;
   - its target and the fragment that locates it;
   - its class: `current`, `drifted` or `wrong-when-written`.
   The census is two LF files in the worktree's `.sir/sessions/20261208-1755-audit-record-sweep/` directory: `census-dir-sdlc.md` (C001-C122) and `census-docs-audit.md` (C123-C179).
2. Every drifted citation names its target's line at `e637d34`, or `not located` with the reason.
3. Every wrong-when-written citation is corrected in place with the E1 note on the same line. Nothing else in its file changes: no line is added or removed, and the line endings, BOM and final-newline state are kept. The proof is the inverse check reproducing the base sha256 in `contracts/C1-base.sha256`.
4. Every citing file with no correction is byte-identical to `e637d34`, checked with `sha256sum -c contracts/C1-base.sha256`.
5. Each of the 9 BP flags at `e637d34` is recorded in `bp-classification.md` beside the census: the block's range, its classification and mechanism, and its repair or `none`.
6. The 7 defective blocks are repaired by deleting the unmatched `**` on their closer lines:
   - in `03-app-shell-and-views.md`: `:450`, `:870`, `:1301`, `:1324`, `:2399`;
   - in `04-app-controls-and-theme.md`: `:1498`, `:1512`.
   BP flags no block at the tip.
7. BP is a committed xunit test in `src/DungeonMaster.Tests/Docs/AuditBoldParity/` over every `docs/audit/*.md` file. Its fixtures prove three things: the instrument-miss shape is not flagged, each defect shape is flagged, and the fix is in the instrument, not an allowlist.
8. `app-core-presentation.cs` line 39 carries the note of `contracts/C3-presentation-note.md` section 2. The file is still 232 CRLF lines, and `grep -o 'note by' | wc -l` prints 2 (E2: both notes share line 39, so `grep -c` prints 1).
9. `dotnet build src/DungeonMaster.sln` prints `0 Warning(s)` and `0 Error(s)`, and `dotnet test src/DungeonMaster.sln --no-build` prints `Failed: 0` for every project.
10. No production `src` file changes: `git diff --name-only e637d34..<tip> -- src` lists only files under `src/DungeonMaster.Tests/Docs/` and `src/DungeonMaster.Tests/README.md`.
11. The three rows above are removed from `.sir/backlog.md` at Gate 3, once their checks pass. Only those three removals, plus whatever Gate 3 itself carries.

## Scope

- T1: the `.dir-sdlc/sessions` half of the census, and its corrections.
- T2: the `docs/audit` half of the census, the BP classification, and the 7 repairs. The two share a task because both write audit files 01, 03 and 04, and ownership must be disjoint.
- T3: the note.
- T4: the committed BP test, after T2.

### Not in scope

- Citation spellings outside the `00-master-index\.md:[0-9]+` predicate, listed in `contracts/C1-citation-census.md` section 1:
  - bare in-file `:NNN` citations;
  - the line-count pair `00-master-index.md 568/568`;
  - the diff stat `00-master-index.md 2 insertions`;
  - register-row prose such as "rows remain at 303/304".
- Citations of the master index under `.sir/` (185 lines, `git grep -n -E "00-master-index\.md:[0-9]+" e637d34 -- .sir | wc -l`). The row names only `docs/audit` and `.dir-sdlc/sessions`.
- Re-anchoring drifted citations, or annotating current or drifted ones (E1). This is enforced by T1's and T2's unchanged-file criteria.
- Edits to `00-master-index.md` or `02-infrastructure.md`. 02's flag is an instrument miss, fixed in the instrument.
- Any assertion-library or xunit-version change. The test discipline names AwesomeAssertions and xUnit v3, while the repository uses FluentAssertions and xunit 2.9.3. The open backlog row from 20261207-1828-test-layer-follow-ups ("settle the assertion library") already owns this.

## Assumptions

| Question | Answer | Rung | Evidence |
|---|---|---|---|
| What is the census population? | `00-master-index\.md:[0-9]+`, with an optional `-N` range suffix, over tracked `docs/audit` and `.dir-sdlc/sessions`: 179 occurrences, 178 lines, 68 files | repo | `git grep -o -E "00-master-index\.md:[0-9]+" e637d34 -- docs/audit .dir-sdlc/sessions \| wc -l` prints 179. The near-miss `grep -rnoE "00-master-index\.md [0-9]+"` prints 2, both outside the predicate |
| Which ref is "when written"? | `W` is the earliest commit whose file holds the occurrence, by `git log -G` with an ordinal, not `git blame`. The citation is judged against every master-index version from its session's start up to `W` | judgment + repo | `contracts/C1-citation-census.md` sections 3.1-3.2. Blame disagreed with `W` on 6 occurrences, all reflows in 01. The 5c records cite the index both at `d33ec23` and after `541f1c7` |
| How is a citation's target decided? | From the citing text; a `MASTER-NNN` id on the line is evidence, not the answer. A citation whose context names nothing is "unanchored" and is classed right when written, so it is never corrected | judgment | C1 section 3.3 |
| What number does a correction use? | The target's line at the first window version that holds it | judgment | C1 section 3.5 |
| How do tasks get git evidence? | The architect froze it as `contracts/C1-citation-evidence.json` (sha256 `705c0f43...`, 179 records). Tasks read only that file and run no git. A target the evidence cannot place is escalated, and the orchestrator measures it | repo (lessons.md:49) | C1 sections 2 and 3.6 |
| Where does the census live? | In the worktree at `.sir/sessions/20261208-1755-audit-record-sweep/`, as LF files carried by the T1 and T2 commits. The orchestrator never creates these files in the main checkout, so closeout's records copy cannot collide with them | orchestrator, repo | Closeout stage copies only main-checkout session files (`closeout.mjs` stage); lessons.md:69 |
| Is BP a test or a script? | A test in `DungeonMaster.Tests` | repo | Precedent: `src/DungeonMaster.Tests/App/XamlIndentation/` and `RepoPaths`. `git ls-tree` at `e637d34` shows no `scripts/` directory |
| How are BP's instrument misses handled? | The instrument is fixed: code spans resolved across line breaks, and a verdict per paragraph. Fixture F3 proves it. There is no allowlist | repo (mechanism measured) | C2 sections 1-2. The row's `bp.py` flags F3 and misses F5 |
| Which files does the BP test cover? | All seven `docs/audit/*.md`; 00, 05 and 06 pass at base | judgment | C2 section 1 |
| Where does the note go, and at which ref? | Appended to line 39, after the 20261203-2349 note, citing `e637d34` | repo | C3. The premise greps print 3 and 5 lines at `e637d34`. The predicted sha256 `063b6f0e...` was reproduced by the orchestrator |
| Which test framework does T4 use? | FluentAssertions 8.9.0 and xunit 2.9.3, as the repository does; this conflicts with the discipline and is left open (Not in scope) | repo | `Directory.Packages.props` |
| How are `Docs/` tests named? | Sentence form, with a README section | repo | `src/DungeonMaster.Tests/README.md`, `App/` scan facts |
| Can tasks build concurrently? | No; `obj/` and `bin/` are shared. Only T4 builds, so nothing needs ordering for the build | repo | Solution layout |
| Which defects are injected, and where? | T4 injects into its own scanner. The T4 reviewer re-appends `**` at `03:450`, a T2-owned file, which is why T4 waits for T2. T1-T3 run their controls only on scratch copies | repo | Manifest T4 criteria |
| Are there renames? | None | - | - |

## Contracts

- [C1-citation-census.md](contracts/C1-citation-census.md): population, `W`, window, target, classes, correction rule, and census format.
- [C1-citation-evidence.json](contracts/C1-citation-evidence.json): frozen git evidence, 179 records.
- [C1-files.md](contracts/C1-files.md): CR, LF and line counts for the 70 files the census may touch.
- [C1-base.sha256](contracts/C1-base.sha256): base hashes for those files, in `sha256sum -c` form.
- [C2-bold-parity.md](contracts/C2-bold-parity.md): BP's definition, the 9 flags classified, the 7 repairs with predicted hashes, and fixtures F1-F7.
- [C3-presentation-note.md](contracts/C3-presentation-note.md): the note's exact text and the predicted bytes.

## Open questions

None.
