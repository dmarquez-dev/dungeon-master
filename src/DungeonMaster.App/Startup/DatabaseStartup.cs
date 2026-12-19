using System.Globalization;
using DungeonMaster.Infrastructure;

namespace DungeonMaster.App.Startup;

/// <summary>
///		The application's <see cref="IDatabaseStartup"/>: creates the database folder, refuses to migrate a database whose history lists a migration this build does not ship, and otherwise applies the shipped migrations.
/// </summary>
/// <remarks>
///		<para>
///		Each of the three steps is a delegate, so a test can make one raise or wait.
///		The two-argument constructor wires the production steps; the five-argument constructor takes them from the caller.
///		</para>
///		<para>
///		The steps share one timeout, which converts the indefinite <c>__EFMigrationsLock</c> wait EF Core documents into a <see cref="DatabaseStartupStatus.Failed"/> outcome.
///		</para>
/// </remarks>
public sealed class DatabaseStartup : IDatabaseStartup
{
	/// <summary>
	///		The step name a failure message uses for creating the database folder.
	/// </summary>
	private const string CreatingTheFolderStep = "creating the database folder";

	/// <summary>
	///		The step name a failure message uses for reading the migration history.
	/// </summary>
	private const string CheckingTheHistoryStep = "checking the database's migration history";

	/// <summary>
	///		The step name a failure message uses for applying the migrations.
	/// </summary>
	private const string ApplyingMigrationsStep = "applying database migrations";

	private readonly string _databasePath;
	private readonly Func<CancellationToken, Task> _createDatabaseFolder;
	private readonly Func<CancellationToken, Task<IReadOnlyList<string>>> _findUnknownAppliedMigrations;
	private readonly Func<CancellationToken, Task> _applyMigrations;
	private readonly TimeSpan _timeout;

	/// <summary>
	///		Initializes a new instance of <see cref="DatabaseStartup"/> with the production steps and the <see cref="ProductionTimeout"/>.
	/// </summary>
	/// <param name="databasePath">
	///		The SQLite file the application opens; its folder is the one the first step creates.
	/// </param>
	/// <param name="services">
	///		The application service provider the history check and the migration resolve the database context factory from.
	/// </param>
	/// <exception cref="ArgumentException">
	///		Thrown when <paramref name="databasePath"/> is null, empty or whitespace.
	/// </exception>
	/// <exception cref="ArgumentNullException">
	///		Thrown when <paramref name="services"/> is null.
	/// </exception>
	public DatabaseStartup(
		string databasePath,
		IServiceProvider services)
	{
		ArgumentException.ThrowIfNullOrWhiteSpace(databasePath);
		ArgumentNullException.ThrowIfNull(services);

		_databasePath = databasePath;
		_createDatabaseFolder = cancellationToken =>
			CreateDatabaseFolder(
				databasePath,
				cancellationToken);

		_findUnknownAppliedMigrations = services.FindUnknownAppliedMigrationsAsync;
		_applyMigrations = services.MigrateDatabaseAsync;
		_timeout = ProductionTimeout;
	}

	/// <summary>
	///		Initializes a new instance of <see cref="DatabaseStartup"/> whose steps and timeout the caller supplies.
	/// </summary>
	/// <param name="databasePath">
	///		The database path the outcome's message names.
	///		The steps receive no path, so they act on whatever path they were built for.
	/// </param>
	/// <param name="createDatabaseFolder">
	///		The first step, which creates the database folder.
	/// </param>
	/// <param name="findUnknownAppliedMigrations">
	///		The second step, which returns the migration IDs the history lists and this build does not ship.
	/// </param>
	/// <param name="applyMigrations">
	///		The third step, which applies the shipped migrations.
	/// </param>
	/// <param name="timeout">
	///		The time all three steps together may take before their token is cancelled.
	/// </param>
	/// <exception cref="ArgumentException">
	///		Thrown when <paramref name="databasePath"/> is null, empty or whitespace.
	/// </exception>
	/// <exception cref="ArgumentNullException">
	///		Thrown when a step is null.
	/// </exception>
	/// <exception cref="ArgumentOutOfRangeException">
	///		Thrown when <paramref name="timeout"/> is zero or negative.
	/// </exception>
	public DatabaseStartup(
		string databasePath,
		Func<CancellationToken, Task> createDatabaseFolder,
		Func<CancellationToken, Task<IReadOnlyList<string>>> findUnknownAppliedMigrations,
		Func<CancellationToken, Task> applyMigrations,
		TimeSpan timeout)
	{
		ArgumentException.ThrowIfNullOrWhiteSpace(databasePath);
		ArgumentNullException.ThrowIfNull(createDatabaseFolder);
		ArgumentNullException.ThrowIfNull(findUnknownAppliedMigrations);
		ArgumentNullException.ThrowIfNull(applyMigrations);
		ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(
			timeout,
			TimeSpan.Zero);

		_databasePath = databasePath;
		_createDatabaseFolder = createDatabaseFolder;
		_findUnknownAppliedMigrations = findUnknownAppliedMigrations;
		_applyMigrations = applyMigrations;
		_timeout = timeout;
	}

	/// <summary>
	///		Gets the time the production steps together may take: 30 seconds.
	/// </summary>
	public static TimeSpan ProductionTimeout { get; } = TimeSpan.FromSeconds(30);

	/// <inheritdoc/>
	/// <remarks>
	///		The steps are started on the thread pool because Microsoft.Data.Sqlite completes its asynchronous calls synchronously: awaited on a UI thread they would hold it until the database was ready.
	///		An exception other than the five handled types faults the returned task.
	/// </remarks>
	public Task<DatabaseStartupOutcome> RunAsync() =>
		Task.Run(RunStepsAsync);

	/// <summary>
	///		Creates the folder of <paramref name="databasePath"/> when the path has one.
	/// </summary>
	/// <param name="databasePath">
	///		The SQLite file whose folder is created.
	/// </param>
	/// <param name="cancellationToken">
	///		Token checked before the folder is created.
	/// </param>
	/// <returns>
	///		A completed task; the folder is created synchronously.
	/// </returns>
	private static Task CreateDatabaseFolder(
		string databasePath,
		CancellationToken cancellationToken)
	{
		cancellationToken.ThrowIfCancellationRequested();

		// Null or empty only when the path is a file system root or a bare file name; there is then no folder to create.
		var databaseFolder = Path.GetDirectoryName(databasePath);

		if (!string.IsNullOrEmpty(databaseFolder))
		{
			Directory.CreateDirectory(databaseFolder);
		}

		return Task.CompletedTask;
	}

	/// <summary>
	///		Runs the three steps in order under one timeout and translates a handled exception into a <see cref="DatabaseStartupStatus.Failed"/> outcome.
	/// </summary>
	/// <returns>
	///		The outcome of the run.
	/// </returns>
	private async Task<DatabaseStartupOutcome> RunStepsAsync()
	{
		using var timeoutSource = new CancellationTokenSource(_timeout);
		var cancellationToken = timeoutSource.Token;
		var step = CreatingTheFolderStep;

		try
		{
			await _createDatabaseFolder(cancellationToken);

			step = CheckingTheHistoryStep;
			var unknownMigrationIds = await _findUnknownAppliedMigrations(cancellationToken);

			if (unknownMigrationIds.Count > 0)
			{
				System.Diagnostics.Debug.WriteLine(
					$"Database startup applied no migration: '{_databasePath}' lists {unknownMigrationIds.Count} unknown migrations.");

				return DatabaseStartupOutcome.UnknownMigrations(
					_databasePath,
					unknownMigrationIds);
			}

			step = ApplyingMigrationsStep;
			await _applyMigrations(cancellationToken);

			return DatabaseStartupOutcome.Ready();
		}
		catch (OperationCanceledException exception) when (timeoutSource.IsCancellationRequested)
		{
			System.Diagnostics.Debug.WriteLine(
				$"Database startup timed out while {step}: {exception}");

			var seconds = _timeout.TotalSeconds.ToString(CultureInfo.InvariantCulture);

			return DatabaseStartupOutcome.Failed(
				$"The database startup did not finish within the timeout of {seconds} seconds while {step} for '{_databasePath}'.");
		}
		catch (Exception exception) when (
			exception is IOException
				or UnauthorizedAccessException
				or OperationCanceledException
				or Microsoft.Data.Sqlite.SqliteException
				or Microsoft.EntityFrameworkCore.DbUpdateException)
		{
			System.Diagnostics.Debug.WriteLine(
				$"Database startup failed while {step}: {exception}");

			return DatabaseStartupOutcome.Failed(
				$"The database startup failed while {step} for '{_databasePath}': {exception.Message}");
		}
	}
}
