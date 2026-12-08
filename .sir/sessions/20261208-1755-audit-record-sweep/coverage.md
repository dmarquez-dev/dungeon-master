# Coverage

| Item | Covering task | Gate 2 | End state |
|---|---|---|---|
| 1. All 179 citations recorded in the two census files with file:line, cited, W, window, target, fragment, class | T1 (C001-C122), T2 (C123-C179) | covered | met (T1 14/14, T2 22/22) |
| 2. Every drifted citation names its target's line at e637d34 or `not located` | T1, T2 | covered | met (T1 14/14, T2 22/22; C023's cell settled by E4) |
| 3. Every wrong-when-written citation corrected in place with the E1 note; inverse check reproduces the base sha256 | T1 (.dir-sdlc), T2 (docs/audit) | covered | met (T1 14/14: 6 corrections in 5 files; T2 22/22: none in docs/audit) |
| 4. Every uncorrected citing file byte-identical to e637d34 (`sha256sum -c contracts/C1-base.sha256`) | T1, T2 | covered | met (T1 14/14, T2 22/22) |
| 5. The 9 BP flags at e637d34 classified in `bp-classification.md` | T2 | covered | met (T2 22/22) |
| 6. The 7 defective blocks repaired; BP flags none at the tip | T2, T4 | covered | met (T2 22/22, T4 23/23) |
| 7. BP committed as an xunit test over `docs/audit/*.md` with fixtures F1-F7 | T4 | covered | met (T4 23/23; fixtures F1-F8 after A2) |
| 8. The note on `app-core-presentation.cs` line 39; 232 CRLF lines; `note by` count 2 | T3 | covered | met (T3 7/7; criterion 2 as amended by A1) |
| 9. Build 0 warnings and 0 errors; every test project `Failed: 0` | T4 | covered | met (T4 23/23) |
| 10. No production `src` change | orchestrator | uncovered: orchestrator's (D1). Evidence at Gate 3: `git diff --name-only e637d34..<tip> -- src` lists only `src/DungeonMaster.Tests/Docs/` files and `src/DungeonMaster.Tests/README.md`, recorded in this cell | met (orchestrator's row): `git diff --name-only e637d34..docs/audit-record-sweep -- src` at tip `a04686a` printed exactly `src/DungeonMaster.Tests/Docs/AuditBoldParity/AmendedBlock.cs`, `.../AuditBoldParityTests.cs`, `.../BoldParityScanner.cs` and `src/DungeonMaster.Tests/README.md` |
| 11. The three rows removed from `.sir/backlog.md` at Gate 3 | orchestrator | uncovered: orchestrator's (D1). Evidence at Gate 3: the backlog edit, with each row's check result, recorded in this cell and in `report.md` | met (applied after approval): the three rows (2026-09-11-measure-then-close-the-test-gaps citation sweep, 20261110-1857-tests-audit-corrections BP classification, 20261203-2349-record-correction-notes presentation note) removed by a byte-level edit after their checks passed (DoD1-DoD8 met); `git diff --stat -- .sir/backlog.md` printed `1 insertion(+), 3 deletions(-)`, the insertion being the carried F2 row; the file stays 44 CRLF lines with 0 lone CR |

| Operation | Implementing task | Consuming task | Gate 2 | End state |
|---|---|---|---|---|
| C1 sections 3-4: classes, correction rule, census format (rule) | | T1, T2 | covered; predicted applied | applied: the two census files and the six corrections; prediction confirmed |
| C1 evidence: `C1-citation-evidence.json` (data) | | T1, T2 | covered; predicted applied | applied: its sha256 `705c0f43...` reproduced by both reviewers; prediction confirmed |
| C1 base hashes: `C1-base.sha256` (data) | | T1, T2 | covered; predicted applied | applied: `sha256sum -c` OK for every uncorrected file, inverse check for the corrected ones; prediction confirmed |
| C2 section 1: the BP definition (rule) | | T2 (scratch), T4 (committed scanner) | covered; predicted applied | applied: `BoldParityScanner.cs`, code spans replaced by one non-* character as amended by A2; prediction confirmed |
| C2 section 3: the seven repairs (rule) | | T2 | covered; predicted applied | applied: the seven `**` deletions in 03 and 04; prediction confirmed |
| C2 section 4: fixtures F1-F7 (rule) | | T4 | covered; predicted applied; amended by A2 (adds F8) | applied: F1-F8 facts in `AuditBoldParityTests.cs`; prediction confirmed |
| C3: the note text and bytes (rule) | | T3 | covered; predicted applied; section 3 amended by A1 | applied: sha256 `063b6f0e...` reproduced; prediction confirmed |
