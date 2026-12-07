# Test-layer follow-ups

Close three test-layer rows of `.sir/backlog.md` (lines 45, 47 and 48 at `2bd6752`) with no production change.

## Context

- Row :45 (20261204-1850-xaml-tabs-and-lone-cr): nothing guards the tab indentation `.editorconfig:38-39` asks of XAML. At `2bd6752`, `git ls-files "src/*.xaml"` lists 27 files, all under `src/DungeonMaster.App/`; 12 start with a UTF-8 BOM. `RepoPaths.ReadAppSources(string, string)` (`src/DungeonMaster.Tests/App/Theme/RepoPaths.cs:132-168`) already reads a glob under a given root, excluding `obj` and `bin`, and refuses an empty scan.
- Rows :47 and :48 (20261204-2245-convention-sweep-follow-ups): `src/DungeonMaster.App.Tests/Graphics/FloorMapDrawableAllocationTests.cs` still has five `///` blocks that wrap sentences across lines (lines 8-9, 12-16, 33-36, 131-133, 153-154) against dotnet-format §9, and a braceless `for` at lines 58-59 against §4.
- Verification probe in the worktree: solution build 0 warnings, 0 errors; tests 238 (App.UnitTests), 1048 (DungeonMaster.Tests), 150 (App.Tests) passed.

## Definition of done

- [ ] DoD1. A test class in `DungeonMaster.Tests` reads every `.xaml` file under `src` outside build output (27 files at `2bd6752`) and passes at the tip.
- [ ] DoD2. The test's shared check reports a fixture file holding one space-led line, naming the file and the 1-based line number.
- [ ] DoD3. A leading BOM is not counted as a line's first character: a fixture starting BOM then space is reported, and one starting BOM then tab is not.
- [ ] DoD4. A space after a leading tab is allowed: a fixture holding such a line is not reported.
- [ ] DoD5. The test is shown able to fail by two defects injected into its own checking code, each reverted and verified byte-identical afterwards.
- [ ] DoD6. The five cited `///` blocks hold one whole sentence per line, each `///` followed by two tabs, with no word changed.
- [ ] DoD7. The `for` loop in `RepresentativeDrawable` is braced.
- [ ] DoD8. Every new and edited `.cs` file is CRLF throughout with no lone CR and is tab-indented, checked at byte level; new files are checked before anything builds them.
- [ ] DoD9. The solution builds with 0 warnings and 0 errors, and every test suite passes.
- [ ] DoD10. No production file changes: `git diff --name-only 2bd6752 <tip> -- src` lists only files under `src/DungeonMaster.Tests/App/XamlIndentation/` and `src/DungeonMaster.App.Tests/Graphics/FloorMapDrawableAllocationTests.cs`.
- [ ] DoD11. Row :45's own check holds at the tip: `git grep -c -E "^ " <tip> -- "src/*.xaml"` prints nothing (exit 1), and the control `git grep -c -P "^\t" <tip> -- "src/*.xaml" | wc -l` prints 27.
- [ ] DoD12. At Gate 3 the three rows are removed from `.sir/backlog.md`: the 20261204-1850-xaml-tabs-and-lone-cr XAML indentation test row and the two 20261204-2245-convention-sweep-follow-ups rows (the `///` sentence reflow and the `for` loop brace). No other row is removed by this item.

## Scope

T1 adds the XAML indentation test under `src/DungeonMaster.Tests/App/XamlIndentation/`. T2 reflows the five blocks and braces the loop in `FloorMapDrawableAllocationTests.cs`. T2 runs after T1 because two builds cannot share the worktree.

### Not in scope

- Deferred, carried to `.sir/backlog.md` at Gate 3: dotnet-format §3 call-argument wrapping elsewhere in `FloorMapDrawableAllocationTests.cs`, for example the two-argument calls at `:59` (`SetPendingMoveOffset`) and `:145`, `:146`, `:168`, `:171` (`Draw(canvas, FrameRect)`) at `2bd6752`. T2's exact-post-state criterion leaves them untouched.
- Deferred, carried to `.sir/backlog.md` at Gate 3 (Gate 2 D1): settle the assertion library, since dotnet-format §12 names AwesomeAssertions while `DungeonMaster.Tests.csproj:9` references only FluentAssertions and 139 files under `src` use it.
- Every other backlog row, including those Gate 1 passed over.

## Assumptions

| Question | Answer | Rung | Evidence |
|---|---|---|---|
| Which files does the test scan? | Every `*.xaml` under `src`, excluding `obj` and `bin`, through `RepoPaths.ReadAppSources(Path.Combine(RepoPaths.Root, "src"), "*.xaml")`. | repo | discussion.md:21 says "the tracked src XAML files"; `find <worktree>/src -name '*.xaml' -not -path '*/obj/*' -not -path '*/bin/*' \| wc -l` prints 27 = `git ls-files "src/*.xaml"`; without the exclusions it prints 28 (generated `obj/.../Platforms/Windows/App.xaml`). |
| How is a leading BOM skipped? | The production read path (`File.ReadAllText` inside `ReadAppSources`) consumes it; two BOM fixtures, written byte by byte, prove it through that same path. | repo | `RepoPaths.cs:149`; first three bytes of the 27 files: 12 `EF BB BF`, 14 `<?x`, 1 `<ma`. |
| What is a line? | The text split on LF; a CRLF terminator never starts the next line. A line of only spaces counts as space-led. | judgment | Same definition as the row's `git grep -E "^ "` check. |
| Do the test methods need a `<summary>`? | No; the class and every non-test member do. | repo | `RepoPathsSourceReaderTests.cs` documents none of its test methods. |
| Can two tasks build at once? | No, so T2 depends on T1. | repo | `DungeonMaster.Tests.csproj:22-24` and `DungeonMaster.App.csproj:135-137` reference the same three projects, whose `obj/` no task owns. |
| Are rows :47 and :48 one task? | Yes. | repo | Both edit `FloorMapDrawableAllocationTests.cs`; ownership must be disjoint. |
| How does the remarks line holding a quoted sentence end? | With `."`, the sentence closing inside the quotation; no word changes. | repo | `FloorMapDrawableAllocationTests.cs:12-13` at `2bd6752`. |
| What exact bytes is T2's file left in? | sha256 `041aeaea...` (169 lines, CRLF): the `2bd6752` bytes with only the five reflows and two brace lines applied; each block's words are identical to the base's. | repo | Architect's expected file; `diff --strip-trailing-cr` against the base shows hunks `8,9c8`, `12,16c11,13`, `33,36c30,31`, `58a54`, `59a56`, `131,133c128`, `153,154c148` only. |
| Which assertion library does T1 use? | FluentAssertions, no new package; the conflict with the convention goes to a backlog row (Gate 2 D1). | user (Gate 2) | `DungeonMaster.Tests.csproj:9` references only FluentAssertions; `git grep -l -E "^using FluentAssertions;" -- src \| wc -l` prints 139, AwesomeAssertions 0; discipline test.md:1036 names AwesomeAssertions. |

## Contracts

None. T1 calls the existing internal `RepoPaths.ReadAppSources(string, string)`, which no task changes; T2 shares nothing with T1.

## Open questions

None.
