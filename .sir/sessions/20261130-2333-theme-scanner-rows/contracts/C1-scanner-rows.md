<!-- frozen: 20261130-2333-theme-scanner-rows, Gate 2 -->

# C1 - Theme scanner rows: the `<Setter.Value>` element form and the reader equality fact

Producers: T1 (part 1), T2 (part 2). Markdown fallback: every member involved is private to, or a test in, the file that owns it, so no C# interface form applies. Declarations and rules only.

**This contract declares no operation.** Nothing here crosses a task boundary: `PropertyOffences`, `XamlPropertyOffenders`, `StillOffends(ThemeDocument)` and `SyntheticDocument` are private members of `src/DungeonMaster.Tests/App/Theme/ThemeHygieneTests.cs` (T1's file), and part 2 adds a test that calls the existing, unchanged `RepoPaths.ReadAppSources(string)` and `RepoPaths.AppSourceFiles(string)`. It exists to freeze the exact XAML forms, report text and test shapes both tasks build, so the Gate 2 reader signs them.

Line numbers are at `695bab2`.

## Part 1 - T1: the typography probe reads the `<Setter.Value>` element form

### 1.1 Forms read

`PropertyOffences(XElement element, string property, Func<string, bool> isBare)` (`ThemeHygieneTests.cs:515-557`) keeps its signature and reads three forms:

1. **Attribute form** (unchanged): an attribute of `element` whose local name `IsProperty`-matches `property` and whose value `isBare` accepts. Line: the attribute's. Text: `<LocalName>="<value>"`.
2. **Setter attribute form** (unchanged): `element` has local name `Setter`, a `Property` attribute that `IsProperty`-matches `property`, and a `Value` attribute that `isBare` accepts. Line: the Setter element's. Text: `Setter Property="<Property>" Value="<Value>"`, byte-for-byte the string `:555-556` builds today.
3. **Setter element form** (new): `element` has local name `Setter` and a `Property` attribute that `IsProperty`-matches `property`; for EACH child element of `element` whose local name is exactly `Setter.Value`, the value is that child's `XElement.Value` (the concatenation of all its descendant text nodes) with leading and trailing white space removed (`string.Trim()`), and an offence is reported when `isBare` accepts that value. Line: the Setter element's (`LineOf(element)`), not the `Setter.Value` child's. Text: `Setter Property="<Property>" Setter.Value="<trimmed value>"`.

Forms 2 and 3 are read independently: a Setter carrying both a `Value` attribute and a `Setter.Value` child (invalid XAML, but parseable XML) is examined under both, and each bare one yields its own offence, attribute form first.

### 1.2 Consequences that are part of the contract

- A `Setter.Value` whose content is an element carrying its value only in attributes, such as `<StaticResource Key="DmFontBody" />`, has empty text, and the empty string is bare to neither `IsBareFontSize` (`:666-670`) nor `IsBareFontFamily` (`:672-676`): never reported.
- **Not read, deliberately:** a literal held in an attribute of a nested element inside `Setter.Value` (for example `<OnPlatform><On Platform="WinUI" Value="14" /></OnPlatform>`), and a `<Setter.Property>` property element. The App tree holds no `Setter.Value` at all at `695bab2` (`grep -rn --include='*.xaml' 'Setter\.Value' src/DungeonMaster.App --exclude-dir=obj --exclude-dir=bin | wc -l` prints 0, worktree root), so neither shape exists to miss.
- `StillOffends(ThemeDocument)` (`:368-390`) calls `PropertyOffences` and inherits form 3 with no change of its own.
- No exception is introduced. A document that does not parse already fails at `XDocument.Parse`, unchanged.

### 1.3 `SyntheticDocument` (`:565-587`)

Its first line gains the XAML-language namespace declaration, so typed values can be written; the line count and every later line are unchanged, so a Setter passed as one string still lands on line 4, 5, ...:

```
<ContentPage xmlns="http://schemas.microsoft.com/dotnet/2021/maui" xmlns:x="http://schemas.microsoft.com/winfx/2009/xaml">
```

(The `x` URI is the one `src/DungeonMaster.App/App.xaml:3` declares.)

### 1.4 The synthetic Setter strings (exact XAML, one per line as passed)

| Id | XAML | `isBare` predicate | Reported |
|---|---|---|---|
| S1 | `<Setter Property="FontSize"><Setter.Value><x:Double>14</x:Double></Setter.Value></Setter>` | `IsBareFontSize` | yes, text `Setter Property="FontSize" Setter.Value="14"` |
| S2 | `<Setter Property="FontFamily"><Setter.Value><x:String>EBGaramondRegular</x:String></Setter.Value></Setter>` | `IsBareFontFamily` | yes, text `Setter Property="FontFamily" Setter.Value="EBGaramondRegular"` |
| S3 | `<Setter Property="FontSize"><Setter.Value><StaticResource Key="DmFontSizeBody" /></Setter.Value></Setter>` | `IsBareFontSize` | no |
| S4 | `<Setter Property="FontFamily"><Setter.Value><StaticResource Key="DmFontBody" /></Setter.Value></Setter>` | `IsBareFontFamily` | no |

`DmFontSizeBody` and `DmFontBody` are real keys (`src/DungeonMaster.App/Resources/Theme/Typography.xaml:35` and `:20`). S4 is the discriminating negative row: a reader that took the nested element's attribute values as the value would read `DmFontBody`, which `IsBareFontFamily` accepts. S3 cannot discriminate that defect, because `DmFontSizeBody` does not start with a digit.

### 1.5 Tests T1 adds (and nothing else)

- Fact `ElementFormBareFontSizeAndFontFamilySettersAreReportedByTheTypographyProbe`: `SyntheticDocument(S1, S2)` through `XamlPropertyOffenders` once with `FontSizeProperty`/`IsBareFontSize` and once with `FontFamilyProperty`/`IsBareFontFamily`; asserts, inside one `AssertionScope`, that the first result equals exactly `[ "<relative>:4 -> Setter Property=\"FontSize\" Setter.Value=\"14\"" ]` and the second exactly `[ "<relative>:5 -> Setter Property=\"FontFamily\" Setter.Value=\"EBGaramondRegular\"" ]`, where `<relative>` is `NativeRelativePath(document)`.
- Fact `ElementFormTokenSettersAreNotReportedByTheTypographyProbe`: `SyntheticDocument(S3, S4)` through `XamlPropertyOffenders` with each property/predicate pair; asserts, inside one `AssertionScope`, both results are empty.
- Three `InlineData` rows appended to the existing Theory `ADocumentWhoseOnlyTypographyIsASetterStillOffendsOnlyWhenTheSetterValueIsBare` (`:255-271`): `(S1, true)`, `(S2, true)`, `(S4, false)`.

Net: +2 Facts, +3 Theory rows = +5 test cases in `DungeonMaster.Tests`.

### 1.6 Doc comments

Every doc comment in the file that enumerates the forms the probe reads states all three. At `695bab2` those are `:35-36` (`FontSizeProperty`), `:44` (`FontFamilyProperty`), `:158` and `:175` (the two typography facts), `:465` (`XamlPropertyOffenders`) and `:502-503` (`PropertyOffences`). No doc comment in the file says the probe reads two forms.

## Part 2 - T2: `ReadAppSources` returns `AppSourceFiles`' paths in order

### 2.1 The test

In `src/DungeonMaster.Tests/App/Theme/RepoPathsSourceReaderTests.cs`, one Theory:

- Name: `ReadAppSourcesReturnsThePathsAppSourceFilesReturnsInTheSameOrder`.
- Rows: `[InlineData("*.cs")]`, `[InlineData("*ViewModel.cs")]`, exactly these two.
- Calls the PUBLIC `RepoPaths.ReadAppSources(string searchPattern)` (`RepoPaths.cs:94`, real `AppRoot`), projects each element's `Path`, and asserts with FluentAssertions' order-sensitive `Equal` that the sequence equals `RepoPaths.AppSourceFiles(searchPattern)` (`RepoPaths.cs:57`). No `BeEquivalentTo`, no re-sorting of either side, no expected value written by hand.

Net: +2 test cases in `DungeonMaster.Tests`.

### 2.2 The class summary

`RepoPathsSourceReaderTests.cs:10-12` says every layout is constructed in a temporary directory. It is amended so it stays true: the constructed layouts remain the rule for the vacuity cases, and the one equality Theory reads the real application tree.

### 2.3 Unchanged

`RepoPaths.cs` ends byte-identical to `695bab2`'s working-tree file (sha256 `56f0af8bff7050dda14385d98f81f28add26f5da568961dbb7e46d21596a416d`). `AppSourceFiles` is not made to delegate to `SourceFilesUnder` (discussion decision).

## Rules for both parts

- No shipped file cites a path under `.sir/`.
- Demonstrations inject into the code under test (`PropertyOffences` for T1, `SourceFilesUnder` in `RepoPaths.cs:278-297` for T2), never into a test's expected value, one injection live at a time, each reverted byte-identically before the next.
