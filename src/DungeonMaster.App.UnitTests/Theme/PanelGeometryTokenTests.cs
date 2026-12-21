using AwesomeAssertions;
using DungeonMaster.App.UnitTests.Fixtures;


using Microsoft.Maui.Controls;

namespace DungeonMaster.App.UnitTests.Theme;

/// <summary>
///		Reads the panel and container geometry tokens out of the LIVE merged application resources and asserts the value and the CLR type each one resolves to.
/// </summary>
/// <remarks>
///		<para>
///		These five tokens replaced six layout literals in the dungeon detail page and its palettes.
///		The values asserted here are the sizes those literals rendered at before the tokens existed, so a token that drifts, or that is retyped so its target property drops it, fails here rather than moving a panel edge in silence.
///		</para>
///		<para>
///		The type is asserted as strictly as the value.
///		<c>BindableProperty.TryConvert</c> does no numeric narrowing, as <see cref="MauiConversionMatrixTests"/> measures, so a token of the right number and the wrong type can be discarded at every evaluation with only a console warning to show for it.
///		</para>
///		<para>
///		This asserts what the dictionaries resolve to and nothing about what is drawn.
///		The on-screen comparison is a human check.
///		</para>
/// </remarks>
[Collection(AppTestCollection.Name)]
public class PanelGeometryTokenTests
{
	private readonly AppFixture _fixture;

	/// <summary>
	///		Initializes the class with the shared application fixture.
	/// </summary>
	/// <param name="fixture">
	///		The collection fixture supplying the constructed application and its merged resources.
	/// </param>
	public PanelGeometryTokenTests(AppFixture fixture)
	{
		_fixture = fixture;
	}

	/// <summary>
	///		Asserts that the width shared by the controls and object palettes resolves as the double 220.
	/// </summary>
	[Fact]
	public void DmWidthPaletteResolvesAsTheDouble220()
	{
		_fixture
			.FindResource("DmWidthPalette")
			.Should()
			.BeOfType<double>("WidthRequest is System.Double and the token is declared x:Double")
			.Which
			.Should()
			.Be(
				220,
				"the controls and object palettes stack in one column and rendered 220 wide before the token");
	}

	/// <summary>
	///		Asserts that the secondary palette's width resolves as the double 272.
	/// </summary>
	[Fact]
	public void DmWidthPaletteSecondaryResolvesAsTheDouble272()
	{
		_fixture
			.FindResource("DmWidthPaletteSecondary")
			.Should()
			.BeOfType<double>("WidthRequest is System.Double and the token is declared x:Double")
			.Which
			.Should()
			.Be(
				272,
				"five 48-wide chip columns, four 4-wide gaps and 8 of padding either side make 272");
	}

	/// <summary>
	///		Asserts that the object palette's category list height resolves as the double 280.
	/// </summary>
	[Fact]
	public void DmHeightPaletteCategoriesResolvesAsTheDouble280()
	{
		_fixture
			.FindResource("DmHeightPaletteCategories")
			.Should()
			.BeOfType<double>("HeightRequest is System.Double and the token is declared x:Double")
			.Which
			.Should()
			.Be(
				280,
				"the category list scrolled inside a 280-high viewport before the token");
	}

	/// <summary>
	///		Asserts that the sidebar column width resolves as an absolute 300 GridLength.
	/// </summary>
	[Fact]
	public void DmWidthSidebarResolvesAsAnAbsolute300GridLength()
	{
		_fixture
			.FindResource("DmWidthSidebar")
			.Should()
			.BeOfType<GridLength>("ColumnDefinition.Width is a GridLength, and the token type guard knows this token as one")
			.Which
			.Should()
			.Be(
				new GridLength(
					300,
					GridUnitType.Absolute),
				"the sidebar column was the 300 in ColumnDefinitions=\"*,300\" before the token");
	}

	/// <summary>
	///		Asserts that the notebook's resting offset resolves as the Thickness 32,158,0,0.
	/// </summary>
	[Fact]
	public void DmMarginNotebookResolvesAsTheMeasuredThickness()
	{
		_fixture
			.FindResource("DmMarginNotebook")
			.Should()
			.BeOfType<Thickness>("Margin is a Thickness")
			.Which
			.Should()
			.Be(
				new Thickness(
					32,
					158,
					0,
					0),
				"the notebook rested at this measured offset before the token");
	}
}
