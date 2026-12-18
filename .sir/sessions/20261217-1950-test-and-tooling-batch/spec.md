# test-and-tooling-batch

Close six open `.sir/backlog.md` rows (by line at `9c173b9`: :44, :39, :24, :23, :12, :38) on one PR-mode branch.

## Context

Base `main` at `9c173b9`. The worktree builds with 0 warnings and passes 1065, 152 and 238 tests (`state.json` verification). Gate 1 settled the scope and two escalations (discussion D1-D12): migrate the tests to AwesomeAssertions (E1) and add a pull-request workflow now (E2).

What the architect measured on a disposable copy at `9c173b9` (`C:/dm-wt/20261217-1950-arch`), each figure re-run by the orchestrator where marked:

- **:44.** `ctok.pl arrow` prints 249 sites on 248 lines in 62 of the 199 test-project files, the same figure as at `3c7bbb3` (orchestrator: `diff` against `contracts/arrow-base-9c173b9.txt` empty). There are 40 switch arms in 4 files and 9 lines with `=>` inside a comment or string. A copy with every site moved passes `prove.pl` 7 of 7 over the 199 files (orchestrator re-ran it). It builds with 0 warnings and passes at base counts.
- **:39.** AwesomeAssertions 9.6.0 is the newest stable release (Apache-2.0). Swapping the package, the four references and the 142 files' `using` lines builds with 0 warnings and passes every suite unchanged. The compile-break list is empty. The four test lock files change 4 lines each.
- **:24/:23.** With `.config/dotnet-tools.json` restored, `dotnet ef --version` prints 10.0.11 inside the repository and the version warning disappears. `has-pending-model-changes` exits 1 on `.IsRequired(false)` at `DungeonConfiguration.cs:49`. A `HasMaxLength` edit does not fire on this SQLite model.
- **:12.** MAUIG2045 no longer names `CreateCommand` at `9c173b9`, with or without `CanExecute`. The generator binds it by reflection either way, and a binding to a missing property still fails. That is a third outcome; discussion D9 foresaw two (Gate 2 D1). [Measured otherwise in implement: on the session branch T7's legs K and E both print MAUIG2045 for `CreateCommand`, 4 of 4 builds; E3 chose `OUTCOME-Z`, and amendment A1 moved T7 criteria 6 and 7 onto the shipped file's generated source.]
- **:38.** Visual Studio 18's MSBuild reproduces MSB3270 (App.Tests, built as MSIL, references the AMD64 App). The TFM reorder alone does not fix it, and `<PlatformTarget>x64</PlatformTarget>` on App.Tests does (Gate 2 D2).

## Definition of done

- [ ] DoD1. In the 199 `.cs` files of the four test projects (outside `obj/`, `bin/`, `Migrations/`), `ctok.pl arrow` prints nothing at the tip. Each of the 249 one-line `=>` bodies sits on its own line, one tab deeper than the line holding `=>` (dotnet-format §7; C1 layout A1-A7, B1).
- [ ] DoD2. Every one of the 199 files has its `ctok-prime-9c173b9.txt` token stream: the base stream with C2's `using` change applied. `prove.pl` checks it with a multiset compare.
- [ ] DoD3. The 40 switch-expression arm lines stay on one line, file by file (`arms-tip-expected.txt`). The 9 lines whose `=>` sits inside a comment or a string keep their tokens.
- [ ] DoD4. `Directory.Packages.props` pins AwesomeAssertions 9.6.0 and has no FluentAssertions entry. The four test csproj files and their four `packages.lock.json` files name AwesomeAssertions and not FluentAssertions.
- [ ] DoD5. `git grep -l -E "^using FluentAssertions" -- src` prints nothing at the tip, and `git grep -l -E "^using (Fluent|Awesome)Assertions;" -- src` lists 142 files, all AwesomeAssertions (row :39's check).
- [ ] DoD6. The solution builds from a fresh compile with `0 Warning(s)` and `0 Error(s)`. The suites pass at their base counts: 238, 1065 and 152. `DungeonMaster.App.UiTests.csproj`, which is not in the solution, builds with 0 warnings.
- [ ] DoD7. `.config/dotnet-tools.json` pins dotnet-ef 10.0.11. Inside the repository, after `dotnet tool restore`, `dotnet ef --version` prints 10.0.11, and a `dotnet ef` run prints no "is older than that of the runtime" warning. The global tool (10.0.3) is untouched.
- [ ] DoD8. `.github/workflows/ef-model-check.yml` runs on `pull_request` to `main` on `ubuntu-latest`. It installs the SDK from `global.json`, runs `dotnet tool restore`, then `dotnet ef migrations has-pending-model-changes --project src/DungeonMaster.Infrastructure`. Its first GitHub run is this session's own pull request, after Gate 3.
- [ ] DoD9. That command exits 0 at the tip. It exits 1 with `.IsRequired(false)` injected at `DungeonConfiguration.cs:49`, and the file is byte-identical after the revert.
- [ ] DoD10. Legs M, K and E of C3 section 3.2 run on the App's Windows target, each from a saved log, and each MAUIG2045 line is quoted verbatim. `CreateDungeonViewModel.cs` ends byte-identical to `9c173b9`.
- [ ] DoD11. Lines 54-58 of `CreateDungeonPopup.xaml` are replaced by the `popup-comment-outcomes.txt` block that the legs select, and nothing else in the file changes. The opt-out at line 130 stays, and the App builds.
- [ ] DoD12. `DungeonMaster.App.csproj:9` lists `net10.0-windows10.0.19041.0` first. Visual Studio's MSBuild reports MSB3270 with the reorder alone and none once the fix is in place, each run from a saved log.
- [ ] DoD13. Human check at Gate 3, in Visual Studio against the session worktree:
  1. Open `src/DungeonMaster.sln` and build the solution.
  2. With `DungeonMaster.App` as the startup project and no framework chosen by hand, press F5.

  Predicted: the Error List shows no MSB3270, and the Dungeon Master window opens instead of a "library project cannot be started" message.
- [ ] DoD14. Gate 3 removes each in-scope backlog row whose check passed, after a grep for rows that borrow their terms, keeping CRLF. It updates row :40's CI clause if needed. It states that the workflow's first GitHub run is this session's pull request.

## Scope

Six tasks edit files and a seventh verifies, in this order:

- T1 migrates the packages and `using` lines.
- T2-T5 move the arrow bodies, project by project, after T1.
- T6 adds the tool manifest and the workflow.
- T7 runs the MAUIG2045 experiment.
- T8 reorders the TFMs and fixes MSB3270.
- T9 verifies the tip.

### Not in scope

- Backlog rows :10, :11, :13, :14, :15, :16, :34, :40, :41, :42 and :43 stay open, each row its own route (discussion D3). Gate 3 only adjusts row :40's clause about the CI check.
- dm-conventions is not edited (D4). Its §7 switch-arm exception is row :43.
- No migration is added and no model changes. The EF control is reverted.
- `CreateDungeonViewModel.cs` keeps its `CanExecute` (D9: experiment only).
- The machine-wide dotnet-ef global tool is not updated (D6).

## Assumptions

| Question | Answer | Rung | Evidence |
|---|---|---|---|
| Which AwesomeAssertions version? | 9.6.0 | external | `dotnet package search AwesomeAssertions --exact-match` (newest stable, orchestrator and architect); nuspec licence Apache-2.0 (C2 §1) |
| Where does the swapped `using` go? | Where the file's sorted `using` block puts it: 113 files move the line, 28 keep it in place, 1 keeps two lines in place | repo | 216 of 222 multi-`using` files under `src` are sorted at `9c173b9`, and an in-place swap leaves 113 unsorted (C2 §3) |
| How do :39 and :44 share the 38 files they both edit (D8)? | Ordered, not split. T1 owns all 142 `using` files; T2-T5 run after T1 and are judged against `ctok-prime-9c173b9.txt`. T1's byte check holds at T1's commit, before T2-T5 and T8 edit 39 of its 151 paths | repo | C1 §3, C2 §6; orchestrator: on the architect's tip copy, `sha256sum -c` fails exactly those 39 paths |
| Which layout rules apply beyond the 1802 C1? | A6: arguments of a wrapped call whose `(` lands on the moved line go one tab deeper (9 sites). A7: a block opened on the `=>` line goes at the `=>` line's depth (1 site) | repo | dotnet-format §3 and §8 example (test.md 174-199, 366-409); without A6 `wrapind` prints 9 lines (C1 §1) |
| Can the toolchain build concurrently in one worktree? | No. The builders T1, T6, T7, T8 and T9 are chained; T2-T5 run no `dotnet` and run beside T6 and T7, whose builds compile no test project | repo | `.sir/lessons.md:29`; C1 §7, C3 §5 |
| Which tasks inject a defect into a shared file? | T6 at `DungeonConfiguration.cs:49`, and T7 at `CreateDungeonViewModel.cs:56` and `CreateDungeonPopup.xaml:130`. No other task builds while either is live. T1-T5, T8 and T9 inject nothing (T9's defect copies are in its scratch) | repo | C3 §2.2, §3.2, §5; `dependsOn` |
| How wide is the widest parallel dispatch? | Five (T2-T6, then T7 after T6). A rate-limit stop resumes the same agents | repo | `.sir/lessons.md:90` |
| What is the EF must-fail control? | `.IsRequired(false)` at `DungeonConfiguration.cs:49` (exit 1). `HasMaxLength` does not fire on this model | repo | C3 §2.2, measured |
| Which dotnet-ef version is pinned? | 10.0.11, the `Microsoft.EntityFrameworkCore.Design` version | repo | `Directory.Packages.props:22` |
| Which action versions does the workflow use? | `actions/checkout@v7`, `actions/setup-dotnet@v6` with `global-json-file` | external | `gh api repos/actions/{checkout,setup-dotnet}/releases/latest`: v7.0.1, v6.1.0 (orchestrator re-ran) |
| Is the YAML valid? | First shown by GitHub on this session's PR; no local YAML parser | judgment | C3 §2.1 |
| What does the MAUIG2045 experiment find? | Expected OUTCOME-X: no MAUIG2045 in K or E, reflection binding either way. T7 selects the block from its own legs | repo | C3 §3.2-3.3, measured |
| Does MSB3270 reproduce, and what fixes it? | Yes, with VS 18 MSBuild. The fix is `<PlatformTarget>x64</PlatformTarget>` on App.Tests, measured with 0 MSB3270, a 0/0 CLI build, base test counts and no lock change | repo | C3 §4.2-4.3, measured |

## Contracts

- [C1 — arrow-body layout, instruments, frozen census](contracts/C1-arrow-measurement.md), with its data files under `contracts/`
- [C2 — AwesomeAssertions migration](contracts/C2-awesomeassertions.md), with `contracts/t1-sha256.txt`
- [C3 — tool manifest, workflow, MAUIG2045 experiment, TFM and MSB3270](contracts/C3-tooling.md), with `contracts/dotnet-tools.expected.json`, `contracts/ef-model-check.expected.yml`, `contracts/popup-comment-outcomes.txt`

## Open questions

None outside Gate 2's decisions D1 (the MAUIG2045 outcome wording) and D2 (the MSB3270 fix).
