# Coverage

**Definition of done**

| Item | Covering task | Gate 2 | End state |
|---|---|---|---|
| DoD1 App.UnitTests census `SUMBLOCKS=116 NOTFORM=0` | T1 (c1, c2), T3 (c1) | covered | met (T1 16/16, T3 15/15) |
| DoD2 App.UiTests census `SUMBLOCKS=101 NOTFORM=0` | T2 (c1, c2), T3 (c1) | covered | met (T2 13/13, T3 15/15) |
| DoD3 Every target reads exactly C1 section 3 (shape equals expected) | T1 (c3), T2 (c3) | covered | met (T1 16/16, T2 13/13) |
| DoD4 The 3 `<para>` blocks move into new `<remarks>` (D7) | T1 (c8, c16) | covered | met (T1 16/16) |
| DoD5 The split compound joins with no space (D8) | T1 (c9, c15) | covered | met (T1 16/16) |
| DoD6 Words unchanged and no non-`///` line changed in all 418 files | T1 (c4, c5), T2 (c4, c5), T3 (c2) | covered | met (T1 16/16, T2 13/13, T3 15/15) |
| DoD7 CR equals LF, LONECR=0, BOM=0 and the LF deltas in the 19 files | T1 (c6, c7), T2 (c6, c7) | covered | met (T1 16/16, T2 13/13) |
| DoD8 Tip `src` census equals `census-expected-src.txt` | T3 (c1) | covered | met (T3 15/15) |
| DoD9 Gate 3 figures: DungeonMaster.Tests 345/55, App.Tests 133/30 | T3 (c3, c4) | covered | met (T3 15/15) |
| DoD10 Fresh Debug solution build 0/0; App.UiTests build 0/0 | T3 (c6, c10) | covered | met (T3 15/15) |
| DoD11 Suites pass: Tests 1065, App.UnitTests 238, App.Tests 152 | T3 (c7, c8, c9) | covered | met (T3 15/15) |
| DoD12 Documentation builds clean, with a must-fire control in both edited projects | T3 (c11-c14) | covered | met (T3 15/15) |
| DoD13 Only `///` lines of the 19 owned files change | T3 (c15; the orchestrator runs both git commands after T3 and before its review, hands the outputs to the reviewer, and they are recorded in `reviews/T3.md`) | covered | met (T3 criterion 15, reviewer-reproduced in `reviews/T3.md`) |

**Contract operations**

| Operation | Implementing task | Consuming task | Gate 2 | End state |
|---|---|---|---|---|

None: C1 declares no operation between tasks.

Rules, end state `applied` at Gate 3: C1 R1-R8 and W1, and the instruments `summary_shape.py` and `doc_diag.py`, evidenced by the runs the T1-T3 criteria quote in `reviews/T1.md` to `reviews/T3.md`. Gate 3 end state: `applied`; no operation row, so no call-site search ran.
