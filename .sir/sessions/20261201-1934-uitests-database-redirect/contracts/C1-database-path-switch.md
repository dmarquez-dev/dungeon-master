<!-- frozen: 20261201-1934-uitests-database-redirect, Gate 2 -->

# C1 - the `--database-path` launch switch

The boundary between T1 (the app reads the switch) and T2 (the Appium harness writes it). The two sides share no assembly: `src/DungeonMaster.App.UiTests/DungeonMaster.App.UiTests.csproj` at `df6074b` has no `ProjectReference` (read in full), and the harness launches `DungeonMaster.App.exe` out of process. So the switch on the command line is the whole interface. Section 1 is that protocol. Section 2 is the app-side declaration T1 owns, frozen so that T2's literal and T1's parser agree. Section 3 is the harness side T2 owns.

Every line number below is at `df6074b`, read with `grep -n` or `cat -n` in the worktree.

## 1. The protocol (operation O1)

- **Spelling.** The switch token is `--database-path`. The argument after it is the value: a separate argument, space-separated. Example command line: `DungeonMaster.App.exe --database-path "C:\Users\x\AppData\Local\Temp\DungeonMaster.App.UiTests\<guid>\dungeon-master.db"`.
- **The value.** A fully qualified path to a SQLite database file, meaning `System.IO.Path.IsPathFullyQualified(value)` is true. The app migrates and opens exactly that file, and creates its directory if it is missing. Today's code already does both, at `MauiProgram.cs:128` and `:162-168`.
- **Quoting.** Whoever writes the command line puts the value in double quotes. A Windows path cannot contain `"`, and a value ending in `dungeon-master.db` never ends in a backslash. That avoids the only two cases where the Windows argument-splitting rules change a quoted value (external: learn.microsoft.com/dotnet/api/system.environment.getcommandlineargs, the Remarks section on backslashes before a quotation mark). The architect measured this in scratch: a .NET 10 process started with the arguments `--database-path "C:\a b\x.db"` got `Environment.GetCommandLineArgs()` elements `--database-path` and `C:\a b\x.db`.
- **Absent switch.** The app uses the default path, `Path.Combine(<LocalApplicationData>, "DungeonMaster", "dungeon-master.db")`. That is byte-for-byte today's expression, `MauiProgram.cs:121-126`.
- **Malformed switch: startup fails.** The app throws and does not start. It never falls back to the default. This encodes backend discipline, Configuration: "A missing or malformed value fails startup". The point of the switch is to keep a run off the real database, so a malformed switch that fell back would put the run on the real database while looking redirected. The malformed cases are listed in section 2, rules R5-R9.

## 2. App side: owned by T1, in `src/DungeonMaster.App/DatabasePathSelection.cs`

This is the source-tree home of the declaration. It is compiled for every TFM of `DungeonMaster.App`, including plain `net10.0`, so it must not sit under `Platforms/`. That is why `src/DungeonMaster.App.UnitTests` can call it.

```csharp
namespace DungeonMaster.App;

public static class DatabasePathSelection
{
	public const string SwitchName = "--database-path";

	public static string Select(
		string? inProcessOverride,
		IReadOnlyList<string> commandLineArgs,
		string localApplicationDataFolder);
}
```

`commandLineArgs` is the array exactly as `Environment.GetCommandLineArgs()` returns it, so element 0 is the program and is never read as an argument. `Select` is pure: it reads no environment, no file system and no static state. It does not create the directory either; `CreateMauiApp` still does that.

Selection rules, applied in this order:

| Id | Input | Result |
| --- | --- | --- |
| R1 | `commandLineArgs` null, or `localApplicationDataFolder` null | `ArgumentNullException`, `ParamName` = that parameter's name |
| R2 | `inProcessOverride` neither null, empty nor whitespace | returns `inProcessOverride` verbatim, **and `commandLineArgs` is not inspected**, so even a malformed switch beside it does not throw |
| R3 | no element at index 1 or later equals `SwitchName` or starts with `SwitchName` (both compared `StringComparison.OrdinalIgnoreCase`) | returns `Path.Combine(localApplicationDataFolder, "DungeonMaster", "dungeon-master.db")`, with `localApplicationDataFolder` not validated beyond R1 (today's code does not validate it) |
| R4 | exactly one element at index >= 1 equals `SwitchName` (`OrdinalIgnoreCase`, so `--DATABASE-PATH` counts), and the next element is a fully qualified path | returns that next element verbatim |
| R5 | the switch is the last element, so it has no value | `ArgumentException` |
| R6 | the value is empty or whitespace | `ArgumentException` |
| R7 | the value starts with `--` (another switch where the value should be) | `ArgumentException` |
| R8 | the value is not fully qualified (`Path.IsPathFullyQualified` false, for example `relative.db`) | `ArgumentException` |
| R9 | two or more elements at index >= 1 equal `SwitchName`, even with equal values; or an element at index >= 1 starts with `SwitchName` without equalling it (for example `--database-path=C:\x.db` or `--database-paths`) | `ArgumentException` |

Every `ArgumentException` from R5-R9 has `ParamName` = `"commandLineArgs"`. Its message contains `SwitchName` and, where one exists, the offending element. That encodes backend discipline, Error handling: "Include the operation and its inputs in the failure". The value is a file path, not a secret. These exception types were not measured, because no code exists yet: they are the design, and T1's tests measure them.

**Precedence (R2) and its reason.** The in-process override wins, and the arguments are not read when it is set. Only the App.Tests host fixture sets the override (`src/DungeonMaster.App.Tests/Hosting/MauiHostFixture.cs:93`), and it runs inside a testhost process whose command line the fixture does not control. R2 keeps App.Tests independent of whatever arguments testhost was started with, which is how it behaves today.

**Where it is read.** In `MauiProgram.CreateMauiApp`, replacing the selection at `MauiProgram.cs:117-126`: `Select(DatabasePathOverride, Environment.GetCommandLineArgs(), Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData))`, read once, before `builder.Build()`. The call is not in `Platforms/Windows/App.xaml.cs`, so the MacCatalyst entry (`Platforms/MacCatalyst/AppDelegate.cs:8`) gets the same behaviour, and the selection stays in code the plain-`net10.0` unit tests reach. An exception from R5-R9 is not caught there: the catch at `MauiProgram.cs:183-192` covers only the file-system and migration steps that follow, and it must not be widened to cover this.

**The `DatabasePathOverride` documentation** (`MauiProgram.cs:18-30`) is rewritten to say two things:
- a null, empty or whitespace override now hands the choice to the launch-time switch, and the default applies only when the switch is absent;
- the out-of-process route is the launch switch, named either as `--database-path` or as a `<see cref>` to `DatabasePathSelection.SwitchName`.

It keeps the substance of `:28-29`: the value is a declared configuration value, not one inferred from an environment name or an environment variable. No code T1 writes calls `Environment.GetEnvironmentVariable`.

## 3. Harness side: owned by T2, in `src/DungeonMaster.App.UiTests/AppSession.cs`

**The switch name is restated, deliberately.** The harness cannot import `DatabasePathSelection.SwitchName`, because it has no reference to `DungeonMaster.App` and adding one is out of this session's scope. So it writes the literal `--database-path` once, in a single `internal const`, and that const's doc comment names `DatabasePathSelection.SwitchName` in `DungeonMaster.App` as the declaration it mirrors. Gate 2 (D1) closed the drift gap: T2 also owns `src/DungeonMaster.App.UnitTests/AppSessionSwitchParityTests.cs`, whose fact reads `AppSession.cs` from the repository and asserts the literal assigned to `DatabasePathSwitch` equals the compiled `DatabasePathSelection.SwitchName` (operation O2, section 4). The fact fails, never passes, when it cannot find that declaration.

Declarations (members of `internal sealed class AppSession`; names are frozen, bodies are not):

```csharp
internal const string DatabasePathSwitch = "--database-path";

internal static readonly string SessionDatabaseRoot; // Path.Combine(Path.GetTempPath(), "DungeonMaster.App.UiTests")

internal string DatabasePath { get; }

internal static string CreateDatabasePath();

internal static string DatabaseArguments(string databasePath);

internal static bool DeleteSessionDatabase(string databasePath);

internal static IReadOnlyDictionary<string, object> Capabilities(string appExecutablePath, string databasePath);
```

- `CreateDatabasePath()` returns `Path.Combine(SessionDatabaseRoot, Guid.NewGuid().ToString("N"), "dungeon-master.db")`, a new directory name on every call. It creates nothing on disk.
- `DatabaseArguments(p)` returns exactly `--database-path "` + `p` + `"` (the switch, one space, then the value in double quotes). It throws `ArgumentException` (`ParamName` `"databasePath"`) when `p` is null, empty or whitespace, contains `"`, or ends with `\`, which are the cases section 1's quoting rule excludes.
- `Capabilities(app, db)` returns today's three entries (`AppSession.cs:42-48`) plus `["appium:appArguments"] = DatabaseArguments(db)`.
- `Open()` (`AppSession.cs:59-71`) does three things. It calls `CreateDatabasePath()` once. It passes `DatabaseArguments(thatPath)` as the capability `appium:appArguments`. And it hands the path to the constructor, which stores it as `DatabasePath`. The installed `appium-windows-driver` 6.1.1 documents `appium:appArguments` as a single string (`C:/Users/dmarq/.appium/node_modules/appium-windows-driver/README.md:39`). In the architect's scratch probe, `Appium.WebDriver` 8.3.2's `AppiumOptions.AddAdditionalAppiumOption` sent `appium:appArguments` on the wire whether it was given `"appArguments"` or `"appium:appArguments"`. Either spelling is conformant.
- `Describe()` (`AppSession.cs:209-211`) adds ` database=<DatabasePath>` to its line.
- `DeleteSessionDatabase(p)`:
  - First it refuses, with `ArgumentException` (`ParamName` `"databasePath"`) and deleting nothing, any `p` that is null, empty or whitespace, or whose directory's parent is not `SessionDatabaseRoot`. Both sides go through `Path.GetFullPath` and are compared `OrdinalIgnoreCase`. This is what makes it impossible to point the method at the real database.
  - Then it deletes exactly four named files: `p`, `p + "-journal"`, `p + "-wal"`, `p + "-shm"`. These are SQLite's rollback-journal, write-ahead-log and shared-memory side files (external: sqlite.org/tempfiles.html). A missing file is not an error.
  - A file the app still holds open is retried through the existing `WaitUntil` (`AppSession.cs:189-206`, bounded by `ConditionTimeout`), never through a fixed sleep. Per attempt, `IOException` and `UnauthorizedAccessException` are caught.
  - After that it removes the directory only when the directory exists and is empty, with a non-recursive `Directory.Delete`. It never deletes recursively and never touches a file it did not name.
  - It returns true when all four named files are absent on return. It does not throw for a file that stays locked.
- `Dispose()` (`AppSession.cs:214-230`) calls `DeleteSessionDatabase(DatabasePath)` after `_driver.Quit()` and `_driver.Dispose()`, so the app has been asked to close first. A `false` result is left as it is, not thrown, and a comment at that call site says why: throwing from `Dispose` would replace the test's own failure, and the leftover sits under the system temp directory, named in that run's `Describe()` line. That comment encodes backend discipline, Error handling: "If it is genuinely ignorable, say why in a comment at the catch site".
- `Open()` does not clean up when `new WindowsDriver(...)` throws. That is a known gap, accepted at Gate 2 (D2) with no backlog row.

## 4. Consumers

| Operation | Defined by | Called by |
| --- | --- | --- |
| O1 `--database-path` switch (section 1) | T1 (`DatabasePathSelection.Select`, rules R3-R9) | T2: `AppSession.Open`, through `DatabaseArguments` |
| O2 `DatabasePathSelection.SwitchName` (section 2) | T1 | T2: `AppSessionSwitchParityTests` (a test-project consumer only) |

Apart from `SwitchName`, the section-2 `Select` method and the section-3 helpers are each called only by their own task, through `MauiProgram.CreateMauiApp` and T1's tests, or through `Open`, `Dispose` and T2's tests. They are frozen here as rules, so each side knows what the other was told to do. They are not cross-task operations.
