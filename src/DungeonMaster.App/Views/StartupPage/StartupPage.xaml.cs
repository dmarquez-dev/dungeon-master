using DungeonMaster.App.Startup;

namespace DungeonMaster.App.Views;

/// <summary>
///		The first page every window shows.
///		It runs the database startup once, then replaces itself in its window with the main page, or shows why the database could not be prepared.
/// </summary>
public partial class StartupPage : ContentPage
{
	private readonly IDatabaseStartup _databaseStartup;
	private readonly Func<Page> _createMainPage;
	private bool _started;

	/// <summary>
	///		Initializes a new instance of <see cref="StartupPage"/> showing its loading view.
	/// </summary>
	/// <param name="databaseStartup">
	///		The database startup this page runs when it first appears.
	/// </param>
	/// <param name="createMainPage">
	///		Creates the page that replaces this one in its window once the startup returns <see cref="DatabaseStartupStatus.Ready"/>.
	///		It is called at most once, and only after the database is ready, because the main page reads the database as soon as it appears.
	/// </param>
	/// <exception cref="ArgumentNullException">
	///		Thrown when <paramref name="databaseStartup"/> or <paramref name="createMainPage"/> is null.
	/// </exception>
	public StartupPage(
		IDatabaseStartup databaseStartup,
		Func<Page> createMainPage)
	{
		ArgumentNullException.ThrowIfNull(databaseStartup);
		ArgumentNullException.ThrowIfNull(createMainPage);

		InitializeComponent();
		_databaseStartup = databaseStartup;
		_createMainPage = createMainPage;
	}

	/// <inheritdoc/>
	/// <remarks>
	///		<para>
	///		The startup runs on the first appearance only: <see cref="IDatabaseStartup.RunAsync"/> is called once per window, and a page that appears again keeps whatever it already shows.
	///		</para>
	///		<para>
	///		<c>async void</c> is forced by the base signature, so an exception escaping this body would be rethrown on the synchronization context and end the process.
	///		The <c>try</c> therefore opens before the first <c>await</c> and wraps everything that can throw, the main-page factory included, and every failure ends on the error view.
	///		</para>
	///		<para>
	///		Every view update after the <c>await</c> goes through the page's <see cref="BindableObject.Dispatcher"/>, because the continuation is not guaranteed to resume on the UI thread.
	///		<see cref="IDatabaseStartup.RunAsync"/> runs its steps off the calling thread's synchronization context, so where the UI thread has none the continuation resumes on a pool thread.
	///		That was measured in the App.Tests host, whose UI thread installs no synchronization context: the first view update after the <c>await</c> threw <c>COMException</c> 0x8001010E (an interface marshalled for a different thread) and crashed the test host.
	///		</para>
	/// </remarks>
	protected override async void OnAppearing()
	{
		base.OnAppearing();

		if (_started)
		{
			return;
		}

		_started = true;

		try
		{
			var outcome = await _databaseStartup.RunAsync();

			await Dispatcher.DispatchAsync(() =>
				ShowOutcome(outcome));
		}
		catch (Exception exception)
		{
			Dispatcher.Dispatch(() =>
				ShowError($"The database startup stopped unexpectedly: {exception.Message}"));
		}
	}

	private void ShowOutcome(DatabaseStartupOutcome outcome)
	{
		if (outcome.Status == DatabaseStartupStatus.Ready)
		{
			ShowMainPage();
			return;
		}

		ShowError(outcome.Message);
	}

	private void ShowMainPage()
	{
		var window = Window
			?? throw new InvalidOperationException("The startup page is not in a window, so there is no window whose page it can replace.");

		window.Page = _createMainPage();
	}

	private void ShowError(string message)
	{
		LoadingIndicator.IsRunning = false;
		LoadingView.IsVisible = false;
		ErrorMessageLabel.Text = message;
		ErrorView.IsVisible = true;

		// Focus moves to the text that replaced the loading view, so a screen reader announces why
		// the dungeons did not open. With no platform view there is nothing to focus: on a label with
		// no handler, SetSemanticFocus throws NullReferenceException ("Can't access view from a null
		// handler"), measured under DungeonMaster.App.UnitTests, where no page has a handler.
		if (ErrorMessageLabel.Handler?.PlatformView is not null)
		{
			ErrorMessageLabel.SetSemanticFocus();
		}
	}
}
