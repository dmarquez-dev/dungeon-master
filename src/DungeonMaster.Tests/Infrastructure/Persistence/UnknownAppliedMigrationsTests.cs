using System.Security.Cryptography;
using AwesomeAssertions;
using DungeonMaster.Infrastructure;
using DungeonMaster.Infrastructure.Persistence;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.DependencyInjection;

namespace DungeonMaster.Tests.Infrastructure.Persistence;

/// <summary>
///		Proves <see cref="InfrastructureServiceCollectionExtensions.FindUnknownAppliedMigrationsAsync"/> over real SQLite files, because the method's promises are about a file on disk: which IDs it reports, that it never creates a missing file, and that it never changes an existing one.
///		Each test builds its own provider with <see cref="InfrastructureServiceCollectionExtensions.AddInfrastructureServices"/> over a path in its own directory under <see cref="Path.GetTempPath"/>, which the test deletes on disposal.
/// </summary>
public sealed class UnknownAppliedMigrationsTests : IDisposable
{
	/// <summary>
	///		The first migration the assembly ships, so a database migrated only to it holds a prefix of the shipped history.
	/// </summary>
	private const string InitialCreate = "20260805014736_InitialCreate";

	/// <summary>
	///		A migration ID no build of this assembly ships.
	/// </summary>
	private const string NotShipped = "29991231000000_NotShipped";

	/// <summary>
	///		The pre-squash initial migration ID a database created before the migration squash still lists (INFRA-020).
	/// </summary>
	private const string PreSquashInitialCreate = "20260511004006_InitialCreate";

	/// <summary>
	///		The product version written into the history rows these tests insert; the check reads only the migration ID.
	/// </summary>
	private const string ProductVersion = "10.0.11";

	private readonly string _directory;
	private readonly string _databasePath;

	/// <summary>
	///		Creates this test's own empty directory and chooses a database path in it where no file exists yet.
	/// </summary>
	public UnknownAppliedMigrationsTests()
	{
		_directory = Path.Combine(
			Path.GetTempPath(),
			"DungeonMaster.Tests",
			Guid.NewGuid().ToString("N"));

		Directory.CreateDirectory(_directory);
		_databasePath = Path.Combine(
			_directory,
			"dungeon-master.db");
	}

	/// <summary>
	///		Verifies that a path where no database file exists yields no IDs and is still free of a file after the call.
	/// </summary>
	[Fact]
	public async Task FindUnknownAppliedMigrationsAsync_WhenNoDatabaseFileExists_ReturnsEmptyAndCreatesNoFile()
	{
		// Arrange
		using var services = BuildServices();

		// Act
		var unknownMigrations = await services.FindUnknownAppliedMigrationsAsync(CancellationToken.None);

		// Assert
		unknownMigrations.Should().BeEmpty();
		File.Exists(_databasePath).Should().BeFalse("the check reads only and must not create the database file");
	}

	/// <summary>
	///		Verifies that a database migrated with <see cref="InfrastructureServiceCollectionExtensions.MigrateDatabaseAsync"/>, holding every shipped migration, yields no IDs.
	/// </summary>
	[Fact]
	public async Task FindUnknownAppliedMigrationsAsync_WhenEveryShippedMigrationIsApplied_ReturnsEmpty()
	{
		// Arrange
		using var services = BuildServices();
		await services.MigrateDatabaseAsync(CancellationToken.None);

		await using (var context = await CreateContextAsync(services))
		{
			var appliedMigrations = await context.Database.GetAppliedMigrationsAsync();
			appliedMigrations.Should().Equal(context.Database.GetMigrations());
		}

		// Act
		var unknownMigrations = await services.FindUnknownAppliedMigrationsAsync(CancellationToken.None);

		// Assert
		unknownMigrations.Should().BeEmpty();
	}

	/// <summary>
	///		Verifies that a database migrated only to the first shipped migration, a prefix of the shipped history, yields no IDs.
	/// </summary>
	[Fact]
	public async Task FindUnknownAppliedMigrationsAsync_WhenOnlyAPrefixOfTheShippedHistoryIsApplied_ReturnsEmpty()
	{
		// Arrange
		using var services = BuildServices();

		await using (var context = await CreateContextAsync(services))
		{
			await context.GetService<IMigrator>().MigrateAsync(InitialCreate);
			var appliedMigrations = await context.Database.GetAppliedMigrationsAsync();
			appliedMigrations.Should().Equal(InitialCreate);
		}

		// Act
		var unknownMigrations = await services.FindUnknownAppliedMigrationsAsync(CancellationToken.None);

		// Assert
		unknownMigrations.Should().BeEmpty();
	}

	/// <summary>
	///		Verifies that a migrated database whose history also lists an ID the assembly does not ship yields exactly that ID.
	/// </summary>
	[Fact]
	public async Task FindUnknownAppliedMigrationsAsync_WhenTheHistoryListsAnUnshippedId_ReturnsExactlyThatId()
	{
		// Arrange
		using var services = BuildServices();
		await services.MigrateDatabaseAsync(CancellationToken.None);
		await InsertHistoryRowAsync(
			services,
			NotShipped);

		// Act
		var unknownMigrations = await services.FindUnknownAppliedMigrationsAsync(CancellationToken.None);

		// Assert
		unknownMigrations.Should().Equal(NotShipped);
	}

	/// <summary>
	///		Verifies that a migrated database whose history lists the pre-squash initial migration reports that ID (INFRA-020).
	/// </summary>
	[Fact]
	public async Task FindUnknownAppliedMigrationsAsync_WhenTheHistoryListsThePreSquashInitialCreate_ReportsIt()
	{
		// Arrange
		using var services = BuildServices();
		await services.MigrateDatabaseAsync(CancellationToken.None);
		await InsertHistoryRowAsync(
			services,
			PreSquashInitialCreate);

		// Act
		var unknownMigrations = await services.FindUnknownAppliedMigrationsAsync(CancellationToken.None);

		// Assert
		unknownMigrations.Should().Contain(PreSquashInitialCreate);
	}

	/// <summary>
	///		Verifies that a call reporting an unknown ID leaves every byte of the database file as it was.
	/// </summary>
	[Fact]
	public async Task FindUnknownAppliedMigrationsAsync_WhenItReportsAnUnknownId_LeavesTheDatabaseFileUnchanged()
	{
		// Arrange
		using var services = BuildServices();
		await services.MigrateDatabaseAsync(CancellationToken.None);
		await InsertHistoryRowAsync(
			services,
			NotShipped);

		var hashBefore = HashCheckpointedDatabaseFile();

		// Act
		var unknownMigrations = await services.FindUnknownAppliedMigrationsAsync(CancellationToken.None);

		// Assert
		unknownMigrations.Should().Equal(NotShipped);
		HashCheckpointedDatabaseFile().Should().Be(
			hashBefore,
			"the check reads only and must not change the database file");
	}

	/// <summary>
	///		Verifies that an existing SQLite file with no migration history table yields no IDs.
	/// </summary>
	[Fact]
	public async Task FindUnknownAppliedMigrationsAsync_WhenTheHistoryTableDoesNotExist_ReturnsEmpty()
	{
		// Arrange
		using var services = BuildServices();
		await ExecuteAsync(
			services,
			$"""
			CREATE TABLE "Unrelated" ("Id" INTEGER NOT NULL);
			""");

		File.Exists(_databasePath).Should().BeTrue();

		// Act
		var unknownMigrations = await services.FindUnknownAppliedMigrationsAsync(CancellationToken.None);

		// Assert
		unknownMigrations.Should().BeEmpty();
	}

	/// <summary>
	///		Verifies that unshipped IDs are reported once each, in the order the history returns them, and that a shipped ID listed beside them is not reported.
	///		The history table is built by hand without a primary key, so it can list one ID twice.
	/// </summary>
	[Fact]
	public async Task FindUnknownAppliedMigrationsAsync_WhenTheHistoryListsAnUnshippedIdTwice_ReportsEachUnshippedIdOnceInHistoryOrder()
	{
		// Arrange
		using var services = BuildServices();
		await ExecuteAsync(
			services,
			$"""
			CREATE TABLE "__EFMigrationsHistory" ("MigrationId" TEXT NOT NULL, "ProductVersion" TEXT NOT NULL);
			""");

		await InsertHistoryRowAsync(
			services,
			"29991231000002_Second");

		await InsertHistoryRowAsync(
			services,
			"29991231000001_First");

		await InsertHistoryRowAsync(
			services,
			"29991231000001_First");

		await InsertHistoryRowAsync(
			services,
			InitialCreate);

		// Act
		var unknownMigrations = await services.FindUnknownAppliedMigrationsAsync(CancellationToken.None);

		// Assert
		unknownMigrations.Should().Equal(
			"29991231000001_First",
			"29991231000002_Second");
	}

	/// <summary>
	///		Verifies that a file at the path that is not a SQLite database raises <see cref="SqliteException"/>.
	/// </summary>
	[Fact]
	public async Task FindUnknownAppliedMigrationsAsync_WhenTheFileIsNotASqliteDatabase_ThrowsSqliteException()
	{
		// Arrange
		var notADatabase = string.Concat(
			Enumerable.Repeat(
				"This file is not a SQLite database. ",
				32));

		await File.WriteAllTextAsync(
			_databasePath,
			notADatabase);

		using var services = BuildServices();

		// Act
		var act = async () =>
			await services.FindUnknownAppliedMigrationsAsync(CancellationToken.None);

		// Assert
		await act.Should().ThrowAsync<SqliteException>();
	}

	/// <summary>
	///		Verifies that a null provider is rejected with an <see cref="ArgumentNullException"/> naming <c>services</c>.
	///		The parameter name is asserted because resolving from a null provider would throw the same exception type under another name.
	/// </summary>
	[Fact]
	public async Task FindUnknownAppliedMigrationsAsync_WithANullProvider_ThrowsArgumentNullExceptionNamingServices()
	{
		// Arrange
		IServiceProvider services = null!;

		// Act
		var act = async () =>
			await services.FindUnknownAppliedMigrationsAsync(CancellationToken.None);

		// Assert
		await act.Should().ThrowExactlyAsync<ArgumentNullException>()
			.WithParameterName("services");
	}

	/// <summary>
	///		Verifies that a token already cancelled before the call stops it with <see cref="OperationCanceledException"/> rather than returning a list.
	/// </summary>
	[Fact]
	public async Task FindUnknownAppliedMigrationsAsync_WithAnAlreadyCancelledToken_ThrowsOperationCanceledException()
	{
		// Arrange
		using var services = BuildServices();
		using var cts = new CancellationTokenSource();
		await cts.CancelAsync();

		// Act
		var act = async () =>
			await services.FindUnknownAppliedMigrationsAsync(cts.Token);

		// Assert
		await act.Should().ThrowAsync<OperationCanceledException>();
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
	///		Runs one SQL statement against this test's database file, creating the file when it does not exist.
	/// </summary>
	/// <param name="services">
	///		The provider whose context runs the statement.
	/// </param>
	/// <param name="sql">
	///		The statement to run.
	/// </param>
	/// <returns>
	///		A task that completes when the statement has run.
	/// </returns>
	private static async Task ExecuteAsync(
		IServiceProvider services,
		FormattableString sql)
	{
		await using var context = await CreateContextAsync(services);
		await context.Database.ExecuteSqlAsync(sql);
	}

	/// <summary>
	///		Inserts one row into the migration history table, as if the named migration had been applied.
	/// </summary>
	/// <param name="services">
	///		The provider whose context runs the insert.
	/// </param>
	/// <param name="migrationId">
	///		The migration ID to list in the history.
	/// </param>
	/// <returns>
	///		A task that completes when the row is written.
	/// </returns>
	private static Task InsertHistoryRowAsync(
		IServiceProvider services,
		string migrationId) =>
			ExecuteAsync(
				services,
				$"""
				INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
				VALUES ({migrationId}, {ProductVersion});
				""");

	/// <summary>
	///		Computes the SHA-256 of this test's database file once every write made so far is in that file.
	///		In write-ahead-log mode SQLite puts a write in the <c>-wal</c> file first and copies it into the database file only at a checkpoint, so hashing the database file alone could miss a write.
	///		Clearing the connection pools closes the last connection, which checkpoints the log into the database file and deletes the log, and the assertion that no <c>-wal</c> file remains proves that happened.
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
