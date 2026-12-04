# Build encoding hygiene

Close the three `2026-08-17-pin-the-build` rows in `.sir/backlog.md`'s "Build, tooling, line endings and CI" section (lines 29, 30 and 31 as numbered at `8baf25c`): settle `.editorconfig`'s line-ending and charset rules against the bytes the repository holds, and convert the four space-indented `.csproj` files to tabs.

## Context

Base: `main` at `8baf25c` (preflight fast-forwarded, clean). PR mode, `gh` ready; preflight found no CLAUDE.md or auto-memory line overriding the PR closeout.

Re-measured at `8baf25c` in this session:

- `.editorconfig:7` is `charset = utf-8` and `.editorconfig:8` is `end_of_line = crlf`, both under `[*]` (`:3`). `[{*.csproj,*.props,*.targets,*.sln,*.slnx,*.config,global.json}]` is at `:35` with `indent_style = tab` at `:36`. `[src/DungeonMaster.Infrastructure/Migrations/*.cs]` is at `:49`, holding only `generated_code = true` at `:50` (`grep -n -e end_of_line -e charset -e '^\[' .editorconfig`, then `sed -n` reads of those lines).
- A Python census of the first three bytes of every file `git ls-files -- 'src/**/*.cs' 'src/**/*.csproj' 'src/**/*.xaml' '*.props'` lists finds 23 files with a UTF-8 BOM: the 9 tracked `.cs` files under `src/DungeonMaster.Infrastructure/Migrations/` (the 4 migration pairs and `AppDbContextModelSnapshot.cs`), `src/DungeonMaster.App/Platforms/MacCatalyst/AppDelegate.cs`, `src/DungeonMaster.App/Platforms/MacCatalyst/Program.cs`, and 12 `.xaml` files under `src/DungeonMaster.App`. The Migrations files are the census's positive control: the row names all nine as BOM-bearing.
- The same census finds 4 tracked `.csproj` files with a line beginning with a space: `src/DungeonMaster.Application/DungeonMaster.Application.csproj`, `src/DungeonMaster.Domain/DungeonMaster.Domain.csproj`, `src/DungeonMaster.Infrastructure/DungeonMaster.Infrastructure.csproj`, `src/DungeonMaster.Tests/DungeonMaster.Tests.csproj` -- the same four the row names.
- `git ls-files .github .config` prints nothing, so the CI row (`:27`) still has nothing to attach to.

Line 30's own wording: strip or scope the BOMs on the two MacCatalyst files "before any unscoped `dotnet format whitespace --verify-no-changes` gate is wired in, since it exits 2 with `CHARSET` on them". Line 29 records that dropping `end_of_line = crlf` was decided at Gate 2 D11 of `20261118-0114-backlog-triage`, and line 31 records that the Migrations exemption was the user's choice at Gate 3 of that same session.

## Decisions

- D1. Scope is backlog lines 29, 30 and 31 (as numbered at `8baf25c`), and their removal from `.sir/backlog.md` at Gate 3. Nothing else.
- D2. Line 29: delete `end_of_line = crlf` from `.editorconfig`'s `[*]` section. Its check: `grep -n end_of_line .editorconfig` prints nothing, and a solution build with one `.cs` file converted to LF in the worktree passes with 0 warnings and 0 errors; the LF conversion is a demonstration and is reverted, not committed.
- D3. Line 30 is resolved by stripping the UTF-8 BOM from `src/DungeonMaster.App/Platforms/MacCatalyst/AppDelegate.cs` and `src/DungeonMaster.App/Platforms/MacCatalyst/Program.cs`, not by scoping an exemption: both are hand-written entry points, not generated code. The rest of each file's bytes, line endings included, are unchanged.
- D4. Line 31a: add `charset = utf-8-bom` to the existing `[src/DungeonMaster.Infrastructure/Migrations/*.cs]` section at `.editorconfig:49`, beside `generated_code = true`. Check: `grep -n utf-8-bom .editorconfig` prints that section's new line.
- D5. Line 31b: convert the leading spaces of the four `.csproj` files to tabs, per `.editorconfig:35-36`. Check: a Python scan prints no tracked `.csproj` line beginning with a space; each file's non-whitespace content and line endings are unchanged; the solution still builds with 0 warnings and the test suites pass at their base counts.
- D6. The 12 BOM-bearing `.xaml` files are out of scope: no row names them, and the XAML tab-conversion row (`.sir/backlog.md:50`) is left for its own session.
- D7. Every write is byte-level and checked by a CR/LF/lone-CR census before and after, per `.sir/lessons.md` lines 16 and 20; no `Write` over an existing CRLF file and no `sed -i`.
- D8. Rows passed over at Gate 1: `:27` (needs CI), `:28` (machine-wide `dotnet-ef` tool update, outside the repository), `:32` (lone CR in `.dir-sdlc/backlog.md`), `:36` (178-citation sweep), `:43` (permanently deferred), `:49` (BP instrument not yet built), `:50` (27-file XAML conversion), `:51` (record note), `:10`-`:20` (App and UI source or running-app checks), `:47` (Visual Studio F5 hand check), `:48` (AAA rule over test code).
- D9. Branch `chore/build-encoding-hygiene`, type `chore`.
