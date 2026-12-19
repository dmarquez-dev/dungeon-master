namespace DungeonMaster.App.Startup;

/// <summary>
///		The result kind of one run of <see cref="IDatabaseStartup.RunAsync"/>.
/// </summary>
public enum DatabaseStartupStatus
{
	/// <summary>
	///		The zero value, which <see cref="IDatabaseStartup.RunAsync"/> never returns.
	/// </summary>
	None,

	/// <summary>
	///		The database folder exists and every shipped migration is applied.
	/// </summary>
	Ready,

	/// <summary>
	///		The migration history lists at least one migration this build does not ship, and no migration was applied.
	/// </summary>
	UnknownMigrations,

	/// <summary>
	///		Creating the folder, checking the migration history or applying the migrations raised a handled exception, or the startup did not finish within its timeout.
	/// </summary>
	Failed,
}
