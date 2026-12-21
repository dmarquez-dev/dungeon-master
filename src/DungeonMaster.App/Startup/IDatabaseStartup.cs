namespace DungeonMaster.App.Startup;

/// <summary>
///		Prepares the application's SQLite database before the first page that reads it is shown.
/// </summary>
public interface IDatabaseStartup
{
	/// <summary>
	///		Creates the database folder, checks the migration history for migrations this build does not ship, and applies the shipped migrations, under one timeout.
	///		The steps run off the calling thread's <see cref="SynchronizationContext"/>, so a UI-thread caller stays free to paint while they run.
	/// </summary>
	/// <returns>
	///		The outcome, whose <see cref="DatabaseStartupOutcome.Status"/> is never <see cref="DatabaseStartupStatus.None"/>.
	///		A handled failure is returned as <see cref="DatabaseStartupStatus.Failed"/> rather than thrown.
	/// </returns>
	Task<DatabaseStartupOutcome> RunAsync();
}
