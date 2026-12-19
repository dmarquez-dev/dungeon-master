using DungeonMaster.App.Startup;
using DungeonMaster.App.Views;

namespace DungeonMaster.App;

/// <summary>
///		Represents the root application class for DungeonMaster.
/// </summary>
public partial class App : Microsoft.Maui.Controls.Application
{
	private readonly IDatabaseStartup _databaseStartup;

	/// <summary>
	///		Initializes a new instance of <see cref="App"/> and loads XAML resources.
	/// </summary>
	/// <param name="databaseStartup">
	///		The database startup each window's <see cref="StartupPage"/> runs before the main page is shown.
	///		MAUI resolves <see cref="App"/> from the container, which supplies the one registered instance.
	/// </param>
	/// <exception cref="ArgumentNullException">
	///		Thrown when <paramref name="databaseStartup"/> is null.
	/// </exception>
	public App(IDatabaseStartup databaseStartup)
	{
		ArgumentNullException.ThrowIfNull(databaseStartup);

		InitializeComponent();
		_databaseStartup = databaseStartup;

#if WINDOWS
		// The WinUI system brushes (scrollbar, text selection, ComboBox popup) have to be
		// overridden from C# because App.xaml on Windows is parsed by WinUI and cannot see
		// MAUI's tokens. Those overrides read DmTheme, which needs Application.Current.Resources
		// — and that only exists once InitializeComponent above has run. This is therefore the
		// earliest point at which they can be applied, and it is still before the first window
		// is created. See the remarks on WinUI.App.ApplyThemeResources.
		global::DungeonMaster.App.WinUI.App.ApplyThemeResources();
#endif
	}

	/// <summary>
	///		Creates the main application window, showing a <see cref="StartupPage"/> that prepares the database and then replaces itself with a new <see cref="AppShell"/>.
	///		The window takes its title from the app's display name (<c>AppInfo.Current.Name</c>, which the csproj <c>ApplicationTitle</c> sets).
	/// </summary>
	/// <param name="activationState">
	///		The activation state provided by the platform at startup.
	/// </param>
	/// <returns>
	///		A new <see cref="Window"/> whose page is a <see cref="StartupPage"/> over this application's <see cref="IDatabaseStartup"/>.
	/// </returns>
	protected override Window CreateWindow(IActivationState? activationState)
	{
		var startupPage = new StartupPage(
			_databaseStartup,
			() =>
				new AppShell());

		return new Window(startupPage)
		{
			Title = AppInfo.Current.Name,
		};
	}
}
