using AwesomeAssertions;
using DungeonMaster.App.Startup;

namespace DungeonMaster.App.UnitTests.Startup;

/// <summary>
///		Pins the three factories of <see cref="DatabaseStartupOutcome"/>: the status each reports, the message each carries, and the argument each rejects.
///		Each rejection asserts its parameter name, because two of the arguments are rejected with the same exception type.
/// </summary>
public sealed class DatabaseStartupOutcomeTests
{
	/// <summary>
	///		A database path the outcome's message must carry verbatim.
	/// </summary>
	private const string DatabasePath = @"C:\Users\someone\AppData\Local\DungeonMaster\dungeon-master.db";

	/// <summary>
	///		Verifies that <see cref="DatabaseStartupOutcome.Ready"/> reports <see cref="DatabaseStartupStatus.Ready"/> with an empty message.
	/// </summary>
	[Fact]
	public void Ready_ReportsReadyWithAnEmptyMessage()
	{
		// Act
		var outcome = DatabaseStartupOutcome.Ready();

		// Assert
		outcome.Status.Should().Be(DatabaseStartupStatus.Ready);
		outcome.Message.Should().BeEmpty();
	}

	/// <summary>
	///		Verifies that <see cref="DatabaseStartupOutcome.UnknownMigrations"/> reports its status with a message carrying every ID and the path verbatim and saying the database was not changed.
	/// </summary>
	[Fact]
	public void UnknownMigrations_ReportsUnknownMigrationsWithEveryIdThePathAndThatNothingChanged()
	{
		// Act
		var outcome = DatabaseStartupOutcome.UnknownMigrations(
			DatabasePath,
			["29991231000000_NotShipped", "20260511004006_InitialCreate"]);

		// Assert
		outcome.Status.Should().Be(DatabaseStartupStatus.UnknownMigrations);
		outcome.Message.Should().Contain("29991231000000_NotShipped");
		outcome.Message.Should().Contain("20260511004006_InitialCreate");
		outcome.Message.Should().Contain(DatabasePath);
		outcome.Message.Should().Contain("not changed");
	}

	/// <summary>
	///		Verifies that <see cref="DatabaseStartupOutcome.Failed"/> reports <see cref="DatabaseStartupStatus.Failed"/> with its message verbatim.
	/// </summary>
	[Fact]
	public void Failed_ReportsFailedWithTheMessageVerbatim()
	{
		// Arrange
		const string message = "The database startup failed while applying database migrations.";

		// Act
		var outcome = DatabaseStartupOutcome.Failed(message);

		// Assert
		outcome.Status.Should().Be(DatabaseStartupStatus.Failed);
		outcome.Message.Should().Be(message);
	}

	/// <summary>
	///		Verifies that a whitespace database path is rejected with an <see cref="ArgumentException"/> naming <c>databasePath</c>.
	/// </summary>
	[Fact]
	public void UnknownMigrations_WithAWhitespaceDatabasePath_ThrowsArgumentExceptionNamingDatabasePath()
	{
		// Act
		var act = () =>
			DatabaseStartupOutcome.UnknownMigrations(
				"   ",
				["29991231000000_NotShipped"]);

		// Assert
		act.Should().ThrowExactly<ArgumentException>()
			.WithParameterName("databasePath");
	}

	/// <summary>
	///		Verifies that a null ID list is rejected with an <see cref="ArgumentNullException"/> naming <c>unknownMigrationIds</c>.
	/// </summary>
	[Fact]
	public void UnknownMigrations_WithANullIdList_ThrowsArgumentNullExceptionNamingUnknownMigrationIds()
	{
		// Act
		var act = () =>
			DatabaseStartupOutcome.UnknownMigrations(
				DatabasePath,
				null!);

		// Assert
		act.Should().ThrowExactly<ArgumentNullException>()
			.WithParameterName("unknownMigrationIds");
	}

	/// <summary>
	///		Verifies that an empty ID list is rejected with an <see cref="ArgumentException"/> naming <c>unknownMigrationIds</c>.
	/// </summary>
	[Fact]
	public void UnknownMigrations_WithAnEmptyIdList_ThrowsArgumentExceptionNamingUnknownMigrationIds()
	{
		// Act
		var act = () =>
			DatabaseStartupOutcome.UnknownMigrations(
				DatabasePath,
				[]);

		// Assert
		act.Should().ThrowExactly<ArgumentException>()
			.WithParameterName("unknownMigrationIds");
	}

	/// <summary>
	///		Verifies that a whitespace failure message is rejected with an <see cref="ArgumentException"/> naming <c>message</c>.
	/// </summary>
	[Fact]
	public void Failed_WithAWhitespaceMessage_ThrowsArgumentExceptionNamingMessage()
	{
		// Act
		var act = () =>
			DatabaseStartupOutcome.Failed("   ");

		// Assert
		act.Should().ThrowExactly<ArgumentException>()
			.WithParameterName("message");
	}
}
