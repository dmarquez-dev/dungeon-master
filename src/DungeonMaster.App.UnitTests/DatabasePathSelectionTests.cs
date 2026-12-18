using AwesomeAssertions;

namespace DungeonMaster.App.UnitTests;

/// <summary>
///		Pins each selection rule of <see cref="DatabasePathSelection.Select"/>: the override, the <c>--database-path</c> launch switch, the default, and every malformed switch that must fail startup rather than fall back to the real database.
/// </summary>
public sealed class DatabasePathSelectionTests
{
	/// <summary>
	///		The program element, standing in for element 0 of <see cref="Environment.GetCommandLineArgs"/>.
	/// </summary>
	private const string Program = "DungeonMaster.App.dll";

	/// <summary>
	///		A local application data folder chosen by the test, so no test reads the real one.
	/// </summary>
	private const string Folder = "local-app-data-chosen-by-the-test";

	/// <summary>
	///		The default path <see cref="Folder"/> selects when no switch is present.
	/// </summary>
	private static readonly string DefaultPath = Path.Combine(
		Folder,
		"DungeonMaster",
		"dungeon-master.db");

	/// <summary>
	///		A fully qualified database path containing a space.
	/// </summary>
	private static readonly string SwitchPath =
		Path.Combine(
			Path.GetTempPath(),
			"DungeonMaster switch test",
			"dungeon-master.db");

	/// <summary>
	///		The prefix forms of the switch, each a single argument that starts with the switch name without equalling it.
	/// </summary>
	public static TheoryData<string> PrefixForms =>
		new()
		{
			DatabasePathSelection.SwitchName + "=" + SwitchPath,
			DatabasePathSelection.SwitchName + "s",
		};

	[Fact]
	public void NullCommandLineArgsThrowsArgumentNullExceptionNamingCommandLineArgs()
	{
		var act = () =>
			DatabasePathSelection.Select(
				null,
				null!,
				Folder);

		act.Should().Throw<ArgumentNullException>().Which.ParamName.Should().Be("commandLineArgs");
	}

	[Fact]
	public void NullFolderThrowsArgumentNullExceptionNamingLocalApplicationDataFolder()
	{
		var act = () =>
			DatabasePathSelection.Select(
				null,
				[Program],
				null!);

		act.Should().Throw<ArgumentNullException>().Which.ParamName.Should().Be("localApplicationDataFolder");
	}

	[Fact]
	public void AnOverrideBesideAValidSwitchIsReturnedVerbatim()
	{
		const string inProcessOverride = "override-chosen-by-the-test.db";

		var selected = DatabasePathSelection.Select(
			inProcessOverride,
			[Program, DatabasePathSelection.SwitchName, SwitchPath],
			Folder);

		selected.Should().Be(inProcessOverride);
	}

	[Fact]
	public void AnOverrideBesideASwitchWithNoValueIsReturnedWithoutThrowing()
	{
		const string inProcessOverride = "override-chosen-by-the-test.db";

		var act = () =>
			DatabasePathSelection.Select(
				inProcessOverride,
				[Program, DatabasePathSelection.SwitchName],
				Folder);

		act.Should().NotThrow().Which.Should().Be(inProcessOverride);
	}

	[Theory]
	[InlineData(null)]
	[InlineData("")]
	[InlineData("   ")]
	public void NoOverrideAndNoSwitchReturnsTheDefaultPathUnderTheFolder(string? inProcessOverride)
	{
		var selected = DatabasePathSelection.Select(
			inProcessOverride,
			[Program, "--unrelated"],
			Folder);

		selected.Should().Be(Path.Combine(
			Folder,
			"DungeonMaster",
			"dungeon-master.db"));
	}

	[Fact]
	public void TheSwitchAsElementZeroIsNotReadAndTheDefaultPathIsReturned()
	{
		var selected = DatabasePathSelection.Select(
			null,
			[DatabasePathSelection.SwitchName, SwitchPath],
			Folder);

		selected.Should().Be(DefaultPath);
	}

	[Fact]
	public void TheSwitchFollowedByAFullyQualifiedPathReturnsThatPathVerbatim()
	{
		var selected = DatabasePathSelection.Select(
			null,
			[Program, DatabasePathSelection.SwitchName, SwitchPath],
			Folder);

		selected.Should().Be(SwitchPath);
	}

	[Fact]
	public void TheSwitchInUpperCaseFollowedByAFullyQualifiedPathReturnsThatPath()
	{
		var selected = DatabasePathSelection.Select(
			null,
			[Program, "--DATABASE-PATH", SwitchPath],
			Folder);

		selected.Should().Be(SwitchPath);
	}

	[Fact]
	public void TheSwitchAsTheLastArgumentThrowsArgumentExceptionNamingCommandLineArgs()
	{
		var act = () =>
			DatabasePathSelection.Select(
				null,
				[Program, DatabasePathSelection.SwitchName],
				Folder);

		act.Should().Throw<ArgumentException>().Which.ParamName.Should().Be("commandLineArgs");
	}

	[Theory]
	[InlineData("")]
	[InlineData("   ")]
	public void TheSwitchFollowedByABlankValueThrowsArgumentExceptionNamingCommandLineArgs(string value)
	{
		var act = () =>
			DatabasePathSelection.Select(
				null,
				[Program, DatabasePathSelection.SwitchName, value],
				Folder);

		act.Should().Throw<ArgumentException>().Which.ParamName.Should().Be("commandLineArgs");
	}

	[Fact]
	public void TheSwitchFollowedByAnotherSwitchThrowsArgumentExceptionNamingTheSwitchAndThatElement()
	{
		const string otherSwitch = "--other-switch";

		var act = () =>
			DatabasePathSelection.Select(
				null,
				[Program, DatabasePathSelection.SwitchName, otherSwitch],
				Folder);

		var exception = act.Should().Throw<ArgumentException>().Which;
		exception.ParamName.Should().Be("commandLineArgs");
		exception.Message.Should().Contain(DatabasePathSelection.SwitchName).And.Contain(otherSwitch);
	}

	[Fact]
	public void TheSwitchFollowedByARelativePathThrowsArgumentExceptionNamingTheSwitchAndThatPath()
	{
		const string relativePath = "relative.db";

		var act = () =>
			DatabasePathSelection.Select(
				null,
				[Program, DatabasePathSelection.SwitchName, relativePath],
				Folder);

		var exception = act.Should().Throw<ArgumentException>().Which;
		exception.ParamName.Should().Be("commandLineArgs");
		exception.Message.Should().Contain(DatabasePathSelection.SwitchName).And.Contain(relativePath);
	}

	[Fact]
	public void TheSwitchRepeatedWithTheSameValueThrowsArgumentExceptionNamingCommandLineArgs()
	{
		var act = () =>
			DatabasePathSelection.Select(
				null,
				[Program, DatabasePathSelection.SwitchName, SwitchPath, DatabasePathSelection.SwitchName, SwitchPath],
				Folder);

		var exception = act.Should().Throw<ArgumentException>().Which;
		exception.ParamName.Should().Be("commandLineArgs");
		exception.Message.Should().Contain(DatabasePathSelection.SwitchName);
	}

	[Theory]
	[MemberData(nameof(PrefixForms))]
	public void AnArgumentStartingWithTheSwitchWithoutEquallingItThrowsArgumentExceptionNamingThatArgument(
		string prefixForm)
	{
		var act = () =>
			DatabasePathSelection.Select(
				null,
				[Program, prefixForm],
				Folder);

		var exception = act.Should().Throw<ArgumentException>().Which;
		exception.ParamName.Should().Be("commandLineArgs");
		exception.Message.Should().Contain(DatabasePathSelection.SwitchName).And.Contain(prefixForm);
	}
}
