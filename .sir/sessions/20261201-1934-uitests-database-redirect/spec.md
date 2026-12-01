# UiTests database redirect

Give the out-of-process Appium suite a launch-time `--database-path` switch so its runs stop migrating and writing the user's real database.

## Context

At `df6074b`, `MauiProgram.CreateMauiApp` opens `Path.Combine(LocalApplicationData, "DungeonMaster", "dungeon-master.db")` (`src/DungeonMaster.App/MauiProgram.cs:121-126`) unless the in-process static `DatabasePathOverride` (`:31`) is set. Only the App.Tests host fixture sets it (`src/DungeonMaster.App.Tests/Hosting/MauiHostFixture.cs:93`). The Appium suite launches `DungeonMaster.App.exe` out of process (`src/DungeonMaster.App.UiTests/AppSession.cs:59-71`), cannot set a static, and so migrates the real database on every run. Its README says as much (`README.md:169`). This closes `.sir/backlog.md:25`.

## Definition of done

1. A test outside the Appium suite shows the `--database-path` switch selects the database path, matching the switch name case-insensitively.
2. The same tests show that with no switch, the selection returns exactly today's default path, and that element 0 of the arguments (the program) is never read as the switch.
3. A malformed switch fails startup with `ArgumentException` and never falls back to the default: missing value, blank value, a `--` value, a relative value, a repeated switch, and the prefix forms `--database-path=...` and `--database-paths`.
4. A non-blank `DatabasePathOverride` still wins, and when it is set the arguments are not read, so App.Tests is unaffected by its testhost's arguments.
5. The `DatabasePathOverride` documentation describes the launch-time route and still says the value is not read from an environment variable.
6. `CreateMauiApp` obtains its path from one `DatabasePathSelection.Select(...)` call and builds no default of its own.
7. `AppSession.Open` passes a per-session database file under `%TEMP%\DungeonMaster.App.UiTests\<guid>\` as `appium:appArguments`, quoted, and `grep -n` on `AppSession.cs` shows it.
8. `AppSession.Describe()` and `AppSession.Capabilities` report that database path as run evidence.
9. `AppSession.Dispose` deletes the session database and its `-journal`, `-wal` and `-shm` files, removes the directory only when it is empty, deletes nothing it did not name, and refuses any path outside the session root.
10. The UiTests README no longer says the suite uses the real database, and says how to run the facts that need no Appium server.
11. `dotnet build src/DungeonMaster.sln` prints 0 Warning(s) and 0 Error(s), `dotnet test src/DungeonMaster.sln --no-build` passes every assembly, and the UiTests project builds with 0 warnings and 0 errors.
12. Human check at Gate 3: with an Appium server running, one UiTests fact run leaves the real `%LOCALAPPDATA%\DungeonMaster\dungeon-master.db` unchanged (same hash and last-write time before and after), prints a `database=` path under `%TEMP%\DungeonMaster.App.UiTests\` in its `Describe()` line, and leaves no session directory behind.
13. The backlog row at `.sir/backlog.md:25` is removed at Gate 3, and the rows at `:26` and `:27` remain.
14. A fact in App.UnitTests fails when the harness's `DatabasePathSwitch` literal in `AppSession.cs` differs from `DatabasePathSelection.SwitchName`, and fails rather than passes when it cannot find that declaration (Gate 2 D1).

## Scope

T1 adds `src/DungeonMaster.App/DatabasePathSelection.cs`, wires it into `MauiProgram.cs`, and adds `src/DungeonMaster.App.UnitTests/DatabasePathSelectionTests.cs`. T2 changes `src/DungeonMaster.App.UiTests/AppSession.cs` and `README.md`, adds `AppSessionDatabaseTests.cs` there, whose facts run without an Appium server, and adds `src/DungeonMaster.App.UnitTests/AppSessionSwitchParityTests.cs` (Gate 2 D1), so T2 also carries the final solution build and test gate.

### Not in scope

- Backlog rows `.sir/backlog.md:26` (Appium display-scale derivation) and `:27` (drag-handle ratchet run) stay open.
- No task owns `DungeonMaster.App.UiTests.csproj`, so the harness gains no reference to `DungeonMaster.App`; it restates the switch literal in one const.
- Running the Appium suite here: no Appium server is listening in this session. That the shipped exe honours the switch is item 12's human check.
- Cleaning up the session database when `new WindowsDriver(...)` throws inside `Open()`: accepted at Gate 2 (D2), no backlog row.

## Assumptions

| Question | Answer | Rung | Evidence |
|---|---|---|---|
| How does the harness pass a launch argument? | Appium capability `appium:appArguments`, a single string | 1 | `C:/Users/dmarq/.appium/node_modules/appium-windows-driver/README.md:39` (driver 6.1.1); architect's scratch probe: `Appium.WebDriver` 8.3.2 sends `appium:appArguments` for both `appArguments` and `appium:appArguments` |
| Switch spelling and form | `--database-path <value>`, value a separate argument, name compared `OrdinalIgnoreCase` | 4 | judgment; contract C1 section 1 |
| What does a malformed switch do? | Throws `ArgumentException` (`ParamName` `commandLineArgs`) and the app does not start; never falls back to the default (R5-R9) | 4 | backend discipline, Configuration: "A missing or malformed value fails startup"; C1 section 2 |
| Which wins when both the in-process override and the switch are set? | The non-blank override, and the arguments are not read at all (R2) | 4 | judgment: keeps App.Tests independent of testhost's arguments (`MauiHostFixture.cs:93`) |
| Where is the switch read? | In `MauiProgram.CreateMauiApp`, through a pure `DatabasePathSelection.Select(override, Environment.GetCommandLineArgs(), localAppDataFolder)` compiled for plain `net10.0` | 1 | `DungeonMaster.App.csproj:9` TargetFrameworks; App.UnitTests is plain `net10.0` and references App; `Platforms/MacCatalyst/AppDelegate.cs:8` shares the entry |
| Does a quoted path with a space survive `GetCommandLineArgs`? | Yes, when the value holds no `"` and does not end in `\`; the harness refuses both | 3 | learn.microsoft.com/dotnet/api/system.environment.getcommandlineargs, Remarks; architect's scratch run: `--database-path "C:\a b\x.db"` gave elements `--database-path` and `C:\a b\x.db` |
| What does the harness delete on Dispose? | The database plus `-journal`, `-wal`, `-shm`, retried through `WaitUntil` while locked; the directory only if empty, non-recursively; refuses a path whose directory's parent is not `%TEMP%\DungeonMaster.App.UiTests` | 3 | sqlite.org/tempfiles.html; C1 section 3 |
| Where do the harness's database-free tests live? | A new `AppSessionDatabaseTests` class in the UiTests project, run with a filter, no server needed | 4 | judgment; F2 discovers the project's tests at base with no server |
| Can T1 and T2 build concurrently? | Not attempted: T2 depends on T1. Their project graphs are disjoint (UiTests is outside the sln, no ProjectReference), unmeasured | 1 | `src/DungeonMaster.App.UiTests/DungeonMaster.App.UiTests.csproj` |
| Discipline fragments | The four bundled bases only; `.sir/config.json` sets no `disciplines` map, as in prior sessions | 1 | `.sir/config.json` |

## Contracts

- [C1 - the `--database-path` launch switch](contracts/C1-database-path-switch.md)

## Open questions

None.
