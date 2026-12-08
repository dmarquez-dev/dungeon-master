# Coverage

| Item | Covering task | Gate 2 | End state |
|---|---|---|---|
| DoD1. Rule 5 and A1-Act stated in C1 sections 1-2 and applied | T1 | covered (a rule, predicted `applied`; T1's site criteria apply it) | met (T1 24/24 met) |
| DoD2. PACT prints nothing over the four test projects at the tip, and fires on its fixture | T1 | covered (PACT post-condition P0; PACT must-fire control) | met (T1 24/24 met) |
| DoD3. The three sites fixed per C1 section 2; no existing fact renamed or removed | T1 | covered (Sites S1, S2, S3; S3 order and comment; test-attribute census; names preserved) | met (T1 24/24 met) |
| DoD4. Guard facts shown able to fail; moved S3 assertion fires first; one injection at a time | T1 | covered (three injection criteria and the one-at-a-time criterion) | met (T1 24/24 met) |
| DoD5. Five calls wrapped per C1 section 4.2 with the §5 blank line; layout only | T2 | covered (B1-B7 criteria; out-of-scope calls untouched) | met (T2 14/14 met) |
| DoD6. Edited files CRLF, no lone CR, no space-led line, at byte level | T1, T2 | covered (T1 line endings and indentation; T2 line endings and line count, tab indentation) | met (T1 24/24 met, T2 14/14 met) |
| DoD7. Build 0/0; suites pass at 1055, 238, 150 | T1, T2 | covered (Build and full-suite criteria in both) | met (T1 24/24 met, T2 14/14 met) |
| DoD8. No production file changes and no instrument committed | orchestrator | uncovered; Gate 2 D3: the orchestrator's, since a task has no git. Evidence at Gate 3: `git -C <main checkout> diff --name-only 2ec3338 <tip> -- src` lists exactly the four owned test files, recorded in this cell | met: orchestrator ran `git -C C:/Users/dmarq/Development/Repos/dungeon-master diff --name-only 2ec3338 test/test-hygiene-follow-ups -- src` at tip f8a004e; it printed exactly the four owned test files (FloorMapDrawableAllocationTests.cs, ConfigureAwaitDisciplineTests.cs, CanvasPointGuardMaterializationTests.cs, AreaPersistenceTests.cs) |
| DoD9. The two rows removed from `.sir/backlog.md` at Gate 3 | orchestrator | uncovered; Gate 2 D3: the orchestrator's, a Gate 3 act. Evidence: the backlog edit in the records commit, its `git diff` showing exactly those two deletions plus the gate's own appends (the D2 §3 call-site wrapping row among them), recorded in the report | applied after approval, then met: `git diff --stat -- .sir/backlog.md` printed `1 insertion(+), 2 deletions(-)`, the two deletions being the 20261104-1726-test-hygiene-sweep Act-block row and the 20261207-1828-test-layer-follow-ups argument-wrapping row, the insertion the carried section 3 call-site wrapping row |

| Operation | Implementing task | Consuming task | Gate 2 | End state |
|---|---|---|---|---|
