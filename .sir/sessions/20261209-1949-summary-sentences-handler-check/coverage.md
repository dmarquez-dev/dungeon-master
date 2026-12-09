# Coverage

**Definition of done**

| Item | Covering task | Gate 2 | End state |
|---|---|---|---|
| D1 No summary text line in src/DungeonMaster.App holds two sentences (row count 0, second count 0, fixtures pass) | T1 (its 7 files), T3 (all 79 files, both counts) | covered | met: T1 13/13 met, T3 12/12 met (`reviews/T1.md`, `reviews/T3.md`) |
| D2 Words unchanged (DOCW) and exact target lines (DOCX) | T1 | covered | met: T1 13/13 met (`reviews/T1.md`) |
| D3 No other line or file changes for Row 1 (CODE, CODEX; census-expected comparison) | T1, T3 | covered | met: T1 13/13 met, T3 12/12 met |
| D4 Debug check on a scope after Build, before the database steps, uncaught | T2 | covered | met: T2 12/12 met (`reviews/T2.md`) |
| D5 Missing handler fails Debug startup naming the command; test fails without the check | T2 | covered | met: T2 12/12 met |
| D6 Duplicated handler fails likewise; injected duplicate fails the real host launch | T2 | covered | met: T2 12/12 met |
| D7 Real container passes at Debug launch: App.Tests 152/152 | T2, T3 | covered | met: T2 12/12 met, T3 12/12 met |
| D8 Release does not call the check; Release App.Tests holds no startup-check tests | T3 | covered | met: T3 12/12 met |
| D9 Debug solution build 0/0; documentation build clean; Release build exits 0 | T3 | covered | met: T3 12/12 met |
| D10 Suites pass: Tests 1065, App.UnitTests 238, App.Tests 152 | T3 | covered | met: T3 12/12 met |
| D11 Exactly the 9 owned paths change; worktree clean before Gate 3 | orchestrator | uncovered: orchestrator's (tasks have no git), decided at Gate 2 D2. Per Gate 2 D1, `src/DungeonMaster.App/packages.lock.json`, rewritten by T3's Release build, is restored through sir-git (`git checkout --`) after T3 and before these reads. Evidence: `git -C C:/dm-wt/20261209-1949-summary-sentences-handler-check diff --name-only 9fc34d5 HEAD` and `git -C C:/dm-wt/20261209-1949-summary-sentences-handler-check status --short`, both run after T3, outputs recorded in this cell at Gate 3 | met, orchestrator-run at Gate 3 at worktree HEAD `e381110`: `diff --name-only 9fc34d5 HEAD` printed exactly the 9 owned paths (T1's 7, `MauiProgram.cs`, `MauiProgramStartupCheckTests.cs`); `status --short` printed nothing |

**Contract operations**

| Operation | Implementing task | Consuming task | Gate 2 | End state |
|---|---|---|---|---|
| `ApplicationServiceCollectionExtensions.ValidateHandlerRegistrations(IServiceProvider)` (exists at 9fc34d5, unchanged) | none (definition at `src/DungeonMaster.Application/DependencyInjection.cs:93`, outside every task's owns) | T2, from `MauiProgram.BuildMauiApp`, Debug only | covered; predicted `called` | called: `src/DungeonMaster.App/MauiProgram.cs:183` at `e381110` (absent at base `9fc34d5`); prediction confirmed |

Rules, end state `applied` at Gate 3 (no operation between tasks), applied as the T1 and T2 criterion runs in `reviews/T1.md` and `reviews/T2.md` quote: C1 S1-S4 and its instruments `summary_shape.py`, `sentence_lines.py`; C2 M1-M6 (`BuildMauiApp` is defined and consumed inside T2) and `name_count.py`.
