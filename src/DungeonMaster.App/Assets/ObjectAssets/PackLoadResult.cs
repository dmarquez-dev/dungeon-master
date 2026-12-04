using DungeonMaster.Domain.Entities.Floors;

namespace DungeonMaster.App.Assets.ObjectAssets;

public sealed record PackLoadResult(
	string DisplayName,
	IReadOnlyDictionary<ObjectKind, string> Paths,
	IReadOnlyList<string> CategoryOrder,
	IReadOnlyDictionary<string, IReadOnlyList<ObjectKind>> Categories);
