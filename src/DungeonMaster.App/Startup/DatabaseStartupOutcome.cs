namespace DungeonMaster.App.Startup;

/// <summary>
///		The outcome of one run of <see cref="IDatabaseStartup.RunAsync"/>: its status and the one text a reader is shown about it.
///		The three factories are the only way to make one, so <see cref="Status"/> is never <see cref="DatabaseStartupStatus.None"/>.
/// </summary>
public sealed class DatabaseStartupOutcome
{
	/// <summary>
	///		Initializes a new instance of <see cref="DatabaseStartupOutcome"/> from a factory.
	/// </summary>
	/// <param name="status">
	///		The status the factory reports.
	/// </param>
	/// <param name="message">
	///		The text the factory composed, or an empty string for <see cref="DatabaseStartupStatus.Ready"/>.
	/// </param>
	private DatabaseStartupOutcome(
		DatabaseStartupStatus status,
		string message)
	{
		Status = status;
		Message = message;
	}

	/// <summary>
	///		Gets the status of the run.
	/// </summary>
	public DatabaseStartupStatus Status { get; }

	/// <summary>
	///		Gets the text a reader is shown about the run.
	///		It is empty for <see cref="DatabaseStartupStatus.Ready"/>, and it carries the database path, and for unknown migrations their IDs, because no other property does.
	/// </summary>
	public string Message { get; }

	/// <summary>
	///		Creates the outcome of a run that left the database folder in place and every shipped migration applied.
	/// </summary>
	/// <returns>
	///		An outcome whose status is <see cref="DatabaseStartupStatus.Ready"/> and whose message is empty.
	/// </returns>
	public static DatabaseStartupOutcome Ready() =>
		new(
			DatabaseStartupStatus.Ready,
			string.Empty);

	/// <summary>
	///		Creates the outcome of a run that found migrations in the history this build does not ship and therefore applied none.
	/// </summary>
	/// <param name="databasePath">
	///		The path of the database whose history lists the migrations.
	/// </param>
	/// <param name="unknownMigrationIds">
	///		The migration IDs the history lists and this build does not ship.
	/// </param>
	/// <returns>
	///		An outcome whose status is <see cref="DatabaseStartupStatus.UnknownMigrations"/> and whose message contains every ID and the path verbatim and says the database was not changed.
	/// </returns>
	/// <exception cref="ArgumentException">
	///		Thrown when <paramref name="databasePath"/> is null, empty or whitespace, or when <paramref name="unknownMigrationIds"/> is empty.
	/// </exception>
	/// <exception cref="ArgumentNullException">
	///		Thrown when <paramref name="unknownMigrationIds"/> is null.
	/// </exception>
	public static DatabaseStartupOutcome UnknownMigrations(
		string databasePath,
		IReadOnlyList<string> unknownMigrationIds)
	{
		ArgumentException.ThrowIfNullOrWhiteSpace(databasePath);
		ArgumentNullException.ThrowIfNull(unknownMigrationIds);

		if (unknownMigrationIds.Count == 0)
		{
			throw new ArgumentException(
				"At least one unknown migration ID is required.",
				nameof(unknownMigrationIds));
		}

		var migrationIds = string.Join(
			", ",
			unknownMigrationIds);

		return new(
			DatabaseStartupStatus.UnknownMigrations,
			$"The database at '{databasePath}' lists migrations this version of Dungeon Master does not know: {migrationIds}. No migration was applied and the database was not changed.");
	}

	/// <summary>
	///		Creates the outcome of a run that a handled exception or the timeout stopped.
	/// </summary>
	/// <param name="message">
	///		The text a reader is shown, naming the step that failed and the database path.
	/// </param>
	/// <returns>
	///		An outcome whose status is <see cref="DatabaseStartupStatus.Failed"/> and whose message is <paramref name="message"/> verbatim.
	/// </returns>
	/// <exception cref="ArgumentException">
	///		Thrown when <paramref name="message"/> is null, empty or whitespace.
	/// </exception>
	public static DatabaseStartupOutcome Failed(string message)
	{
		ArgumentException.ThrowIfNullOrWhiteSpace(message);

		return new(
			DatabaseStartupStatus.Failed,
			message);
	}
}
