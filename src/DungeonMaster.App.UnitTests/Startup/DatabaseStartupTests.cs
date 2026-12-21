using AwesomeAssertions;
using DungeonMaster.App.Startup;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace DungeonMaster.App.UnitTests.Startup;

/// <summary>
///		Pins how <see cref="DatabaseStartup"/> coordinates its three steps, with the steps supplied by each test: which exceptions become a <see cref="DatabaseStartupStatus.Failed"/> outcome, what that outcome says, the timeout, and the thread the steps run on.
///		No test here opens a database; <see cref="DatabaseStartupSqliteTests"/> runs the production steps over real SQLite files.
/// </summary>
public sealed class DatabaseStartupTests
{
	/// <summary>
	///		The database path every outcome message here must name; no file is created at it.
	/// </summary>
	private const string DatabasePath = @"C:\DungeonMaster.App.UnitTests\never-created\dungeon-master.db";

	/// <summary>
	///		The message every raised exception carries, so a test can find it in the outcome's message.
	/// </summary>
	private const string RaisedMessage = "raised by the test step";

	/// <summary>
	///		The failure message's name for the first step.
	/// </summary>
	private const string CreatingTheFolder = "creating the database folder";

	/// <summary>
	///		The failure message's name for the second step.
	/// </summary>
	private const string CheckingTheHistory = "checking the database's migration history";

	/// <summary>
	///		The failure message's name for the third step.
	/// </summary>
	private const string ApplyingMigrations = "applying database migrations";

	/// <summary>
	///		A timeout no test here reaches unless it means to.
	/// </summary>
	private static readonly TimeSpan GenerousTimeout = TimeSpan.FromSeconds(30);

	/// <summary>
	///		How long a test waits for <see cref="DatabaseStartup.RunAsync"/> before failing, so a broken timeout fails the test rather than hanging the run.
	/// </summary>
	private static readonly TimeSpan TestWait = TimeSpan.FromSeconds(30);

	/// <summary>
	///		Verifies that an <see cref="IOException"/> raised by any step is returned as <see cref="DatabaseStartupStatus.Failed"/>, with a message naming the path and the step.
	/// </summary>
	/// <param name="failingStep">
	///		The failure message's name for the step that raises.
	/// </param>
	[Theory]
	[InlineData(CreatingTheFolder)]
	[InlineData(CheckingTheHistory)]
	[InlineData(ApplyingMigrations)]
	public async Task RunAsync_WhenAStepRaisesIOException_ReturnsFailedNamingThePathAndTheStep(string failingStep)
	{
		await AssertFailedNamingThePathAndTheStep(
			failingStep,
			new IOException(RaisedMessage));
	}

	/// <summary>
	///		Verifies that an <see cref="UnauthorizedAccessException"/> raised by any step is returned as <see cref="DatabaseStartupStatus.Failed"/>, with a message naming the path and the step.
	/// </summary>
	/// <param name="failingStep">
	///		The failure message's name for the step that raises.
	/// </param>
	[Theory]
	[InlineData(CreatingTheFolder)]
	[InlineData(CheckingTheHistory)]
	[InlineData(ApplyingMigrations)]
	public async Task RunAsync_WhenAStepRaisesUnauthorizedAccessException_ReturnsFailedNamingThePathAndTheStep(string failingStep)
	{
		await AssertFailedNamingThePathAndTheStep(
			failingStep,
			new UnauthorizedAccessException(RaisedMessage));
	}

	/// <summary>
	///		Verifies that a <see cref="SqliteException"/> raised by any step is returned as <see cref="DatabaseStartupStatus.Failed"/>, with a message naming the path and the step.
	/// </summary>
	/// <param name="failingStep">
	///		The failure message's name for the step that raises.
	/// </param>
	[Theory]
	[InlineData(CreatingTheFolder)]
	[InlineData(CheckingTheHistory)]
	[InlineData(ApplyingMigrations)]
	public async Task RunAsync_WhenAStepRaisesSqliteException_ReturnsFailedNamingThePathAndTheStep(string failingStep)
	{
		await AssertFailedNamingThePathAndTheStep(
			failingStep,
			new SqliteException(
				RaisedMessage,
				1));
	}

	/// <summary>
	///		Verifies that a <see cref="DbUpdateException"/> raised by any step is returned as <see cref="DatabaseStartupStatus.Failed"/>, with a message naming the path and the step.
	/// </summary>
	/// <param name="failingStep">
	///		The failure message's name for the step that raises.
	/// </param>
	[Theory]
	[InlineData(CreatingTheFolder)]
	[InlineData(CheckingTheHistory)]
	[InlineData(ApplyingMigrations)]
	public async Task RunAsync_WhenAStepRaisesDbUpdateException_ReturnsFailedNamingThePathAndTheStep(string failingStep)
	{
		await AssertFailedNamingThePathAndTheStep(
			failingStep,
			new DbUpdateException(RaisedMessage));
	}

	/// <summary>
	///		Verifies that an <see cref="OperationCanceledException"/> raised by any step before the timeout is returned as <see cref="DatabaseStartupStatus.Failed"/>, with a message naming the path and the step.
	/// </summary>
	/// <param name="failingStep">
	///		The failure message's name for the step that raises.
	/// </param>
	[Theory]
	[InlineData(CreatingTheFolder)]
	[InlineData(CheckingTheHistory)]
	[InlineData(ApplyingMigrations)]
	public async Task RunAsync_WhenAStepRaisesOperationCanceledException_ReturnsFailedNamingThePathAndTheStep(string failingStep)
	{
		await AssertFailedNamingThePathAndTheStep(
			failingStep,
			new OperationCanceledException(RaisedMessage));
	}

	/// <summary>
	///		Verifies that a step still waiting on its token when the timeout elapses ends the run as <see cref="DatabaseStartupStatus.Failed"/>, with a message saying the startup did not finish within the timeout and naming its length.
	/// </summary>
	[Fact]
	public async Task RunAsync_WhenAStepOutlastsTheTimeout_ReturnsFailedSayingTheStartupDidNotFinishWithinIt()
	{
		// Arrange
		var startup = new DatabaseStartup(
			DatabasePath,
			_ =>
				Task.CompletedTask,
			_ =>
				Task.FromResult<IReadOnlyList<string>>([]),
			cancellationToken =>
				Task.Delay(
					Timeout.InfiniteTimeSpan,
					cancellationToken),
			TimeSpan.FromMilliseconds(100));

		// Act
		var outcome = await startup.RunAsync().WaitAsync(TestWait);

		// Assert
		outcome.Status.Should().Be(DatabaseStartupStatus.Failed);
		outcome.Message.Should().Contain("did not finish within the timeout of 0.1 seconds");
		outcome.Message.Should().Contain(ApplyingMigrations);
		outcome.Message.Should().Contain(DatabasePath);
	}

	/// <summary>
	///		Verifies that an exception outside the five handled types is not turned into an outcome: the task <see cref="DatabaseStartup.RunAsync"/> returns faults with it.
	/// </summary>
	[Fact]
	public async Task RunAsync_WhenAStepRaisesInvalidOperationException_FaultsTheReturnedTaskWithIt()
	{
		// Arrange
		var raised = new InvalidOperationException(RaisedMessage);
		var startup = StartupWhoseStepThrows(
			ApplyingMigrations,
			raised);

		// Act
		var run = startup.RunAsync();
		var act = () =>
			run.WaitAsync(TestWait);

		// Assert
		(await act.Should().ThrowExactlyAsync<InvalidOperationException>())
			.Which
			.Should()
			.BeSameAs(raised);
	}

	/// <summary>
	///		Verifies that the steps do not run on the <see cref="SynchronizationContext"/> of the thread that calls <see cref="DatabaseStartup.RunAsync"/>, as a UI-thread caller's would be.
	/// </summary>
	[Fact]
	public async Task RunAsync_CalledUnderASynchronizationContext_RunsTheStepsOffThatContext()
	{
		// Arrange
		var installed = new SynchronizationContext();
		SynchronizationContext? seenByTheStep = installed;
		var startup = new DatabaseStartup(
			DatabasePath,
			_ =>
			{
				seenByTheStep = SynchronizationContext.Current;

				return Task.CompletedTask;
			},
			_ =>
				Task.FromResult<IReadOnlyList<string>>([]),
			_ =>
				Task.CompletedTask,
			GenerousTimeout);

		var previous = SynchronizationContext.Current;
		Task<DatabaseStartupOutcome> run;

		// Act
		SynchronizationContext.SetSynchronizationContext(installed);

		try
		{
			run = startup.RunAsync();
		}
		finally
		{
			SynchronizationContext.SetSynchronizationContext(previous);
		}

		var outcome = await run.WaitAsync(TestWait);

		// Assert
		outcome.Status.Should().Be(DatabaseStartupStatus.Ready);
		seenByTheStep.Should().NotBeSameAs(installed);
	}

	/// <summary>
	///		Runs a startup whose named step raises <paramref name="raised"/> and asserts the handled failure the coordinator returns.
	/// </summary>
	/// <param name="failingStep">
	///		The failure message's name for the step that raises.
	/// </param>
	/// <param name="raised">
	///		The exception the step raises.
	/// </param>
	/// <returns>
	///		A task that completes when the assertions have run.
	/// </returns>
	private static async Task AssertFailedNamingThePathAndTheStep(
		string failingStep,
		Exception raised)
	{
		// Arrange
		var startup = StartupWhoseStepThrows(
			failingStep,
			raised);

		// Act
		var outcome = await startup.RunAsync().WaitAsync(TestWait);

		// Assert
		outcome.Status.Should().Be(DatabaseStartupStatus.Failed);
		outcome.Message.Should().Contain(DatabasePath);
		outcome.Message.Should().Contain(failingStep);
		outcome.Message.Should().Contain(RaisedMessage);
	}

	/// <summary>
	///		Builds a startup whose named step raises <paramref name="raised"/> and whose other steps succeed, the history step reporting no unknown migration.
	/// </summary>
	/// <param name="failingStep">
	///		The failure message's name for the step that raises.
	/// </param>
	/// <param name="raised">
	///		The exception the step raises.
	/// </param>
	/// <returns>
	///		The startup under test.
	/// </returns>
	private static DatabaseStartup StartupWhoseStepThrows(
		string failingStep,
		Exception raised) =>
			new(
				DatabasePath,
				_ =>
					failingStep == CreatingTheFolder
						? throw raised
						: Task.CompletedTask,
				_ =>
					failingStep == CheckingTheHistory
						? throw raised
						: Task.FromResult<IReadOnlyList<string>>([]),
				_ =>
					failingStep == ApplyingMigrations
						? throw raised
						: Task.CompletedTask,
				GenerousTimeout);
}
