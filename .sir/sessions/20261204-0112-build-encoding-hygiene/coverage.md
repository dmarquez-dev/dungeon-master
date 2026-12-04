# Coverage

<!-- Definition of done: one row per spec.md item. `Item`, `Covering task`, and
     `Gate 2` are written at Gate 2; `End state` is written at Gate 3.

     Every `|` inside a cell is written `\|` — an evidence cell naming a
     `grep ... | wc -l` otherwise splits the row. After writing, mask every
     `\|` and then check that each data row's field count equals the
     header's: a count that splits on raw bytes counts the escape too and
     rejects a row that renders correctly. -->

| Item | Covering task | Gate 2 | End state |
|---|---|---|---|
| DoD-1 row 29 `end_of_line` kept (Gate 2 D1) | T1 (criteria 5, 6) | covered | met: criteria 5, 6 met (`reviews/T1.md`); `.editorconfig:8` still `end_of_line = crlf` |
| DoD-2 MacCatalyst BOMs stripped | T1 (criteria 1, 2, 3) | covered | met: criteria 1, 2, 3 met (`reviews/T1.md`) |
| DoD-3 unscoped format gate exits 0 | T1 (criterion 4) | covered | met: criterion 4 met (`reviews/T1.md`) |
| DoD-4 Migrations `charset = utf-8-bom` | T1 (criteria 5, 6, 7) | covered | met: criteria 5, 6, 7 met (`reviews/T1.md`) |
| DoD-5 four `.csproj` tab-indented, lock files unchanged | T1 (criteria 8-12, 17) | covered | met: criteria 8-12, 17 met (`reviews/T1.md`) |
| DoD-6 build clean, tests at base counts | T1 (criteria 13-16) | covered | met: criteria 13-16 met (`reviews/T1.md`) |
| DoD-7 no file outside the seven changed | orchestrator: tasks have no git | uncovered: orchestrator's, decided at Gate 2 D2; evidence `git diff --name-only 8baf25c..<tip>` read at Gate 3 and recorded in this cell | met (orchestrator's row, evidence approved at Gate 2 D2): `git diff --name-only 8baf25c..chore/build-encoding-hygiene`, run from the main checkout at tip `a5e8e13`, printed exactly the 7 paths `.editorconfig`, `src/DungeonMaster.App/Platforms/MacCatalyst/AppDelegate.cs`, `src/DungeonMaster.App/Platforms/MacCatalyst/Program.cs` and the Application, Domain, Infrastructure and Tests `.csproj` |
| DoD-8 three `pin-the-build` rows removed | orchestrator: Gate 3 backlog edit | uncovered: orchestrator's, decided at Gate 2 D2; evidence the Gate 3 `.sir/backlog.md` edit, `git diff --stat` on it, recorded in the report | met (applied after approval): the Gate 3 edit removed the three `2026-08-17-pin-the-build` rows byte-level; `git diff --stat -- .sir/backlog.md` printed `3 deletions(-)`, CRLF census 48/48/48 with no lone CR; row 29 closed on F1 as the report records |

<!-- Contract operations: one row per declared contract operation. `Operation`,
     `Consuming task`, and `Gate 2` are written at Gate 2; `Implementing task`
     and `End state` are written at Gate 3. -->

| Operation | Implementing task | Consuming task | Gate 2 | End state |
|---|---|---|---|---|
