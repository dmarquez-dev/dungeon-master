# C3 — Tooling rows: dotnet-ef pin (:24), EF model-change CI check (:23), MAUIG2045 experiment (:12), Windows TFM first and MSB3270 (:38)

Session `20261217-1950-test-and-tooling-batch`. Base: `main` at `9c173b9`. Names `$C`, `$WT` and `<S>` as in C1.
Every result below was measured by the architect on the scratch build worktree `C:/dm-wt/20261217-1950-arch`
(detached at `9c173b9`), with the command named; the logs were scratch logs and are not part of this contract.
`env -C <dir> <command>` runs a command with `<dir>` as its working directory without a `cd` (GNU coreutils 8.32 in
Git Bash); `dotnet ef` resolves a local tool only from the working directory, so every `dotnet ef` command here uses it.

## 1. Row :24 — repository-local tool manifest (T6, discussion D6)

**1.1 The file.** `.config/dotnet-tools.json`, the 13 lines of `$C/dotnet-tools.expected.json`, CRLF, ending in CRLF
(`.editorconfig` line 8 `end_of_line = crlf`, line 9 `insert_final_newline = true`; section `[*.{json,yml,yaml}]`
lines 41-43, two-space indent):

```
{
  "version": 1,
  "isRoot": true,
  "tools": {
    "dotnet-ef": {
      "version": "10.0.11",
      "commands": [
        "dotnet-ef"
      ],
      "rollForward": false
    }
  }
}
```

This is exactly what `dotnet tool install dotnet-ef --version 10.0.11 --tool-manifest <file>` writes, except that the
tool omits the final newline. Write it as bytes, not with the dotnet commands: on SDK 10.0.403 `dotnet new
tool-manifest` creates `dotnet-tools.json` at the repository root, not under `.config/` (architect's run), and the
root file must not exist. 10.0.11 is the `Microsoft.EntityFrameworkCore.Design` version of `Directory.Packages.props`
line 22; the NuGet cache also holds a newer `dotnet-ef` 10.0.15, which is not chosen because the tool's version is
compared with the project's EF Core runtime version.

**1.2 Measured.** After `env -C <tree> dotnet tool restore` (`Restore was successful.`):
`env -C <tree> dotnet ef --version` prints `Entity Framework Core .NET Command-line Tools` / `10.0.11`; the same
command with a working directory outside the repository (`env -C <S> dotnet ef --version`) prints `10.0.3`, the
global tool, untouched. `env -C <tree> dotnet ef migrations has-pending-model-changes --project src/DungeonMaster.Infrastructure`
prints `Build started...`, `Build succeeded.`, `No changes have been made to the model since the last migration.` and
exits 0, with no line containing `is older than that of the runtime`. Without the manifest (the architect's copy
with `.config/dotnet-tools.json` moved aside, and the orchestrator's probe at `9c173b9` in `state.json`) the same
command printed `The Entity Framework tools version '10.0.3' is older than that of the runtime '10.0.11'. Update the
tools for the latest features and bug fixes. …` once (`grep -c 'is older than that of the runtime'` 1), then
`No changes have been made to the model since the last migration.`, exit 0.

## 2. Row :23 — the pull-request workflow (T6, discussion D5)

**2.1 The file.** `.github/workflows/ef-model-check.yml`, the 21 lines of `$C/ef-model-check.expected.yml`, CRLF,
ending in CRLF, two-space indent and no tab (YAML forbids tab indentation; `.editorconfig` lines 41-43):

```
name: EF Core model check

on:
  pull_request:
    branches:
      - main

jobs:
  pending-model-changes:
    name: No pending EF Core model changes
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v7

      - uses: actions/setup-dotnet@v6
        with:
          global-json-file: global.json

      - run: dotnet tool restore

      - run: dotnet ef migrations has-pending-model-changes --project src/DungeonMaster.Infrastructure
```

Evidence for the versions and the input (external, fetched 2026-12-17 with `gh api`): `repos/actions/checkout/releases/latest`
is `v7.0.1` and its README uses `actions/checkout@v7`; `repos/actions/setup-dotnet/releases/latest` is `v6.1.0`, its
README uses `actions/setup-dotnet@v6`, documents the `global-json-file` input, and states that `rollForward`
`latestPatch` is honoured, which `global.json` (`10.0.400`, `latestPatch`) uses. The job needs no MAUI workload:
`src/DungeonMaster.Infrastructure` targets `net10.0` and references only `DungeonMaster.Domain` and
`DungeonMaster.Application` (its csproj lines 4-5, 17). No YAML parser is available on this machine (`python -c
"import yaml"` failed), so the file's validity is first shown by GitHub on this session's own pull request, after
Gate 3 (D5).

**2.2 The must-fail control (an injection, live in the worktree).** The model change: in
`src/DungeonMaster.Infrastructure/Persistence/Configurations/DungeonConfiguration.cs`, lines 47-49 read
`→→builder.Property(dungeon =>` / `→→→dungeon.Name)` / `→→→.IsRequired()`; the injection replaces line 49 with
`→→→.IsRequired(false)` (an Edit keyed on `dungeon.Name)` plus the next line, since `.IsRequired()` occurs three times
in the file, at 49, 62 and 66). Measured: the check printed `Changes have been made to the model since the last
migration. Add a new migration.` and exited 1; reverted, the file was byte-identical to `9c173b9` (`cmp`).
**Near miss, do not use:** `.HasMaxLength(2000)` to `2001` at line 54 is invisible to the check on this SQLite model
(measured: `No changes have been made …`, exit 0), so a max-length edit cannot serve as the control.

## 3. Row :12 — the MAUIG2045 experiment (T7, discussion D9)

**3.1 Sites at `9c173b9`.** `src/DungeonMaster.App/ViewModels/CreateDungeonViewModel.cs:56` reads
`→[RelayCommand(CanExecute = nameof(CanCreate))]` above `→private async Task CreateAsync()`; `:82` is a plain
`[RelayCommand]` on `private void Cancel()`. `src/DungeonMaster.App/Views/CreateDungeonPopup/CreateDungeonPopup.xaml:130`
reads six tabs then `Command="{Binding CreateCommand, x:DataType={x:Null}}"`; the same attribute text also occurs at
line 50, inside the comment, so the XAML edit is keyed on line 130's six leading tabs plus its next line
`CharacterSpacing="1">`. The comment spans lines 17-58. The XAML file has a UTF-8 BOM and 142 CRLF lines (`fcheck.pl`:
`CR=142 LF=142 CRLF=142 loneCR=0 BOM=yes`).

**3.2 Four builds, each `dotnet build $WT/src/DungeonMaster.App/DungeonMaster.App.csproj -f net10.0-windows10.0.19041.0 --no-incremental`:**

| Leg | Edit in place | Architect's result |
|---|---|---|
| M (must fire) | line 130 becomes six tabs + `Command="{Binding NoSuchCommand}"` | `CreateDungeonPopup.xaml(130,8): error MAUIG2045: Binding: Property "NoSuchCommand" not found on "global::DungeonMaster.App.ViewModels.CreateDungeonViewModel". …`, `grep -c MAUIG2045` 2, exit 1 |
| K (control) | line 130 becomes six tabs + `Command="{Binding CreateCommand}"`; line 56 unchanged | `grep -c MAUIG2045` 0, `0 Error(s)`, exit 0 |
| E (experiment, D9) | as K, and line 56 becomes `→[RelayCommand]` | `grep -c MAUIG2045` 0, `0 Error(s)`, exit 0 |
| G (generated source) | K, then E, each rebuilt with `-p:EmitCompilerGeneratedFiles=true -p:CompilerGeneratedFilesOutputPath=<S>/gen-K` (`<S>/gen-E`) | in `Microsoft.Maui.Controls.SourceGen/Microsoft.Maui.Controls.SourceGen.XamlGenerator/Views_CreateDungeonPopup_CreateDungeonPopup.xaml.xsg.cs`, in both: 7 `Path = "` lines, 6 `= CreateTypedBindingFrom_bindingExtension` lines, 1 `= new global::Microsoft.Maui.Controls.Binding(` line (the `CreateCommand` binding); `CancelCommand` is a `TypedBinding` (`getter: source => (source.CancelCommand, true)`) |

K also built clean for all three App TFMs (no `-f`), `grep -c MAUIG2045` 0. So at `9c173b9` the generator no longer
reports `CreateCommand` (the 2026-09-01 diagnostic quoted in the comment), yet still binds it by reflection with or
without `CanExecute`; leg M shows the build still surfaces MAUIG2045 for a real missing property. Both edits are reverted
after the legs, and both files are then byte-identical to `9c173b9`.

**3.3 Outcome table and the comment.** The outcome is decided by legs K and E. Lines 54-58 of the XAML (the closing
paragraph of the comment, through `-->`) are replaced by exactly one block of `$C/popup-comment-outcomes.txt`, nothing
else in the file changing (D9: no behaviour change, the opt-out at line 130 stays):

| K prints MAUIG2045 for `CreateCommand` | E prints it | Block | Statement |
|---|---|---|---|
| no | no | `OUTCOME-X` (the architect's measured outcome) | the diagnostic is gone, the fallback stays, CanExecute is not the cause |
| yes | no | `OUTCOME-Y` | CanExecute is the cause |
| yes | yes | `OUTCOME-Z` | CanExecute is not the cause |
| no | yes | none: stop and escalate | not a state D9 or this contract foresees |

`OUTCOME-X` is 10 lines and `OUTCOME-Y` and `OUTCOME-Z` 7 each, so the file grows by 5 or 2 lines (147 or 144 CRLF
lines, BOM kept). The architect's copy with `OUTCOME-X` in place printed `fcheck.pl`
`CR=147 LF=147 CRLF=147 loneCR=0 BOM=yes SPACELED=0 BLANK=14`, built clean (App Windows target, then the solution,
`0 Warning(s)` `0 Error(s)`) and passed every suite at its base count. The block is extracted with
`perl -ne 'print if /^# BEGIN OUTCOME-X/../^# END OUTCOME-X/' $C/popup-comment-outcomes.txt | grep -v '^# '`.

## 4. Row :38 — Windows TFM first, and MSB3270 (T8, discussion D10)

**4.1 The reorder.** `src/DungeonMaster.App/DungeonMaster.App.csproj:9` becomes
`→→<TargetFrameworks>net10.0-windows10.0.19041.0;net10.0;net10.0-maccatalyst</TargetFrameworks>`. The comment at lines
4-8 describes what the plain `net10.0` TFM is for, not its position, and stays true. No `packages.lock.json` changed
after the reorder's restores (architect's `cmp` of all nine against their pre-reorder copies).

**4.2 Reproduction with Visual Studio's MSBuild.** `"/c/Program Files (x86)/Microsoft Visual Studio/Installer/vswhere.exe" -latest -prerelease -products '*' -requires Microsoft.Component.MSBuild -find 'MSBuild/**/Bin/MSBuild.exe'`
prints `C:\Program Files\Microsoft Visual Studio\18\Community\MSBuild\Current\Bin\MSBuild.exe`. The run:

```
"/c/Program Files/Microsoft Visual Studio/18/Community/MSBuild/Current/Bin/MSBuild.exe" C:/dm-wt/20261217-1950-test-and-tooling-batch/src/DungeonMaster.sln -restore -t:Rebuild -p:Configuration=Debug -nologo
```

Measured, before and after the reorder alike: `error MSB3270: There was a mismatch between the processor
architecture of the project being built "MSIL" and the processor architecture of the reference
"…\src\DungeonMaster.App\bin\Debug\net10.0-windows10.0.19041.0\win-x64\DungeonMaster.App.dll", "AMD64". …
[…\src\DungeonMaster.App.Tests\DungeonMaster.App.Tests.csproj]`, `grep -c 'error MSB3270'` 2 (the error and its
repeat in the summary), `    1 Error(s)`, exit 1. The row's inferred cause is therefore confirmed, and the reorder
alone does not fix it: App.Tests (an MSIL library, `net10.0-windows10.0.19041.0`) references the App's `win-x64`
build. `dotnet build` of the solution does not report it (0 warnings at `9c173b9`, state.json probe).

**4.3 The fix.** In `src/DungeonMaster.App.Tests/DungeonMaster.App.Tests.csproj`, after line 12
(`→→<AppxGeneratePriEnabled>false</AppxGeneratePriEnabled>`), insert these 8 lines (the comment form of that file's
lines 13-20):

```
→→<!--
→→→Visual Studio's MSBuild fails the solution build with MSB3270, an error under
→→→TreatWarningsAsErrors, because this test library is otherwise built as MSIL while it references
→→→the AMD64 DungeonMaster.App.dll of the net10.0-windows10.0.19041.0 target (win-x64);
→→→`dotnet build` does not report it. Building the library for x64 matches the reference
→→→(measured 2026-12-17 with Visual Studio 18's MSBuild.exe).
→→-->
→→<PlatformTarget>x64</PlatformTarget>
```

Measured with the property in place: the same MSBuild run printed no `MSB3270` (`grep -c MSB3270` 0), `0 Error(s)`,
exit 0; then `dotnet build <tree>/src/DungeonMaster.sln --no-incremental` printed `0 Warning(s)`, `0 Error(s)` with
`DungeonMaster.App ->` lines for all three TFMs, and `dotnet test --no-build` passed 238, 1065 and 152, exit 0. No lock
file changed. Alternatives not taken: `<RuntimeIdentifier>win-x64</RuntimeIdentifier>` on App.Tests moves its output
under `win-x64/` and adds RID sections to its lock file (`.sir/lessons.md` line 42 notes VS restores already do);
suppressing MSB3270 hides a real architecture mismatch.

**4.4 What only a person can check.** Whether F5 in Visual Studio now starts the Windows app (DoD13) is the user's
check at Gate 3; no task can press F5.

## 5. Schedule facts

- **Concurrency.** The toolchain cannot build concurrently in one worktree (C1 section 7). T6's `dotnet ef` builds
  Infrastructure, Domain and Application; T7's build compiles those and App, App.Core; T1, T8 and T9 build the solution.
  These five run one after another: T1, T6, T7, T8, T9. T2-T5 build nothing and run beside T6 and T7, whose builds
  compile none of the test projects T2-T5 edit.
- **Injections live in the worktree.** T6: `DungeonConfiguration.cs` line 49 (section 2.2), read by any build of
  Infrastructure, App or the solution. T7: `CreateDungeonViewModel.cs:56` and `CreateDungeonPopup.xaml:130` (section
  3.2), read by any build of App or the solution. While either is live no other task builds: T6 and T7 are ordered,
  T8 and T9 come after both, and T2-T5 do not build. T1, T2-T5, T8 and T9 inject nothing into a worktree file (T8's
  must-fire is its own intermediate state, the reorder before the fix; T9's defect copies are in its scratch).
