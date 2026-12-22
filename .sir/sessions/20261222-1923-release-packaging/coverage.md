# Coverage

<!-- Definition of done: one row per spec.md item. `Item`, `Covering task`, and
     `Gate 2` are written at Gate 2; `End state` is written at Gate 3. -->

| Item | Covering task | Gate 2 | End state |
|---|---|---|---|
| DoD1 English-only payload | T1 c6; T3 c13 | covered | met (T1 c6, T3 c13 met: `reviews/T1.md`, `reviews/T3.md`) |
| DoD2 no `.pdb` in either artifact | T1 c7; T3 c13 | covered | met (T1 c7, T3 c13 met) |
| DoD3 no `.gitkeep`, 29 pack images kept | T1 c8; T3 c13 | covered | met (T1 c8, T3 c13 met) |
| DoD4 ML binaries absent | T1 c9; T3 c13 | covered | met (T1 c9, T3 c13 met) |
| DoD5 slimmed build launches, no ML module loaded | T1 c11, c12 | covered | met (T1 c11, c12 met) |
| DoD6 slimmed build works beyond launch | orchestrator | uncovered: Gate 2 D4 routed it to Gate 3 human check H1. State: the slimmed build, installed from the Setup.exe the orchestrator builds from the worktree at Gate 3 (`Build-Release.ps1` then `Build-Installer.ps1`, the commands of T2 criterion 16). Action: open an existing dungeon; its floor map shows the object images; placing an object works as in v0.1.0. Recorded in `report.md`. | met: human check H1 passed (the user's observation at Gate 3), on the Setup.exe built at Gate 3 from `98c00d0` with `Build-Release.ps1 -BuildNumber 9` then `Build-Installer.ps1 -Version 0.1.0` from the worktree, installed per H2 |
| DoD7 totals 466 files, about 252 MiB, zip about 97 MiB | T1 c10; T3 c13 | covered | met (T1 c10, T3 c13 met) |
| DoD8 `RELEASE_PUBLISH` third environment line | T1 c5 | covered | met (T1 c5 met) |
| DoD9 `.iss` section lines, guards, no extra section | T2 c4, c5, c6 | covered | met (T2 c4, c5, c6 met: `reviews/T2.md`) |
| DoD10 `Build-Installer.ps1` interface, failures I1-I5 | T2 c2, c3, c7-c13 | covered | met (T2 c2, c3, c7-c13 met) |
| DoD11 installer compiles from a real publish | T2 c16, c17, c18; T3 c12, c14 | uncovered at the draft; Gate 2 D1 installed Inno Setup per user and added T2 c16-c18, so now covered | met (T2 c16-c18, T3 c12, c14 met) |
| DoD12 release job attaches both assets, new notes | T3 c4 | covered (static; the GitHub run stays on the H1-H7 row) | met (T3 c4 met; static) |
| DoD13 dry run uploads both files | T3 c5 | covered (static; observed on the pull request) | met (T3 c5 met; static) |
| DoD14 workflow proof P1-P4 on exports | T3 c10-c16 | covered | met (T3 c10-c16 met) |
| DoD15 build-number claim reworded in both files | T3 c7, c8; T4 c5, c6 | covered | met (T3 c7, c8, T4 c5, c6 met: `reviews/T4.md`) |
| DoD16 ADR-004 recorded | T4 c7-c15 | covered | met (T4 c7-c15 met) |
| DoD17 ADR-001/002 unchanged, ADR-003 changed only where C1 says | T4 c2, c3, c4 | covered | met (T4 c2, c3, c4 met) |
| DoD18 no lock file moves, build 0 warnings, tests pass | T1 c15, c16, c17 | covered | met (T1 c15, c16, c17 met) |
| DoD19 real-machine install and uninstall | orchestrator | uncovered: Gate 2 D4 routed it to Gate 3 human check H2 (D1 made it performable; D2 declined the automated round trip). State: the same Gate 3 Setup.exe. Action: run it; no UAC prompt; it installs to `%LocalAppData%\Programs\Dungeon Master`; Dungeon Master appears in Start and in Settings > Apps; after uninstalling, the dungeons under `%LocalAppData%\DungeonMaster` are still there. Recorded in `report.md`. | met: human check H2 passed (the user's observation at Gate 3), on the same Setup.exe; after the uninstall `C:\Users\dmarq\AppData\Local\Programs\Dungeon Master` was gone and `dungeon-master.db` was still present (`ls`, read by the orchestrator) |
| DoD20 signing backlog row; dry run and release recorded on the H1-H7 row | orchestrator | orchestrator: Gate 3 backlog edit, evidence `.sir/backlog.md` read at Gate 3 | met: applied after approval in the Gate 3 backlog edit; `.sir/backlog.md` now holds the code-signing row and the H1-H7 row trimmed to H3-H7 with this session's installer dry run and `v0.1.1` installer release (`git diff -- .sir/backlog.md`: 3 insertions, 2 deletions) |

<!-- Contract operations: one row per declared contract operation. `Operation`,
     `Consuming task`, and `Gate 2` are written at Gate 2; `Implementing task`
     and `End state` are written at Gate 3. -->

| Operation | Implementing task | Consuming task | Gate 2 | End state |
|---|---|---|---|---|
| `Build-Release.ps1` (C1 section 4) | T1 | T3 (R6, D6) | covered; predicted `called` | `called (pre-existing)`, `.github/workflows/release.yml:113` and `:184` at `f7b5b40` (called at `0c7590c` too); confirmed |
| `Build-Installer.ps1` (C1 section 5) | T2 | T3 (R7, D7) | covered; predicted `called` | `called`, `.github/workflows/release.yml:127` and `:191` at `f7b5b40`; confirmed |
| `RELEASE_VERSION` (C1 section 4) | T1 | T3 (R7, D7, R8) | covered; predicted `applied` | `applied`: written at `Build-Release.ps1:140`, read at `release.yml:127`, `:140`, `:142`, `:191` at `f7b5b40`; confirmed |
| `RELEASE_ZIP` (C1 section 4) | T1 | T3 (R8, D9) | covered; predicted `applied` | `applied`: written at `Build-Release.ps1:141`, read at `release.yml:140`, `:208` at `f7b5b40`; confirmed |
| `RELEASE_PUBLISH` (C1 section 4) | T1 | T3 (R7, D7) | covered; predicted `applied` | `applied`: written at `Build-Release.ps1:142`, read at `release.yml:127`, `:191` at `f7b5b40`; confirmed |
| `RELEASE_SETUP` (C1 section 5.2 step 7) | T2 | T3 (R8, D8) | covered; predicted `applied` | `applied`: written at `Build-Installer.ps1:183`, read at `release.yml:140`, `:201` at `f7b5b40`; confirmed |
| `DungeonMaster.iss` (C1 section 6) | T2 | none in another task: read only by T2's own `Build-Installer.ps1` through ISCC, and recorded by T4 | a rule, not an operation (lesson 2026-11-30): predicted `applied` | `applied`: compiled by `Build-Installer.ps1:91`, and by the Gate 3 build (`build-installer.log`, exit 0); confirmed |
