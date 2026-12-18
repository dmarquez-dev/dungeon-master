using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using OpenQA.Selenium;
using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Windows;

namespace DungeonMaster.App.UiTests;

/// <summary>
///		One Appium session against one freshly launched <c>DungeonMaster.App.exe</c>.
/// </summary>
/// <remarks>
/// <para>
///		Each test opens and disposes its own session, so no test can be handed a window another test left in a state it did not create.
///		That is more expensive than sharing one session and it is what makes the tests order-independent.
/// </para>
/// <para>
///		A test may open two sessions in sequence over one database: the first ends through <see cref="EndKeepingDatabase"/> and keeps its database, and the second is opened on that path through <see cref="Open(string)"/>.
///		The database still belongs to that one test, and the second session's <see cref="Dispose"/> deletes it.
/// </para>
/// <para>
///		Driver lifetime here is an ordinary <see cref="IDisposable"/> owned by the test method.
///		This project uses xunit, so there is no framework-scoped setup class holding a static driver.
/// </para>
/// </remarks>
internal sealed class AppSession : IDisposable
{
	/// <summary>
	///		How long a lookup waits for an element to appear before failing.
	/// </summary>
	internal static readonly TimeSpan ElementTimeout = TimeSpan.FromSeconds(15);

	/// <summary>
	///		The launch switch whose following argument is the database file the app opens.
	/// </summary>
	/// <remarks>
	///		This mirrors <c>DatabasePathSelection.SwitchName</c> in <c>DungeonMaster.App</c>, the declaration the app parses.
	///		This project has no reference to the app's assembly, so the value is restated here once.
	///		<c>AppSessionSwitchParityTests</c> in <c>DungeonMaster.App.UnitTests</c> reads this declaration from source and fails when the two differ, so a rename of the app's switch cannot silently send Appium runs back to the real database.
	/// </remarks>
	internal const string DatabasePathSwitch = "--database-path";

	/// <summary>
	///		The directory every session's database directory is created under: a folder named for this project inside the system temp directory.
	/// </summary>
	internal static readonly string SessionDatabaseRoot = Path.Combine(
		Path.GetTempPath(),
		"DungeonMaster.App.UiTests");

	/// <summary>
	///		The SQLite side files that sit beside a database, by the suffix appended to its path.
	/// </summary>
	private static readonly string[] SideFileSuffixes = ["-journal", "-wal", "-shm"];

	private readonly WindowsDriver _driver;
	private bool _disposed;

	private AppSession(WindowsDriver driver, string databasePath)
	{
		_driver = driver;
		DatabasePath = databasePath;
	}

	/// <summary>
	///		The session id the server issued.
	///		Non-null once the session is open.
	/// </summary>
	internal string SessionId =>
		_driver.SessionId?.ToString() ?? throw new InvalidOperationException("The driver has no session id.");

	/// <summary>
	///		The database file this session's app was launched against, through <see cref="DatabasePathSwitch"/>.
	/// </summary>
	internal string DatabasePath { get; }

	/// <summary>
	///		The capabilities this session was opened with, for the run's own evidence.
	/// </summary>
	internal static IReadOnlyDictionary<string, object> Capabilities(string appExecutablePath, string databasePath) =>
		new Dictionary<string, object>(StringComparer.Ordinal)
		{
			["platformName"] = "Windows",
			["appium:automationName"] = "Windows",
			["appium:app"] = appExecutablePath,
			["appium:appArguments"] = DatabaseArguments(databasePath),
		};

	/// <summary>
	///		A new database path for one session: <c>dungeon-master.db</c> in a directory of its own under <see cref="SessionDatabaseRoot"/>.
	///		Creates nothing on disk.
	/// </summary>
	internal static string CreateDatabasePath() =>
		Path.Combine(
			SessionDatabaseRoot,
			Guid.NewGuid().ToString("N"),
			"dungeon-master.db");

	/// <summary>
	///		The app's launch arguments that select <paramref name="databasePath"/>: the switch, one space, then the path in double quotes.
	/// </summary>
	/// <remarks>
	///		The two refused shapes are the ones the Windows argument-splitting rules would change inside a quoted value: a <c>"</c> ends the quote, and a backslash before the closing quote escapes it.
	///		A Windows path cannot contain <c>"</c>, and a path to a file never ends in a backslash.
	/// </remarks>
	/// <exception cref="ArgumentException">
	///		<paramref name="databasePath"/> is null, empty or whitespace, contains <c>"</c>, or ends with a backslash.
	/// </exception>
	internal static string DatabaseArguments(string databasePath)
	{
		if (string.IsNullOrWhiteSpace(databasePath)
			|| databasePath.Contains(
				'"',
				StringComparison.Ordinal)
			|| databasePath.EndsWith('\\'))
		{
			throw new ArgumentException(
				$"The database path '{databasePath}' cannot be passed as a quoted launch argument: it is blank, contains a double quote, or ends with a backslash.",
				nameof(databasePath));
		}

		return DatabasePathSwitch + " \"" + databasePath + "\"";
	}

	/// <summary>
	///		Deletes a session database and its SQLite side files, then its directory if that is left empty.
	/// </summary>
	/// <remarks>
	/// <para>
	///		Only a path whose directory's parent is <see cref="SessionDatabaseRoot"/> is accepted, so this cannot be pointed at the real database.
	///		Exactly four files are deleted: the database and its <c>-journal</c>, <c>-wal</c> and <c>-shm</c> files.
	///		No other file is touched, and the directory is removed only when nothing else is in it.
	/// </para>
	/// <para>
	///		A file the app still holds open is retried through <see cref="WaitUntil"/>, bounded by <see cref="ConditionTimeout"/>.
	/// </para>
	/// </remarks>
	/// <returns>
	///		Whether all four named files are absent on return.
	/// </returns>
	/// <exception cref="ArgumentException">
	///		<paramref name="databasePath"/> is null, empty or whitespace, or its directory's parent is not <see cref="SessionDatabaseRoot"/>.
	///		Nothing is deleted.
	/// </exception>
	internal static bool DeleteSessionDatabase(string databasePath)
	{
		if (string.IsNullOrWhiteSpace(databasePath))
		{
			throw new ArgumentException(
				"A session database path must not be blank.",
				nameof(databasePath));
		}

		var fullPath = Path.GetFullPath(databasePath);
		var directory = Path.GetDirectoryName(fullPath);

		if (!IsInSessionDirectory(databasePath))
		{
			throw new ArgumentException(
				$"Refusing to delete '{databasePath}': its directory's parent is not the session database root '{SessionRootFullPath()}'.",
				nameof(databasePath));
		}

		string[] files = [fullPath, .. SideFileSuffixes.Select(suffix =>
			fullPath + suffix)];

		var allAbsent = WaitUntil(() =>
			files.Select(TryDeleteFile).ToArray().All(absent =>
				absent));

		if (Directory.Exists(directory) && !Directory.EnumerateFileSystemEntries(directory).Any())
		{
			try
			{
				Directory.Delete(
					directory,
					recursive: false);
			}
			catch (IOException)
			{
				// Ignorable: something appeared in the directory between the check and the delete. It
				// is left under the system temp directory, and no file it holds was one this method named.
			}
		}

		return allAbsent;
	}

	/// <summary>
	///		Whether the directory of <paramref name="databasePath"/> sits directly under <see cref="SessionDatabaseRoot"/>.
	///		Both are compared as full paths without a trailing separator, ignoring case, as Windows paths are.
	/// </summary>
	/// <remarks>
	///		This is the one rule both <see cref="DeleteSessionDatabase"/> and <see cref="Open(string)"/> apply, so a path a session may launch on is exactly a path it may later delete.
	///		The caller has already refused a blank value.
	/// </remarks>
	private static bool IsInSessionDirectory(string databasePath)
	{
		var directory = Path.GetDirectoryName(Path.GetFullPath(databasePath));
		var parent = directory is null ? null : Path.GetDirectoryName(directory);

		return parent is not null
			&& string.Equals(
				Path.TrimEndingDirectorySeparator(Path.GetFullPath(parent)),
				SessionRootFullPath(),
				StringComparison.OrdinalIgnoreCase);
	}

	/// <summary>
	///		The full path of <see cref="SessionDatabaseRoot"/> without a trailing separator.
	/// </summary>
	private static string SessionRootFullPath() =>
		Path.TrimEndingDirectorySeparator(Path.GetFullPath(SessionDatabaseRoot));

	/// <summary>
	///		Deletes one file if it exists; returns whether it is absent afterwards.
	/// </summary>
	private static bool TryDeleteFile(string path)
	{
		if (!File.Exists(path))
		{
			return true;
		}

		try
		{
			File.Delete(path);
		}
		catch (IOException)
		{
			// Retried: the app may not have released the file yet. WaitUntil re-attempts it.
			return false;
		}
		catch (UnauthorizedAccessException)
		{
			// Retried for the same reason: Windows reports a file pending release this way too.
			return false;
		}

		return !File.Exists(path);
	}

	/// <summary>
	///		Launches the app under Appium and returns the open session.
	/// </summary>
	/// <remarks>
	///		The capability spelling is the one the installed <c>appium-windows-driver@6.1.1</c> documents in its own README: <c>platformName</c> <c>windows</c>, <c>appium:automationName</c> <c>windows</c>, and <c>appium:app</c> set to the full path of a classic app.
	///		No AUMID form is used, because the app has no package identity.
	/// <para>
	///		The app is launched against a database of this session's own, through <c>appium:appArguments</c>, which the same README documents as a single string.
	///		The real local database is never opened.
	/// </para>
	/// </remarks>
	internal static AppSession Open() =>
		Open(CreateDatabasePath());

	/// <summary>
	///		Launches the app under Appium against <paramref name="databasePath"/> and returns the open session.
	/// </summary>
	/// <remarks>
	///		This is how a test relaunches the app on a database an earlier session of its own kept through <see cref="EndKeepingDatabase"/>.
	///		The returned session owns that database from then on, and its <see cref="Dispose"/> deletes it.
	///		The value is checked before the executable path is read or a driver is constructed, so a refused value never reaches the server.
	///		The capabilities are the ones <see cref="Open()"/> documents.
	/// </remarks>
	/// <param name="databasePath">
	///		The database file the app opens, in a directory directly under <see cref="SessionDatabaseRoot"/>.
	/// </param>
	/// <exception cref="ArgumentException">
	///		<paramref name="databasePath"/> is blank, its directory's parent is not <see cref="SessionDatabaseRoot"/>, or <see cref="DatabaseArguments"/> cannot quote it.
	/// </exception>
	internal static AppSession Open(string databasePath)
	{
		if (string.IsNullOrWhiteSpace(databasePath))
		{
			throw new ArgumentException(
				"A session database path must not be blank.",
				nameof(databasePath));
		}

		if (!IsInSessionDirectory(databasePath))
		{
			throw new ArgumentException(
				$"Refusing to launch on '{databasePath}': its directory's parent is not the session database root '{SessionDatabaseRoot}'.",
				nameof(databasePath));
		}

		var arguments = DatabaseArguments(databasePath);

		var options = new AppiumOptions
		{
			PlatformName = "Windows",
			AutomationName = "Windows",
			App = UiTestEnvironment.AppExecutablePath,
		};
		options.AddAdditionalAppiumOption(
			"appium:appArguments",
			arguments);

		var driver = new WindowsDriver(
			UiTestEnvironment.ServerUri,
			options,
			TimeSpan.FromMinutes(3));

		driver.Manage().Timeouts().ImplicitWait = ElementTimeout;
		return new AppSession(
			driver,
			databasePath);
	}

	/// <summary>
	///		Finds the element carrying <paramref name="automationId"/>, waiting on its appearance up to <see cref="ElementTimeout"/>.
	///		The wait is the driver's implicit wait — a condition wait on the server, not a fixed delay.
	/// </summary>
	internal AppiumElement WaitForElement(string automationId) =>
		(AppiumElement)_driver.FindElement(MobileBy.AccessibilityId(automationId));

	/// <summary>
	///		How many elements currently carry <paramref name="automationId"/>, with no waiting at all.
	/// </summary>
	/// <remarks>
	///		The implicit wait is dropped to zero for the duration and restored afterwards.
	///		Without that, asking whether something is ABSENT would block for the full timeout before answering, and the answer would be the same.
	/// </remarks>
	internal int CountElements(string automationId) =>
		CountMatches(MobileBy.AccessibilityId(automationId));

	/// <summary>
	///		How many elements currently match <paramref name="xpath"/>, with no waiting at all.
	/// </summary>
	/// <remarks>
	///		The implicit wait is dropped to zero for the duration and restored afterwards, as <see cref="CountElements"/> does.
	///		A caller waiting for a match re-reads this through <see cref="WaitUntil"/>, so each read answers at once instead of blocking for <see cref="ElementTimeout"/>.
	/// </remarks>
	internal int CountElementsByXPath(string xpath) =>
		CountMatches(By.XPath(xpath));

	private int CountMatches(By by)
	{
		_driver.Manage().Timeouts().ImplicitWait = TimeSpan.Zero;
		try
		{
			return _driver.FindElements(by).Count;
		}
		finally
		{
			_driver.Manage().Timeouts().ImplicitWait = ElementTimeout;
		}
	}

	/// <summary>
	///		How long a condition wait keeps re-reading before it gives up.
	/// </summary>
	internal static readonly TimeSpan ConditionTimeout = TimeSpan.FromSeconds(10);

	/// <summary>
	///		Every element carrying <paramref name="automationId"/>, in tree order, waiting for the first one to appear.
	/// </summary>
	/// <remarks>
	///		The page's floor list is a templated BindableLayout over FloorList.Items, which builds one FloorSidebarItem per floor from its row template, so every id contract C2 section 1 tables appears ONCE PER FLOOR in the UIA tree.
	///		Nothing in this project may assume a unique match; a card's own controls are reached positionally within the card's index.
	/// </remarks>
	internal IReadOnlyList<AppiumElement> FindAllElements(string automationId)
	{
		_ = WaitForElement(automationId);
		return _driver.FindElements(MobileBy.AccessibilityId(automationId)).Cast<AppiumElement>().ToArray();
	}

	/// <summary>
	///		Finds one element by XPath over the UIA tree.
	/// </summary>
	/// <remarks>
	///		Used for the sidebar's scroll viewport, which declares no AutomationId.
	///		It is NOT given one: contract C2 section 1 freezes the id table and this project adds none, so the viewport is reached as the floor card's parent and its ClassName is asserted at the point of use rather than trusted.
	/// </remarks>
	internal AppiumElement FindByXPath(string xpath) =>
		(AppiumElement)_driver.FindElement(By.XPath(xpath));

	/// <summary>
	///		The current UIA page source, re-read on a transient server failure until <see cref="ConditionTimeout"/> elapses.
	/// </summary>
	/// <remarks>
	///		The retry is not a wait for the UI to settle.
	///		A source read was MEASURED failing once mid-transition on 2026-09-14 while every read either side of it succeeded, so a single failed read must not be reported as a failed assertion.
	/// </remarks>
	internal string PageSource
	{
		get
		{
			var deadline = Stopwatch.StartNew();
			WebDriverException? last = null;
			do
			{
				try
				{
					return _driver.PageSource;
				}
				catch (WebDriverException exception)
				{
					last = exception;
					Thread.Sleep(TimeSpan.FromMilliseconds(250));
				}
			}
			while (deadline.Elapsed < ConditionTimeout);

			throw new InvalidOperationException(
				$"The driver would not return a page source within {ConditionTimeout}.",
				last);
		}
	}

	/// <summary>
	///		The AutomationId of the element that currently holds the keyboard focus.
	/// </summary>
	internal string FocusedAutomationId() =>
		UiaFocus.FocusedAutomationId(PageSource);

	/// <summary>
	///		Presses Tab once, by sending the key to the application window element.
	/// </summary>
	/// <remarks>
	///		The key goes to an ELEMENT rather than through a W3C action chain because this server/driver pair rejects a key input source outright — measured 2026-09-14, see <see cref="UiaFocus"/>.
	///		The window element is the recipient because the key is meant for whatever holds focus, not for a particular control.
	/// </remarks>
	internal void PressTab() =>
		FindByXPath("/*").SendKeys(Keys.Tab);

	/// <summary>
	///		The text of the application window element's UIA <c>NativeWindowHandle</c> attribute, as the driver returns it.
	/// </summary>
	/// <remarks>
	///		The element is the one <see cref="PressTab"/> sends keys to, the app's top-level window.
	///		The text is returned unparsed: <see cref="DisplayScale.ParseNativeWindowHandle"/> reads it, and refuses any value that does not name a window, so the caller can quote exactly what was read.
	/// </remarks>
	internal string? ReadAppWindowNativeWindowHandle() =>
		FindByXPath("/*").GetAttribute("NativeWindowHandle");

	/// <summary>
	///		Re-evaluates <paramref name="condition"/> until it holds or <see cref="ConditionTimeout"/> elapses; returns whether it came to hold.
	/// </summary>
	/// <remarks>
	///		This is what the no-sleeping rule asks for: the test waits on the condition it cares about with a bounded timeout, instead of guessing a duration the UI will have settled in.
	/// </remarks>
	internal static bool WaitUntil(Func<bool> condition)
	{
		ArgumentNullException.ThrowIfNull(condition);

		var deadline = Stopwatch.StartNew();
		do
		{
			if (condition())
			{
				return true;
			}

			Thread.Sleep(TimeSpan.FromMilliseconds(100));
		}
		while (deadline.Elapsed < ConditionTimeout);

		return condition();
	}

	/// <summary>
	///		A one-line description of this session, for console evidence.
	/// </summary>
	internal string Describe() =>
		string.Create(
			CultureInfo.InvariantCulture,
			$"session={SessionId} app={UiTestEnvironment.AppExecutablePath} server={UiTestEnvironment.ServerUri} database={DatabasePath}");

	/// <summary>
	///		Ends the session and keeps its database, for a later session of the same test to open through <see cref="Open(string)"/>.
	/// </summary>
	/// <remarks>
	///		The driver is quit and disposed as <see cref="Dispose"/> does it, which closes the application window this session launched.
	///		None of the four files <see cref="DeleteSessionDatabase"/> names is deleted.
	///		The instance is left disposed, so a later <see cref="Dispose"/> on it deletes nothing and does not throw.
	///		The caller now owns <see cref="DatabasePath"/>: it must open a session on it, whose own <see cref="Dispose"/> deletes it, or delete it through <see cref="DeleteSessionDatabase"/>.
	/// </remarks>
	internal void EndKeepingDatabase()
	{
		if (_disposed)
		{
			return;
		}

		_disposed = true;
		try
		{
			_driver.Quit();
		}
		finally
		{
			_driver.Dispose();
		}
	}

	/// <summary>
	///		Ends the session, which closes the application window it launched, then deletes the session's database.
	/// </summary>
	/// <remarks>
	///		A session already ended through <see cref="EndKeepingDatabase"/> is already disposed, so this deletes nothing for it: its database belongs to the session opened on it next.
	/// </remarks>
	public void Dispose()
	{
		if (_disposed)
		{
			return;
		}

		_disposed = true;
		try
		{
			_driver.Quit();
		}
		finally
		{
			try
			{
				_driver.Dispose();
			}
			finally
			{
				// A false result is deliberately not thrown. Throwing from Dispose would replace the
				// test's own failure, and the leftover sits under the system temp directory, at the
				// path this session's Describe() line names.
				_ = DeleteSessionDatabase(DatabasePath);
			}
		}
	}
}
