using CommunityToolkit.Maui;
using Plugin.Maui.KeyListener;
using DungeonMaster.Application;
using DungeonMaster.App.Services.Navigation;
using DungeonMaster.App.ViewModels;
using DungeonMaster.App.Views;
using DungeonMaster.Infrastructure;
using DungeonMaster.Infrastructure.Persistence;
using Microsoft.Extensions.Logging;

namespace DungeonMaster.App;

/// <summary>
///		Provides the entry point for building and configuring the MAUI application.
/// </summary>
public static class MauiProgram
{
	/// <summary>
	///		Overrides, in process, the SQLite file the application migrates and opens.
	///		Set before the WinUI application starts; read once per build, inside <see cref="BuildMauiApp"/>.
	///		Null, empty or whitespace defers to the <see cref="DatabasePathSelection.SwitchName"/> launch switch, and the default location under <see cref="Environment.SpecialFolder.LocalApplicationData"/> applies only when that switch is absent.
	/// </summary>
	/// <remarks>
	///		A process-wide static rather than a parameter because the production callers of <see cref="CreateMauiApp"/> are the two platform entry points, the <c>CreateMauiApp()</c> overrides in <c>Platforms/Windows/App.xaml.cs</c> and <c>Platforms/MacCatalyst/AppDelegate.cs</c>, which take none.
	///		Single-writer: the test host fixture sets it before <c>Application.Start</c> and nothing writes it afterwards.
	///		When it is set it wins and the command line is not read, so the test host's own arguments cannot redirect the database.
	///		The out-of-process route is the launch switch <c>--database-path</c>, followed by a fully qualified path, which a process starting the application (the UI test harness) passes on its command line; see <see cref="DatabasePathSelection"/>.
	///		Either route is a declared configuration value, not one inferred from an environment name or an environment variable.
	/// </remarks>
	public static string? DatabasePathOverride { get; set; }

	/// <summary>
	///		Creates and configures the <see cref="MauiApp"/> instance with all required services.
	/// </summary>
	/// <returns>
	///		The fully configured <see cref="MauiApp"/>.
	/// </returns>
	public static MauiApp CreateMauiApp()
	{
		return BuildMauiApp(null);
	}

	/// <summary>
	///		Builds the <see cref="MauiApp"/> that <see cref="CreateMauiApp"/> returns, letting a caller change its services before the container is built.
	///		In a Debug build it then checks that every command and query has exactly one registered handler.
	/// </summary>
	/// <param name="configureServices">
	///		Called with the service collection after every registration this method makes and before the container is built, or null to change nothing.
	/// </param>
	/// <returns>
	///		The fully configured <see cref="MauiApp"/>.
	/// </returns>
	/// <exception cref="InvalidOperationException">
	///		Thrown in Debug builds only, when the handler-registration self-check finds a command or query with no registered handler, with more than one, or with more than one request marker.
	/// </exception>
	internal static MauiApp BuildMauiApp(Action<IServiceCollection>? configureServices)
	{
		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			.UseMauiCommunityToolkit()
			.UseKeyListener()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont(
					"Cinzel-Regular.ttf",
					"CinzelRegular");

				fonts.AddFont(
					"Cinzel-SemiBold.ttf",
					"CinzelSemiBold");

				fonts.AddFont(
					"CinzelDecorative-Regular.ttf",
					"CinzelDecorative");

				fonts.AddFont(
					"EBGaramond-Regular.ttf",
					"EBGaramondRegular");

				fonts.AddFont(
					"EBGaramond-Italic.ttf",
					"EBGaramondItalic");

				fonts.AddFont(
					"rpgawesome-webfont.ttf",
					"RpgAwesome");
			});

		// Strip native border/focus chrome from all Entry and Editor controls so our themed
		// Border wrappers render cleanly without the platform's default focus ring / underline.
		Microsoft.Maui.Handlers.EntryHandler.Mapper.AppendToMapping(
			"DmNativeStyle",
			(handler, _) =>
			{
#if WINDOWS
				if (handler.PlatformView is Microsoft.UI.Xaml.Controls.TextBox tb)
				{
					ApplyDmNativeStyle(tb);
				}
#elif MACCATALYST
				// On macCatalyst the Entry platform view is a UITextField.
				// Remove the system border/background so our MAUI Border wrapper is the only visible frame.
				if (handler.PlatformView is UIKit.UITextField tf)
				{
					tf.BorderStyle = UIKit.UITextBorderStyle.None;
					tf.BackgroundColor = UIKit.UIColor.Clear;
				}
#endif
			});

		Microsoft.Maui.Handlers.EditorHandler.Mapper.AppendToMapping(
			"DmNativeStyle",
			(handler, _) =>
			{
#if WINDOWS
				if (handler.PlatformView is Microsoft.UI.Xaml.Controls.TextBox tb)
				{
					ApplyDmNativeStyle(tb);
				}
#elif MACCATALYST
				// On macCatalyst the Editor platform view is a UITextView.
				// Clear its default system background so the MAUI Border wrapper is the sole visual frame.
				if (handler.PlatformView is UIKit.UITextView tv)
				{
					tv.BackgroundColor = UIKit.UIColor.Clear;
					// UITextView draws a system border via its layer; clear it.
					tv.Layer.BorderWidth = 0;
					tv.Layer.BorderColor = CoreGraphics.CGColor.CreateSrgb(
						0,
						0,
						0,
						0);
				}
#endif
			});

		// DatabasePathOverride is read exactly once per build, here, where the connection string is built.
		// Setting it after this method has returned has no effect on the application it built.
		// A malformed launch switch throws from the selection and fails startup: the catch below
		// covers only the file-system and migration steps and deliberately does not reach it.
		var dbPath = DatabasePathSelection.Select(
			DatabasePathOverride,
			Environment.GetCommandLineArgs(),
			Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData));

		var dbFolder = Path.GetDirectoryName(dbPath);
		var connectionString = $"Data Source={dbPath}";

		builder.Services.AddApplicationServices();
		builder.Services.AddInfrastructureServices(connectionString);

		// Shell navigation, behind an interface so no view model reads Shell.Current itself.
		// A singleton: it holds no state and reads the ambient Shell on each call.
		builder.Services.AddSingleton<INavigationService, ShellNavigationService>();

		builder.Services.AddTransient<DungeonListViewModel>();
		builder.Services.AddTransient<DungeonListPage>();
		builder.Services.AddTransient<CreateDungeonViewModel>();
		builder.Services.AddTransient<CreateDungeonPopup>();

		// The create-dungeon popup is resolved PER CLICK: DungeonListPage takes this factory
		// rather than the container, and each invocation is a fresh resolution of the transient
		// registration above, so a second click builds a second popup with an empty form.
		builder.Services.AddTransient<Func<CreateDungeonPopup>>(
			sp =>
				sp.GetRequiredService<CreateDungeonPopup>);

		builder.Services.AddTransient<DungeonDetailViewModel>();
		builder.Services.AddTransient<DungeonDetailPage>();

#if DEBUG
		builder.Logging.AddDebug();
#endif

		configureServices?.Invoke(builder.Services);

		var app = builder.Build();

#if DEBUG
		// Debug-only, so a registration mistake fails a developer's launch loudly and a shipped build skips the reflection scan.
		// Handlers are registered Scoped, so they are resolved from a scope that is disposed here rather than held by the root.
		using (var scope = app.Services.CreateScope())
		{
			ApplicationServiceCollectionExtensions.ValidateHandlerRegistrations(scope.ServiceProvider);
		}
#endif

		// The database folder and the migration are the two startup steps that touch the file system.
		// Neither may take the shell down: a failure here is logged and the app still starts.
		var startupStep = "creating the database folder";

		try
		{
			// Null or empty only when the database path is a filesystem root, which the default
			// path never is; there is then no folder to create.
			if (!string.IsNullOrEmpty(dbFolder))
			{
				Directory.CreateDirectory(dbFolder);
			}

			startupStep = "applying database migrations";

			// The migration is awaited synchronously on purpose: there is no schema until it completes and
			// CreateMauiApp is not async. It runs before the MAUI application loop installs a
			// SynchronizationContext, so GetResult cannot deadlock. The timeout converts the indefinite
			// __EFMigrationsLock wait EF documents into a caught, logged failure.
			using var startupCts = new CancellationTokenSource(TimeSpan.FromSeconds(30));

			app.Services
				.MigrateDatabaseAsync(startupCts.Token)
				.GetAwaiter()
				.GetResult();
		}
		catch (Exception exception) when (
			exception is IOException
				or UnauthorizedAccessException
				or OperationCanceledException
				or Microsoft.Data.Sqlite.SqliteException
				or Microsoft.EntityFrameworkCore.DbUpdateException)
		{
			System.Diagnostics.Debug.WriteLine(
				$"Startup failed while {startupStep}: {exception}");
		}

		return app;
	}

#if WINDOWS
	/// <summary>
	///		Applies the <c>DmNativeStyle</c> chrome removal to one WinUI text box.
	///		It strips the native border, focus ring and background so the themed MAUI <c>Border</c> wrapper is the only visible frame.
	/// </summary>
	/// <remarks>
	///		One body, two callers: the <c>EntryHandler</c> and <c>EditorHandler</c> <c>DmNativeStyle</c> mappings in <see cref="BuildMauiApp"/> set the same eight values, and a key added to only one copy would leave an <c>Entry</c> and an <c>Editor</c> that no longer look alike.
	///		Each caller has already narrowed its handler's platform view to <see cref="Microsoft.UI.Xaml.Controls.TextBox"/>, which is what makes this parameter type correct; this method performs no narrowing of its own.
	///		Windows-only, so both the declaration and its call sites sit inside <c>#if WINDOWS</c>.
	/// </remarks>
	/// <param name="textBox">
	///		The already-narrowed WinUI platform view to restyle.
	/// </param>
	private static void ApplyDmNativeStyle(Microsoft.UI.Xaml.Controls.TextBox textBox)
	{
		textBox.BorderThickness = new Microsoft.UI.Xaml.Thickness(0);
		textBox.Background = new Microsoft.UI.Xaml.Media.SolidColorBrush(Microsoft.UI.Colors.Transparent);
		textBox.Resources["TextControlBorderBrush"] = new Microsoft.UI.Xaml.Media.SolidColorBrush(Microsoft.UI.Colors.Transparent);
		textBox.Resources["TextControlBorderBrushPointerOver"] = new Microsoft.UI.Xaml.Media.SolidColorBrush(Microsoft.UI.Colors.Transparent);
		textBox.Resources["TextControlBorderBrushFocused"] = new Microsoft.UI.Xaml.Media.SolidColorBrush(Microsoft.UI.Colors.Transparent);
		textBox.Resources["TextControlBackground"] = new Microsoft.UI.Xaml.Media.SolidColorBrush(Microsoft.UI.Colors.Transparent);
		textBox.Resources["TextControlBackgroundPointerOver"] = new Microsoft.UI.Xaml.Media.SolidColorBrush(Microsoft.UI.Colors.Transparent);
		textBox.Resources["TextControlBackgroundFocused"] = new Microsoft.UI.Xaml.Media.SolidColorBrush(Microsoft.UI.Colors.Transparent);
	}
#endif
}
