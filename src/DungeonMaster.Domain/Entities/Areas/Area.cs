using DungeonMaster.Domain.ValueObjects;

namespace DungeonMaster.Domain.Entities.Areas;

/// <summary>
///		Represents a discrete area within a floor, defined by an optional outline path in floor-absolute tile coordinates.
/// </summary>
public sealed partial class Area : Entity
{
	private readonly List<PathSegment> _outline = [];

	// MASTER-114. Outline hands back a cached read-only wrapper instead of allocating a fresh one per
	// call. The wrapper is built on first read and cached in _outlineView, and the list it wraps is
	// recorded in _outlineViewSource. Every read compares that recorded list with the one _outline
	// holds now: while they are the same instance the cached wrapper is returned, and once _outline
	// has been replaced the next read builds a wrapper over the new list and caches it in place of
	// the old one. context.Entry(area).Reload() is one path on which EF assigns a new converted list
	// over _outline on an instance whose Outline has already been read; it is pinned by
	// Outline_ReadAgainAfterReloadOfAChangedOutline_ReturnsTheReloadedOutline in
	// CollectionWrapperCachingTests.
	//
	// Outline is not safe for concurrent reads and must not be read on two threads at once, and
	// EF's own reads count: AreaConfiguration maps Outline with PreferFieldDuringConstruction, under
	// which EF reads it through the getter below outside entity construction, so the app must not
	// read Outline while an EF operation on this entity runs on another thread. Under that rule each
	// read returns a wrapper over the list it loaded from _outline, and leaves _outlineView wrapping
	// the list recorded in _outlineViewSource. A read that overlaps EF's replacement of _outline
	// loads either the old list or the new one, so it returns as if ordered before or after that
	// write; if it loaded the old list, the next read sees the new one and rebuilds. That holds for
	// the assignment alone: the EF operation making it may also read Outline through the getter, so
	// overlapping that operation is a concurrent read, which the rule forbids. Reads on two threads
	// at once break these guarantees, because the getter's compare-then-assign is not atomic. Two of
	// them can each build and return their own wrapper, so the cached instance is not unique. One
	// that starts after a replacement can return the wrapper over the old list: it loads the new
	// list and the old wrapper, the other read then stores the new pair, and its comparison finds
	// the new list recorded. And two that straddle a replacement can record the new list beside a
	// wrapper over the old one, which every read then returns until _outline is replaced again.
	// These interleavings are reasoned from the getter below, not observed in a test.
	//
	// Unlike the wrappers on Dungeon.Floors, Floor.Areas and Floor.Objects, this one CANNOT be a
	// readonly field built in the constructor. Outline is a value-converted property mapped with
	// .HasField("_outline") and PropertyAccessMode.PreferFieldDuringConstruction in
	// AreaConfiguration, and the converter's provider-to-model lambda returns a NEW List<PathSegment>
	// that EF assigns over the field after the constructor has run. A wrapper captured in the
	// constructor therefore wraps the pre-materialization list and Outline reads back empty forever.
	// Measured: with the wrapper built in the constructor, AreaOutlineChangeTrackingTests failed 2 of
	// 3 (the assertions on the loaded aggregate and on the reloaded edited outline); deferring the
	// wrapper to first read passes 3 of 3. First read always follows materialization, so the wrapper
	// pairs with whichever list instance EF installed, and keying the cache on that instance extends
	// the same pairing to any list EF installs later, under the rule above against concurrent reads,
	// EF's own included.
	private IReadOnlyList<PathSegment>? _outlineView;

	private List<PathSegment>? _outlineViewSource;

	private Area() { }

	/// <summary>
	///		Initializes a new <see cref="Area"/> belonging to the specified floor with the given name and optional description.
	/// </summary>
	/// <param name="floorId">
	///		The unique identifier of the floor this area belongs to.
	/// </param>
	/// <param name="name">
	///		The display name of the area.
	///		Must not be null or whitespace.
	/// </param>
	/// <param name="description">
	///		The optional description of the area.
	/// </param>
	internal Area(
		Guid floorId,
		string name,
		string? description)
	{
		ArgumentException.ThrowIfNullOrWhiteSpace(name);
		FloorId = floorId;
		Name = name;
		Description = description;
	}

	/// <summary>
	///		Gets the unique identifier of the floor this area belongs to.
	/// </summary>
	public Guid FloorId { get; private set; }

	/// <summary>
	///		Gets the display name of this area.
	/// </summary>
	public string Name { get; private set; } = default!;

	/// <summary>
	///		Gets the optional description of this area.
	/// </summary>
	public string? Description { get; private set; }

	/// <summary>
	///		Gets the optional notes associated with this area.
	/// </summary>
	public string? Notes { get; private set; }

	/// <summary>
	///		Gets the read-only list of path segments that form the outline of this area.
	/// </summary>
	public IReadOnlyList<PathSegment> Outline
	{
		get
		{
			var outline = _outline;
			var view = _outlineView;

			if (view is null || !ReferenceEquals(
				_outlineViewSource,
				outline))
			{
				view = outline.AsReadOnly();
				_outlineView = view;
				_outlineViewSource = outline;
			}

			return view;
		}
	}
}
