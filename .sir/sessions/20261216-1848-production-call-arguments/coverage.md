# Coverage

<!-- Definition of done: one row per spec.md item. `Item`, `Covering task`, and
     `Gate 2` are written at Gate 2; `End state` is written at Gate 3. -->

| Item | Covering task | Gate 2 | End state |
|---|---|---|---|
| DoD1 T1 files (16, Domain and App.Core) in form, +97 lines | T1 criteria 1-10 | covered | met (T1 10/10, reviews/T1.md) |
| DoD2 T2 `DungeonDetailPage.xaml.cs` in form, +165 lines, K1 kept | T2 criteria 1-11 | covered | met (T2 11/11, reviews/T2.md) |
| DoD3 T3 files (2) in form, +183 lines | T3 criteria 1-10 | covered | met (T3 10/10, reviews/T3.md) |
| DoD4 T4 files (9 controls) in form, +199 lines | T4 criteria 1-10 | covered | met (T4 10/10, reviews/T4.md) |
| DoD5 T5 files (6 page-folder views) in form, +113 lines | T5 criteria 1-10 | covered | met (T5 10/10, reviews/T5.md) |
| DoD6 T6 files (13, the rest of App) in form, +78 lines | T6 criteria 1-10 | covered | met (T6 10/10, reviews/T6.md) |
| DoD7 No token changes in the 210 files | T1-T6 criterion 5; T7 criterion 8 | covered | met (T1-T6 criterion 5 met; T7 criterion 8 met) |
| DoD8 Bytes kept in the 210 files (`fcheck-tip-expected.txt`) | T1-T6 criterion 6; T7 criterion 9 | covered | met (T1-T6 criterion 6 met; T7 criterion 9 met) |
| DoD9 Tip census prints exactly K2 and K3 | T1-T6 criterion 4; T7 criterion 7 | covered (K3 kept, Gate 2 D1) | met (T1-T6 criterion 4 met; T7 criterion 7 met) |
| DoD10 The instruments can fail (controls; pre-edit `TOTAL PASS=3 FAIL=2`) | T1-T6 criteria 2, 3; T7 criterion 6 | covered | met (T1-T6 criteria 2, 3 met; T7 criterion 6 met) |
| DoD11 No app lock; fresh solution build 0/0, maccatalyst included | T7 criteria 1-3 | covered | met (T7 criteria 1-3 met) |
| DoD12 Suites 238, 1065, 152 | T7 criterion 4 | covered | met (T7 criterion 4 met) |
| DoD13 Population still the 210 files | T7 criterion 5 | covered | met (T7 criterion 5 met) |
| DoD14 partwrap exactly the 5, wrapind exactly the 2 | T1-T6 criteria 7, 8; T7 criteria 10, 11 | covered | met (T1-T6 criteria 7, 8 met; T7 criteria 10, 11 met) |
| DoD15 Only the 47 files change, each in its own task's commit (git) | orchestrator | uncovered: no task runs git; the orchestrator's (Gate 2 D3): after T7 and before T7's review it runs, in the worktree, `git diff --name-only ecf933b HEAD -- src` (sorted, must equal the sorted 47 lines of `files-T1.txt` to `files-T6.txt`) and, per task commit, `git show --name-only --format= <commit>` (must equal that task's list), and records both in `reviews/T7.md` | met, the orchestrator's own row: per-commit file lists SAME for all six commits and 47 changed paths, recorded in reviews/T7.md; re-run at Gate 3 in the worktree at `fd35355`, `git diff --name-only ecf933b HEAD -- src` sorted against the sorted union of `files-T1.txt` to `files-T6.txt` printed nothing (`diff-exit=0`), control with only T1 and T3's lists printed 29 differing paths |
| DoD16 Gate 3 backlog row for the layout gaps (5 partwrap, 2 wrapind, one-line `=>` bodies outside the census sites) | orchestrator | uncovered: the Gate 3 backlog edit is the orchestrator's (Gate 2 D3), its figures from T7's `<S>/log-tip/partwrap.log` and `wrapind.log`, recorded in `report.md` | applied after approval: the row is appended in Gate 3's backlog edit; its figures are T7's partwrap.log (5 lines) and wrapind.log (2 lines) per reviews/T7.md criteria 10, 11, each line re-read at `fd35355` with `git grep -n` |
| DoD17 Call-site wrapping row trimmed to the four test projects, figures restated at the tip | orchestrator | uncovered: the orchestrator's at Gate 3 (Gate 2 D3, discussion D11): TWOARG2 over `src` at the tip summed per project (at `ecf933b` 1046/93, 385/28, 89/9, 59/8), the backlog grepped for rows borrowing the row's terms by position or subject before the edit, CRLF kept; recorded in `report.md` | applied after approval: TWOARG2 (extracted from C1 section 2, fixture control equal to the `== TWOARG2` block of `controls-expected.txt`) over every `src` `.cs` file outside `obj/`, `bin/`, `Migrations/` at `fd35355` prints 1582 lines: DungeonMaster.Tests 1046 / 93 files, App.Tests 385 / 28, App.UnitTests 89 / 9, App.UiTests 59 / 8 (1579 in 138), plus the 3 kept lines (Application 2, Infrastructure 1); the row is rewritten in Gate 3's backlog edit |
| DoD18 K1-K3 recorded with file, base line and reason | orchestrator | uncovered: the record is spec.md's Scope itself (Gate 2 D3); Gate 3 fills this row from spec.md and T2 criterion 11, T7 criterion 7 | met: spec.md Scope lines 36-38 name K1, K2 and K3 with file, base lines and reason; T2 criterion 11 (K1) and T7 criterion 7 (K2, K3) met |

<!-- Contract operations: one row per declared contract operation. `Operation`,
     `Consuming task`, and `Gate 2` are written at Gate 2; `Implementing task`
     and `End state` are written at Gate 3. C1 declares no code operation: every
     row is an instrument or data file in this session's contracts, with no
     repository call site, so each is a rule whose predicted end state is
     `applied`, evidenced by the runs its criteria quote (.sir/lessons.md lines
     52 and 61). -->

| Operation | Implementing task | Consuming task | Gate 2 | End state |
|---|---|---|---|---|
| `twoarg2.pl` (C1 section 2) | none: defined in C1, frozen at Gate 2 | T1-T7 | covered; predicted applied | applied (T1-T6 criterion 4, T7 criterion 7); prediction confirmed |
| `ctok.pl hash` (C1 section 4) | none: defined in C1, frozen at Gate 2 | T1-T7 | covered; predicted applied | applied (T1-T6 criterion 5, T7 criterion 8); prediction confirmed |
| `ctok.pl partwrap` and `ctok.pl wrapind` (C1 section 4) | none: defined in C1, frozen at Gate 2 | T1-T7 | covered; predicted applied | applied (T1-T6 criteria 7, 8, T7 criteria 10, 11); prediction confirmed |
| `fcheck.pl` (C1 section 5) | none: defined in C1, frozen at Gate 2 | T1-T7 | covered; predicted applied | applied (T1-T6 criterion 6, T7 criterion 9); prediction confirmed |
| `snap.pl` (C1 section 6) | none: defined in C1, frozen at Gate 2 | T1-T6 | covered; predicted applied | applied (T1-T6 criterion 3, the pre-edit snapshot); prediction confirmed |
| `prove.pl` (C1 section 6) | none: defined in C1, frozen at Gate 2 | T1-T7 | covered; predicted applied | applied (T1-T6 criteria 3, 4, T7 criteria 7-11); prediction confirmed |
| `controls.pl` (C1 section 7) | none: defined in C1, frozen at Gate 2 | T1-T7 | covered; predicted applied | applied (T1-T6 criterion 2, T7 criterion 6); prediction confirmed |
| `sites-ecf933b.txt` (the sites the edits follow) | none: data in C1's contracts, frozen at Gate 2 | T1-T6 (criteria 9, 10) | covered; predicted applied | applied (T1-T6 criteria 9, 10); prediction confirmed |
