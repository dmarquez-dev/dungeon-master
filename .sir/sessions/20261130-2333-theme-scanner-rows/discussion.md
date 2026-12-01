# theme-scanner-rows

Close two test-only rows of `.sir/backlog.md`, both in `src/DungeonMaster.Tests/App/Theme`, read at `695bab2`: line 76 (20261118-2110-decided-test-rows, extend the `ThemeHygieneTests` typography probe to the `<Setter.Value>` element form) and line 78 (20261130-2035-source-scan-readers, an equality test pinning `RepoPaths.SourceFilesUnder` to `AppSourceFiles`).

## Context

- Auto-memory overrides the PR closeout at memory/MEMORY.md:3, memory/feedback_git.md:2, memory/feedback_git.md:3, memory/feedback_git.md:14; this session follows the plugin. Reword or remove those notes.
- Base: `main` at `695bab2` (preflight fast-forwarded, `gh` ready).
- Row 76: `PropertyOffences` (`src/DungeonMaster.Tests/App/Theme/ThemeHygieneTests.cs:515-557` at `695bab2`) reads two forms only: an attribute named for the property, and a `Setter` whose `Value` is an attribute (`:540-556`). A `Setter` whose value is a `<Setter.Value>` child element is not read. `XamlPropertyOffenders` (`:476-498`) is the shared probe the typography facts and their synthetic controls call. The row asks for a synthetic positive control fed through `XamlPropertyOffenders` (a `FontSize` or `FontFamily` Setter outside `Resources/Theme` whose child element holds a literal is reported) and a negative control whose child element is a `{StaticResource}` markup extension (not reported); check: both controls behave and `DungeonMaster.Tests` passes.
- Row 78: `RepoPaths.SourceFilesUnder` (`src/DungeonMaster.Tests/App/Theme/RepoPaths.cs:278-297` at `695bab2`, private) copies the body of the public `AppSourceFiles` (`:57-74`): recursive enumeration, `obj`/`bin` exclusion, `StringComparer.Ordinal` ordering. `ReadAppSources` (`:94`, `:132`) enumerates through `SourceFilesUnder`. No test compares the two populations. The row asks for a test in `RepoPathsSourceReaderTests.cs` that the paths `ReadAppSources(p)` returns equal `AppSourceFiles(p)` in order for `"*.cs"` and `"*ViewModel.cs"`; check: removing the `bin` exclusion or the `StringComparer.Ordinal` ordering from `SourceFilesUnder` turns it red, and it is green after the revert.

## Decisions

- Track: Standard (Gate 1, approved as recommended).
- Branch: `test/theme-scanner-rows`, type `test`.
- Row 78 takes its first remedy, the new test. `AppSourceFiles` is not made to delegate to `SourceFilesUnder`; the public member stays byte-identical.
- The spec phase measures, on this tree, whether each injection row 78 names (dropping the `bin` exclusion, dropping the `StringComparer.Ordinal` ordering from `SourceFilesUnder`) actually turns the new fact red; an injection that cannot is reported at Gate 2 rather than assumed.
- Every demonstration injects into the code under test (the probe or the reader), never into the test's expected value, and is reverted byte-identically.
- No production file changes; human checks: none.
- Gate 3 removes backlog lines 76 and 78.
