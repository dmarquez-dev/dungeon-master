using System;
using System.Collections.Generic;
using System.IO;
using AwesomeAssertions;

namespace DungeonMaster.App.UiTests;

/// <summary>
///		The facts about a session's own database that need no Appium server: how its path is chosen, how it is passed to the app, and what is deleted when the session ends.
/// </summary>
/// <remarks>
/// <para>
///		No test here opens an Appium session or constructs a driver, so these run with no server and no built app.
///		Each test creates the directories it needs under the system temp directory and removes them itself, including <see cref="AppSession.SessionDatabaseRoot"/> when the test was the one that created it.
/// </para>
/// </remarks>
public sealed class AppSessionDatabaseTests
{
	/// <summary>
	///		The database file name every session path ends in.
	/// </summary>
	private const string DatabaseFileName = "dungeon-master.db";

	/// <summary>
	///		Values <see cref="AppSession.DatabaseArguments"/> cannot put inside double quotes unchanged: a blank value, one containing a double quote, and one ending in a backslash.
	///		Built here rather than written as literals so the separator is the platform's own.
	/// </summary>
	public static TheoryData<string> UnquotableValues =>
		new()
		{
			string.Empty,
			"   ",
			Path.Combine(
				Path.GetTempPath(),
				"has\"quote",
				DatabaseFileName),
			Path.Combine(
				Path.GetTempPath(),
				"ends-in-a-separator") + Path.DirectorySeparatorChar,
		};

	[Fact]
	public void DatabaseArgumentsForAFullyQualifiedPathContainingASpaceIsTheSwitchThenThePathInQuotes()
	{
		var path = Path.Combine(
			Path.GetTempPath(),
			"DungeonMaster quoting test",
			DatabaseFileName);

		var arguments = AppSession.DatabaseArguments(path);

		arguments.Should().Be(
			"--database-path \"" + path + "\"",
			because: "the app reads the switch and then one quoted value, and the space must not split it");
	}

	[Theory]
	[MemberData(nameof(UnquotableValues))]
	public void DatabaseArgumentsForAValueItCannotQuoteThrowsArgumentExceptionNamingDatabasePath(string value)
	{
		var act = () =>
			AppSession.DatabaseArguments(value);

		act.Should().Throw<ArgumentException>().Which.ParamName.Should().Be("databasePath");
	}

	[Fact]
	public void CreateDatabasePathReturnsAFullyQualifiedDatabaseInANewDirectoryUnderTheSessionRootOnEachCall()
	{
		var first = AppSession.CreateDatabasePath();
		var second = AppSession.CreateDatabasePath();

		Path.IsPathFullyQualified(first).Should().BeTrue(because: "the app refuses a switch value that is not fully qualified");
		Path.GetFileName(first).Should().Be(DatabaseFileName);

		var firstDirectory = Path.GetDirectoryName(first);
		Path.GetDirectoryName(firstDirectory).Should().Be(
			Path.Combine(
				Path.GetTempPath(),
				"DungeonMaster.App.UiTests"),
			because: "every session directory sits directly under the session database root");

		AppSession.SessionDatabaseRoot.Should().Be(Path.Combine(
			Path.GetTempPath(),
			"DungeonMaster.App.UiTests"));

		Path.GetDirectoryName(second).Should().NotBe(
			firstDirectory,
			because: "two sessions must never share a database");
		Directory.Exists(firstDirectory).Should().BeFalse(because: "choosing a path creates nothing on disk");
	}

	[Fact]
	public void DeleteSessionDatabaseRemovesTheDatabaseItsThreeSideFilesAndTheEmptiedDirectory()
	{
		using var session = new SessionDirectory();
		session.Create();
		string[] files =
		[
			session.DatabasePath,
			session.DatabasePath + "-journal",
			session.DatabasePath + "-wal",
			session.DatabasePath + "-shm",
		];
		foreach (var file in files)
		{
			File.WriteAllText(
				file,
				"x");
		}

		var deleted = AppSession.DeleteSessionDatabase(session.DatabasePath);

		deleted.Should().BeTrue(because: "all four named files were unlocked and are gone");
		foreach (var file in files)
		{
			File.Exists(file).Should().BeFalse(because: $"'{file}' is one of the four files the method names");
		}

		Directory.Exists(session.DirectoryPath).Should().BeFalse(because: "the directory was left empty");
	}

	[Fact]
	public void DeleteSessionDatabaseLeavesAFileItDoesNotNameAndItsDirectoryInPlace()
	{
		using var session = new SessionDirectory();
		session.Create();
		File.WriteAllText(
			session.DatabasePath,
			"x");

		var unnamed = Path.Combine(
			session.DirectoryPath,
			"unnamed.txt");

		File.WriteAllText(
			unnamed,
			"x");

		var deleted = AppSession.DeleteSessionDatabase(session.DatabasePath);

		deleted.Should().BeTrue();
		File.Exists(session.DatabasePath).Should().BeFalse();
		File.Exists(unnamed).Should().BeTrue(because: "a file the method does not name is never touched");
		Directory.Exists(session.DirectoryPath).Should().BeTrue(because: "a directory still holding a file is not removed");
	}

	[Fact]
	public void DeleteSessionDatabaseForADirectoryThatWasNeverCreatedReturnsTrueWithoutThrowing()
	{
		using var session = new SessionDirectory();

		var act = () =>
			AppSession.DeleteSessionDatabase(session.DatabasePath);

		act.Should().NotThrow().Which.Should().BeTrue(because: "none of the four files exists");
	}

	[Fact]
	public void DeleteSessionDatabaseForAPathOutsideTheSessionRootThrowsArgumentExceptionAndDeletesNothing()
	{
		var directory = Path.Combine(
			Path.GetTempPath(),
			Guid.NewGuid().ToString("N"));

		var path = Path.Combine(
			directory,
			DatabaseFileName);

		Directory.CreateDirectory(directory);
		try
		{
			File.WriteAllText(
				path,
				"x");

			var act = () =>
				AppSession.DeleteSessionDatabase(path);

			act.Should().Throw<ArgumentException>().Which.ParamName.Should().Be("databasePath");
			File.Exists(path).Should().BeTrue(because: "a path outside the session root is refused before anything is deleted");
		}
		finally
		{
			// Guarded: a defect that deleted the file may have removed the directory too, and the
			// cleanup must not replace that failure with its own.
			if (Directory.Exists(directory))
			{
				Directory.Delete(
					directory,
					recursive: true);
			}
		}
	}

	[Theory]
	[InlineData("")]
	[InlineData("   ")]
	public void DeleteSessionDatabaseForABlankPathThrowsArgumentExceptionNamingDatabasePath(string value)
	{
		var act = () =>
			AppSession.DeleteSessionDatabase(value);

		act.Should().Throw<ArgumentException>().Which.ParamName.Should().Be("databasePath");
	}

	[Fact]
	public void CapabilitiesHoldTheThreeLaunchEntriesAndTheDatabaseArguments()
	{
		var app = Path.Combine(
			Path.GetTempPath(),
			"DungeonMaster.App.exe");

		var database = AppSession.CreateDatabasePath();

		var capabilities = AppSession.Capabilities(
			app,
			database);

		capabilities.Should().BeEquivalentTo(new Dictionary<string, object>(StringComparer.Ordinal)
		{
			["platformName"] = "Windows",
			["appium:automationName"] = "Windows",
			["appium:app"] = app,
			["appium:appArguments"] = AppSession.DatabaseArguments(database),
		});
	}

	/// <summary>
	///		A blank value is refused before anything about the launch is read.
	///		A defect that let it through would reach the executable path or the driver, which throw an exception that is not an <see cref="ArgumentException"/> naming the parameter.
	/// </summary>
	[Theory]
	[InlineData("")]
	[InlineData("   ")]
	public void OpenForABlankPathThrowsArgumentExceptionNamingDatabasePath(string value)
	{
		var act = () =>
			AppSession.Open(value);

		act.Should().Throw<ArgumentException>().Which.ParamName.Should().Be("databasePath");
	}

	/// <summary>
	///		A path inside the session root that cannot be quoted is refused before anything about the launch is read.
	///		Its directory's parent is the session root, so only the quoting rule can refuse it.
	/// </summary>
	[Fact]
	public void OpenForAPathInsideTheSessionRootContainingADoubleQuoteThrowsArgumentExceptionNamingDatabasePath()
	{
		var path = Path.Combine(
			AppSession.SessionDatabaseRoot,
			"has\"quote",
			DatabaseFileName);

		Path.GetDirectoryName(Path.GetDirectoryName(path)).Should().Be(
			AppSession.SessionDatabaseRoot,
			because: "the case must pass the root rule, so that the refusal under test is the quoting rule's");

		var act = () =>
			AppSession.Open(path);

		act.Should().Throw<ArgumentException>().Which.ParamName.Should().Be("databasePath");
	}

	/// <summary>
	///		A quotable path outside the session root is refused before anything about the launch is read, and nothing is created for it.
	///		The quoting rule accepts it, so only the root rule can refuse it.
	/// </summary>
	[Fact]
	public void OpenForAPathOutsideTheSessionRootThrowsArgumentExceptionNamingDatabasePathAndCreatesNothing()
	{
		var directory = Path.Combine(
			Path.GetTempPath(),
			Guid.NewGuid().ToString("N"));

		var path = Path.Combine(
			directory,
			DatabaseFileName);

		AppSession.DatabaseArguments(path).Should().NotBeNullOrEmpty(
			because: "the case must pass the quoting rule, so that the refusal under test is the root rule's");
		try
		{
			var act = () =>
				AppSession.Open(path);

			act.Should().Throw<ArgumentException>().Which.ParamName.Should().Be("databasePath");
			Directory.Exists(directory).Should().BeFalse(because: "a refused path creates nothing on disk");
		}
		finally
		{
			// Guarded: the directory exists only if a defect created it, and the cleanup must not
			// replace that failure with its own.
			if (Directory.Exists(directory))
			{
				Directory.Delete(
					directory,
					recursive: true);
			}
		}
	}

	/// <summary>
	///		One session directory a test owns.
	///		Removes it on dispose, and the session database root too when this instance found it missing and leaves it empty.
	/// </summary>
	private sealed class SessionDirectory : IDisposable
	{
		private readonly bool _rootExisted = Directory.Exists(AppSession.SessionDatabaseRoot);

		/// <summary>
		///		A fresh path from <see cref="AppSession.CreateDatabasePath"/>.
		/// </summary>
		internal string DatabasePath { get; } = AppSession.CreateDatabasePath();

		/// <summary>
		///		The directory <see cref="DatabasePath"/> sits in.
		/// </summary>
		internal string DirectoryPath =>
			Path.GetDirectoryName(DatabasePath)!;

		/// <summary>
		///		Creates <see cref="DirectoryPath"/> on disk.
		/// </summary>
		internal void Create() =>
			Directory.CreateDirectory(DirectoryPath);

		public void Dispose()
		{
			if (Directory.Exists(DirectoryPath))
			{
				Directory.Delete(
					DirectoryPath,
					recursive: true);
			}

			if (!_rootExisted
				&& Directory.Exists(AppSession.SessionDatabaseRoot)
				&& !Directory.EnumerateFileSystemEntries(AppSession.SessionDatabaseRoot).Any())
			{
				Directory.Delete(AppSession.SessionDatabaseRoot);
			}
		}
	}
}
