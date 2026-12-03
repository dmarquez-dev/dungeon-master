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
	// CollectionWrapperCachingTests. The compare-then-assign is not atomic: two threads making the
	// first read at once, or the first read after a replacement, can each build a wrapper over the
	// same list, and the fields keep whichever is assigned last, so the instance is unique only when
	// those reads are not concurrent. A single read cannot leave the fields mismatched, because it
	// records the same list it wrapped: one that overlaps the replacement returns a wrapper over the
	// old list at worst, and the next read sees the new list and rebuilds. A mismatch needs two
	// concurrent reads straddling the replacement: if the reader that saw the old list assigns
	// _outlineView last and the reader that saw the new list assigns _outlineViewSource last, the new
	// list is recorded beside a wrapper over the old one, the comparison holds, and the stale wrapper
	// is returned until _outline is replaced again. Outline must not be read on one thread while EF
	// is writing the entity on another, and that rule is what rules the straddling pair out. It does
	// not rule out a stale return. Two first reads that both start after a replacement, neither
	// overlapping EF's write, can still return the old wrapper: reader B reads the new list and then
	// the old cached wrapper into its locals, reader A then stores the new wrapper and the new list,
	// and reader B finds _outlineViewSource equal to the new list and returns the old-list wrapper it
	// already read. The fields stay consistent, so only reader B's return is stale and the next read
	// is correct. Both interleavings are reasoned from the code above, not observed in any test. What
	// avoids every stale return is not reading Outline concurrently on two threads at all; the rule
	// against reading it while EF writes the entity avoids only the stale stored pairing.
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
	// the same stored pairing to any list EF installs later, provided the rule above against reading
	// Outline while EF writes the entity holds. Even with that rule held, a read is certain to return
	// the wrapper over the list _outline holds only when Outline is not also read on another thread.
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
	///		The display name of the area. Must not be null or whitespace.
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

			if (view is null || !ReferenceEquals(_outlineViewSource, outline))
			{
				view = outline.AsReadOnly();
				_outlineView = view;
				_outlineViewSource = outline;
			}

			return view;
		}
	}
}
