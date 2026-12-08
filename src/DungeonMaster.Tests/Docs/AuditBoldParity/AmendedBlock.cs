namespace DungeonMaster.Tests.Docs.AuditBoldParity;

/// <summary>
///		Identifies one AMENDED block of an audit file and whether bold-marker parity flags it.
/// </summary>
/// <param name="Path">
///		The absolute path of the file that holds the block.
/// </param>
/// <param name="OpenerLineNumber">
///		The 1-based number of the block's opener line within that file.
/// </param>
/// <param name="IsFlagged">
///		Whether the block is flagged, because a paragraph of it holds an odd number of bold markers or because it is still open when the next opener or the end of the file is met.
/// </param>
internal sealed record AmendedBlock(
	string Path,
	int OpenerLineNumber,
	bool IsFlagged);
