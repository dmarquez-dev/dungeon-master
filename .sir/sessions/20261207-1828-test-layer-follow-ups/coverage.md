# Coverage

| Item | Covering task | Gate 2 | End state |
|---|---|---|---|
| DoD1. Test reads every `src` XAML outside build output (27) and passes at the tip | T1 | covered (File and scope, Population, Production fact) | met (T1 17/17 met) |
| DoD2. Shared check reports a fixture with one space-led line, naming file and line | T1 | covered (Fixture: one space-led line) | met (T1 17/17 met) |
| DoD3. Leading BOM not counted: BOM+space reported, BOM+tab not | T1 | covered (both BOM fixtures, read through the production path) | met (T1 17/17 met) |
| DoD4. Space after a leading tab allowed | T1 | covered (Fixture: tab then space) | met (T1 17/17 met) |
| DoD5. Shown able to fail by two injected defects, each reverted and verified | T1 | covered (injections I1 and I2) | met (T1 17/17 met) |
| DoD6. Five `///` blocks one sentence per line, two tabs, no word changed | T2 | covered (Exact post-state and the five block criteria) | met (T2 11/11 met) |
| DoD7. `for` loop in `RepresentativeDrawable` braced | T2 | covered (Loop braces) | met (T2 11/11 met) |
| DoD8. New and edited `.cs` files CRLF, no lone CR, tab-indented, byte-checked | T1, T2 | covered (T1 Line endings and indentation; T2 Line endings, Exact post-state) | met (T1 17/17 met, T2 11/11 met) |
| DoD9. Solution builds 0/0 and every suite passes | T1, T2 | covered (Solution build and suites, in both) | met (T1 17/17 met, T2 11/11 met) |
| DoD10. No production file changes | orchestrator | uncovered; Gate 2 D2: the orchestrator's, since a task has no git. Evidence at Gate 3: `git diff --name-only 2bd6752 <tip> -- src` lists only `src/DungeonMaster.Tests/App/XamlIndentation/` files and `src/DungeonMaster.App.Tests/Graphics/FloorMapDrawableAllocationTests.cs`, recorded in this cell | met (orchestrator, at Gate 3, re-run after the A1 fix): `git diff --name-only 2bd6752 75d5306 -- src`, run from the main checkout, printed four paths, `src/DungeonMaster.App.Tests/Graphics/FloorMapDrawableAllocationTests.cs` and `SpaceLedLine.cs`, `SpaceLedLineScanner.cs`, `XamlIndentationTests.cs` under `src/DungeonMaster.Tests/App/XamlIndentation/` |
| DoD11. Row :45's own `git grep` check holds at the tip | orchestrator | uncovered; Gate 2 D2: the orchestrator's, a check over a git ref. Evidence at Gate 3: `git grep -c -E "^ " <tip> -- "src/*.xaml"` prints nothing (exit 1); control `git grep -c -P "^\t" <tip> -- "src/*.xaml" \| wc -l` prints 27; recorded in this cell | met (orchestrator, at Gate 3, re-run after the A1 fix): `git grep -c -E "^ " 75d5306 -- "src/*.xaml"` printed nothing, exit=1; control `git grep -c -P "^\t" 75d5306 -- "src/*.xaml" \| wc -l` printed 27; positive control `git grep -c -E "^ " 3ed28d4 -- "*.md"` matched (first hit `.dir-sdlc/backlog.md:72`) |
| DoD12. The three rows removed from `.sir/backlog.md` at Gate 3 | orchestrator | uncovered; Gate 2 D2: the orchestrator's, a Gate 3 act. Evidence: the backlog edit in the records commit, `git diff` of `.sir/backlog.md` showing exactly those three deletions plus the gate's own appends, recorded in the report | applied after approval (its evidence is the backlog edit approval triggers) |

| Operation | Implementing task | Consuming task | Gate 2 | End state |
|---|---|---|---|---|
