# Test and tooling batch

Close six open `.sir/backlog.md` rows in one session, the most of the 16 open rows that this repository alone can close. By `.sir/backlog.md` line at `9c173b9` they are :44, :39, :24, :23, :12 and :38.

## Context

The user asked to clear backlog items and to close as many as possible in this session. Preflight passed at `9c173b9` (`main`, remote `origin`, `gh` ready). PR mode · gh ready. Preflight found no `CLAUDE.md` or auto-memory line that overrides the PR closeout.

`.sir/backlog.md` holds 17 dated rows at `9c173b9`, counted with `grep -c -E '^20[0-9]{2}-[0-9]{2}-[0-9]{2} ' .sir/backlog.md`. They sit on lines 10, 11, 12, 13, 14, 15, 16, 23, 24, 34, 38, 39, 40, 41, 42, 43 and 44. Row :34 is permanently deferred, which leaves 16 open rows.

Measured in this phase at `9c173b9`:

- **Row :44 (one-line `=>` bodies in the four test projects).** `git diff --stat 3c7bbb3 HEAD -- src/DungeonMaster.Tests src/DungeonMaster.App.Tests src/DungeonMaster.App.UnitTests src/DungeonMaster.App.UiTests` prints nothing, so these projects have not changed since the row's census ref. The row's sizing grep still prints 297 lines in 67 files at HEAD, the figure the row records. The row's token census figure, 249 lines in 62 files, comes from 20261217-1802-production-arrow-bodies at `3c7bbb3` and is inherited, not re-run here. That session's census tool `ctok.pl` is embedded in `.sir/sessions/20261217-1802-production-arrow-bodies/contracts/C1-measurement.md`; line 45 gives the extraction command.
- **Row :39 (the assertion library).**
  - `Directory.Packages.props:20` pins `FluentAssertions` 8.9.0.
  - Four test csproj files reference it: `DungeonMaster.Tests.csproj:9`, `DungeonMaster.App.Tests.csproj:26`, `DungeonMaster.App.UnitTests.csproj:20` and `DungeonMaster.App.UiTests.csproj:16`. Each of those projects has a tracked `packages.lock.json` that names it.
  - 142 files under `src` carry a `using FluentAssertions` line of some kind (`git grep -l -E "^using FluentAssertions" HEAD -- src | wc -l`). That is a wider pattern than the row's `^using FluentAssertions;`, which counted 140 at `3ed28d4`.
  - No file has a global using for either library, and none uses AwesomeAssertions.
  - dotnet-format §12, at `dm-conventions/backend/dotnet-format.md:999` on the checkout's `docs/best-practice-audit` branch (merged as dm-conventions PR #1), names AwesomeAssertions and rejects FluentAssertions because v8 is commercially licensed (Xceed). The row's recommendation, amending §12 to name FluentAssertions, did not weigh that rule.
- **Row :24 (pin dotnet-ef).** `dotnet ef --version` prints 10.0.3 on this machine. `Directory.Packages.props:22` pins `Microsoft.EntityFrameworkCore.Design` 10.0.11. HEAD has no `.config` directory.
- **Row :23 (the CI check).** HEAD has no `.github` directory. `src/DungeonMaster.Infrastructure` (net10.0) holds the design-time factory `AppDbContextFactory` (`Persistence/AppDbContextFactory.cs:13-14`), so `dotnet ef` can run with `--project src/DungeonMaster.Infrastructure` and needs no MAUI startup project. `global.json` pins SDK 10.0.400 with `rollForward` `latestPatch`.
- **Row :12 (MAUIG2045).**
  - `CreateDungeonViewModel.cs:56` reads `[RelayCommand(CanExecute = nameof(CanCreate))]`.
  - `CreateDungeonPopup.xaml:130` carries the opt-out `Command="{Binding CreateCommand, x:DataType={x:Null}}"`.
  - The comment at `CreateDungeonPopup.xaml:17-58` records the 2026-09-01 diagnostic and notes that `CancelCommand`, from the same generator, is not reported.
- **Row :38 (Visual Studio build and F5).** `DungeonMaster.App.csproj:9` reads `<TargetFrameworks>net10.0;net10.0-windows10.0.19041.0;net10.0-maccatalyst</TargetFrameworks>`. `DungeonMaster.App.Tests.csproj:4` targets `net10.0-windows10.0.19041.0`. The row's MSB3270 cause is inferred and has never been reproduced.

## Decisions

- **D1. Track: Standard** (Gate 1, approved). The six rows are independent concerns across more than 200 files. They need parallel tasks and recorded criteria, and they are not separate subsystems, so the batch is not Large.
- **D2. In scope: backlog rows :44, :39, :24, :23, :12 and :38** (by line at `9c173b9`). Gate 3 removes each row whose check passes.
- **D3. Out of scope.** Each of these rows stays where it is, and the row itself is the route:
  - :10 and :11 need a loading state and a user-visible error surface designed first.
  - :13, :14 and :15 are measurements the user takes by hand in the running app.
  - :16 is a token-naming design.
  - :40 has four open release choices.
  - :41, :42 and :43 amend dm-conventions, a separate repository that this session's worktree and pull request do not reach.
  - :34 is permanently deferred.
- **D4. E1, row :39: migrate the test projects to AwesomeAssertions** (Gate 1, user chose the recommended option; reason `ambiguous`).
  - The options offered were: (1) migrate to AwesomeAssertions, recommended; (2) amend §12 to name FluentAssertions, the row's own recommendation; (3) leave row :39 out.
  - The change: swap the `PackageVersion` in `Directory.Packages.props` and the `PackageReference` in the four test csproj files, update their `packages.lock.json`, and change every `using FluentAssertions…` line to its AwesomeAssertions namespace. dm-conventions is not edited.
  - The spec phase resolves the AwesomeAssertions version and measures any API difference by building. The architect lists every compile break, file by file.
  - Row :39's own check is the pass condition: the convention and `git grep -l -E "^using (Fluent|Awesome)Assertions;" -- src` name the same library.
- **D5. E2, row :23: add a GitHub Actions pull-request workflow now** (Gate 1, user chose the recommended option; reason `ambiguous`).
  - The options offered were: (1) add a PR-check workflow now, recommended; (2) leave the check for row :40's release workflow.
  - The workflow runs on `pull_request` to `main`, on `ubuntu-latest`, with the SDK from `global.json`. It runs `dotnet tool restore` (D6's manifest) and then `dotnet ef migrations has-pending-model-changes --project src/DungeonMaster.Infrastructure`.
  - It is proven locally before Gate 3: the command passes at the tip, and a must-fail control fails, namely a model change made in the worktree with no migration, then reverted.
  - The workflow's first run on GitHub is this session's own pull request, which happens after Gate 3. Gate 3 must say so, and the closeout's wait sees the run's result.
  - Row :40 can build on this workflow later. Its text that the check "attaches once it exists" stays accurate, and Gate 3 updates that clause if needed.
- **D6. Row :24 adds a repository-local tool manifest**, `.config/dotnet-tools.json`, pinning `dotnet-ef` 10.0.11.
  - The machine-wide global tool (10.0.3) is left alone, because updating it would write outside the repository.
  - Pass condition: inside the repository, after `dotnet tool restore`, `dotnet ef --version` prints 10.0.11, and a `dotnet ef` run prints no "is older than that of the runtime" warning.
- **D7. Row :44 reuses `ctok.pl`** from 20261217-1802-production-arrow-bodies (its `contracts/C1-measurement.md`, extraction at line 45), run again at this session's base over the four test projects.
  - Switch-expression arms stay on one line (Gate 1 E1 of that session), and so does any `=>` inside a comment, a string or an interpolation hole.
  - Each edited file's token stream must equal its token stream at the base.
  - That session's lesson applies: its `prove.pl` compares output as a set and is blind to a duplicated line (`.sir/lessons.md:91`). Any reuse pairs it with a multiset compare.
- **D8. Rows :44 and :39 both edit test `.cs` files.** The spec phase must assign each file one owning task, or order the two kinds of edit, so that no two tasks own one file. The token-stream check of D7 has to account for the D4 `using` change in any file both edit. For example, compare the arrow-body edit against a base with the `using` change applied, or compare everything except the `using` lines.
- **D9. Row :12 is an experiment only.** In the worktree:
  1. Remove `CanExecute = nameof(CanCreate)` from `CreateDungeonViewModel.cs:56`.
  2. Remove the per-binding opt-out at `CreateDungeonPopup.xaml:130`.
  3. Build the App's Windows target and record what MAUIG2045 names, verbatim.
  4. Revert both edits.

  The finding goes into the comment at `CreateDungeonPopup.xaml:17-58`, and no behaviour changes. If MAUIG2045 still names `CreateCommand` with `CanExecute` gone, the comment says that `CanExecute` is not the cause. If the error disappears, it says `CanExecute` is the cause. Either way the opt-out stays. The build log of each run is saved to the task's scratch directory and named in the criterion (`.sir/lessons.md:86`).
- **D10. Row :38: list `net10.0-windows10.0.19041.0` first in `TargetFrameworks`** (`DungeonMaster.App.csproj:9`).
  - The task tries to reproduce MSB3270 with Visual Studio's own MSBuild (located with `vswhere`) on `src/DungeonMaster.sln`. If it reproduces, the task fixes it and the fix is shown by that same MSBuild run. If it does not reproduce, the session ships the reorder alone.
  - The user's Visual Studio check at Gate 3 decides whether the row closes: build the solution, then press F5 with `DungeonMaster.App` as the startup project. Pass: no MSB3270, and the app window opens.
  - The CLI solution build and every test suite must stay green after the reorder, including `DungeonMaster.Tests` and `App.UnitTests`, which consume the App's `net10.0` target (`.sir/lessons.md`, the App plain-TFM memory).
- **D11. Models.** Implementers and reviewers run on opus, and sir-git runs on haiku. Each commit brief hands sir-git the owning project of each file, the 72-column body wrap, and the change kinds and counts from the task's review file (`.sir/lessons.md:31`, `:82`, `:92`).
- **D12. Lessons that bind this session's spec.**
  - Package and `ProjectReference` changes rewrite the tracked `packages.lock.json` files, so every task that changes a package owns the lock file beside its csproj (`.sir/lessons.md:42`).
  - A running `DungeonMaster.App.exe` locks `bin`, so run `tasklist` before each build (`:29`).
  - Order a build whose warning summary is evidence first, or run it with `--no-incremental` (`:74`).
  - A wide parallel dispatch plans for a rate-limit stop and resumes the same agents (`:90`).
