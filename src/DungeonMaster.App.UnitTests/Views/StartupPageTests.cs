using AwesomeAssertions;
using DungeonMaster.App.Startup;
using DungeonMaster.App.UnitTests.Fixtures;

using Microsoft.Maui.Controls;

using NSubstitute;

namespace DungeonMaster.App.UnitTests.Views;

/// <summary>
///		Verifies what a <see cref="DungeonMaster.App.Views.StartupPage"/> shows, and which page its window holds, for each way the database startup can end.
/// </summary>
/// <remarks>
///		<para>
///		Each test drives the page's real <c>async void</c> <c>OnAppearing</c> override under a <see cref="PumpingSynchronizationContext"/>, completes the startup's task itself, and then pumps the context, so the override's continuation has run before anything is asserted and nothing waits on a clock.
///		</para>
///		<para>
///		<see cref="DatabaseStartupStatus.None"/> is not covered: <see cref="DatabaseStartupOutcome"/> has no public constructor and none of its three factories produces it, so no outcome carrying it can be built.
///		</para>
/// </remarks>
[Collection(AppTestCollection.Name)]
public class StartupPageTests
{
	private readonly AppFixture _fixture;

	/// <summary>
	///		Initializes a new instance of <see cref="StartupPageTests"/>.
	/// </summary>
	/// <param name="fixture">
	///		The collection fixture, which supplies the application whose theme resources the page's XAML resolves.
	/// </param>
	public StartupPageTests(AppFixture fixture)
	{
		_fixture = fixture;
	}

	/// <summary>
	///		Verifies that while the startup has not completed the page runs it once, shows its loading view and does not show its error view.
	/// </summary>
	[Fact]
	public void Appearing_WhileTheStartupHasNotCompleted_ShowsTheLoadingViewAndNotTheErrorView()
	{
		// Arrange
		var completion = new TaskCompletionSource<DatabaseStartupOutcome>();
		var databaseStartup = StartupReturning(completion.Task);

		var page = _fixture.Construct(() =>
			new AppearingStartupPage(
				databaseStartup,
				() =>
					new ContentPage()));

		var window = new Window(page);
		var context = new PumpingSynchronizationContext();

		// Act
		context.RunInside(page.Appear);
		context.Pump();

		// Assert
		databaseStartup.Received(1).RunAsync();
		ViewNamed(page, "LoadingView").IsVisible.Should().BeTrue();
		ViewNamed(page, "ErrorView").IsVisible.Should().BeFalse();
		window.Page.Should().BeSameAs(page);
		context.Escaped.Should().BeEmpty();
	}

	/// <summary>
	///		Verifies that when the startup returns <see cref="DatabaseStartupStatus.Ready"/> the window's page becomes the page the main-page factory returned.
	/// </summary>
	[Fact]
	public void Appearing_WhenTheStartupReturnsReady_ReplacesTheWindowsPageWithTheMainPage()
	{
		// Arrange
		var completion = new TaskCompletionSource<DatabaseStartupOutcome>();
		var mainPage = new ContentPage();
		var mainPagesCreated = 0;

		var page = _fixture.Construct(() =>
			new AppearingStartupPage(
				StartupReturning(completion.Task),
				() =>
				{
					mainPagesCreated++;

					return mainPage;
				}));

		var window = new Window(page);
		var context = new PumpingSynchronizationContext();

		// Act
		context.RunInside(page.Appear);
		completion.SetResult(DatabaseStartupOutcome.Ready());
		context.Pump();

		// Assert
		window.Page.Should().BeSameAs(mainPage);
		mainPagesCreated.Should().Be(1);
		context.Escaped.Should().BeEmpty();
	}

	/// <summary>
	///		Verifies that when the startup reports unknown migrations the page shows its error view with the outcome's message verbatim, hides its loading view, and stays in the window without creating the main page.
	/// </summary>
	[Fact]
	public void Appearing_WhenTheStartupReportsUnknownMigrations_ShowsTheOutcomesMessageAndKeepsTheStartupPage()
	{
		// Arrange
		var outcome = DatabaseStartupOutcome.UnknownMigrations(
			@"C:\data\dungeon-master.db",
			["20990101000000_FromANewerBuild"]);

		var completion = new TaskCompletionSource<DatabaseStartupOutcome>();
		var mainPagesCreated = 0;

		var page = _fixture.Construct(() =>
			new AppearingStartupPage(
				StartupReturning(completion.Task),
				() =>
				{
					mainPagesCreated++;

					return new ContentPage();
				}));

		var window = new Window(page);
		var context = new PumpingSynchronizationContext();

		// Act
		context.RunInside(page.Appear);
		completion.SetResult(outcome);
		context.Pump();

		// Assert
		ViewNamed(page, "ErrorView").IsVisible.Should().BeTrue();
		ViewNamed(page, "LoadingView").IsVisible.Should().BeFalse();
		ErrorMessageOf(page).Should().Be(outcome.Message);
		window.Page.Should().BeSameAs(page);
		mainPagesCreated.Should().Be(0);
		context.Escaped.Should().BeEmpty();
	}

	/// <summary>
	///		Verifies that when the startup reports a failure the page shows its error view with the outcome's message verbatim.
	/// </summary>
	[Fact]
	public void Appearing_WhenTheStartupReportsAFailure_ShowsTheOutcomesMessage()
	{
		// Arrange
		var outcome = DatabaseStartupOutcome.Failed(@"Applying the migrations to C:\data\dungeon-master.db failed: disk I/O error.");
		var completion = new TaskCompletionSource<DatabaseStartupOutcome>();

		var page = _fixture.Construct(() =>
			new AppearingStartupPage(
				StartupReturning(completion.Task),
				() =>
					new ContentPage()));

		var window = new Window(page);
		var context = new PumpingSynchronizationContext();

		// Act
		context.RunInside(page.Appear);
		completion.SetResult(outcome);
		context.Pump();

		// Assert
		ViewNamed(page, "ErrorView").IsVisible.Should().BeTrue();
		ErrorMessageOf(page).Should().Be(outcome.Message);
		window.Page.Should().BeSameAs(page);
		context.Escaped.Should().BeEmpty();
	}

	/// <summary>
	///		Verifies that when the startup's task faults the page shows its error view with text containing the exception's message, and that the exception does not escape the <c>async void</c> override.
	/// </summary>
	[Fact]
	public void Appearing_WhenTheStartupFaults_ShowsTheExceptionsMessageAndNothingEscapes()
	{
		// Arrange
		var failure = new InvalidOperationException("The startup was stopped by a fault no outcome describes.");
		var completion = new TaskCompletionSource<DatabaseStartupOutcome>();

		var page = _fixture.Construct(() =>
			new AppearingStartupPage(
				StartupReturning(completion.Task),
				() =>
					new ContentPage()));

		var window = new Window(page);
		var context = new PumpingSynchronizationContext();

		// Act
		context.RunInside(page.Appear);
		completion.SetException(failure);
		context.Pump();

		// Assert
		context.Escaped.Should().BeEmpty("an exception escaping an async void override fail-fasts the process");
		context.OutstandingOperations.Should().Be(0, "the override must have run to its end");
		ViewNamed(page, "ErrorView").IsVisible.Should().BeTrue();
		ErrorMessageOf(page).Should().Contain(failure.Message);
		window.Page.Should().BeSameAs(page);
	}

	/// <summary>
	///		Verifies that when the startup reports a failure and the screen-reader announcement throws, the page still shows its error view with the outcome's message verbatim and nothing escapes the <c>async void</c> override.
	/// </summary>
	[Fact]
	public void Appearing_WhenTheStartupReportsAFailureAndTheAnnouncementThrows_ShowsTheOutcomesMessageAndNothingEscapes()
	{
		// Arrange
		var outcome = DatabaseStartupOutcome.Failed(@"Applying the migrations to C:\data\dungeon-master.db failed: disk I/O error.");
		var completion = new TaskCompletionSource<DatabaseStartupOutcome>();

		var page = _fixture.Construct(() =>
			new AppearingStartupPage(
				StartupReturning(completion.Task),
				() =>
					new ContentPage()));

		page.AnnouncingError = message =>
			throw new InvalidOperationException("The screen reader could not take the announcement.");

		var window = new Window(page);
		var context = new PumpingSynchronizationContext();

		// Act
		context.RunInside(page.Appear);
		completion.SetResult(outcome);
		context.Pump();

		// Assert
		context.Escaped.Should().BeEmpty("an exception escaping an async void override fail-fasts the process");
		ViewNamed(page, "ErrorView").IsVisible.Should().BeTrue();
		ErrorMessageOf(page).Should().Be(outcome.Message);
		window.Page.Should().BeSameAs(page);
	}

	/// <summary>
	///		Verifies that when the startup's task faults and the screen-reader announcement throws, the page still shows its error view with the unexpected-stop text and the exception's message, and nothing escapes the <c>async void</c> override.
	/// </summary>
	[Fact]
	public void Appearing_WhenTheStartupFaultsAndTheAnnouncementThrows_ShowsTheExceptionsMessageAndNothingEscapes()
	{
		// Arrange
		var failure = new InvalidOperationException("The startup was stopped by a fault no outcome describes.");
		var completion = new TaskCompletionSource<DatabaseStartupOutcome>();

		var page = _fixture.Construct(() =>
			new AppearingStartupPage(
				StartupReturning(completion.Task),
				() =>
					new ContentPage()));

		page.AnnouncingError = message =>
			throw new InvalidOperationException("The screen reader could not take the announcement.");

		var window = new Window(page);
		var context = new PumpingSynchronizationContext();

		// Act
		context.RunInside(page.Appear);
		completion.SetException(failure);
		context.Pump();

		// Assert
		context.Escaped.Should().BeEmpty("an exception escaping an async void override fail-fasts the process");
		ViewNamed(page, "ErrorView").IsVisible.Should().BeTrue();
		ErrorMessageOf(page).Should().Be($"The database startup stopped unexpectedly: {failure.Message}");
		window.Page.Should().BeSameAs(page);
	}

	/// <summary>
	///		Verifies that when the startup reports a failure the page makes its screen-reader announcement exactly once, with the outcome's message.
	/// </summary>
	[Fact]
	public void Appearing_WhenTheStartupReportsAFailure_AnnouncesTheOutcomesMessageOnce()
	{
		// Arrange
		var outcome = DatabaseStartupOutcome.Failed(@"Applying the migrations to C:\data\dungeon-master.db failed: disk I/O error.");
		var completion = new TaskCompletionSource<DatabaseStartupOutcome>();
		var announced = new List<string>();

		var page = _fixture.Construct(() =>
			new AppearingStartupPage(
				StartupReturning(completion.Task),
				() =>
					new ContentPage()));

		page.AnnouncingError = announced.Add;

		var context = new PumpingSynchronizationContext();

		// Act
		context.RunInside(page.Appear);
		completion.SetResult(outcome);
		context.Pump();

		// Assert
		announced.Should().ContainSingle().Which.Should().Be(outcome.Message);
		context.Escaped.Should().BeEmpty();
	}

	private static IDatabaseStartup StartupReturning(Task<DatabaseStartupOutcome> run)
	{
		var databaseStartup = Substitute.For<IDatabaseStartup>();
		databaseStartup.RunAsync().Returns(run);

		return databaseStartup;
	}

	private static VisualElement ViewNamed(
		Element page,
		string name)
	{
		var view = page.FindByName<VisualElement>(name);
		view.Should().NotBeNull($"the startup page's XAML names an element {name}");

		return view!;
	}

	private static string ErrorMessageOf(Element page)
	{
		var label = page.FindByName<Label>("ErrorMessageLabel");
		label.Should().NotBeNull("the startup page's XAML names its error message label ErrorMessageLabel");

		return label!.Text;
	}
}
