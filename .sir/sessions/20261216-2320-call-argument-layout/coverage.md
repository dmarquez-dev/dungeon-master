# Coverage

<!-- Definition of done: one row per spec.md item. `Item`, `Covering task`, and
     `Gate 2` are written at Gate 2; `End state` is written at Gate 3. -->

| Item | Covering task | Gate 2 | End state |
|---|---|---|---|
| DoD1 T1 production files (5) in form, +13 lines | T1 criteria 1-10 | covered | met (T1 10/10, reviews/T1.md) |
| DoD2 T2 files (6) in form, +246 lines | T2 criteria 1-10 | covered | met (T2 10/10, reviews/T2.md) |
| DoD3 T3 files (4) in form, +280 lines | T3 criteria 1-10 | covered | met (T3 10/10, reviews/T3.md) |
| DoD4 T4 files (9) in form, +343 lines | T4 criteria 1-10 | covered | met (T4 10/10, reviews/T4.md) |
| DoD5 T5 files (16) in form, +274 lines | T5 criteria 1-10 | covered | met (T5 10/10, reviews/T5.md) |
| DoD6 T6 files (11) in form, +401 lines | T6 criteria 1-10 | covered | met (T6 10/10, reviews/T6.md) |
| DoD7 T7 files (15) in form, +113 lines | T7 criteria 1-10 | covered | met (T7 10/10, reviews/T7.md) |
| DoD8 T8 files (12) in form, +220 lines | T8 criteria 1-10 | covered | met (T8 10/10, reviews/T8.md) |
| DoD9 T9 files (5) in form, +229 lines | T9 criteria 1-10 | covered | met (T9 10/10, reviews/T9.md) |
| DoD10 T10 files (5) in form, +334 lines | T10 criteria 1-10 | covered | met (T10 10/10, reviews/T10.md) |
| DoD11 T11 files (3) in form, +422 lines | T11 criteria 1-10 | covered | met (T11 10/10, reviews/T11.md) |
| DoD12 T12 files (13) in form, +226 lines | T12 criteria 1-10 | covered | met (T12 10/10, reviews/T12.md) |
| DoD13 T13 files (15) in form, +179 lines | T13 criteria 1-10 | covered | met (T13 10/10, reviews/T13.md) |
| DoD14 T14 files (3) in form, +295 lines | T14 criteria 1-10 | covered | met (T14 10/10, reviews/T14.md) |
| DoD15 T15 files (9) in form, +221 lines | T15 criteria 1-10 | covered | met (T15 10/10, reviews/T15.md) |
| DoD16 T16 files (6) in form, +223 lines | T16 criteria 1-10 | covered | met (T16 10/10, reviews/T16.md) |
| DoD17 T17 files (10) in form, +146 lines | T17 criteria 1-10 | covered | met (T17 10/10, reviews/T17.md) |
| DoD18 Every changed line is a listed site laid out per C1 section 1, blanks only at `B1` entries | T1-T17 criteria 9, 10 | covered | met (T1-T17 criteria 9, 10 met) |
| DoD19 No token changes in the 409 files | T1-T17 criterion 5; T18 criterion 8 | covered | met (T1-T17 criterion 5 met; T18 criterion 8 met) |
| DoD20 Bytes kept in the 409 files (`fcheck-tip-expected.txt`) | T1-T17 criterion 6; T18 criterion 9 | covered | met (T1-T17 criterion 6 met; T18 criterion 9 met) |
| DoD21 Tip TWOARG2 prints exactly the 122 kept lines (K2-K5) | T1-T17 criterion 4; T18 criterion 7 | covered (K4 kept, Gate 2 D1) | met (T1-T17 criterion 4 met; T18 criterion 7 met) |
| DoD22 Tip partwrap and wrapind print nothing | T1-T17 criteria 7, 8; T18 criteria 10, 11 | covered | met (T1-T17 criteria 7, 8 met; T18 criteria 10, 11 met) |
| DoD23 The instruments can fail (controls; pre-edit CHECK lines) | T1-T17 criteria 2, 3; T18 criterion 6 | covered | met (T1-T17 criteria 2, 3 met; T18 criterion 6 met) |
| DoD24 No app lock; fresh solution build 0/0 | T18 criteria 1, 2 | covered | met (T18 criteria 1, 2 met) |
| DoD25 App.UiTests builds 0/0; Appium suite not run | T18 criterion 3 | covered | met (T18 criterion 3 met) |
| DoD26 Suites 238, 1065, 152 | T18 criterion 4 | covered | met (T18 criterion 4 met) |
| DoD27 Population still the 409 files | T18 criterion 5 | covered | met (T18 criterion 5 met) |
| DoD28 Only the 147 files change, each in its own task's commit (git) | orchestrator | uncovered: no task runs git; the orchestrator's (Gate 2 D2). After T18 and before T18's review it runs, in the worktree, `git diff --name-only a46cfdf HEAD -- src` (sorted, must equal the sorted 147 lines of `files-T1.txt` to `files-T17.txt`) and, per task commit, `git show --name-only --format= <commit>` (must equal that task's list); recorded in `reviews/T18.md` and the Gate 3 report | met, the orchestrator's own row: `dod28.js` before T18's review printed `DOD28 PASS` (17 commits, each one's files equal to its `files-T<n>.txt`, union 147, none outside the lists, no file in two commits; must-fail control with T2's commit swapped for T1's printed `DOD28 FAIL`), recorded in reviews/T18.md; re-run at Gate 3 in the worktree at `0b43e9a`: `git diff --name-only a46cfdf HEAD -- src` sorted against the sorted union of `files-T1.txt` to `files-T17.txt` printed nothing (`diff-exit=0`, 147 lines each), control holding only T1's and T3's lists printed 138 differing paths |
| DoD29 Gate 3 removes the test-project row and trims the production-layout row to part (3) | orchestrator | uncovered: the Gate 3 backlog edit is the orchestrator's (Gate 2 D2, discussion D11). Before editing it greps `.sir/backlog.md` for rows borrowing either row's terms by position or subject; it checks CRLF and lone CR before and after; recorded in `report.md` | met, applied after approval: Gate 3's backlog edit removed the row and trimmed the other (`git diff --stat -- .sir/backlog.md` 3 insertions, 2 deletions; CR=LF=CRLF 42 before, 43 after, 0 lone CR; no other row borrowed either row's terms by position or subject). Before it: the test-project row (2026-12-08 20261207-1958-test-hygiene-follow-ups) is removed and the production-layout row (2026-12-16 20261216-1848-production-call-arguments) trimmed to part (3) in Gate 3's backlog edit; parts (1) and (2) are T1's (reviews/T1.md criteria 7-9) and the test-project work is T2-T17's, TWOARG2 at the tip printing only the 122 kept lines (T18 criterion 7) |
| DoD30 Gate 3 backlog row: dm-conventions section 3 to exempt attribute argument lists | orchestrator | uncovered: the orchestrator's (Gate 2 D2), since D1 kept K4; the row names the 94 kept lines (C1 section 1.5) and the 5 wrapped ones; recorded in `report.md` | met, applied after approval: Gate 3's backlog edit appended the row under `## Appended at Gate 3`, its predicate stored with its backslashes intact. Before it: the row is appended in Gate 3's backlog edit; at `0b43e9a` `git grep -h -E '^\s*\[(InlineData\|GeneratedRegex)\(.*,.*\)\]' 0b43e9a -- src` prints 94 lines (13 files with `-l`, 3 of them `[GeneratedRegex(`), equal to the 91 `[InlineData(` and 3 `[GeneratedRegex(` lines of `twoarg2-tip-expected.txt`; the 5 wrapped lists sit at `MutationOutcomeExtensionsTests.cs:26`, `:30`, `:34` and `MauiHostFixture.cs:153`, `:224` at `0b43e9a` (`:147`, `:218` at `a46cfdf`), each read with `git grep -n` |
| DoD31 K1-K5 recorded with file, base line and reason | orchestrator | uncovered: the record is spec.md's Scope itself (Gate 2 D2); Gate 3 fills this row from spec.md and T18 criterion 7 | met: spec.md Scope lines 47-53 name K1-K5 with file, base lines and reason; T18 criterion 7 met (tip TWOARG2 equals the 122 kept lines as a multiset, `GOT=122 WANT=122 MISMATCH_KEYS=0`) |

<!-- Contract operations: one row per declared contract operation. `Operation`,
     `Consuming task`, and `Gate 2` are written at Gate 2; `Implementing task`
     and `End state` are written at Gate 3. C1 declares no code operation: every
     row is an instrument, a rule or a data file in this session's contracts, with
     no repository call site, so each is a rule whose predicted end state is
     `applied`, evidenced by the runs its criteria quote (.sir/lessons.md lines
     52 and 61). -->

| Operation | Implementing task | Consuming task | Gate 2 | End state |
|---|---|---|---|---|
| `twoarg2.pl` (C1 section 2) | none: defined in C1, frozen at Gate 2 | T1-T18 | covered; predicted applied | applied (T1-T17 criterion 4, T18 criterion 7); prediction confirmed |
| `ctok.pl hash` (C1 section 4) | none: defined in C1, frozen at Gate 2 | T1-T18 | covered; predicted applied | applied (T1-T17 criterion 5, T18 criterion 8); prediction confirmed |
| `ctok.pl partwrap` and `wrapind`, corrected (C1 sections 4.0-4.3) | none: defined in C1, frozen at Gate 2 | T1-T18 | covered; predicted applied | applied (T1-T17 criteria 7, 8, T18 criteria 10, 11); prediction confirmed |
| `fcheck.pl` (C1 section 5) | none: defined in C1, frozen at Gate 2 | T1-T18 | covered; predicted applied | applied (T1-T17 criterion 6, T18 criterion 9); prediction confirmed |
| `snap.pl` (C1 section 6) | none: defined in C1, frozen at Gate 2 | T1-T17 | covered; predicted applied | applied (T1-T17 criterion 3, the pre-edit snapshot); prediction confirmed |
| `prove.pl` (C1 section 6) | none: defined in C1, frozen at Gate 2 | T1-T18 | covered; predicted applied | applied (T1-T17 criteria 3, 4, T18 criteria 7-11); prediction confirmed |
| `controls.pl`, fixtures held as bytes (C1 section 7) | none: defined in C1, frozen at Gate 2 | T1-T18 | covered; predicted applied | applied (T1-T17 criterion 2, T18 criterion 6); prediction confirmed |
| L1, L2, L3, R-TAIL (C1 section 1.1) | none: rule in C1, frozen at Gate 2 | T2-T17 | covered; predicted applied | applied (T2-T17 criterion 9); prediction confirmed |
| R-ARROW (C1 section 1.1) | none: rule in C1, frozen at Gate 2 | T2, T4, T6-T11, T14, T15, T17 | covered; predicted applied | applied (criterion 9 of each consuming task); prediction confirmed |
| R-COLL (C1 section 1.2) | none: rule in C1, frozen at Gate 2 | T3, T10 | covered; predicted applied | applied (T3, T10 criterion 9); prediction confirmed |
| R-INIT (C1 section 1.2) | none: rule in C1, frozen at Gate 2 | T4, T11 | covered; predicted applied | applied (T4, T11 criterion 9); prediction confirmed |
| R-REWRAP (C1 section 1.3) | none: rule in C1, frozen at Gate 2 | T1, T2, T5-T8 | covered; predicted applied | applied (criterion 9 of each consuming task); prediction confirmed |
| R-ARROWIND (C1 section 1.3) | none: rule in C1, frozen at Gate 2 | T1, T3, T7, T8, T11, T14, T17 | covered; predicted applied | applied (criterion 9 of each consuming task); prediction confirmed |
| B1 (C1 section 1.4) | none: rule in C1, frozen at Gate 2 | T2-T6, T9-T17 | covered; predicted applied | applied (criterion 10 of each consuming task); prediction confirmed |
| K2-K5 kept lines (C1 section 1.5) | none: rule in C1, frozen at Gate 2 | T3, T5, T7-T11, T15, T17, T18 | covered; predicted applied | applied (criterion 4 of each consuming editing task, T18 criterion 7); prediction confirmed |
| `sites-a46cfdf.txt` (the sites the edits follow) | none: data in C1's contracts, frozen at Gate 2 | T1-T17 (criteria 9, 10) | covered; predicted applied | applied (T1-T17 criteria 9, 10); prediction confirmed |
