using DungeonMaster.Domain.Entities.Floors;

namespace DungeonMaster.App.Assets.ObjectAssets;

/// <summary>
///		The contents of an object pack, as loaded by <see cref="ObjectPackRegistry.LoadPackAsync"/>.
/// </summary>
/// <param name="DisplayName">
///		The pack's display name, as its manifest gives it.
/// </param>
/// <param name="Paths">
///		The asset path of each object kind the pack supplies, each path beginning with the pack's identifier.
/// </param>
/// <param name="CategoryOrder">
///		The pack's non-empty categories in display order: the manifest's own order first, then any category it does not list, alphabetically.
/// </param>
/// <param name="Categories">
///		The object kinds in each category, keyed by category name.
/// </param>
public sealed record PackLoadResult(
	string DisplayName,
	IReadOnlyDictionary<ObjectKind, string> Paths,
	IReadOnlyList<string> CategoryOrder,
	IReadOnlyDictionary<string, IReadOnlyList<ObjectKind>> Categories);
