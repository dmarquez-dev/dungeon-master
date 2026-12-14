# Coverage

Session 20261214-1937-i1-and-migration-summaries. `Item`, `Covering task` and `Gate 2` written at Gate 2; `End state` at Gate 3. Task criteria are cited as task (criterion numbers), numbered as in the frozen `manifest.json`.

| Item | Covering task | Gate 2 | End state |
|---|---|---|---|
| DoD1. Every `<summary>` under `src` in section 9 form (`src` census `SUMBLOCKS=2154 NOTFORM=0`; Infrastructure census `SUMBLOCKS=27 NOTFORM=0`) | T1 (1), T3 (1, 3) | covered | met (T1 1, T3 1 and 3 met in `reviews/T1.md`, `reviews/T3.md`) |
| DoD2. No I1 line under `src` (`desc_shape.py` I1 0, `i1.awk` 0, committed tip of the 8 files clean) | T1 (3, 4, 5), T2 (1, 3), T3 (4, 5); orchestrator-run T3 (18), after T3 and before its review, output handed to the reviewer and recorded in `reviews/T3.md` | covered | met (T1 3, 4, 5; T2 1, 3; T3 4, 5 and the orchestrator-run 18, reviewer-reproduced in `reviews/T3.md`) |
| DoD3. Every rebuilt element exactly as `C1-targets.md` (six shape and desc diffs against the expected files) | T1 (1, 2, 3, 4), T2 (1, 2) | covered | met (all six criteria met) |
| DoD4. Migration `<para>` blocks move into one new `<remarks>` each, no description-line defect (migration desc `I1=0 DESC=23 DTAB=0 DEND=0 DMID=0`; tag counts) | T1 (4, 10) | covered | met (T1 4 and 10 met) |
| DoD5. Words and code unchanged per file and over all 418 `src` files | T1 (6, 7), T2 (4, 5), T3 (2) | covered | met (all five criteria met) |
| DoD6. CR equals LF, LONECR=0, BOM kept (1 on the migrations, 0 elsewhere); LF per file | T1 (8, 9), T2 (6, 7) | covered | met (all four criteria met) |
| DoD7. Tip census over `src` equals `census-expected-src.txt` | T3 (1) | covered | met (T3 1 met) |
| DoD8. Description-line figures at the tip (`src` desc census equals `desc-census-expected-src.txt`) | T3 (4) | covered | met (T3 4 met) |
| DoD9. `sentence_lines.py count src` prints `COUNT 0`, seeing the migration summaries | T3 (6), T1 (19) | covered | met (T3 6 and T1 19 met) |
| DoD10. Fresh Debug solution build, 0 warnings and 0 errors | T3 (10) | covered | met (T3 10 met) |
| DoD11. Suites pass with totals 1065, 238, 152 | T3 (11, 12, 13) | covered | met (T3 11, 12, 13 met) |
| DoD12. Documentation build `NON1591=0` and its must-fire copy `NON1591=10` | T3 (14, 15) | covered | met (T3 14 and 15 met) |
| DoD13. Session diff: the 8 numstat lines of `numstat-expected.txt` (95 added, 76 deleted), every `-U0` `+`/`-` line a `///` line | Orchestrator-run T3 (16, 17), after T3 and before its review, output handed to the reviewer and recorded in `reviews/T3.md` | covered | met (T3 16 and 17, run by the orchestrator and reviewer-reproduced in `reviews/T3.md`) |

C1 declares no contract operation: every rule and instrument in it is a rule whose end state is `applied` (`.sir/lessons.md` lines 52 and 61). End state at Gate 3: `applied`, evidenced by the criteria runs in `reviews/T1.md` to `reviews/T3.md`.

| Operation | Implementing task | Consuming task | Gate 2 | End state |
|---|---|---|---|---|
