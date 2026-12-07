# Coverage

| Item | Covering task | Gate 2 | End state |
|---|---|---|---|
| D1 No "Both target frameworks" or third-TFM compile-error claim | T1 (2, 3, 4) | covered | met (reviews/T1.md 2, 3, 4) |
| D2 Remarks name and explain the three implementing files | T1 (5, 6, 7, 8) | covered | met (reviews/T1.md 5-8) |
| D3 Remarks still document the CS8795 tripwire | T1 (9) | covered | met (reviews/T1.md 9) |
| D4 Summary cites no production file or line | T2 (2, 3, 4) | covered | met (reviews/T2.md 2, 3, 4) |
| D5 Summary describes the commented blocking call | T2 (5) | covered | met (reviews/T2.md 5) |
| D6 Minimum of at least three rounds per side, no tolerance | T3 (3) | covered | met (reviews/T3.md 3) |
| D7 Fails with the per-point injection; one-shot stray allocation red at base, green after | T3 (4, 5, 6, 7) | covered | met (reviews/T3.md 4-7) |
| D8 20 consecutive filtered runs pass | T3 (9) | covered | met (reviews/T3.md 9) |
| D9 No production behaviour change | T1 (13, 16, 17), T2 (7, 10, 12), T3 (17, 20) | covered | met (reviews/T1.md 13, 16, 17; reviews/T2.md 7, 10, 12; reviews/T3.md 17, 20) |
| D10 CRLF kept | T1 (14), T2 (8), T3 (18) | covered | met (reviews/T1.md 14; reviews/T2.md 8; reviews/T3.md 18) |
| D11 Tabs kept | T1 (15), T2 (9), T3 (19) | covered | met (reviews/T1.md 15; reviews/T2.md 9; reviews/T3.md 19) |
| D12 The three rows removed from `.sir/backlog.md` | orchestrator | uncovered: the orchestrator's (Gate 2 D1). Evidence at Gate 3: `git diff --minimal fd0565c <records commit> -- .sir/backlog.md`, whose `-` lines are exactly the three 20261204-2106-app-convention-sweep rows (PlatformCanvasCursor remarks, SyncOverAsyncIsAbsentTests summary, MovedAreas allocation test) and whose `+` lines are only rows Gate 3 carries; recorded in this cell | applied after approval, then met: `git diff --minimal -- .sir/backlog.md` in the main checkout before the records commit (the commit's form of the same diff, against `51d41d0`, the last commit to touch the file) printed 3 `-` lines, exactly the three 20261204-2106-app-convention-sweep rows, and 2 `+` lines, the two spec-routing rows Gate 3 carried; `git diff --stat` 2 insertions, 3 deletions |

| Operation | Implementing task | Consuming task | Gate 2 | End state |
|---|---|---|---|---|
