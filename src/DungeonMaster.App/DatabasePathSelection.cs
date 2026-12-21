namespace DungeonMaster.App;

/// <summary>
///		Selects the SQLite file the application migrates and opens, from the in-process override, the <c>--database-path</c> launch switch, or the default location, in that order.
/// </summary>
/// <remarks>
///		<para>
///		Pure: <see cref="Select"/> reads no environment, no file system and no static state, and creates no directory.
///		<see cref="MauiProgram.CreateMauiApp"/> hands it everything it reads, and <see cref="Startup.DatabaseStartup"/> creates the directory when the database startup runs.
///		</para>
///		<para>
///		A malformed switch fails startup rather than falling back to the default.
///		The switch exists to keep a run off the real database, so a fallback would put the run on the real database while it looked redirected.
///		</para>
/// </remarks>
public static class DatabasePathSelection
{
	/// <summary>
	///		The launch switch whose following argument is the database path.
	///		Compared <see cref="StringComparison.OrdinalIgnoreCase"/>.
	/// </summary>
	public const string SwitchName = "--database-path";

	/// <summary>
	///		Selects the database path.
	/// </summary>
	/// <param name="inProcessOverride">
	///		The in-process override.
	///		When it is neither null, empty nor whitespace it is returned verbatim and <paramref name="commandLineArgs"/> is not inspected.
	/// </param>
	/// <param name="commandLineArgs">
	///		The command line exactly as <see cref="Environment.GetCommandLineArgs"/> returns it.
	///		Element 0 is the program and is never read as an argument.
	/// </param>
	/// <param name="localApplicationDataFolder">
	///		The local application data folder the default path is built under.
	/// </param>
	/// <returns>
	///		The override when one is set; otherwise the fully qualified value following <see cref="SwitchName"/> when the switch is present; otherwise <c>Path.Combine(localApplicationDataFolder, "DungeonMaster", "dungeon-master.db")</c>.
	/// </returns>
	/// <exception cref="ArgumentNullException">
	///		<paramref name="commandLineArgs"/> or <paramref name="localApplicationDataFolder"/> is null.
	/// </exception>
	/// <exception cref="ArgumentException">
	///		No override is set and the switch is malformed: it is the last argument, its value is blank, starts with <c>--</c> or is not fully qualified, it appears more than once, or an argument starts with it without equalling it.
	/// </exception>
	public static string Select(
		string? inProcessOverride,
		IReadOnlyList<string> commandLineArgs,
		string localApplicationDataFolder)
	{
		ArgumentNullException.ThrowIfNull(commandLineArgs);
		ArgumentNullException.ThrowIfNull(localApplicationDataFolder);

		if (!string.IsNullOrWhiteSpace(inProcessOverride))
		{
			return inProcessOverride;
		}

		var switchIndex = -1;

		for (var index = 1; index < commandLineArgs.Count; index++)
		{
			var argument = commandLineArgs[index];

			if (argument is null
				|| !argument.StartsWith(
					SwitchName,
					StringComparison.OrdinalIgnoreCase))
			{
				continue;
			}

			if (argument.Length != SwitchName.Length)
			{
				throw Malformed(
					nameof(commandLineArgs),
					$"the argument '{argument}' starts with {SwitchName} without equalling it");
			}

			if (switchIndex >= 0)
			{
				throw Malformed(
					nameof(commandLineArgs),
					$"{SwitchName} appears more than once, at arguments {switchIndex} and {index} ('{argument}')");
			}

			switchIndex = index;
		}

		if (switchIndex < 0)
		{
			return Path.Combine(
				localApplicationDataFolder,
				"DungeonMaster",
				"dungeon-master.db");
		}

		if (switchIndex == commandLineArgs.Count - 1)
		{
			throw Malformed(
				nameof(commandLineArgs),
				$"{SwitchName} is the last argument and has no value");
		}

		var value = commandLineArgs[switchIndex + 1];

		if (string.IsNullOrWhiteSpace(value))
		{
			throw Malformed(
				nameof(commandLineArgs),
				$"the value after {SwitchName} is empty or whitespace");
		}

		if (value.StartsWith(
			"--",
			StringComparison.Ordinal))
		{
			throw Malformed(
				nameof(commandLineArgs),
				$"the value after {SwitchName} is another switch, '{value}'");
		}

		if (!Path.IsPathFullyQualified(value))
		{
			throw Malformed(
				nameof(commandLineArgs),
				$"the value after {SwitchName} is not a fully qualified path, '{value}'");
		}

		return value;
	}

	/// <summary>
	///		Creates the startup failure for a malformed switch, naming the switch and its input.
	/// </summary>
	/// <param name="paramName">
	///		The parameter that carried the switch; every caller passes <c>commandLineArgs</c>.
	/// </param>
	/// <param name="detail">
	///		What is wrong, including the offending argument where there is one.
	/// </param>
	/// <returns>
	///		An <see cref="ArgumentException"/> whose <see cref="ArgumentException.ParamName"/> is <paramref name="paramName"/>.
	/// </returns>
	private static ArgumentException Malformed(string paramName, string detail) =>
		new(
			$"The {SwitchName} launch switch is malformed: {detail}.",
			paramName);
}
