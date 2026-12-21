# C1 — Startup: unknown-migration detection and the database startup outcome

Session `20261218-2243-startup-and-conventions-batch`. Frozen at Gate 2. Declarations only: what each boundary
type and member is, what it returns and throws, and which source file owns it. How a member is implemented is
the owning task's decision within its criteria.

Base: `main` at `60472ab`. Worktree: `C:/dm-wt/20261218-2243-startup-and-conventions-batch`. Every path below is
relative to that worktree.

## 0. Boundaries and owners

| # | Declaration | Owning file (ships) | Implemented by | Consumed by |
|---|---|---|---|---|
| 1 | `InfrastructureServiceCollectionExtensions.FindUnknownAppliedMigrationsAsync` | `src/DungeonMaster.Infrastructure/InfrastructureServiceCollectionExtensions.cs` | T1 | T2 (the production steps of `DatabaseStartup`) |
| 2 | `IDatabaseStartup` | `src/DungeonMaster.App/Startup/IDatabaseStartup.cs` | T2 | T3 (`StartupPage`) |
| 3 | `DatabaseStartupOutcome` | `src/DungeonMaster.App/Startup/DatabaseStartupOutcome.cs` | T2 | T3 (`StartupPage` and its tests) |
| 4 | `DatabaseStartupStatus` | `src/DungeonMaster.App/Startup/DatabaseStartupStatus.cs` | T2 | T3 (`StartupPage` and its tests) |
| 5 | `IDatabaseStartup` registered in the MAUI container | `src/DungeonMaster.App/MauiProgram.cs` | T2 | T3 (`App`'s constructor) |

A consumer imports the owning file's type; it never re-declares it. `DatabaseStartup` (the implementation of
`IDatabaseStartup`) and its step delegates are T2's own and are not part of this contract; `StartupPage` is T3's
own and is not part of this contract.

## 1. `FindUnknownAppliedMigrationsAsync` (T1)

```csharp
namespace DungeonMaster.Infrastructure;

public static class InfrastructureServiceCollectionExtensions
{
	// existing, unchanged: AddInfrastructureServices, MigrateDatabaseAsync

	public static Task<IReadOnlyList<string>> FindUnknownAppliedMigrationsAsync(
		this IServiceProvider services,
		CancellationToken cancellationToken);
}
```

- **Returns** the ids the database's migration history (`__EFMigrationsHistory`, read through EF Core's
  `GetAppliedMigrationsAsync`) lists and the `DungeonMaster.Infrastructure` assembly does not ship (EF Core's
  `GetMigrations`), compared ordinally, in the order the history returns them, each id once.
- **Returns an empty list** when every applied id is shipped, when the history table does not exist, and when no
  database file exists at the configured path.
- **Reads only.** It applies no migration and writes no row; the database file's bytes are the same before and
  after a call that returns, and when no file exists at the path before the call, none exists after it. (Whether
  EF Core's `GetAppliedMigrationsAsync` alone creates no file was not measured when this contract was written; the
  implementation guarantees it either way.)
- **Resolves** `IDbContextFactory<AppDbContext>` from `services`, as `MigrateDatabaseAsync` does.
- **Throws** `ArgumentNullException` (`ParamName` `services`) when `services` is null; `OperationCanceledException`
  when `cancellationToken` is cancelled; `Microsoft.Data.Sqlite.SqliteException` when the file exists and is not a
  readable SQLite database. Nothing else is caught or translated.
- **Placement.** Added after `MigrateDatabaseAsync`; lines 1-60 of the file stay byte-identical to `60472ab`
  (`docs/audit/02-infrastructure.md` and `docs/audit/06-cross-cutting.md` cite `:51-60` of this file).

Rule (not an operation): `MigrateDatabaseAsync` keeps its signature and body.

## 2. `DatabaseStartupStatus` (T2)

```csharp
namespace DungeonMaster.App.Startup;

public enum DatabaseStartupStatus
{
	None,
	Ready,
	UnknownMigrations,
	Failed,
}
```

- `None` is the zero value and is never returned by `IDatabaseStartup.RunAsync` (the repository's enum-zero
  convention, as `MutationOutcome.None` and `ObjectKind.None`).
- `Ready`: the database folder exists and every shipped migration is applied.
- `UnknownMigrations`: the history lists at least one id the assembly does not ship; no migration was applied.
- `Failed`: the folder creation, the history check or the migration raised one of the five handled exception
  types of section 4, or the timeout elapsed.

## 3. `DatabaseStartupOutcome` (T2)

```csharp
namespace DungeonMaster.App.Startup;

public sealed class DatabaseStartupOutcome
{
	public DatabaseStartupStatus Status { get; }
	public string Message { get; }

	public static DatabaseStartupOutcome Ready();

	public static DatabaseStartupOutcome UnknownMigrations(
		string databasePath,
		IReadOnlyList<string> unknownMigrationIds);

	public static DatabaseStartupOutcome Failed(
		string message);
}
```

- No public constructor; the three factories are the only way to make one, so `Status` is never `None`.
- No property carries the path or the ids (Gate 2 D3): `Message` is the one reader-facing text and carries both.
- `Message` is empty for `Ready`. For `UnknownMigrations` the factory composes it: a sentence a user can read that
  contains every unknown id verbatim, the database path verbatim, and says the database was not changed. For
  `Failed` it is the `message` argument verbatim (the coordinator composes it with the path; section 4).
- **Throws** `ArgumentException` when `databasePath` is null, empty or whitespace (`ParamName` `databasePath`);
  `ArgumentNullException` when `unknownMigrationIds` is null; `ArgumentException` when `unknownMigrationIds` is
  empty (`ParamName` `unknownMigrationIds`); `ArgumentException` when `message` is null, empty or whitespace
  (`ParamName` `message`).

## 4. `IDatabaseStartup` (T2)

```csharp
namespace DungeonMaster.App.Startup;

public interface IDatabaseStartup
{
	Task<DatabaseStartupOutcome> RunAsync();
}
```

What the production implementation's `RunAsync` does, in this order, under one timeout of 30 seconds that covers
all three steps:

1. Creates the database file's folder when the path has one.
2. Calls `FindUnknownAppliedMigrationsAsync`; when it returns any id, returns
   `DatabaseStartupOutcome.UnknownMigrations(path, ids)` and does not migrate.
3. Calls `MigrateDatabaseAsync`, then returns `DatabaseStartupOutcome.Ready()`.

- The three steps run off the calling thread's `SynchronizationContext`, so a UI-thread caller stays free to paint
  while they run (`Microsoft.Data.Sqlite` completes its async calls synchronously).
- **Handled, returned as `Failed`:** `System.IO.IOException`, `System.UnauthorizedAccessException`,
  `System.OperationCanceledException` (the timeout), `Microsoft.Data.Sqlite.SqliteException` and
  `Microsoft.EntityFrameworkCore.DbUpdateException`, raised by any of the three steps. The `Failed` message is a
  sentence a user can read that names the step that failed, the database path, and the exception's message; for
  the timeout it says the startup did not finish within the timeout and names its length (30 seconds in
  production; a test may shorten it through the implementation's constructor).
- **Not handled:** any other exception propagates from the returned task.
- `RunAsync` is called once per window; a second call is not part of this contract.

## 5. Registration (T2) and resolution (T3)

`MauiProgram.BuildMauiApp` registers `IDatabaseStartup` as a singleton whose path is the one
`DatabasePathSelection.Select` returned in that build. `BuildMauiApp` itself creates no folder, opens no
database and applies no migration.

`App` receives it by constructor injection — `public App(IDatabaseStartup databaseStartup)`, the only public
constructor — and `CreateWindow` hands that instance to the startup page. MAUI resolves `App` from the container
(`UseMauiApp<App>()`, `MauiProgram.cs:60`), so nothing resolves it at runtime from `activationState` or a static:
the backend discipline's *Dependency injection* rules ("Dependencies are declared in the constructor"; "A type
resolves nothing at runtime from a global container"). The one other construction of `App`,
`src/DungeonMaster.App.UnitTests/Fixtures/AppFixture.cs:37` (`new DungeonMaster.App.App()`), is T3's to change.
