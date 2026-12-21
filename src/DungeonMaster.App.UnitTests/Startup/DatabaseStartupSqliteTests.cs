using System.Security.Cryptography;
using AwesomeAssertions;
using DungeonMaster.App.Startup;
using DungeonMaster.Infrastructure;
using DungeonMaster.Infrastructure.Persistence;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.DependencyInjection;

namespace DungeonMaster.App.UnitTests.Startup;

/// <summary>
///		Runs the production <see cref="DatabaseStartup"/> steps over real SQLite files, because what they promise is about a folder and a file on disk.
///		Each test builds its own provider with <see cref="InfrastructureServiceCollectionExtensions.AddInfrastructureServices"/> over a path in its own directory under <see cref="Path.GetTempPath"/>, which the test deletes on disposal.
/// </summary>
public sealed class DatabaseStartupSqliteTests : IDisposable
{
	/// <summary>
	///		The first migration the Infrastructure assembly ships.
	/// </summary>
	private const string InitialCreate = "20260805014736_InitialCreate";

	/// <summary>
	///		A migration ID no build of the Infrastructure assembly ships.
	/// </summary>
	private const string NotShipped = "29991231000000_NotShipped";

	/// <summary>
	///		The product version written into the history row a test inserts; the check reads only the migration ID.
	/// </summary>
	private const string ProductVersion = "10.0.11";

	/// <summary>
	///		The four migration IDs the Infrastructure assembly ships, in the order they apply.
	/// </summary>
	private static readonly string[] ShippedMigrations =
	[
		InitialCreate,
		"20260805184106_AddFloorDescription",
		"20260818232300_UtcDateTimeTimestampsAndScaleWithoutStoreDefault",
		"20261105195218_RenameObjectRotationClockwiseMembers",
	];

	private readonly string _directory;
	private readonly string _databasePath;

	/// <summary>
	///		Chooses this test's own directory under <see cref="Path.GetTempPath"/> and a database path in it, creating neither.
	/// </summary>
	public DatabaseStartupSqliteTests()
	{
		_directory = Path.Combine(
			Path.GetTempPath(),
			"DungeonMaster.App.UnitTests",
			Guid.NewGuid().ToString("N"));

		_databasePath = Path.Combine(
			_directory,
			"dungeon-master.db");
	}

	/// <summary>
	///		Verifies that a path whose folder does not exist ends <see cref="DatabaseStartupStatus.Ready"/>, with the folder and the file created and every shipped migration in the history.
	/// </summary>
	[Fact]
	public async Task RunAsync_WhenTheFolderDoesNotExist_CreatesItAndAppliesEveryShippedMigration()
	{
		// Arrange
		using var services = BuildServices();
		Directory.Exists(_directory).Should().BeFalse();

		var startup = new DatabaseStartup(
			_databasePath,
			services);

		// Act
		var outcome = await startup.RunAsync();

		// Assert
		outcome.Status.Should().Be(DatabaseStartupStatus.Ready);
		Directory.Exists(_directory).Should().BeTrue();
		File.Exists(_databasePath).Should().BeTrue();
		(await ReadAppliedMigrationsAsync(services)).Should().Equal(ShippedMigrations);
	}

	/// <summary>
	///		Verifies that a database migrated only to the first shipped migration ends <see cref="DatabaseStartupStatus.Ready"/> with every shipped migration in the history.
	/// </summary>
	[Fact]
	public async Task RunAsync_WhenOnlyTheFirstMigrationIsApplied_AppliesTheRest()
	{
		// Arrange
		Directory.CreateDirectory(_directory);
		using var services = BuildServices();

		await using (var context = await CreateContextAsync(services))
		{
			await context.GetService<IMigrator>().MigrateAsync(InitialCreate);
		}

		(await ReadAppliedMigrationsAsync(services)).Should().Equal(InitialCreate);

		var startup = new DatabaseStartup(
			_databasePath,
			services);

		// Act
		var outcome = await startup.RunAsync();

		// Assert
		outcome.Status.Should().Be(DatabaseStartupStatus.Ready);
		(await ReadAppliedMigrationsAsync(services)).Should().Equal(ShippedMigrations);
	}

	/// <summary>
	///		Verifies that a migrated database whose history also lists an unshipped migration ends <see cref="DatabaseStartupStatus.UnknownMigrations"/>, names the ID and the path, and leaves every byte of the file as it was.
	/// </summary>
	[Fact]
	public async Task RunAsync_WhenTheHistoryListsAnUnshippedId_ReportsItAndLeavesTheFileUnchanged()
	{
		// Arrange
		Directory.CreateDirectory(_directory);
		using var services = BuildServices();
		await services.MigrateDatabaseAsync(CancellationToken.None);

		await using (var context = await CreateContextAsync(services))
		{
			await context.Database.ExecuteSqlAsync(
				$"""
				INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
				VALUES ({NotShipped}, {ProductVersion});
				""");
		}

		var hashBefore = HashCheckpointedDatabaseFile();

		var startup = new DatabaseStartup(
			_databasePath,
			services);

		// Act
		var outcome = await startup.RunAsync();

		// Assert
		outcome.Status.Should().Be(DatabaseStartupStatus.UnknownMigrations);
		outcome.Message.Should().Contain(NotShipped);
		outcome.Message.Should().Contain(_databasePath);
		HashCheckpointedDatabaseFile().Should().Be(
			hashBefore,
			"a database whose history lists an unknown migration must not be migrated");
	}

	/// <inheritdoc/>
	public void Dispose()
	{
		// Microsoft.Data.Sqlite pools connections and a pooled connection keeps the file open,
		// so the pools are cleared before the directory and its database file are deleted.
		SqliteConnection.ClearAllPools();

		if (Directory.Exists(_directory))
		{
			Directory.Delete(
				_directory,
				true);
		}
	}

	/// <summary>
	///		Builds a provider the way the application does, with <see cref="InfrastructureServiceCollectionExtensions.AddInfrastructureServices"/> over this test's database path.
	/// </summary>
	/// <returns>
	///		A provider the caller owns and disposes.
	/// </returns>
	private ServiceProvider BuildServices() =>
		new ServiceCollection()
			.AddInfrastructureServices($"Data Source={_databasePath}")
			.BuildServiceProvider();

	/// <summary>
	///		Creates a context from the provider's registered factory.
	/// </summary>
	/// <param name="services">
	///		The provider to resolve the factory from.
	/// </param>
	/// <returns>
	///		A new <see cref="AppDbContext"/> the caller owns and disposes.
	/// </returns>
	private static Task<AppDbContext> CreateContextAsync(IServiceProvider services) =>
		services
			.GetRequiredService<IDbContextFactory<AppDbContext>>()
			.CreateDbContextAsync();

	/// <summary>
	///		Reads the migration IDs the database's history lists.
	/// </summary>
	/// <param name="services">
	///		The provider whose context reads the history.
	/// </param>
	/// <returns>
	///		The applied migration IDs in the order the history returns them.
	/// </returns>
	private static async Task<IReadOnlyList<string>> ReadAppliedMigrationsAsync(IServiceProvider services)
	{
		await using var context = await CreateContextAsync(services);

		return [.. await context.Database.GetAppliedMigrationsAsync()];
	}

	/// <summary>
	///		Computes the SHA-256 of this test's database file once every write made so far is in that file.
	///		Clearing the connection pools closes the last connection, which checkpoints the write-ahead log into the database file and deletes the log, and the assertion that no <c>-wal</c> file remains proves that happened.
	/// </summary>
	/// <returns>
	///		The hash as upper-case hexadecimal text.
	/// </returns>
	private string HashCheckpointedDatabaseFile()
	{
		SqliteConnection.ClearAllPools();
		File.Exists($"{_databasePath}-wal").Should().BeFalse("every write must be in the database file before it is hashed");

		using var stream = new FileStream(
			_databasePath,
			FileMode.Open,
			FileAccess.Read,
			FileShare.ReadWrite);

		return Convert.ToHexString(SHA256.HashData(stream));
	}
}
