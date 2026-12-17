using Foundation;

namespace DungeonMaster.App;

/// <summary>
///		The Mac Catalyst application delegate, which builds the MAUI app through <see cref="MauiProgram"/>.
/// </summary>
[Register("AppDelegate")]
public class AppDelegate : MauiUIApplicationDelegate
{
	/// <inheritdoc/>
	protected override MauiApp CreateMauiApp() =>
		MauiProgram.CreateMauiApp();
}
