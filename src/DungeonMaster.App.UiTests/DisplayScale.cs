using System;
using System.Globalization;
using System.Runtime.InteropServices;

namespace DungeonMaster.App.UiTests;

/// <summary>
///		The display scale of one window, read as that window's DPI over the 96-DPI baseline, and the conversion of a physical-pixel measurement to device-independent units (DIU) at that scale.
/// </summary>
/// <remarks>
/// <para>
///		The driver reports element rectangles in physical pixels, while the app's XAML and this project's size thresholds are written in DIU.
///		A measurement is converted with <see cref="ToDiu"/> before it is compared with a DIU threshold, so the comparison is like for like at any scale.
/// </para>
/// <para>
///		The scale is read with <c>GetDpiForWindow</c> on the window's own handle, and no fallback exists.
///		A handle that does not parse, a zero handle, or a window for which <c>GetDpiForWindow</c> returns 0 throws, naming the value read.
///		A silent factor of 1.0 would compare pixels with DIU again, which is the comparison this type exists to remove.
/// </para>
/// <para>
///		<c>GetDpiForWindow</c> is documented at https://learn.microsoft.com/windows/win32/api/winuser/nf-winuser-getdpiforwindow: its value depends on the DPI awareness of the window, and it returns 0 for an invalid handle.
///		It is declared with <c>DllImport</c> rather than <c>LibraryImport</c>, because the source-generated form needs unsafe code enabled in this project.
/// </para>
/// </remarks>
internal sealed record DisplayScale
{
	/// <summary>
	///		The DPI at which one DIU is one physical pixel.
	/// </summary>
	internal const int BaselineDpi = 96;

	private DisplayScale(int dpi)
	{
		Dpi = dpi;
		Factor = dpi / (double)BaselineDpi;
	}

	/// <summary>
	///		The window's DPI, always greater than 0.
	/// </summary>
	internal int Dpi { get; }

	/// <summary>
	///		The scale factor, <see cref="Dpi"/> divided by <see cref="BaselineDpi"/>, unrounded.
	/// </summary>
	internal double Factor { get; }

	/// <summary>
	///		The scale for a window reporting <paramref name="dpi"/>.
	/// </summary>
	/// <param name="dpi">
	///		The window's DPI.
	///		It must be greater than 0.
	/// </param>
	/// <exception cref="ArgumentOutOfRangeException">
	///		<paramref name="dpi"/> is 0 or negative.
	/// </exception>
	internal static DisplayScale FromDpi(int dpi)
	{
		if (dpi <= 0)
		{
			throw new ArgumentOutOfRangeException(
				nameof(dpi),
				dpi,
				string.Create(
					CultureInfo.InvariantCulture,
					$"A display scale needs a DPI greater than 0, and {dpi} was given."));
		}

		return new DisplayScale(dpi);
	}

	/// <summary>
	///		Converts a physical-pixel measurement to DIU at this scale, unrounded.
	/// </summary>
	/// <param name="pixels">
	///		The measurement in physical pixels, as the driver reported it.
	///		Any value is converted, negatives included.
	/// </param>
	internal double ToDiu(int pixels) =>
		pixels / Factor;

	/// <summary>
	///		Parses the text of a UIA <c>NativeWindowHandle</c> attribute into a window handle.
	/// </summary>
	/// <remarks>
	///		Two spellings are accepted, both read with the invariant culture: a decimal integer with an optional leading <c>-</c>, or <c>0x</c> or <c>0X</c> followed by hexadecimal digits.
	///		No surrounding whitespace is accepted, and the value must not be zero.
	/// </remarks>
	/// <param name="nativeWindowHandle">
	///		The attribute's text, as the driver returned it.
	/// </param>
	/// <exception cref="ArgumentException">
	///		<paramref name="nativeWindowHandle"/> is null, empty, whitespace, not in either accepted spelling, or zero.
	///		The message quotes the text in single quotes, and shows null as <c>(null)</c>.
	/// </exception>
	internal static nint ParseNativeWindowHandle(string? nativeWindowHandle)
	{
		var shown = nativeWindowHandle ?? "(null)";

		long value;
		bool parsed;
		if (nativeWindowHandle is not null
			&& (nativeWindowHandle.StartsWith(
				"0x",
				StringComparison.Ordinal) || nativeWindowHandle.StartsWith(
					"0X",
					StringComparison.Ordinal)))
		{
			parsed = long.TryParse(
				nativeWindowHandle.AsSpan(2),
				NumberStyles.AllowHexSpecifier,
				CultureInfo.InvariantCulture,
				out value);
		}
		else
		{
			parsed = long.TryParse(
				nativeWindowHandle,
				NumberStyles.AllowLeadingSign,
				CultureInfo.InvariantCulture,
				out value);
		}

		if (!parsed)
		{
			throw new ArgumentException(
				$"The NativeWindowHandle '{shown}' is neither a decimal integer nor 0x followed by hexadecimal digits.",
				nameof(nativeWindowHandle));
		}

		if (value == 0)
		{
			throw new ArgumentException(
				$"The NativeWindowHandle '{shown}' is zero, which names no window.",
				nameof(nativeWindowHandle));
		}

		return checked((nint)value);
	}

	/// <summary>
	///		The scale of the window <paramref name="windowHandle"/> names, read with <c>GetDpiForWindow</c>.
	/// </summary>
	/// <param name="windowHandle">
	///		The window's handle.
	/// </param>
	/// <exception cref="InvalidOperationException">
	///		<c>GetDpiForWindow</c> returned 0 for the handle, which it does for a handle that names no window.
	///		The message shows the handle as <c>0x</c> followed by hexadecimal digits.
	/// </exception>
	internal static DisplayScale ForWindow(nint windowHandle)
	{
		var dpi = GetDpiForWindow(windowHandle);
		if (dpi == 0)
		{
			throw new InvalidOperationException(
				string.Create(
					CultureInfo.InvariantCulture,
					$"GetDpiForWindow returned 0 for the window handle 0x{(long)windowHandle:X}, so no display scale can be read for it."));
		}

		return FromDpi(checked((int)dpi));
	}

	[DllImport("user32.dll")]
	private static extern uint GetDpiForWindow(nint hwnd);
}
