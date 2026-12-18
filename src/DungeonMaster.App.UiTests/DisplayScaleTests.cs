using System;
using System.Runtime.InteropServices;
using AwesomeAssertions;

namespace DungeonMaster.App.UiTests;

/// <summary>
///		The facts about <see cref="DisplayScale"/> that need no Appium server: the factor a DPI gives, the conversion of pixels to DIU against the floor sidebar's thresholds, the handle text the parse accepts and refuses, and the DPI read for a real and an invalid window handle.
/// </summary>
/// <remarks>
///		No test here opens an Appium session or constructs a driver, so these run with no server and no built app.
///		The conversion facts reference the thresholds of <see cref="FloorSidebarAutomationTests"/> by name, so a change to a threshold is checked against the same pixel figures.
/// </remarks>
public sealed class DisplayScaleTests
{
	/// <summary>
	///		How close a converted value must be to its expected DIU figure.
	/// </summary>
	private const double Tolerance = 1e-9;

	[Fact]
	public void FromDpi120HasAFactorOf1Point25()
	{
		var scale = DisplayScale.FromDpi(120);

		scale.Factor.Should().BeApproximately(
			1.25,
			Tolerance);
	}

	[Fact]
	public void TwentyFivePixelsAtDpi120Are20DiuWhichIsBelowMinimumToggleEdge()
	{
		var diu = DisplayScale.FromDpi(120).ToDiu(25);

		diu.Should().BeApproximately(
			20,
			Tolerance);
		diu.Should().BeLessThan(
			FloorSidebarAutomationTests.MinimumToggleEdge,
			because: "a 20-DIU edge is below the touch minimum, though its 25 pixels cleared it when pixels were compared with the DIU threshold");
	}

	[Fact]
	public void FortyFivePixelsAtDpi240Are18DiuWhichIsAtMostMaximumToggleWidth()
	{
		var diu = DisplayScale.FromDpi(240).ToDiu(45);

		diu.Should().BeApproximately(
			18,
			Tolerance);
		diu.Should().BeLessThanOrEqualTo(
			FloorSidebarAutomationTests.MaximumToggleWidth,
			because: "the predicted 18-DIU chevron is within the bound at any scale, though its 45 pixels at a 2.5 scale exceeded the old 40-pixel bound");
	}

	[Fact]
	public void TwentyOnePixelsAtDpi120Are16Point8DiuWhichIsAtMostMaximumToggleWidth()
	{
		var diu = DisplayScale.FromDpi(120).ToDiu(21);

		diu.Should().BeApproximately(
			16.8,
			Tolerance);
		diu.Should().BeLessThanOrEqualTo(
			FloorSidebarAutomationTests.MaximumToggleWidth,
			because: "the toggle measured 21 pixels wide at a 1.25 scale on 2026-12-01 and must stay within the bound");
	}

	[Fact]
	public void FiftyFivePixelsAtDpi120Are44DiuWhichExceedsMaximumToggleWidth()
	{
		var diu = DisplayScale.FromDpi(120).ToDiu(55);

		diu.Should().BeApproximately(
			44,
			Tolerance);
		diu.Should().BeGreaterThan(
			FloorSidebarAutomationTests.MaximumToggleWidth,
			because: "the implicit Button style's un-overridden 44-DIU minimum width must fail the toggle's maximum");
	}

	[Theory]
	[InlineData(0)]
	[InlineData(-96)]
	public void FromDpiForADpiOfZeroOrLessThrowsArgumentOutOfRangeExceptionNamingDpi(int dpi)
	{
		var act = () =>
			DisplayScale.FromDpi(dpi);

		act.Should().ThrowExactly<ArgumentOutOfRangeException>().Which.ParamName.Should().Be("dpi");
	}

	[Theory]
	[InlineData("131850", 131850L)]
	[InlineData("0x2030A", 0x2030AL)]
	public void ParseNativeWindowHandleReturnsTheHandleForADecimalOrA0xHexadecimalValue(
		string text,
		long expected)
	{
		var handle = DisplayScale.ParseNativeWindowHandle(text);

		handle.Should().Be((nint)expected);
	}

	[Theory]
	[InlineData(null, "'(null)'")]
	[InlineData("", "''")]
	[InlineData("abc", "'abc'")]
	[InlineData("0", "'0'")]
	[InlineData("0x0", "'0x0'")]
	public void ParseNativeWindowHandleForTextThatNamesNoWindowThrowsArgumentExceptionQuotingTheText(
		string? text,
		string quoted)
	{
		var act = () =>
			DisplayScale.ParseNativeWindowHandle(text);

		var thrown = act.Should().ThrowExactly<ArgumentException>().Which;
		thrown.ParamName.Should().Be("nativeWindowHandle");
		thrown.Message.Should().Contain(quoted);
	}

	[Fact]
	public void ForWindowOfAZeroHandleThrowsInvalidOperationExceptionNaming0x0()
	{
		var act = () =>
			DisplayScale.ForWindow((nint)0);

		act.Should().ThrowExactly<InvalidOperationException>().Which.Message.Should().Contain("0x0");
	}

	[Fact]
	public void ForWindowOfTheDesktopWindowReadsADpiGreaterThanZero()
	{
		var scale = DisplayScale.ForWindow(GetDesktopWindow());

		scale.Dpi.Should().BeGreaterThan(
			0,
			because: "the desktop window always exists, so GetDpiForWindow names a real DPI for it");
	}

	[DllImport("user32.dll")]
	private static extern nint GetDesktopWindow();
}
