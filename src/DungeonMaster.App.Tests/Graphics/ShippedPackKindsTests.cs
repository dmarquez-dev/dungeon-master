using System.Text.Json;

using DungeonMaster.App.Assets.ObjectAssets;

namespace DungeonMaster.App.Tests.Graphics;

/// <summary>
///		Holds <see cref="ObjectCatalogueScope.ShippedPackKinds"/> to the pack manifest the app ships, so that a kind added to or removed from either side reddens a fact instead of leaving the disposal facts exercising a catalogue the running app no longer loads.
/// </summary>
/// <remarks>
///		<para>
///		The literal stays a literal and is not derived from the manifest: the disposal facts need a fixed list they can name, and this fact is what keeps that list honest.
///		</para>
///		<para>
///		The manifest is read from the test build's output, where the App's <c>Resources/Raw</c> assets are copied, and deserialised into the App's own <c>PackManifest</c> record, the type <see cref="ObjectPackRegistry.LoadPackAsync"/> deserialises it into.
///		That record is <c>internal</c>; the App assembly grants <c>InternalsVisibleTo("DungeonMaster.App.Tests")</c>.
///		</para>
///		<para>
///		This fact only reads the static list.
///		It never opens a catalogue scope and never touches the process-wide catalogue, so it shares no state with the disposal facts and can run beside them.
///		</para>
/// </remarks>
public sealed class ShippedPackKindsTests
{
	/// <summary>
	///		The kinds the shipped pack's <c>pack.json</c> lists under <c>objects[].kind</c> are exactly the kinds of <see cref="ObjectCatalogueScope.ShippedPackKinds"/>, compared as multisets: order is ignored, a repeat on either side counts.
	/// </summary>
	[Fact]
	public void WhenTheShippedPackManifestIsReadItsObjectKindsEqualTheShippedPackKindsLiteral()
	{
		var pack = Assert.Single(ObjectPackRegistry.AvailablePacks);

		var manifestPath = Path.Combine(
			AppContext.BaseDirectory,
			"packs",
			pack.Id,
			"pack.json");

		var manifest = JsonSerializer.Deserialize<PackManifest>(File.ReadAllText(manifestPath));

		Assert.NotNull(manifest);

		var manifestKinds = manifest.Objects.Select(entry =>
			entry.Kind).ToList();

		var literalKinds = ObjectCatalogueScope.ShippedPackKinds
			.Select(kind =>
				kind.ToString())
			.ToList();

		var onlyInManifest = MultisetExcept(
			manifestKinds,
			literalKinds);

		var onlyInLiteral = MultisetExcept(
			literalKinds,
			manifestKinds);

		Assert.True(
			onlyInManifest.Count == 0 && onlyInLiteral.Count == 0,
			$"Kinds only in pack.json: [{string.Join(", ", onlyInManifest)}]. "
				+ $"Kinds only in ShippedPackKinds: [{string.Join(", ", onlyInLiteral)}].");
	}

	/// <summary>
	///		The members of <paramref name="left"/> left over after removing one occurrence for each member of <paramref name="right"/>, in <paramref name="left"/>'s order.
	/// </summary>
	private static List<string> MultisetExcept(IEnumerable<string> left, IEnumerable<string> right)
	{
		var remaining = right
			.GroupBy(
				kind =>
					kind,
				StringComparer.Ordinal)
			.ToDictionary(
				group =>
					group.Key,
				group =>
					group.Count(),
				StringComparer.Ordinal);

		var leftover = new List<string>();

		foreach (var kind in left)
		{
			if (remaining.TryGetValue(
				kind,
				out var count) && count > 0)
				remaining[kind] = count - 1;
			else
				leftover.Add(kind);
		}

		return leftover;
	}
}
