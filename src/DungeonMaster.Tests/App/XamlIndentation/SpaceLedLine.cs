namespace DungeonMaster.Tests.App.XamlIndentation;

/// <summary>
///		Identifies one source line that begins with a space character.
/// </summary>
/// <param name="Path">
///		The absolute path of the file that holds the line.
/// </param>
/// <param name="LineNumber">
///		The 1-based number of the line within that file.
/// </param>
internal sealed record SpaceLedLine(
	string Path,
	int LineNumber);
