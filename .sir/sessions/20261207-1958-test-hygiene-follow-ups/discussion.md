# Test hygiene follow-ups

Close two test-layer rows of `.sir/backlog.md`, lines 42 and 46 as numbered at `2ec3338`: move assertions out of `// Act` blocks, and put each argument of five two-argument calls in `FloorMapDrawableAllocationTests.cs` on its own line.

## Context

The user asked for the next batch of backlog work. `closeout.mjs preflight` passed at `2ec3338` (base `main`, remote `origin`, gh ready, no CLAUDE.md or auto-memory overrides of the PR closeout).

Row 42 (`.sir/backlog.md:42` at `2ec3338`, source 20261104-1726-test-hygiene-sweep reviews/T4.md advisory 1 and reviews/T8.md): extend the AAA rule, its PA predicate and the A1 precondition rule from Arrange blocks to Act blocks, then move the assertions under `// Act` into the Assert section or a guard fact. The predicates check only the span from Arrange to Act (`.sir/sessions/20261104-1726-test-hygiene-sweep/report.md:102`). Re-measured in this phase at `2ec3338`:

- `src/DungeonMaster.Tests/Infrastructure/Persistence/Repositories/AreaPersistenceTests.cs`: `// Act` at :34, and the assertion `loaded!.Floors.Single().Areas.Single().Outline.Should().BeEmpty();` at :38 (Grep tool over the working tree at `2ec3338`, clean checkout).
- `src/DungeonMaster.Tests/Infrastructure/Async/ConfigureAwaitDisciplineTests.cs`: `// Act` at :44, `.Should()` at :52, `// Assert` at :80 (`git grep -n -E "Should\(\)|Assert\.|// (Act|Assert)" 2ec3338 -- <file>`). The row cites :51-53, and :52 falls inside that range.
- `src/DungeonMaster.Tests/Infrastructure/Persistence/Configurations/CanvasPointGuardMaterializationTests.cs`: `// Act.` at :50, assertions at :60 and :61, `// Assert.` at :68 (same command).

The row named only those three sites. Whether other files hold assertions under `// Act` is unknown until the extended predicate runs.

Row 46 (`.sir/backlog.md:46` at `2ec3338`, source 20261207-1828-test-layer-follow-ups): `git grep -n -F -e SetPendingMoveOffset -e "Draw(canvas, FrameRect)" 2ec3338 -- src/DungeonMaster.App.Tests/Graphics/FloorMapDrawableAllocationTests.cs` prints :55 (`SetPendingMoveOffset`) and :140, :141, :162, :165 (`Draw(canvas, FrameRect)`). All five still hold both arguments on one line, against dotnet-format §3 (`../dm-conventions/backend/dotnet-format.md`).

Rows passed over at Gate 1, by backlog line at `2ec3338`, and why: 10-14 are App code, and 11-12 also need a user-visible error surface first; 15, 16, 17 and 41 need a person in the running app or in Visual Studio; 18 is a token-design decision; 25 needs a CI pipeline; 26 is a machine-wide tool update; 30, 43 and 44 are audit-record corrections; 37 is permanently deferred; 45 is a larger App documentation sweep; 47's recommended fix is in `../dm-conventions`, outside this repository.

## Decisions

- Track: Standard, approved at Gate 1. Branch `test/test-hygiene-follow-ups`, branch type `test`. Integration: PR mode.
- Scope: backlog rows 42 and 46 only. Both are removed from `.sir/backlog.md` at Gate 3.
- Test-only. No production file changes. Every existing test still passes. The test total stays the same unless an assertion is split into a new guard fact, and then the new total is stated with the command that produced it.
- The extended Act-block predicate is a session instrument with a must-fail fixture control. It is not committed as a guard test.
- The spec phase finds the AAA rule, PA predicate and A1 precondition rule in the 20261104-1726-test-hygiene-sweep records (its contracts and report) before extending them. If the extended predicate finds sites beyond the three the row names, the spec phase decides at Gate 2 whether they join the scope.
- Every edited file keeps CRLF line endings and tab indentation, checked at byte level, per the `.sir/lessons.md` lines about the Write and Edit tools. Never use Write or `sed -i` on an existing file.
- Human checks: none.
