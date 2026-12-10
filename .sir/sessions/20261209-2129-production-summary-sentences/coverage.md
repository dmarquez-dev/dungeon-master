# Coverage

**Definition of done**

| Item | Covering task | Gate 2 | End state |
|---|---|---|---|
| D1 Row count 0 over App.Core, Application and Domain; both instruments' fixtures pass | T1, T2, T3 (per project), T5 (tip) | covered | met (T1 13/13, T2 13/13, T3 13/13, T5 15/15 met) |
| D2 Each of the 34 elements reads exactly its C1 section 3 target (shape equals expected) | T1, T2, T3 | covered | met (T1 13/13, T2 13/13, T3 13/13 met) |
| D3 Words unchanged (DOCW) and no code line changes (CODE, CODEX) | T1, T2, T3, T4 | covered | met (T1 13/13, T2 13/13, T3 13/13, T4 12/12 met) |
| D4 Remark reads exactly C2 section 2, names both entry points, false claim gone | T4 | covered | met (T4 12/12 met) |
| D5 CR equals LF, LONECR=0, BOM=0 in the 23 files | T1, T2, T3, T4 | covered | met (T1 13/13, T2 13/13, T3 13/13, T4 12/12 met) |
| D6 No other file of the four projects changes (census equals expected) | T5 | covered | met (T5 15/15 met) |
| D7 Debug solution build 0/0 from a fresh compile; documentation build clean with must-fire control | T5 | covered | met (T5 15/15 met) |
| D8 Suites pass: Tests 1065, App.UnitTests 238, App.Tests 152 | T5 | covered | met (T5 15/15 met) |
| D9 Exactly the 23 owned paths change; worktree clean before Gate 3 | orchestrator | uncovered: the orchestrator's (tasks have no git), decided at Gate 2 D3. Evidence: `git -C C:/dm-wt/20261209-2129-production-summary-sentences diff --name-only cd50df4 HEAD` and `git -C C:/dm-wt/20261209-2129-production-summary-sentences status --short`, both run after T5, outputs recorded in this cell at Gate 3 | met, orchestrator's own row run at Gate 3 at tip 67a2d34: the diff command printed 23 paths, 11 under src/DungeonMaster.App.Core, 1 src/DungeonMaster.App/MauiProgram.cs, 8 under src/DungeonMaster.Application and 3 under src/DungeonMaster.Domain, equal to the union of T1-T4 `owns` in manifest.json; the status command printed nothing |

**Contract operations**

| Operation | Implementing task | Consuming task | Gate 2 | End state |
|---|---|---|---|---|

None: the contracts declare no operation between tasks.

Rules, end state `applied` at Gate 3: C1 S1-S5 and its instruments `summary_shape.py`, `sentence_lines.py`, `doc_diag.py`; C2 R1-R3.

End state at Gate 3: `applied`. C1 S1-S5 were applied by T1-T3 and C2 R1-R3 by T4, as their reviewed criteria record. The three instruments were applied in the runs those criteria quote (reviews/T1.md to reviews/T5.md).
