# C3 — Lock files: one App.Tests lock for Visual Studio and the CLI, and the App lock refresh

Session `20261218-2243-startup-and-conventions-batch`. Frozen at Gate 2. Owner: T6. Worktree
`C:/dm-wt/20261218-2243-startup-and-conventions-batch`, base `60472ab`; paths below are relative to it.

## 1. Mechanism (measured)

- `Microsoft.Windows.SDK.BuildTools.MSIX.MrtCore.PriGen.targets`, in the `build/` folder of NuGet package
  `microsoft.windows.sdk.buildtools.msix` 1.7.20250829.1, sets
  `<RuntimeIdentifiers Condition="'$(RuntimeIdentifiers)'=='' and ...">win-x86;win-x64;win-arm64</RuntimeIdentifiers>`
  (located with `dotnet msbuild -pp` on the App.Tests project).
- `dotnet restore` evaluates the project with `ExcludeRestorePackageImports=true`, so that package `.targets` is
  not imported and `RuntimeIdentifiers` is empty: the lock holds the single target `net10.0-windows10.0.19041`.
- Visual Studio's restore evaluates with package imports, sees three RIDs, and writes
  `net10.0-windows10.0.19041/win-arm64`, `/win-x64` and `/win-x86` sections (117 added lines — reproduced
  exactly in a scratch copy by setting those three RIDs in the csproj and running `dotnet restore`).
- The two evaluations, on `src/DungeonMaster.App.Tests/DungeonMaster.App.Tests.csproj` at `60472ab`:
  `dotnet msbuild <csproj> -getProperty:RuntimeIdentifiers` prints `win-x86;win-x64;win-arm64`;
  `dotnet msbuild <csproj> -getProperty:RuntimeIdentifiers -p:ExcludeRestorePackageImports=true` prints an empty
  line. `RuntimeIdentifier` (singular) is empty in both.

## 2. The fix

`src/DungeonMaster.App.Tests/DungeonMaster.App.Tests.csproj` sets `<RuntimeIdentifiers>win-x64</RuntimeIdentifiers>`
in the property group that sets `PlatformTarget` `x64`, with an XML comment naming the package targets file
above and why the property is set (both restores then evaluate the same RID graph). It sets no singular
`RuntimeIdentifier` (that changes `OutDir`, which `CopyAppPriForTestHost` and test discovery depend on).

Measured on a scratch copy of the tree at `60472ab` with only that property added:

- both `getProperty` evaluations above print `win-x64`;
- `dotnet restore` adds **39** lines to `src/DungeonMaster.App.Tests/packages.lock.json`: one
  `net10.0-windows10.0.19041/win-x64` section, starting at line 658, holding Win2D, WebView2,
  WindowsAppSDK.Foundation, `SQLitePCLRaw.lib.e_sqlite3`, EventLog and Speech entries
  (`diff --strip-trailing-cr` of base and result is one hunk `656a657,695`);
- the resulting file: `python eol.py` prints `CRLF=697 LONECR=0 BARELF=0 BOM=0 FINAL=NONE`; `sha256sum` prints
  `2ae9c36f143e8d8ea17be4c08fb7ec0868a183c74fe69f7f3831772e9fad2b90`;
- a second `dotnet restore`, a `dotnet restore --force`, and a `dotnet build --no-incremental` of the solution
  each leave it byte-identical; the build printed `0 Warning(s)` and `0 Error(s)`;
- App.Tests output stays at `bin/Debug/net10.0-windows10.0.19041.0/`, and `dotnet test` of App.Tests on that
  build printed `Passed: 152` of `Total: 152`.

The base App.Tests lock: `CRLF=658 ... FINAL=NONE`, sha256 `c6a7cc93c5ddb10568571d94ff0856a9cc3eb8bde6b66790bc8ffe9b1aec30d4`.

## 3. The App lock refresh

`src/DungeonMaster.App/packages.lock.json` is rewritten by every restore on this machine (the worktree held the
rewrite before the session started). `diff --strip-trailing-cr` of `60472ab`'s blob against it: the three
`net10.0-maccatalyst26.5` target names become `net10.0-maccatalyst27.3` (lines 382, 752, 759), and
`Microsoft.NET.ILLink.Tasks` moves from `10.0.14` to `10.0.16` with its `contentHash` (lines 424-426) — 6 lines
changed, none added. Rewritten file: `CRLF=1356 LONECR=0 BARELF=0 BOM=0 FINAL=NONE`, sha256
`fe45e2d9a4c89d1fe7d05219002f86957e9849d62a30dbb73247a1f318214822`; the scratch build above left it byte-identical.
The drivers are machine state, not repository state: the installed maccatalyst workload's platform version and
the SDK's implicit ILLink package version (`global.json` pins `10.0.400` with `latestPatch`).

Gate 2 D2 put it in scope: T6 owns the file and its refreshed bytes are committed with T6's commit.

## 4. What Visual Studio may still do (H3)

No CLI command evaluates as Visual Studio does, so H3 is the instrument for the Visual Studio half. Predicted:
after a Visual Studio restore and after a `dotnet restore src/DungeonMaster.sln`,
`git diff -- src/DungeonMaster.App.Tests/packages.lock.json` prints nothing. If Visual Studio still writes
`win-arm64`/`win-x86` sections, the property did not reach Visual Studio's evaluation: D6 applies (Gate 3 trims
row :39 and keeps it open with that observation).
