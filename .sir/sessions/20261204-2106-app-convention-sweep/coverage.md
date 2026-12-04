# Coverage

<!-- Definition of done: one row per spec.md item. `Item`, `Covering task`, and
     `Gate 2` are written at Gate 2; `End state` is written at Gate 3. -->

| Item | Covering task | Gate 2 | End state |
|---|---|---|---|
| 1. Row :18 census prints nothing; population still examines the moved types | T1 (c1, c2) | covered | met (T1 c1, c2; reviews/T1.md) |
| 2. FloorMapPalette, PackLoadResult, PackObjectEntry each in a file named after it, byte-for-byte, same namespace | T1 (c3, c8, c9) | covered | met (T1 c3, c8, c9) |
| 3. PlatformSeams.Unsupported.cs split (D1 option A), remarks kept true | T1 (c4, c5, c6, c7) | covered | met (T1 c4-c7) |
| 4. All 75 single-line summaries in the three-line §9 form | T1 (c3: 10), T2 (c1, c4: 28), T3 (c1, c2: 37) | covered | met (T1 c3; T2 c1, c4; T3 c1, c2) |
| 5. 8 `*Args` records one parameter per line | T2 (c2, c4) | covered | met (T2 c2, c4) |
| 6. Base lists and the DungeonDetailViewModel constructor wrapped | T2 (c3, c4) | covered | met (T2 c3, c4) |
| 7. CRLF only, no lone CR, no space-led line, no trailing whitespace, no BOM on every touched or new file | T1 (c10), T2 (c5), T3 (c3) | covered | met (T1 c10; T2 c5; T3 c3) |
| 8. No other line changes (LF counts equal C1 §5) | T1 (c11), T2 (c6), T3 (c4) | covered | met (T1 c11; T2 c6; T3 c4) |
| 9. 0-warning build of the solution and of the UiTests project | T1 (c13), T2 (c7), T3 (c5, c6) | covered | met (T1 c13; T2 c7; T3 c5, c6) |
| 10. `dotnet test` passes with the base totals 238/1048/150 | T1 (c14), T2 (c8), T3 (c7) | covered | met (T1 c14; T2 c8; T3 c7) |
| 11. The row's own whole-`src` checks print nothing at the branch tip | orchestrator | uncovered, orchestrator's: each task's check is scoped to its own projects, so the whole-`src` run is the orchestrator's at Gate 3, in the worktree at the tip, the four commands of spec.md item 11 run as written with `<WT>/src`, output recorded in this cell | met, orchestrator's own row run at Gate 3 in `C:/dm-wt/20261204-2106-app-convention-sweep` at `140c763`: the two `grep -rn` checks over `<WT>/src` and the two C1 §3.3 `grep -n -F` checks (C1-measurement.md:104-105) each printed nothing, exit 1; control at `de3753c` with `git grep` over `src/*.cs`: 75 summary lines, 8 Args lines, and `DungeonDetailViewModel.cs:23`, `:54`, `DungeonListViewModel.cs:17` |
| 12. Backlog: rows :18 and :19 removed, the split-off `<param>` row appended | orchestrator | uncovered, orchestrator's: the Gate 3 backlog edit, evidenced by `git diff` of `.sir/backlog.md` in the records commit, recorded in this cell | met, applied after approval: `git diff --stat -- .sir/backlog.md` in the main checkout before the records commit printed `5 insertions(+), 3 deletions(-)`: rows :18 and :19 removed, the split-off `<param>` row appended with three other Gate 3 carries, and one row's `NotebookView.xaml.cs` citation updated; CRLF kept (CR=LF=CRLF=49) |

<!-- Contract operations: one row per declared contract operation. `Operation`,
     `Consuming task`, and `Gate 2` are written at Gate 2; `Implementing task`
     and `End state` are written at Gate 3. -->

| Operation | Implementing task | Consuming task | Gate 2 | End state |
|---|---|---|---|---|
| C1-measurement.md (rules and instruments, no operation) | T1, T2, T3 | T1, T2, T3 | rule; predicted applied | applied, by every task's criteria runs of its censuses, verify-blocks.pl and bytes.pl (reviews/T1.md, T2.md, T3.md); prediction confirmed |
