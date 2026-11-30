using DungeonMaster.App.Controls;
using DungeonMaster.App.Tests.Hosting;

namespace DungeonMaster.App.Tests.Views;

/// <summary>
///		Pins <see cref="FloorSidebarItem.ContainsKeyboardFocus"/>, the gate
///		<c>DungeonDetailPage</c> reads for its Ctrl+Up / Ctrl+Down reorder route: it reports
///		focus held by a descendant nested below the item's direct children, and reports none
///		when no descendant is focused.
/// </summary>
/// <remarks>
///		Focus is set through the public <see cref="VisualElement.IsFocusedPropertyKey"/>, so the
///		facts run without a platform handler and reach nothing private.
/// </remarks>
[Collection(MauiHostCollection.Name)]
public sealed class FloorSidebarItemKeyboardFocusTests(MauiHostFixture host)
{
	/// <summary>
	///		The chevron, two or more visual levels below the item, turns
	///		<see cref="FloorSidebarItem.ContainsKeyboardFocus"/> from false to true when it takes focus.
	/// </summary>
	[Fact]
	public void DescendantAtDepthFocused_ContainsKeyboardFocusTurnsTrue()
	{
		host.Invoke(() =>
		{
			var item = new FloorSidebarItem();
			var toggle = item.FindByName<Button>("ExpandToggle");

			Assert.NotNull(toggle);
			Assert.True(VisualDepthBelow(item, toggle) >= 2);
			Assert.False(item.ContainsKeyboardFocus);

			toggle.SetValue(VisualElement.IsFocusedPropertyKey, true);

			Assert.True(item.ContainsKeyboardFocus);
		});
	}

	/// <summary>
	///		A freshly constructed item with no focused descendant reports
	///		<see cref="FloorSidebarItem.ContainsKeyboardFocus"/> false.
	/// </summary>
	[Fact]
	public void NoDescendantFocused_ContainsKeyboardFocusIsFalse()
	{
		host.Invoke(() =>
		{
			var item = new FloorSidebarItem();

			Assert.False(item.ContainsKeyboardFocus);
		});
	}

	// Counts GetVisualParent steps from the descendant up to the item; fails if the walk leaves
	// the tree without reaching it.
	private static int VisualDepthBelow(IVisualTreeElement ancestor, IVisualTreeElement descendant)
	{
		var depth = 0;
		var current = descendant;

		while (!ReferenceEquals(current, ancestor))
		{
			current = current.GetVisualParent();

			Assert.NotNull(current);

			depth++;
		}

		return depth;
	}
}
