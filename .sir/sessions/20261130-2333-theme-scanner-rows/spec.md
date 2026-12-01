# theme-scanner-rows

Close two test-only rows of `.sir/backlog.md` in `src/DungeonMaster.Tests/App/Theme`: the typography probe learns the `<Setter.Value>` element form, and a new fact pins `RepoPaths.ReadAppSources` to `RepoPaths.AppSourceFiles`.

## Context

Base: `main` at `695bab2`. Both rows were re-measured there for this spec.

- **Row from 20261118-2110-decided-test-rows** (typography probe). `PropertyOffences` (`ThemeHygieneTests.cs:515-557`) reads only two forms: an attribute named for the property, and a `Setter` whose `Value` is an attribute. A `Setter` whose value is a `<Setter.Value>` child element is not read. `XamlPropertyOffenders` (`:476-498`) is the probe that the typography facts and their synthetic controls share. The allow-list self-check `StillOffends(ThemeDocument)` (`:368-390`) also calls `PropertyOffences`. The App tree holds no `Setter.Value` at all: `grep -rn --include=*.xaml 'Setter.Value' <worktree>/src/DungeonMaster.App --exclude-dir=obj --exclude-dir=bin | wc -l` prints 0. The control, `<Setter ` with `-rln`, prints 11 files. So only synthetic controls can show the probe reaches the new form.
- **Row from 20261130-2035-source-scan-readers** (reader equality). The private `SourceFilesUnder` (`RepoPaths.cs:278-297`) copies the body of the public `AppSourceFiles` (`:57-74`), and `ReadAppSources` enumerates through it. No test compares the two populations. Measured in the worktree after a solution build:
  - `"*.cs"` matches 74 paths. With the `bin` exclusion dropped it matches 78, because a build copies 4 `Assets/ObjectAssets/*.cs` files under `bin/Debug/net10.0-windows10.0.19041.0/win-x64`.
  - For `"*.cs"`, raw enumeration order first differs from ordinal order at index 3.
  - `"*ViewModel.cs"` matches 6 paths. Neither injection the row names affects it.
  - The architect ran each injection on a scratch copy and confirmed this.

## Definition of done

1. `PropertyOffences` reads a third form, the `Setter` element form, exactly as C1 §1.1-1.2 freezes it: the value is the trimmed text of each `Setter.Value` child, reported at the Setter's line as `Setter Property="X" Setter.Value="v"`. Forms 1 and 2 report exactly what they did at `695bab2`.
2. A synthetic positive control fed through `XamlPropertyOffenders` reports S1 (`FontSize`, `<x:Double>14</x:Double>`) and S2 (`FontFamily`, `<x:String>EBGaramondRegular</x:String>`). A red step against the `695bab2` probe shows it failing on its assertions.
3. A synthetic negative control whose child element is `<StaticResource Key="…" />` reports nothing for S3 (FontSize) or S4 (FontFamily). An injected defect that reads nested attribute values turns it red through S4.
4. Every doc comment in `ThemeHygieneTests.cs` that lists the forms read names all three. The `RepoPathsSourceReaderTests` class summary no longer claims every test uses a constructed layout.
5. A Theory in `RepoPathsSourceReaderTests.cs` asserts that the paths `ReadAppSources(p)` returns equal `AppSourceFiles(p)` in order, for `"*.cs"` and `"*ViewModel.cs"`.
6. Dropping the `bin` exclusion from `SourceFilesUnder` turns the `"*.cs"` row red. It is green after a byte-identical revert.
7. Dropping the `StringComparer.Ordinal` ordering from `SourceFilesUnder` turns the `"*.cs"` row red. It is green after a byte-identical revert.
8. `RepoPaths.cs` ends byte-identical to `695bab2`, so `AppSourceFiles` does not delegate. No production file (anything outside `src/DungeonMaster.Tests`) is in the session's diff.
9. `dotnet build src/DungeonMaster.sln` reports 0 warnings and 0 errors. `dotnet test src/DungeonMaster.sln --no-build` passes in full: DungeonMaster.Tests 1047, App.UnitTests 217, App.Tests 149.
10. Gate 3 removes the two backlog rows this session closes, identified by source session and subject: 20261118-2110-decided-test-rows (`<Setter.Value>` element form) and 20261130-2035-source-scan-readers (`SourceFilesUnder` equality test).
11. Changing `SourceFilesUnder`'s `searchPattern` argument to `"*.cs"` turns the `"*ViewModel.cs"` row red. It is green after a byte-identical revert. Without this, that row is shown able to fail by no demonstration.

## Scope

Two test files change: `ThemeHygieneTests.cs` (T1) and `RepoPathsSourceReaderTests.cs` (T2). `RepoPaths.cs` is edited only transiently, for T2's injections. Every demonstration injects into the code under test and never into a test's expected value.

### Not in scope

- Making `AppSourceFiles` delegate to `SourceFilesUnder` (the row's second remedy). The discussion took the first; `RepoPaths.cs` stays byte-identical (item 8 carries it).
- Any production file (item 8 carries it, checked by the orchestrator from git).
- Reading a literal held in an attribute of a nested element inside `Setter.Value`, such as `<OnPlatform><On Platform="WinUI" Value="14" /></OnPlatform>`, and reading a `<Setter.Property>` property element. The App tree holds no `Setter.Value` at all, so neither shape exists today. No backlog row is filed.
- Human checks: none.

## Assumptions

| Question | Answer | Rung | Evidence |
|---|---|---|---|
| What is the element form's value? | The `Setter.Value` child's `XElement.Value` (all descendant text), trimmed. An element carrying its value only in attributes reads as empty and is never bare. | judgment | C1 §1.1-1.2. The architect measured that StaticResource reads as empty in scratch. |
| Which `x` namespace URI goes in `SyntheticDocument`? | `http://schemas.microsoft.com/winfx/2009/xaml` | repo | `src/DungeonMaster.App/App.xaml:3` |
| Are the negative control's token keys real? | `DmFontSizeBody` and `DmFontBody` | repo | `Resources/Theme/Typography.xaml:35`, `:20` |
| New Theory, or rows on the existing self-check Theory? | Three rows appended to `ADocumentWhoseOnlyTypographyIsASetterStillOffendsOnlyWhenTheSetterValueIsBare`. Its name and summary still hold for the element form. | judgment | `ThemeHygieneTests.cs:245-271` |
| Can T1 and T2 build concurrently? | No. Both build and test `DungeonMaster.Tests` and share its `obj/` and `bin/`, so T2 runs after T1. | repo | Both owned files are in `src/DungeonMaster.Tests/DungeonMaster.Tests.csproj`. |
| Where are defects injected? | T1 injects into `ThemeHygieneTests.cs`. T2 injects into `RepoPaths.cs`, which every `RepoPaths` caller in the test project compiles against. The serial chain already orders them. | repo | manifest `dependsOn` |
| Can the `bin` injection bite on this tree? | Yes, for `"*.cs"` only, and only once a solution build has copied the 4 `Assets/ObjectAssets/*.cs` files under App `bin/`. T2 checks this precondition before injecting. | repo | `find <worktree>/src/DungeonMaster.App/bin -name '*.cs' \| wc -l` prints 4 after a fresh worktree build |
| What is each task's test-count baseline? | T1: 1040 at `695bab2`, plus 5, gives 1045. T2: 1045 at its startRef, plus 2, gives 1047. | repo | Probe `dotnet test` gave 1040. Architect scratch runs gave 1045 and 1047. |
| What does the ordering injection turn red? | Only the new `"*.cs"` row. The existing constructed-layout test's two files already enumerate in ordinal order. | repo | Architect scratch run: Failed 1 |

## Contracts

- [C1 - scanner rows](contracts/C1-scanner-rows.md): the three forms, the `SyntheticDocument` root line, S1-S4, the report text, the tests each task adds, the doc-comment rules, and the `RepoPaths.cs` sha256. It declares no operation.

## Open questions

None.
