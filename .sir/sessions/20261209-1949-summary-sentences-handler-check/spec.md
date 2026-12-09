# summary-sentences-handler-check

Clear two backlog rows: one sentence per `<summary>` text line across `src/DungeonMaster.App`, and the handler-registration self-check run at Debug startup so a missing or duplicated handler fails loudly at launch.

## Context

Base `main` at `9fc34d5`. Row 1 (`.sir/backlog.md:42` at `9fc34d5`, filed by 20261209-1756-app-summary-docs): 23 `<summary>` text lines in 7 App files hold two or more sentences (`summary_shape.py census` MIDSENT=23; `sentence_lines.py count` COUNT 23, line for line). Row 2 (`.sir/backlog.md:10` at `9fc34d5`, filed by 2026-08-18-make-failure-observable): `ApplicationServiceCollectionExtensions.ValidateHandlerRegistrations(IServiceProvider)` (`src/DungeonMaster.Application/DependencyInjection.cs:93`) has no production caller; only `DungeonMaster.Tests` calls it. Contracts C1 and C2 hold every figure with its command.

## Definition of done

- [ ] D1. No `<summary>` text line in `src/DungeonMaster.App` holds two sentences: the backlog row's count (`summary_shape.py census` MIDSENT) is 0 over the 79 files, a second independent count (`sentence_lines.py count`) prints `COUNT 0`, and both instruments' fixtures, holding the row's two controls, pass.
- [ ] D2. The words, punctuation and inline tags of every touched summary are unchanged (DOCW per file equals base), and each of the 23 lines reads exactly its target lines in C1 section 3 (DOCX per file equals C1 section 4's predicted value).
- [ ] D3. No other line or file changes for Row 1: CODE and CODEX equal base in the 7 files, and every App file other than `MauiProgram.cs` matches `census-expected.txt` line for line.
- [ ] D4. In a Debug build, `MauiProgram` runs `ValidateHandlerRegistrations` on a scope of the built container directly after `builder.Build()`, before the database steps and outside the startup `try`, with nothing catching it (C2 M1-M5).
- [ ] D5. A missing command handler makes Debug startup (`BuildMauiApp`) throw `InvalidOperationException` naming `UpdateAreaCommand ... 0 registered handlers`, and the test proving it fails when the check is removed.
- [ ] D6. A duplicated command handler does the same with `2 registered handlers`, and a duplicate injected into `MauiProgram` makes the real App.Tests host launch fail.
- [ ] D7. The real application container passes the check at Debug launch: App.Tests passes 152 of 152 (150 at base plus T2's 2).
- [ ] D8. Release startup does not call the check: the Release `DungeonMaster.App.dll` names `ValidateHandlerRegistrations` 0 times against at least 1 in the Debug one, and the Release App.Tests assembly holds no `MauiProgramStartupCheckTests`.
- [ ] D9. The Debug solution builds with `0 Warning(s)` and `0 Error(s)`; the documentation build of App reports NON1591=0, APPSRC1591=0 and APPCS1570=0; the Release App.Tests build exits 0.
- [ ] D10. Every suite passes with stated totals: DungeonMaster.Tests 1065, App.UnitTests 238, App.Tests 152.
- [ ] D11. The session changes exactly the 9 paths the tasks own and leaves the worktree clean: `git -C <worktree> diff --name-only 9fc34d5 HEAD` lists exactly T1's 7 files, `src/DungeonMaster.App/MauiProgram.cs` and `src/DungeonMaster.App.Tests/Hosting/MauiProgramStartupCheckTests.cs`, and `git -C <worktree> status --short` prints nothing before Gate 3.

## Scope

Row 1: line breaks between sentences in the 23 summary lines of C1 section 3. Row 2: the `BuildMauiApp` seam, the Debug-only check in `MauiProgram.cs`, and two tests in `src/DungeonMaster.App.Tests/Hosting/MauiProgramStartupCheckTests.cs`.

### Not in scope

- Two-sentence lines in `<remarks>`, `<param>` and `<returns>` elements, and any summary outside `src/DungeonMaster.App` (the backlog row names App `<summary>` elements only).
- Any change to `ValidateHandlerRegistrations` itself, to the startup `try`/`catch`, or to Release startup.
- A startup error surface for the user (backlog rows filed by 2026-08-18-settle-the-data-access-lifetime): in Debug the exception propagates and the app does not start.
- The assertion-library conflict between dotnet-format section 12 and the repository (open row filed by 20261207-1828-test-layer-follow-ups).
- Any change to `src/DungeonMaster.App/packages.lock.json`, which a Release restore rewrites (Gate 2 decision D1).

## Assumptions

| Question | Answer | Rung | Evidence |
|---|---|---|---|
| Debug-only mechanism | `#if DEBUG` block in the method body, plus an `internal static MauiApp BuildMauiApp(Action<IServiceCollection>? configureServices)` seam that `CreateMauiApp()` returns with `null`, so a test drives the real startup body with a handler removed or added | 1 | `MauiProgram.cs:152-154`, the only Debug idiom under `src` (Grep for `Conditional\(\|#if DEBUG\|#if !DEBUG\|IsDebug` excluding bin and obj); rejected: a `[Conditional("DEBUG")]` helper proven only by a name count, which shows the call exists but not where it sits or that the exception propagates |
| Why a new name and not an overload | An overload would make the three `<see cref="CreateMauiApp"/>` references ambiguous (CS0419) | 1 | `MauiProgram.cs:20`, `:205`; `DatabasePathSelection.cs:9` |
| Scope or root provider | A scope from `app.Services`, disposed before the `try` | 1 | Handlers Scoped, `DependencyInjection.cs:44-76`; MAUI 10.0.41 dlls hold 0 `ValidateScopes` and 0 `ServiceProviderOptions` (Hosting control 1 and 1), C2 section 2 |
| Exception behaviour | Propagates unwrapped, raised before any database step | 1 | `MauiProgram.cs:184-193` catch filter admits no `InvalidOperationException`; the check sits outside the `try` at `:162` |
| Test project | `DungeonMaster.App.Tests`, inside the shared MAUI host via `host.Invoke` | 1 | `src/DungeonMaster.App/AssemblyInfo.cs:3` `InternalsVisibleTo("DungeonMaster.App.Tests")`; `MauiHostFixture.cs:36-38` STA thread, `:86-93` database redirect |
| Release | The check and its test file are compiled out, proven by name counts on the Release assemblies | 1 | `Directory.Build.props:5` `TreatWarningsAsErrors`; `name_count.py` at base: `ValidateHandlerRegistrations` in the Debug App dll 0, control `AddApplicationServices` in the same dll 1; Release App.Tests build at base exits 0, `0 Error(s)` (orchestrator probe) |
| Row 1 census | 23 lines in 7 files at `9fc34d5`; two independent counts agree line for line; the census population equals `git ls-files -- 'src/DungeonMaster.App/*.cs'` (79) | 1 | C1 section 2; orchestrator re-ran T1's commands at base (MIDSENT=23, COUNT 23) and diffed the census file list against `git ls-files` (no difference) |
| Documentation-build baseline | The previous session's tip figures apply at `9fc34d5` | 1 | `git diff --quiet d3622d9 9fc34d5 -- src` exits 0 |
| Assertion library | FluentAssertions, as every test project uses | 1 | `src/DungeonMaster.App.Tests/DungeonMaster.App.Tests.csproj:26` |
| Build concurrency | No two builds at once in one worktree; only T2 and T3 build and T3 runs after T2; T1 runs no build | 1 | `.sir/lessons.md` line 29 (shared bin/obj file locks); manifest `dependsOn` |
| Building the app a second time in the test process | Accepted: an idempotent static mapper append, a re-read of `DatabasePathOverride`, and a throw before the migration; not yet measured, T2's tests measure it, and a failure there is an escalation | 4 | C2 section 4; the architect could not build MAUI in scratch (MAX_PATH, `.sir/lessons.md` line 29) |

## Contracts

- [C1 — summary sentences and their instruments](contracts/C1-summary-sentences.md), with `contracts/sentence_lines.py`, `contracts/census-base-9fc34d5.txt`, `contracts/census-expected.txt`, and the reused `../20261209-1756-app-summary-docs/contracts/summary_shape.py` and `doc_diag.py`.
- [C2 — the Debug-only startup handler check](contracts/C2-startup-handler-check.md), with `contracts/name_count.py`.

## Open questions

None.
