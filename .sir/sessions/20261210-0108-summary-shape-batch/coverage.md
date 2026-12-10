# Coverage

**Definition of done**

| Item | Covering task | Gate 2 | End state |
|---|---|---|---|
| DoD1 App.Core and Application census NOTFORM=0 | T1 (App.Core), T2 (Application), T5 (`src` census) | covered | met (T1 12/12, T2 13/13, T5 17/17) |
| DoD2 Infrastructure in form outside Migrations; the 4 migration summaries untouched | T2, T5 | covered | met (T2 13/13, T5 17/17) |
| DoD3 Row count `COUNT 0` over App.UnitTests and App.UiTests | T3, T4, T5 | covered | met (T3 15/15, T4 15/15, T5 17/17) |
| DoD4 Every target reads exactly C1 section 3 (shape equals expected) | T1, T2, T3, T4 | covered | met (T1 12/12, T2 13/13, T3 15/15, T4 15/15) |
| DoD5 No other test summary reshaped (SUMBLOCKS and NOTFORM at base) | T3, T4, T5 | covered | met (T3 15/15, T4 15/15, T5 17/17) |
| DoD6 Words unchanged and no non-`///` line changed in all 418 files | T1-T4 (per file), T5 (whole tree) | covered | met (T1 12/12, T2 13/13, T3 15/15, T4 15/15, T5 17/17) |
| DoD7 CR equals LF, LONECR=0, BOM=0 in the 21 files | T1, T2, T3, T4 | covered | met (T1 12/12, T2 13/13, T3 15/15, T4 15/15) |
| DoD8 Tip `src` census equals `census-expected-src.txt` | T5 | covered | met (T5 17/17) |
| DoD9 Row remainder `COUNT 381` (325 Tests, 56 App.Tests) | T5 | covered | met (T5 17/17) |
| DoD10 Debug solution build 0/0 from a fresh compile; App.UiTests build 0/0 | T5 | covered | met (T5 17/17) |
| DoD11 Suites pass: Tests 1065, App.UnitTests 238, App.Tests 152 | T5 | covered | met (T5 17/17) |
| DoD12 Documentation builds clean, with a must-fire control in all five edited projects | T5 | covered | met (T5 17/17) |
| DoD13 Only `///` lines of the 21 owned files change | T5 (criterion 17; the orchestrator runs both git commands before T5's review and hands the outputs to the reviewer, recorded in `reviews/T5.md`) | covered | met (T5 criterion 17) |

**Contract operations**

| Operation | Implementing task | Consuming task | Gate 2 | End state |
|---|---|---|---|---|

None: C1 declares no operation between tasks.

Rules, end state `applied` at Gate 3: C1 P1-P3, S1-S5, W1-W3, and the instruments `summary_shape.py`, `sentence_lines.py` and `doc_diag.py`. Gate 3 end state: `applied`, evidenced by the runs the T1-T5 criteria quote in `reviews/T1.md` to `reviews/T5.md`; no operation row, so no call-site search ran.
