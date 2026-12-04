#if !WINDOWS && !MACCATALYST
namespace DungeonMaster.App.Services.Platform;

/// <content>
///		The implementing declaration of the secondary-button seam for target frameworks that carry
///		no platform. The rules in the remarks on <see cref="PlatformCanvasCursor"/> in
///		<c>PlatformCanvasCursor.Unsupported.cs</c> — a platform-less body per seam, never the discard
///		token, and no body that throws — govern this type too.
/// </content>
internal static partial class PlatformPointer
{
	/// <inheritdoc cref="IsSecondaryButtonPressed()"/>
	internal static partial bool IsSecondaryButtonPressed() =>
		// PlatformPointer.IsSecondaryButtonPressed documents false as "the answer that leaves the
		// caller's behaviour unchanged" for a platform that cannot answer the question. A target
		// framework with no platform cannot answer it, so false is that documented answer and not
		// a guess.
		false;
}
#endif
