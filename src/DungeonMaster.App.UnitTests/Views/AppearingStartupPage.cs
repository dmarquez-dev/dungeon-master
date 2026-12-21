using DungeonMaster.App.Startup;
using DungeonMaster.App.Views;

using Microsoft.Maui.Controls;

namespace DungeonMaster.App.UnitTests.Views;

/// <summary>
///		A <see cref="StartupPage"/> whose appearing a test can raise.
/// </summary>
/// <remarks>
///		With no MAUI host nothing shows a page, so nothing calls its <c>OnAppearing</c>.
///		This type adds one member that calls the page's own override, exactly as the framework would when the window first shows the page.
///		It also lets a test stand in for the page's screen-reader announcement, and changes nothing else.
/// </remarks>
/// <param name="databaseStartup">
///		The database startup the page runs.
/// </param>
/// <param name="createMainPage">
///		Creates the page that replaces the startup page in its window.
/// </param>
internal sealed class AppearingStartupPage(
	IDatabaseStartup databaseStartup,
	Func<Page> createMainPage)
		: StartupPage(
			databaseStartup,
			createMainPage)
{
	/// <summary>
	///		Calls the page's <c>OnAppearing</c> override.
	/// </summary>
	public void Appear() =>
		OnAppearing();

	/// <summary>
	///		Gets or sets what runs in place of the page's own screen-reader announcement, given the message the error view shows.
	///		When it is <see langword="null"/>, the page's own announcement runs.
	/// </summary>
	public Action<string>? AnnouncingError { get; set; }

	/// <inheritdoc/>
	protected override void AnnounceError(string message)
	{
		if (AnnouncingError is null)
		{
			base.AnnounceError(message);
			return;
		}

		AnnouncingError(message);
	}
}
