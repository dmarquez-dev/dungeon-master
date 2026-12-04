# Build encoding hygiene

Settle the three `2026-08-17-pin-the-build` backlog rows: `.editorconfig`'s line-ending and Migrations charset rules, the two MacCatalyst BOMs, and the four space-indented `.csproj` files.

## Context

Base: `main` at `8baf25c`; worktree `C:/dm-wt/20261204-0112-build-encoding-hygiene`, branch `chore/build-encoding-hygiene`. Scope is fixed by `discussion.md` D1-D9.

Measured at `8baf25c` in the worktree, this phase:

- `dotnet format whitespace src/DungeonMaster.sln --verify-no-changes` exits 2 with exactly two `error CHARSET` lines, on `Platforms/MacCatalyst/AppDelegate.cs(1,1)` and `Program.cs(1,1)` (row 30's defect).
- With `--include-generated` the same run reports one `error CHARSET` on each of the 9 tracked `src/DungeonMaster.Infrastructure/Migrations/*.cs` files; with `charset = utf-8-bom` added to that section (applied temporarily, reverted) those go to 0.
- **F1, row 29's premise is false on Windows.** `src/DungeonMaster.Domain/ValueObjects/TilePoint.cs` converted to LF: with `end_of_line = crlf` the solution build exits 1 with 10 `IDE0055`; with the line removed, a `--no-incremental` Domain build after `dotnet build-server shutdown` exits 1 with the same 10 `IDE0055`; with `end_of_line = lf` it exits 1 with 926 (every CRLF file). Unset, Roslyn uses the platform newline, CRLF here, so dropping the line does not let an LF-converted file build, and D2's check cannot pass on this machine. All reverted; tree clean, rebuild green. `core.autocrlf=true` (system gitconfig), `.gitattributes` `* text=auto`.
- The four `.csproj` files are 2-space indented (no odd widths, no mixed leads); the other five tracked `.csproj` are tab-led.

## Definition of done

- [ ] DoD-1 (row 29, decided at Gate 2 D1): `.editorconfig:8` `end_of_line = crlf` is kept, no edit is made for row 29, and the row closes on the F1 measurement, which the Gate 3 report records as its disposition.
- [ ] DoD-2 (row 30): `AppDelegate.cs` and `Program.cs` under `src/DungeonMaster.App/Platforms/MacCatalyst/` carry no UTF-8 BOM and are otherwise byte-identical to their `8baf25c` checkout bytes, CRLF kept.
- [ ] DoD-3: `dotnet format whitespace src/DungeonMaster.sln --verify-no-changes` exits 0 (base: exit 2, two `CHARSET`).
- [ ] DoD-4 (row 31a): the `[src/DungeonMaster.Infrastructure/Migrations/*.cs]` section gains `charset = utf-8-bom`; under `--include-generated` the Migrations `CHARSET` count goes 9 to 0.
- [ ] DoD-5 (row 31b): the Application, Domain, Infrastructure and Tests `.csproj` files have each leading run of 2N spaces replaced by N tabs, nothing else changed; no tracked `.csproj` line begins with a space; no `packages.lock.json` is rewritten.
- [ ] DoD-6: the solution builds with `0 Warning(s)` and `0 Error(s)`, and tests pass at base counts: App.UnitTests 238, DungeonMaster.Tests 1048, App.Tests 150.
- [ ] DoD-7: no file outside `.editorconfig`, the two MacCatalyst `.cs` files and the four `.csproj` files differs from `8baf25c` in the session's commits.
- [ ] DoD-8: the three `2026-08-17-pin-the-build` rows are removed from `.sir/backlog.md` at Gate 3, row 29 with its F1 disposition recorded in the Gate 3 report.

## Scope

One task, T1 (`sir-backend-engineer`), owning `.editorconfig`, the two MacCatalyst `.cs` files, the four `.csproj` files and those four projects' `packages.lock.json` (owned only so a rewrite can be reported; criterion 17 requires them unchanged). All writes are byte-level.

### Not in scope

- The 12 BOM-bearing `.xaml` files and the XAML tab-conversion row (D6).
- The other BOM-bearing tracked files a whole-repository census finds (`Package.appxmanifest`, `Entitlements.plist`, `AboutAssets.txt`, `docs/rpg-awesome-ref.html`): no row names them, and `dotnet format` does not read them.
- The `WHITESPACE` errors `--include-generated` reports on the generated Migrations files.
- Tab-then-space comment alignment in `DungeonMaster.App.csproj` and `DungeonMaster.App.UnitTests.csproj`.
- Every row passed over at Gate 1 (D8).

## Assumptions

| Question | Answer | Rung | Evidence |
|---|---|---|---|
| Does removing `end_of_line = crlf` let an LF `.cs` file build on Windows? | No: 10 `IDE0055` either way; Roslyn falls back to the platform newline | 1 repo | F1 runs in this worktree, outputs in the spec-phase scratch |
| How many tasks? | One: every edit is small, only one task builds, and the `.editorconfig` work sits in criteria 5-6 | 3 judgment | architect report; manifest `T1` |
| Build concurrency? | The solution build shares `obj/` and `bin/`, so it cannot run concurrently; one building task, nothing to order | 1 repo | `src/DungeonMaster.sln`; lessons.md:29 |
| Injected defects? | None. Every must-fail control is a base state T1 quotes before its first edit | 3 judgment | criteria 1-12 |
| Where does `charset = utf-8-bom` go in its section? | After `generated_code = true`, as `.editorconfig:51` | 3 judgment | D4 says "beside"; criterion 5's hash fixes it |
| Do criterion hashes read the blob or the checkout? | The `8baf25c` worktree checkout (CRLF), not the LF blob | 1 repo | `core.autocrlf=true`; `git status` clean before the census |
| Is `UiTests` in the test gate? | No, it is not in `src/DungeonMaster.sln` | 1 repo | `grep UiTests src/DungeonMaster.sln` prints nothing |

## Contracts

None. One task, no boundary between tasks.

## Open questions

None. Gate 2 settled D1 (keep `end_of_line = crlf`, close row 29 on F1) and D2 (the orchestrator fills DoD-7 and DoD-8 at Gate 3 from the named evidence).
