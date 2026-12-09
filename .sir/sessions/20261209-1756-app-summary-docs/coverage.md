# Coverage

| Item | Covering task | Gate 2 | End state |
|---|---|---|---|
| 1. Row's count is 0 over src/DungeonMaster.App, with both controls | T7 (census TOTAL, selftest); T1-T5 (NOTFORM=0 per file) | covered | met: T7 8/8 met (reviews/T7.md criteria 1-2: census `NOTFORM=0`, `SELFTEST PASS=29 FAIL=0`); T1 11/11, T2-T5 10/10 each |
| 2. No non-`///` line changes apart from the wrapped declaration | T1-T6 (CODE, CODEX per file); T7 (all 79 App lines equal C1 section 6); orchestrator for paths outside the owned set | covered; orchestrator part at Gate 3 from `git -C C:/dm-wt/20261209-1756-app-summary-docs diff --name-only 14c8570 HEAD -- src` (exactly the 43 owned paths) and `git -C C:/dm-wt/20261209-1756-app-summary-docs diff --minimal 14c8570 HEAD -- src \| grep -E '^[-+]' \| grep -vE '^(\+\+\+\|---) ' \| grep -vE '^[-+][[:space:]]*///'` (exactly 4 lines: the `-` declaration and its three `+` lines; control at Gate 2 by `git diff --no-index` on the predicted copies printed 4 for ObjectPackRegistry.cs and 0 for DmTheme.cs, whose doc-only diff has 109 changed lines), recorded in this cell | met: T1 11/11, T2-T5 10/10 each, T6 6/6, T7 8/8; orchestrator part at Gate 3 (`d3622d9`): the `--name-only` listing printed 43 paths, and `diff --strip-trailing-cr` against the 43 `owns` paths from `manifest.json` exited 0; the `--minimal` predicate printed exactly 4 lines, the `-` LoadPackAsync declaration and its three `+` lines, which are its must-match case |
| 3. Solution builds with 0 warnings | T7 (S-BUILD) | covered | met: T7 8/8 met |
| 4. Every suite passes with unchanged totals | T7 (S-TEST: 238, 1065, 150) | covered | met: T7 8/8 met |
| 5. MapEditorState carries the 18 mapping sentences, citing no session path | T6 | covered | met: T6 6/6 met |
| 6. Both backlog rows removed at Gate 3 | orchestrator | orchestrator; evidence at Gate 3: `git diff` of `.sir/backlog.md` in the records commit shows the two rows (20261208-2034-app-param-docs, 2026-08-27-give-the-editor-a-seam) removed, recorded in this cell | met (applied after approval): `grep -c` for the two rows' opening `<date> <id>` prints 0 in the edited `.sir/backlog.md` and 2 at `HEAD` (`14c8570`), the control; `git diff --stat` shows 1 insertion (the D2 row appended) and 2 deletions |

| Operation | Implementing task | Consuming task | Gate 2 | End state |
|---|---|---|---|---|
| C1 section 1 rules R1-R8 (rule) | T1-T6 | T1-T5; T6 applies R1 to its new lines | rule, predicted `applied` | applied, confirmed: by T1-T5's 145 re-broken elements (each task's criterion 1, NOTFORM=0) and T6's added lines (criterion 2) |
| C1 section 2 LoadPackAsync declaration (rule) | T1 | T1 | rule, predicted `applied` | applied, confirmed: by T1 (criterion 5, `ObjectPackRegistry.cs` lines 26-29 at `f0c36db`) |
| C1 section 3 MapEditorState mapping (rule) | T6 | T6 | rule, predicted `applied` | applied, confirmed: by T6 (criterion 1, 18 sentences) |
| `summary_shape.py` (session instrument, never committed) | | T1-T7 | rule, predicted `applied` | applied, confirmed: by the runs every task's criteria quote |
| `doc_diag.py` (session instrument, never committed) | | T7 | rule, predicted `applied` | applied, confirmed: by T7's runs (criteria 5-6) |
