# UiTests database redirect

Give the out-of-process Appium suite (`src/DungeonMaster.App.UiTests`) a launch-time database redirect, so its runs stop migrating and writing the user's real database under `LocalApplicationData`. This closes the backlog row at `.sir/backlog.md:25` (filed by 2026-09-02-app-sub-suite-rebuild, source `.dir-sdlc/backlog.md:82`).

## Context

Measured at `df6074b` (main, this session's base) with `grep -n` and Read, one file at a time:

- `src/DungeonMaster.App/MauiProgram.cs:31` declares `public static string? DatabasePathOverride { get; set; }`. Its remark (`:24-30`) says it is a process-wide static because the only call site, `MauiWinUIApplication.CreateMauiApp()`, takes no parameter; that the test host fixture sets it before `Application.Start`; and (`:28-29`) that it "is a declared configuration value, not one inferred from an environment name or an environment variable".
- `MauiProgram.cs:117-126` reads the override once and, when it is null, empty or whitespace, builds the default path `Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "DungeonMaster", "dungeon-master.db")` (`:123` is the `GetFolderPath` line).
- `src/DungeonMaster.App/Platforms/Windows/App.xaml.cs:27` is the Windows entry: `protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();`.
- `src/DungeonMaster.App.UiTests/AppSession.cs:59-71`, `AppSession.Open()`, builds `AppiumOptions` with `PlatformName`, `AutomationName` and `App = UiTestEnvironment.AppExecutablePath` (`:65`) and nothing else, so every Appium run launches the app against the real database. `AppSession.Capabilities` (`:42-48`) mirrors those capabilities for run evidence, and `Describe()` (`:209-211`) prints the session, app and server.
- The UiTests project sits outside `src/DungeonMaster.sln` (`src/DungeonMaster.App.UiTests/README.md:5` at `4d874be`, per the backlog row), so no session command runs it; it needs an Appium server.
- Closeout: PR mode, `gh` ready; preflight found no CLAUDE.md or auto-memory line overriding the PR closeout.

## Decisions

- Track: Standard (Gate 1, user confirmed the recommendation).
- Branch: `test/uitests-database-redirect`, `branchType` `test`, cut from `main` at `df6074b`.
- Scope is the backlog row at `.sir/backlog.md:25` only. Rows `:26` (Appium display-scale derivation) and `:27` (drag-handle Appium ratchet run) stay open.
- The redirect is a value the launched process can read at launch, by default a command-line switch, parsed by a small pure helper that a test can call directly. Not an environment variable (Gate 1 default, not corrected).
- With the switch absent, production startup takes the same default path as today; `DatabasePathOverride`, as set in-process by the App.Tests host fixture, keeps working.
- The `DatabasePathOverride` remark at `MauiProgram.cs:24-30` is updated to describe the launch-time route, as the row requires.
- `AppSession.Open` passes a per-session database file under the system temp directory beside `App` (the Appium Windows driver's `appium:appArguments` capability is the expected route; the spec phase confirms the spelling against the installed driver), reports it in `Describe()`/`Capabilities` as run evidence, and deletes it on `Dispose` (Gate 1 default).
- Check required by the row: a test outside the Appium suite shows the launch-time redirect selects the database path (and its absence leaves the default untouched), and `grep -n` on `AppSession.cs` shows the redirect passed.
- Human check, offered at Gate 3: with the Appium server running, run one UiTests fact and confirm the real `dungeon-master.db` under `LocalApplicationData` is unchanged while the redirected file was created.
- Dispatch models (Gate 1 defaults): implementer and reviewer on opus, sir-git on haiku.
- The orchestrator removes the backlog row at `.sir/backlog.md:25` at Gate 3.
