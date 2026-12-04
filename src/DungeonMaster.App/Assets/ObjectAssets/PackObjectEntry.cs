using System.Text.Json.Serialization;

namespace DungeonMaster.App.Assets.ObjectAssets;

internal sealed record PackObjectEntry(
	[property: JsonPropertyName("kind")] string Kind,
	[property: JsonPropertyName("path")] string Path);
