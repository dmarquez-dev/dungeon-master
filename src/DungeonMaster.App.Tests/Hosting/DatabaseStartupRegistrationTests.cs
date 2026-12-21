using AwesomeAssertions;
using DungeonMaster.App.Startup;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.DependencyInjection;

namespace DungeonMaster.App.Tests.Hosting;

/// <summary>
///		Proves that <see cref="MauiProgram.BuildMauiApp"/> registers <see cref="IDatabaseStartup"/> as one singleton and leaves the database alone: it creates no folder and no file.
///		The build runs on the host's UI thread, as the platform entry point runs it.
/// </summary>
[Collection(MauiHostCollection.Name)]
public sealed class DatabaseStartupRegistrationTests(
	MauiHostFixture host)
{
	/// <summary>
	///		Verifies that building the application over a database path in a fresh directory creates neither the directory nor the database file, and that resolving the registered <see cref="IDatabaseStartup"/> creates neither.
	/// </summary>
	[Fact]
	public void BuildMauiApp_CreatesNeitherTheDatabaseFolderNorTheDatabaseFile()
	{
		// Arrange
		var directory = Path.Combine(
			Path.GetTempPath(),
			"DungeonMaster.App.Tests",
			Guid.NewGuid().ToString("N"));

		var databasePath = Path.Combine(
			directory,
			"dungeon-master.db");

		var hostOverride = MauiProgram.DatabasePathOverride;

		try
		{
			// Act
			try
			{
				MauiProgram.DatabasePathOverride = databasePath;

				var app = host.Invoke(() =>
					MauiProgram.BuildMauiApp(null));

				app.Services.GetRequiredService<IDatabaseStartup>().Should().NotBeNull();
			}
			finally
			{
				MauiProgram.DatabasePathOverride = hostOverride;
			}

			// Assert
			Directory.Exists(directory).Should().BeFalse("BuildMauiApp must not create the database folder");
			File.Exists(databasePath).Should().BeFalse("BuildMauiApp must not create the database file");
		}
		finally
		{
			// Only a regression creates anything here; a pooled SQLite connection would keep the file open.
			SqliteConnection.ClearAllPools();

			if (Directory.Exists(directory))
			{
				Directory.Delete(
					directory,
					true);
			}
		}
	}

	/// <summary>
	///		Verifies that the host's container returns the same <see cref="IDatabaseStartup"/> instance on every resolution.
	/// </summary>
	[Fact]
	public void TheHostsDatabaseStartup_ResolvedTwice_IsOneInstance()
	{
		// Act
		var first = host.Resolve<IDatabaseStartup>();
		var second = host.Resolve<IDatabaseStartup>();

		// Assert
		first.Should().NotBeNull();
		second.Should().BeSameAs(first);
	}
}
