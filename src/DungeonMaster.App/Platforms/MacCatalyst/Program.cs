using ObjCRuntime;
using UIKit;

namespace DungeonMaster.App;

/// <summary>
///		Holds the Mac Catalyst entry point, which starts UIKit with <see cref="AppDelegate"/> as the application delegate.
/// </summary>
public class Program
{
	// This is the main entry point of the application.
	static void Main(string[] args)
	{
		// if you want to use a different Application Delegate class from "AppDelegate"
		// you can specify it here.
		UIApplication.Main(
			args,
			null,
			typeof(AppDelegate));
	}
}
