using System.Text.RegularExpressions;

using FluentAssertions;

namespace DungeonMaster.App.UnitTests;

/// <summary>
///		Drift guard between the launch switch the app parses and the one the Appium harness writes.
/// </summary>
/// <remarks>
///		<para>
///		<c>DungeonMaster.App.UiTests</c> has no reference to <c>DungeonMaster.App</c> and launches the
///		app out of process, so its <c>AppSession.DatabasePathSwitch</c> restates
///		<see cref="DatabasePathSelection.SwitchName"/> as a literal. Nothing compiled ties the two
///		together: a rename of the app's switch that the harness did not follow would leave every
///		Appium run launching the app with a switch it rejects, or ignores, instead of a run on its own
///		database. This assembly can see the compiled switch, so the comparison lives here.
///		</para>
///		<para>
///		The harness side is read from source, because that project is outside the solution and is
///		not built beside this one. The fact never passes, returns early or skips when it cannot find
///		the declaration: it fails, naming the path it read.
///		</para>
/// </remarks>
public sealed class AppSessionSwitchParityTests
{
	/// <summary>
	///		The harness source file, relative to the repository root.
	/// </summary>
	private static readonly string AppSessionRelativePath =
		Path.Combine("src", "DungeonMaster.App.UiTests", "AppSession.cs");

	/// <summary>
	///		Asserts that the string literal assigned to the harness's <c>DatabasePathSwitch</c>
	///		const equals <see cref="DatabasePathSelection.SwitchName"/>, compared ordinally.
	/// </summary>
	[Fact]
	public void TheHarnessDatabasePathSwitchLiteralEqualsTheAppSwitchName()
	{
		var appSessionPath = Path.Combine(
			RepositoryRoot(),
			AppSessionRelativePath);

		File.Exists(appSessionPath)
			.Should()
			.BeTrue(
				$"the harness declares its database switch in '{appSessionPath}', and a missing file "
				+ "cannot be shown to agree with the app");

		var declarations = Regex.Matches(
			File.ReadAllText(appSessionPath),
			@"\bconst\s+string\s+DatabasePathSwitch\s*=\s*""(?<value>[^""]*)""\s*;");

		declarations
			.Should()
			.ContainSingle(
				$"'{appSessionPath}' must declare exactly one 'const string DatabasePathSwitch' assigned a "
				+ "string literal; without it there is nothing to compare with the app's switch");

		var harnessSwitch = declarations[0].Groups["value"].Value;

		string.Equals(
				harnessSwitch,
				DatabasePathSelection.SwitchName,
				StringComparison.Ordinal)
			.Should()
			.BeTrue(
				$"'{appSessionPath}' declares DatabasePathSwitch as '{harnessSwitch}', and the app parses "
				+ $"'{DatabasePathSelection.SwitchName}'; Appium runs would no longer reach their own database");
	}

	/// <summary>
	///		Returns the repository root: the first ancestor of <see cref="AppContext.BaseDirectory"/>
	///		holding both a <c>.git</c> entry, a directory in a clone or a file in a linked worktree,
	///		and a <c>src/DungeonMaster.App</c> directory.
	/// </summary>
	private static string RepositoryRoot()
	{
		for (var directory = new DirectoryInfo(AppContext.BaseDirectory); directory is not null; directory = directory.Parent)
		{
			var gitEntry = Path.Combine(
				directory.FullName,
				".git");

			var appProject = Path.Combine(
				directory.FullName,
				"src",
				"DungeonMaster.App");

			if ((Directory.Exists(gitEntry) || File.Exists(gitEntry)) && Directory.Exists(appProject))
			{
				return directory.FullName;
			}
		}

		throw new InvalidOperationException(
			$"No ancestor of '{AppContext.BaseDirectory}' holds both a '.git' entry and a "
			+ "'src/DungeonMaster.App' directory, so the harness source cannot be read.");
	}
}
