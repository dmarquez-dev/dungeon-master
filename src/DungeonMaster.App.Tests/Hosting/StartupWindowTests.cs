using System.Diagnostics;
using System.Reflection;

using AwesomeAssertions;
using DungeonMaster.App.Views;
using DungeonMaster.Infrastructure.Persistence;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace DungeonMaster.App.Tests.Hosting;

/// <summary>
///		Proves, in the real host, that the window the application creates starts on a <see cref="StartupPage"/>, that the page runs the database startup and then shows the <see cref="AppShell"/>, and that the startup migrated the fixture's database before that swap.
/// </summary>
/// <remarks>
///		The fixture points the host at a fresh database file under <see cref="Path.GetTempPath"/>, and nothing migrates it but the window's startup page, so its migration history is this page's work.
/// </remarks>
/// <param name="host">
///		The collection's one running application host.
/// </param>
[Collection(MauiHostCollection.Name)]
public sealed class StartupWindowTests(
	MauiHostFixture host)
{
	private static readonly TimeSpan SwapTimeout = TimeSpan.FromSeconds(30);
	private static readonly TimeSpan PollInterval = TimeSpan.FromMilliseconds(50);

	/// <summary>
	///		Verifies that the window <see cref="App"/> creates has a <see cref="StartupPage"/> as its page.
	/// </summary>
	/// <remarks>
	///		<c>CreateWindow</c> is protected, so it is called by reflection on the host's own application, on the host's UI thread.
	///		The window it returns is never opened, so its page never appears and never runs the startup.
	///		This runs in the host rather than in DungeonMaster.App.UnitTests because <c>CreateWindow</c> reads <c>AppInfo.Current.Name</c>, which throws <c>NotImplementedInReferenceAssemblyException</c> on the plain net10.0 build that project tests.
	/// </remarks>
	[Fact]
	public void CreateWindow_ReturnsAWindowWhosePageIsAStartupPage()
	{
		// Arrange
		var createWindow = typeof(App).GetMethod(
			"CreateWindow",
			BindingFlags.Instance | BindingFlags.NonPublic,
			[typeof(IActivationState)]);

		createWindow.Should().NotBeNull("App overrides the protected CreateWindow(IActivationState?)");

		// Act
		var pageType = host.Invoke(() =>
		{
			var window = (Window)createWindow!.Invoke(
				Microsoft.Maui.Controls.Application.Current,
				[null])!;

			return window.Page?.GetType();
		});

		// Assert
		pageType.Should().Be<StartupPage>();
	}

	/// <summary>
	///		Verifies that the host's window shows the <see cref="AppShell"/> within 30 seconds of the host starting, which it does only once its startup page has run the database startup and received <c>Ready</c>.
	/// </summary>
	[Fact]
	public async Task TheHostsWindow_AfterTheDatabaseStartup_ShowsTheAppShell()
	{
		// Act
		var shown = await WaitForTheAppShellAsync();

		// Assert
		shown.PageType.Should().Be<AppShell>(
			"the startup page replaces itself with the AppShell once the database is ready; the window showed {0}, whose startup error message is {1}",
			shown.PageType?.Name ?? "no window",
			shown.ErrorMessage ?? "absent");
	}

	/// <summary>
	///		Verifies that once the window shows the <see cref="AppShell"/>, the fixture's database file's <c>__EFMigrationsHistory</c> lists exactly the migrations the Infrastructure assembly ships.
	/// </summary>
	[Fact]
	public async Task TheFixturesDatabase_AfterTheSwapToTheAppShell_ListsEveryShippedMigration()
	{
		// Arrange
		var shown = await WaitForTheAppShellAsync();

		shown.PageType.Should().Be<AppShell>(
			"the history is read after the swap; the window showed {0}, whose startup error message is {1}",
			shown.PageType?.Name ?? "no window",
			shown.ErrorMessage ?? "absent");

		var databasePath = MauiProgram.DatabasePathOverride;

		databasePath.Should().StartWith(
			Path.GetTempPath(),
			"the fixture points the host at a fresh database under the temporary directory");

		var shippedIds = ShippedMigrationIds();

		// Act
		var appliedIds = ReadAppliedMigrationIds(databasePath!);

		// Assert
		shippedIds.Should().HaveCount(
			4,
			"the Infrastructure assembly ships four migrations at the commit this test was written against; a new migration updates this count");

		appliedIds.Should().Equal(shippedIds);
	}

	private async Task<(Type? PageType, string? ErrorMessage)> WaitForTheAppShellAsync()
	{
		var stopwatch = Stopwatch.StartNew();

		while (true)
		{
			var current = host.Invoke(() =>
			{
				var windows = Microsoft.Maui.Controls.Application.Current?.Windows;
				var page = windows is { Count: > 0 }
					? windows[0].Page
					: null;

				return (
					PageType: page?.GetType(),
					ErrorMessage: page is StartupPage startupPage
						? startupPage.FindByName<Label>("ErrorMessageLabel")?.Text
						: null);
			});

			if (current.PageType == typeof(AppShell) || stopwatch.Elapsed >= SwapTimeout)
			{
				return current;
			}

			await Task.Delay(PollInterval);
		}
	}

	private string[] ShippedMigrationIds()
	{
		var contextFactory = host.Resolve<IDbContextFactory<AppDbContext>>();
		using var context = contextFactory.CreateDbContext();

		return [.. context.Database.GetMigrations()];
	}

	private static List<string> ReadAppliedMigrationIds(string databasePath)
	{
		var connectionString = new SqliteConnectionStringBuilder
		{
			DataSource = databasePath,
			Mode = SqliteOpenMode.ReadOnly,
			Pooling = false,
		}.ToString();

		var appliedIds = new List<string>();

		try
		{
			using var connection = new SqliteConnection(connectionString);
			connection.Open();

			using var command = connection.CreateCommand();
			command.CommandText = "SELECT MigrationId FROM __EFMigrationsHistory ORDER BY MigrationId";

			using var reader = command.ExecuteReader();

			while (reader.Read())
			{
				appliedIds.Add(reader.GetString(0));
			}
		}
		finally
		{
			// A pooled connection would keep the file open past the fixture's cleanup.
			SqliteConnection.ClearAllPools();
		}

		return appliedIds;
	}
}
