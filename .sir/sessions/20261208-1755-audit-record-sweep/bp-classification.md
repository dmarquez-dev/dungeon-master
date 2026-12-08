# BP flags at `e637d34`, classified -- the nine flags of C2 section 2

Backlog row answered: 20261110-1857-tests-audit-corrections, classify the AMENDED blocks BP flags in the other audit
files and repair the defective ones. Written by task T2 of session 20261208-1755-audit-record-sweep. Line numbers are
at `e637d34` unless a ref is named; the `at 4d874be` column is taken from C2 section 2 (this task has no git). Each
mechanism below was stated after reading the whole block, AMENDED text included (lessons.md:47), from a pristine copy
of the base file; every reading agrees with C2 section 2.

Instruments: the row's own `bp.py` (sha256 `54522a2ef868ceb0e508a0005fc65b988f63076e6054a9d6d6a9bde25f35168f`) flags
all nine at base; BP as defined in C2 section 1, implemented in this task's scratch (`bp_c2.py`), flags exactly #3-#9
at base (each by the one odd paragraph named below) and none after the repairs.

| # | block at e637d34 | at 4d874be | classification | mechanism, read by eye | repair |
| --- | --- | --- | --- | --- | --- |
| 1 | `01-domain-application.md:2270-2394` | `:2270` | instrument miss | the code span opened by the backtick before `:12, :37, :40, :49, :52,` on `:2314` closes after `:55` on `:2315`; `bp.py` removes spans line by line, so on `:2315` the stray closing backtick pairs with the opening backtick of `<param>` and the `**` after `:55` is deleted with that false span: paragraph `:2312-2321` counts 9 line by line and 10 across the break, so `bp.py`'s block total is odd (103). With spans resolved across the line break every paragraph is even; the block closes `unchanged.**]**`, the last paragraph holding exactly that one pair. | none |
| 2 | `02-infrastructure.md:159-261` | `:159` | instrument miss | same mechanism: the span opened by the backtick before `grep -c` at the end of `:211` closes after `'MaximumLength(100)'` on `:212`; per-line removal on `:212` pairs the stray closing backtick with the one before `Name` and deletes the three `**` between them (both markers of `6 of 6` and the opener of `every one guards a ...`): paragraph `:208-221` counts 23 line by line and 26 across the break, so `bp.py`'s block total is odd (83). Every paragraph is even once spans are resolved across the break. The block closes with a plain `]` at `:261`, which the definition accepts. | none |
| 3 | `03-app-shell-and-views.md:411-450` | `:411` | rendering defect | paragraphs `:411-414` (opener, 2), `:426-434` (2) and `:436-443` (2) are even; the last paragraph `:445-450` holds no bold at all and ends `unchanged.]**`, so its one `**` is unmatched and renders literally | delete the final `**` of `:450`, which now ends `unchanged.]` |
| 4 | `03-app-shell-and-views.md:840-870` | `:840` | rendering defect | as #3: `:840-843` (2), `:845-857` (2), `:859-862` (2) even; the last paragraph `:864-870` has no bold and ends `unchanged.]**`, one unmatched `**` | delete the final `**` of `:870`, which now ends `unchanged.]` |
| 5 | `03-app-shell-and-views.md:1278-1301` | (added by `5a623dd`) | rendering defect | one paragraph of 13 `**`: six bold pairs (the opener, `The cause is ...`, `The corrected predicate ...`, `12 sites across 6 files`, `It is validated ...`, `No other wording above is changed.`), the last closed by the `**` after `changed.`; the final `**` after `]` on `:1301` is unmatched (the TEST-029 shape) | delete the final `**` of `:1301`, which now ends `changed.**]` |
| 6 | `03-app-shell-and-views.md:1303-1324` | (added by `5a623dd`) | rendering defect | as #5: one paragraph of 13 `**`, six pairs (the opener, `Indentation, rule ...`, `Sentence breaks, rule ...`, `31`, `An undocumented member, rule ...`, `Nothing above is deleted.`); the final `**` after `]` on `:1324` is unmatched | delete the final `**` of `:1324`, which now ends `deleted.**]` |
| 7 | `03-app-shell-and-views.md:2369-2399` | `:2314` | rendering defect | as #3: `:2369-2372` (2) even, `:2374-2386` none; the last paragraph `:2388-2399` holds no bold and ends with a code span then `.]**`, one unmatched `**` | delete the final `**` of `:2399`, which now ends with the code span then `.]` |
| 8 | `04-app-controls-and-theme.md:1435-1498` | `:1366` | rendering defect | as #5: the last paragraph `:1489-1498` holds 11 `**`, five pairs (`14`, `That figure is an UPPER BOUND ...`, `THE EXACT GENUINE FIGURE ...`, `only SetAreaEditing ...`, `effort is corrected from S to XS.`); the final `**` after `]` on `:1498` is unmatched. Earlier paragraphs are even. | delete the final `**` of `:1498`, which now ends `.**]` |
| 9 | `04-app-controls-and-theme.md:1500-1512` | (added by `9b6ff35`) | rendering defect | as #5: one paragraph of 17 `**`, eight pairs (the opener, `14`, `58`, `62`, `75`, `75`, `14`, `Nothing above is deleted.`); the final `**` after `]` on `:1512` is unmatched | delete the final `**` of `:1512`, which now ends `deleted.**]` |

Counts: instrument miss 2 (`grep -c -E '^\| [1-9] \|.*\| instrument miss \|' <this file>`), rendering defect 7
(`grep -c -E '^\| [1-9] \|.*\| rendering defect \|' <this file>`); both patterns are anchored to a table row, so
this line, which quotes them, is not counted.

Repairs: seven, each the deletion of the two bytes `**` at the end of the closer line and nothing else, by a
byte-level script in the task's scratch (`repair_bp.py`), with no line added or removed. With no census correction in
either file, the repaired files' sha256 equal C2 section 3's predictions: `03-app-shell-and-views.md`
`8823efe913d29991b361c983bce1f66125b1a908ea8873422137d855ab20395d`, `04-app-controls-and-theme.md`
`198929934498f8894dce022a196c00fe8cbd8c629f826da9f6f2434f947f08a0`.

Note for the committed scanner: C2 section 1 says code spans are "removed". Deleting a span outright fuses an italic
`*` on each side into a fake `**`, and does so at `05-tests.md:264` (an italic around a code span), which then flags
`05-tests.md:262-284`. Replacing each span with one non-asterisk placeholder, as `bp.py` does with `C`, gives the
verdicts C2 section 2 states; this task's scratch BP does that.
