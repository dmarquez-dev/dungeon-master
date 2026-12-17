using System.Text.Json;
using DungeonMaster.Domain.Entities.Floors;

namespace DungeonMaster.App.Assets.ObjectAssets;

/// <summary>
///		Lists the object packs shipped with the app and loads a pack's manifest into a <see cref="PackLoadResult"/>.
/// </summary>
public static class ObjectPackRegistry
{
	/// <summary>
	///		The packs shipped with the app, each given as its identifier and its display name.
	/// </summary>
	public static IReadOnlyList<(string Id, string DisplayName)> AvailablePacks { get; } =
		[("2_Minute_Tabletop", "2 Minute Tabletop")];

	/// <summary>
	///		Reads the named pack's manifest from the app package and resolves its object asset paths and categories, or yields <see langword="null"/> when the manifest deserializes to <see langword="null"/> or any exception, cancellation included, is thrown while opening, deserializing or resolving it.
	/// </summary>
	/// <param name="packId">
	///		The pack's identifier, which names its folder under <c>packs</c> in the app package.
	/// </param>
	/// <param name="cancellationToken">
	///		Token passed only to the deserialization of the manifest's JSON, not to the opening of the package file, so it cancels only that deserialization, in which case the method yields <see langword="null"/>.
	/// </param>
	public static async Task<PackLoadResult?> LoadPackAsync(
		string packId,
		CancellationToken cancellationToken = default)
	{
		var manifestPath = $"packs/{packId}/pack.json";
		try
		{
			await using var stream = await FileSystem.OpenAppPackageFileAsync(manifestPath);
			var manifest = await JsonSerializer.DeserializeAsync<PackManifest>(
				stream,
				cancellationToken: cancellationToken);

			if (manifest is null)
			{
				return null;
			}

			var paths = new Dictionary<ObjectKind, string>();
			foreach (var entry in manifest.Objects)
			{
				if (Enum.TryParse<ObjectKind>(
					entry.Kind,
					out var kind))
				{
					paths[kind] = $"{packId}/Objects/{entry.Path}";
				}
			}

			// Build category → kinds map from paths (category = third component: packId/Objects/category/file).
			var byCat = paths
				.GroupBy(kv =>
					kv.Value.Split('/')[2])
				.ToDictionary(
					g =>
						g.Key,
					g =>
						(IReadOnlyList<ObjectKind>)g.Select(kv =>
							kv.Key).ToList());

			// Respect pack-defined category order; append any unlisted categories alphabetically.
			var ordered = manifest.CategoryOrder
				.Where(c =>
					byCat.ContainsKey(c))
				.Concat(byCat.Keys.Except(manifest.CategoryOrder).OrderBy(c =>
					c))
				.ToList();

			return new PackLoadResult(
				manifest.DisplayName,
				paths,
				ordered,
				byCat);
		}
		catch
		{
			return null;
		}
	}
}
