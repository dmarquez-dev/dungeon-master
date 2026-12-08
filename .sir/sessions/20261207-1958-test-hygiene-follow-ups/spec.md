# Test hygiene follow-ups

Close two test-layer rows of `.sir/backlog.md` (lines 42 and 46 at `2ec3338`) with no production change: move the assertions that sit under `// Act` out of the Act blocks, and put each argument of five two-argument calls in `FloorMapDrawableAllocationTests.cs` on its own line.

## Context

- Row :42 (20261104-1726-test-hygiene-sweep): the AAA rule, its PA predicate and amendment A1 of that session's `contracts/C1-measurement.md` (section 2 at :69, section 4 at :189-271, A1 at :371-374) check only the span from `// Arrange` to `// Act`. This session adds rule 5 and its predicate PACT, the span from `// Act` to `// Assert`, as a session instrument with a must-fire fixture (contract C1 sections 1-2). PACT over the 195 `.cs` files of the four test projects at `2ec3338` prints 4 lines in 3 methods, exactly the three sites the row names: `AreaPersistenceTests.cs:38`, `ConfigureAwaitDisciplineTests.cs:52` (statement :51-53) and `CanvasPointGuardMaterializationTests.cs:60-61`. A method-bounded second walk prints the same 4.
- Row :46 (20261207-1828-test-layer-follow-ups): `src/DungeonMaster.App.Tests/Graphics/FloorMapDrawableAllocationTests.cs` holds `SetPendingMoveOffset` at :55 and four `Draw(canvas, FrameRect)` calls at :140, :141, :162 and :165, each with both arguments on one line, against dotnet-format §3 (composed `disciplines/test.md:171-194`).
- Verification probe in the worktree: solution build 0 warnings, 0 errors; tests 238 (App.UnitTests), 1053 (DungeonMaster.Tests), 150 (App.Tests) passed.

## Definition of done

- [ ] DoD1. Rule 5 (no assertion between `// Act` and the next `// Assert`) and A1-Act (an assertion on an effect of the Act block moves into Assert; a precondition follows A1) are stated in contract C1 sections 1-2, and T1's edits apply them.
- [ ] DoD2. PACT, run over every `.cs` of the four test projects outside build output, prints nothing at the tip, and prints exactly the two expected lines of its must-fire fixture in the same run.
- [ ] DoD3. The three sites are fixed as C1 section 2 states (S1 and S2 into guard facts, S3 into the Assert section ahead of `ThrowExactlyAsync`), and no existing fact is renamed or removed.
- [ ] DoD4. Each guard fact is shown able to fail by a defect injected into its test file, and the moved S3 assertion is shown to fire before `ThrowExactlyAsync`; each injection is reverted and verified byte-identical before the next.
- [ ] DoD5. The five calls take the file's own wrapped form (C1 section 4.2), with the §5 blank line between the two wrapped `Draw` calls of `PhantomDistanceLabel_IsTheSameInstanceAcrossFramesAtTheSameDistance`, and the change is layout only (whitespace-insensitive hash unchanged).
- [ ] DoD6. Every edited file is CRLF throughout with no lone CR and holds no space-led line, checked at byte level.
- [ ] DoD7. The solution builds with 0 warnings and 0 errors, and every suite passes: DungeonMaster.Tests 1055 (1053 plus the two guard facts), App.UnitTests 238, App.Tests 150.
- [ ] DoD8. No production file changes and no instrument is committed: `git diff --name-only 2ec3338 <tip> -- src` lists exactly the four owned test files.
- [ ] DoD9. At Gate 3 the two rows are removed from `.sir/backlog.md`: the 20261104-1726-test-hygiene-sweep Act-block row and the 20261207-1828-test-layer-follow-ups argument-wrapping row. No other row is removed by this item.

## Scope

T1 moves the four assertion lines out of the Act blocks of three `DungeonMaster.Tests` facts and adds two guard facts. T2 wraps the five calls in `FloorMapDrawableAllocationTests.cs`. T2 runs after T1 because two builds cannot share the worktree.

### Not in scope

- The other 17 one-line multi-argument calls in `FloorMapDrawableAllocationTests.cs` (C1 section 5), including the inner `new TilePoint(2, 3)` at :55, and the 1896 such calls TWOARG prints across `src` outside `obj/`, `bin/` and `Migrations/` at `2ec3338`. T2's TWOARG criterion leaves the 17 untouched. Deferred, carried to `.sir/backlog.md` at Gate 3 (Gate 2 D2): one row for §3 call-site wrapping across `src`, citing the 1896 figure and C1 section 5's instrument.
- Committing PACT, TWOARG or GM as a guard test: they are session instruments (discussion.md Decisions).
- Every other backlog row, including those Gate 1 passed over.

## Assumptions

| Question | Answer | Rung | Evidence |
|---|---|---|---|
| Are there assertions under `// Act` beyond the three the row names? | No. | repo | PACT over 195 files prints 4 lines in 3 methods (orchestrator re-ran it at `2ec3338`); the method-bounded walk agrees; `actforms.pl` broad census adds 0; combined and Given/When/Then markers 0. |
| Is S3 an effect of the Act block or a precondition? | An effect: `updated` is the raw-SQL write's return and the stored value is what it landed, so both move into Assert. | repo | The test's own `// Act.` marker at `CanvasPointGuardMaterializationTests.cs:50` covers the write at :51-55; precedent `:115` and `CanvasPointNonFinitePersistenceTests.cs:86-97`. |
| Do S1 and S2 already have a dedicated fact? | No, so A1 puts each in a guard fact. | repo | `git grep -n -E "Outline\.Should\(\)\|Outline.*BeEmpty" 2ec3338 -- src/DungeonMaster.Tests` prints 11 lines, none on a reloaded area seeded without an outline; `git grep -n "File\.Exists" 2ec3338 -- src/DungeonMaster.Tests` prints 9, `:51` the only one in `Infrastructure/`. |
| Does the §5 blank line between the wrapped `Draw` calls at :140-141 belong in scope? | Yes. | repo | `disciplines/test.md:231` requires a blank line after a statement spanning lines through 2+ wrapped arguments; the same file does it at `:112-118`. |
| Where do the closing parenthesis and semicolon of a wrapped call go? | On the last argument's line (`FrameRect);`). | repo | `FloorMapDrawableAllocationTests.cs:72-74` and `:81-83` at `2ec3338`. |
| Can two tasks build at once? | No, so T2 depends on T1. | repo | Both run `dotnet build src/DungeonMaster.sln`, which writes the one shared `obj/`/`bin/` tree (20261104 C1:368-369; `.sir/lessons.md:29`). |
| Can a T1 injection be read by a peer? | No: T1 injects only into its own files, one at a time, and T2 starts after T1. | repo | `manifest.json` `dependsOn`. |
| Is the UiTests project in the test totals? | No: the probe prints no result line for `DungeonMaster.App.UiTests`. | repo | `state.json` verification record. |
| How is each site fixed? | S1 and S2 into guard facts, S3 into Assert; DungeonMaster.Tests 1053 to 1055. | user (Gate 2 D1) | C1 section 2; A1 of 20261104 C1:371-374. |
| What else changes in S1's fact? | `:39` becomes `loaded!.RemoveArea(floorId, areaId);`; nothing else. | user (Gate 2 D1) | `LoadAsync` returns `Task<Dungeon?>` (`DungeonWriteRepository.cs:16`); `Directory.Build.props` sets `Nullable` enable and `TreatWarningsAsErrors`; deleting `:38` removes the only `loaded!`; precedent `:62`, `:84`, `:93`. |
| Who checks DoD8 and DoD9? | The orchestrator, at Gate 3, from the evidence in `coverage.md`. | user (Gate 2 D3) | Tasks have no git. |
| Which assertion library do new facts use? | FluentAssertions, as the three files already do. | repo | Each owned file's `using FluentAssertions;`; the library question is already a backlog row. |

## Contracts

`contracts/C1-measurement.md`: no callable operation. It states rule 5 and A1-Act, the instruments PACT, GM and TWOARG with their fixture controls, the target layout of the five calls with checks B1-B10, the byte census, build and test commands, and the editing hazards.

## Open questions

None.
