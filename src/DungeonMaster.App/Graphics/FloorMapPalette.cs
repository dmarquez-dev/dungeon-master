using DungeonMaster.App.Theme;
using Microsoft.Maui.Graphics;

namespace DungeonMaster.App.Graphics;

/// <summary>
///		The colours and the one font size a single map frame is painted with, resolved together rather than read one at a time from the draw path.
/// </summary>
/// <remarks>
///		LIFETIME: <see cref="FromTheme"/> reads <see cref="DmTheme"/>, so it must not be called
///		before <c>Application.Current.Resources</c> exists. <see cref="FloorMapDrawable"/> holds it
///		as a method group and invokes it at the top of <see cref="FloorMapDrawable.Draw"/> — inside
///		the draw path — never at construction time. See the remarks on <see cref="DmTheme"/> and the
///		guard test <c>DmThemeKeysResolveTests.NoEagerDmThemeRead</c>.
///		<para>
///		The four dimmed and tinted variants are materialised HERE, once per frame, because
///		<c>Color.WithAlpha</c> allocates: computing them at their use sites allocated one Color per
///		area and per phantom-segment label on every frame (MASTER-097 / UIKIT-009).
///		</para>
/// </remarks>
/// <param name="Grid">
///		The tile grid stroke.
/// </param>
/// <param name="AreaOutline">
///		The area outline stroke at full opacity.
/// </param>
/// <param name="AreaOutlineDimmed">
///		The area outline stroke for areas that are not highlighted.
/// </param>
/// <param name="ObjectHighlightFill">
///		The hover-glow fill behind a hovered placed object.
/// </param>
/// <param name="ObjectHighlightStroke">
///		The hover-glow border around a hovered placed object.
/// </param>
/// <param name="ObjectPlaceholder">
///		The stroke and glyph colour of the missing-object placeholder.
/// </param>
/// <param name="Vertex">
///		The confirmed in-progress vertex dot fill.
/// </param>
/// <param name="VertexPath">
///		The stroke joining the confirmed in-progress vertices.
/// </param>
/// <param name="PhantomSegment">
///		The dashed stroke from the last vertex to the pointer.
/// </param>
/// <param name="DistanceLabel">
///		The font colour of the phantom segment's distance label.
/// </param>
/// <param name="DistanceLabelFontSize">
///		The font size of the phantom segment's distance label.
/// </param>
public readonly record struct FloorMapPalette(
	Color Grid,
	Color AreaOutline,
	Color AreaOutlineDimmed,
	Color ObjectHighlightFill,
	Color ObjectHighlightStroke,
	Color ObjectPlaceholder,
	Color Vertex,
	Color VertexPath,
	Color PhantomSegment,
	Color DistanceLabel,
	float DistanceLabelFontSize)
{
	/// <summary>
	///		The opacity every area that is not the highlighted one renders at.
	/// </summary>
	public const float DimmedAlpha = 0.3f;

	/// <summary>
	///		Reads the live theme.
	///		Call this only from the draw path; see the remarks on this type.
	/// </summary>
	public static FloorMapPalette FromTheme()
	{
		// Read once each and derive the variants, so the twelve DmTheme reads a frame used to make
		// are seven resource-dictionary lookups.
		var areaOutline = DmTheme.MapAreaStroke;
		var vertex = DmTheme.MapVertex;

		return new FloorMapPalette(
			DmTheme.MapGrid,
			// WithAlpha(1f) rather than the token as read: the call sites this replaced always
			// went through WithAlpha, so a token declared with alpha below 1 must keep rendering
			// exactly as it did.
			areaOutline.WithAlpha(1f),
			areaOutline.WithAlpha(DimmedAlpha),
			DmTheme.MapAreaFillActive,
			DmTheme.MapAreaStrokeActive,
			DmTheme.MapObjectPlaceholder,
			vertex,
			vertex.WithAlpha(0.85f),
			vertex.WithAlpha(0.5f),
			vertex.WithAlpha(0.9f),
			(float)DmTheme.FontSizeMicro);
	}
}
