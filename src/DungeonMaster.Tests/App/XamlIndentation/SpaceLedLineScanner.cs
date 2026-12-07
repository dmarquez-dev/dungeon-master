namespace DungeonMaster.Tests.App.XamlIndentation;

/// <summary>
///		Finds the lines of source files whose first character is a space.
///		It is the one decision procedure every XAML indentation fact shares, so the production scan and each fixture exercise the same rule.
/// </summary>
internal static class SpaceLedLineScanner
{
	/// <summary>
	///		The byte order mark as it appears when a reader leaves it in the decoded text.
	/// </summary>
	private const char ByteOrderMark = '\uFEFF';

	/// <summary>
	///		Returns every line, across the supplied sources, whose first character is a space.
	///		Lines are the text split on line feed, so a carriage return before a line feed stays at the end of its own line and never begins the next one.
	///		A byte order mark at the start of a file is not treated as the first character of its first line.
	/// </summary>
	/// <param name="sources">
	///		The files to scan, each as its path and its full text.
	/// </param>
	/// <returns>
	///		One element per space-led line, in source order and then line order, carrying the file's path and the line's 1-based number.
	/// </returns>
	internal static IReadOnlyList<SpaceLedLine> Find(IReadOnlyList<(string Path, string Text)> sources)
	{
		var offenders = new List<SpaceLedLine>();

		foreach (var source in sources)
		{
			var lines = WithoutByteOrderMark(source.Text).Split('\n');

			for (var index = 0; index < lines.Length; index++)
			{
				if (IsSpaceLed(lines[index]))
				{
					offenders.Add(
						new SpaceLedLine(
							source.Path,
							index + 1));
				}
			}
		}

		return offenders;
	}

	/// <summary>
	///		Returns the text without a leading byte order mark, or the text unchanged when it has none.
	/// </summary>
	/// <param name="text">
	///		The full text of one file.
	/// </param>
	private static string WithoutByteOrderMark(string text)
	{
		if (text.Length > 0 && text[0] == ByteOrderMark)
		{
			return text[1..];
		}

		return text;
	}

	/// <summary>
	///		Returns whether the line's first character is a space.
	///		A space that follows a leading tab does not count.
	/// </summary>
	/// <param name="line">
	///		One line of a file, without its line feed.
	/// </param>
	private static bool IsSpaceLed(string line) =>
		line.Length > 0
		&& line[0] == ' ';
}
