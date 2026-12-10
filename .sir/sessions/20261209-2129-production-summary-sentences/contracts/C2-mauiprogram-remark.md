# C2: Correct the `<remarks>` on `MauiProgram.DatabasePathOverride`

Session 20261209-2129-production-summary-sentences. Frozen at Gate 2. Every figure below was measured by the architect in the worktree `C:/dm-wt/20261209-2129-production-summary-sentences` at `cd50df4`, or on the architect's scratch copy of `src/DungeonMaster.App/MauiProgram.cs` with section 2's target applied ("predicted"), with the command beside it. The instruments are those of C1 section 2 (`C1-production-summary-sentences.md` beside this file), used unchanged. Every rule here is a rule whose end state is `applied`; none is an operation another task calls.

## 1. The defect and the rule

`src/DungeonMaster.App/MauiProgram.cs` lines 23-33 at `cd50df4` are the `<remarks>` element of `DatabasePathOverride` (`<TAB>/// <remarks>` at 23, `<TAB>/// </remarks>` at 33). Its first sentence, lines 24-25, reads `A process-wide static rather than a parameter because the only production call site is <c>MauiWinUIApplication.CreateMauiApp()</c>, which takes none.` It is false in two ways: there are two production call sites, and neither is `MauiWinUIApplication.CreateMauiApp()`. Measured at `cd50df4`: `grep -rlF --include=*.cs --exclude-dir=bin --exclude-dir=obj 'MauiProgram.CreateMauiApp()' C:/dm-wt/20261209-2129-production-summary-sentences/src/DungeonMaster.App` prints exactly two paths, `.../src/DungeonMaster.App/Platforms/MacCatalyst/AppDelegate.cs` and `.../src/DungeonMaster.App/Platforms/Windows/App.xaml.cs`; each holds `protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();` (AppDelegate.cs:12, App.xaml.cs:28), a parameterless override. `net10.0-maccatalyst` is one of App's three target frameworks (`DungeonMaster.App.csproj:9`), so both are production entry points. The predicted remark does not contain the literal `MauiProgram.CreateMauiApp()`, so the census above is not changed by the edit.

- R1. The first sentence is reworded to name both platform entry points and keep the reason (the entry points take no parameter). `<see cref="CreateMauiApp"/>` resolves inside `MauiProgram` (the same cref already appears at `MauiProgram.cs:48`); the two platform files are named with `<c>`, not `cref`, because their types exist only in their own target framework.
- R2. The element is put in the dotnet-format section 9 form ("## 9. XML Documentation Comments", `disciplines/backend.md` line 413, rule at line 421): at `cd50df4` its nine text lines break four of its five sentences across lines, and rewording the first sentence alone would leave the second (`Single-writer: the test`) starting mid-line. Each of the five sentences goes on its own `<TAB>///<TAB><TAB>` line. Sentences 2-5 keep their words exactly: the architect joined base lines 24-32 with single spaces, split at `(?<=\.)\s+(?=[A-Z0-9<("])`, and the last four pieces equal the predicted lines 25-28 after `///<TAB><TAB>` (Python comparison, `True`).
- R3. Nothing else in the file changes: no other `///` line and no code line. Lines 19-21 of the `<summary>` above (which say "Set before the WinUI application starts") restate no call-site claim and stay as they are. A search of `src` for `only production call site` and `production call site` (Grep tool, case-insensitive, `*.cs`) found only line 24 at `cd50df4`, so no other sentence restates the corrected claim.

Writing the file (`.sir/lessons.md` line 20 at `cd50df4`): `Edit` only, never `Write` and never `sed -i`; no `new_string` ends on whitespace.

## 2. Target

Base lines 24-32 (nine lines) become target lines 24-28 (`<TAB>` is one tab byte; every line CRLF-terminated; line 23 `<TAB>/// <remarks>` and the closer, now line 29, unchanged):

```text
<TAB>///<TAB><TAB>A process-wide static rather than a parameter because the production callers of <see cref="CreateMauiApp"/> are the two platform entry points, the <c>CreateMauiApp()</c> overrides in <c>Platforms/Windows/App.xaml.cs</c> and <c>Platforms/MacCatalyst/AppDelegate.cs</c>, which take none.
<TAB>///<TAB><TAB>Single-writer: the test host fixture sets it before <c>Application.Start</c> and nothing writes it afterwards.
<TAB>///<TAB><TAB>When it is set it wins and the command line is not read, so the test host's own arguments cannot redirect the database.
<TAB>///<TAB><TAB>The out-of-process route is the launch switch <c>--database-path</c>, followed by a fully qualified path, which a process starting the application (the UI test harness) passes on its command line; see <see cref="DatabasePathSelection"/>.
<TAB>///<TAB><TAB>Either route is a declared configuration value, not one inferred from an environment name or an environment variable.
```

## 3. Figures (T4)

The T4 command: `python -I C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261209-1756-app-summary-docs/contracts/summary_shape.py shape C:/dm-wt/20261209-2129-production-summary-sentences/src/DungeonMaster.App MauiProgram.cs`. Its outputs are frozen beside this file as `shape-T4-base-cd50df4.txt` and `shape-T4-expected.txt` (LF; they differ in the file line only, 2 `<`/`>` lines).

```text
base:      MauiProgram.cs LF=256 CR=256 LONECR=0 BOM=0 SUMMARIES=5 SUMBLOCKS=5 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=2ad194d962f40ff7 CODEX=5a1a8585c1ebffcc DOCW=5ef1b0ae78e766d0 DOCX=4df2f2fd606b0857
predicted: MauiProgram.cs LF=252 CR=252 LONECR=0 BOM=0 SUMMARIES=5 SUMBLOCKS=5 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=2ad194d962f40ff7 CODEX=5a1a8585c1ebffcc DOCW=f9d09f288375c230 DOCX=2a85a4cedb9395b4
TOTAL (both): TOTAL FILES=1 SUMMARIES=5 SUMBLOCKS=5 NOTFORM=0 FILESNOTFORM=0 MIDSENT=0 XMLBAD=0
```

CODE and CODEX unchanged (no code line moves); LF -4 (nine lines become five); DOCW changes (sentence 1's words change); DOCX is the fingerprint of section 2's exact bytes together with every other `///` line of the file. `summary_shape.py` does not parse `<remarks>`, so NOTFORM and MIDSENT cannot see this element; DOCX is the discriminator.

Literal checks on the file (`grep -cF <literal> C:/dm-wt/20261209-2129-production-summary-sentences/src/DungeonMaster.App/MauiProgram.cs`), base then predicted: `the only production call site` 1 then 0; `MauiWinUIApplication.CreateMauiApp()` 1 then 0; `<c>Platforms/Windows/App.xaml.cs</c>` 0 then 1; `<c>Platforms/MacCatalyst/AppDelegate.cs</c>` 0 then 1.

## 4. Controls on the finished file

As C1 section 5: a copy of the finished `MauiProgram.cs` at `<copy root>/MauiProgram.cs` in the implementer's or reviewer's scratch directory, never the worktree, one byte replacement in Python on bytes, old bytes occurring once. `\r`, `\n`, `\t` are the single bytes 0x0D, 0x0A, 0x09; each printed line begins `MauiProgram.cs `, omitted here.

| Control | Old bytes (occur once) | New bytes | `summary_shape.py shape <copy root> MauiProgram.cs` printed |
|---|---|---|---|
| a. changed word | `which take none.` | `which take no argument.` | `LF=252 CR=252 LONECR=0 BOM=0 SUMMARIES=5 SUMBLOCKS=5 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=2ad194d962f40ff7 CODEX=5a1a8585c1ebffcc DOCW=ae8061cc3f98d342 DOCX=93a434619cc70b9d` |
| b. sentence broken mid-line | `\t///\t\tSingle-writer: the test host fixture sets it before <c>Application.Start</c> and nothing writes it afterwards.\r\n` | `\t///\t\tSingle-writer: the test host fixture sets it before\r\n\t///\t\t<c>Application.Start</c> and nothing writes it afterwards.\r\n` | `LF=253 CR=253 LONECR=0 BOM=0 SUMMARIES=5 SUMBLOCKS=5 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=2ad194d962f40ff7 CODEX=5a1a8585c1ebffcc DOCW=f9d09f288375c230 DOCX=538626145101090b` |
| c. one LF terminator | `\t///\t\tSingle-writer: the test host fixture sets it before <c>Application.Start</c> and nothing writes it afterwards.\r\n` | `\t///\t\tSingle-writer: the test host fixture sets it before <c>Application.Start</c> and nothing writes it afterwards.\n` | `LF=252 CR=251 LONECR=0 BOM=0 SUMMARIES=5 SUMBLOCKS=5 NOTFORM=0 MIDSENT=0 XMLBAD=0 CODE=2ad194d962f40ff7 CODEX=5a1a8585c1ebffcc DOCW=f9d09f288375c230 DOCX=2a85a4cedb9395b4` |

What each shows: (a) DOCX and DOCW see a changed word; (b) DOCX sees a sentence re-wrapped, DOCW does not, and nothing else here sees it; (c) CR=LF sees a lost CR, DOCX (CR excluded) does not.
