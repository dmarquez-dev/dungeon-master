namespace DungeonMaster.App.Services.Platform;

/// <summary>
///		Sets the mouse cursor shown over the map canvas.
/// </summary>
/// <remarks>
///		<para>
///		This is a compile-time seam, not a dependency-injected service: nothing is registered in <c>MauiProgram.cs</c> and nothing is resolved at run time.
///		Three files supply the implementing declaration, and each target framework compiles exactly one of them.
///		<c>PlatformCanvasCursor.Windows.cs</c> under <c>Platforms/Windows</c> and <c>PlatformCanvasCursor.MacCatalyst.cs</c> under <c>Platforms/MacCatalyst</c> are selected by the MAUI single-project convention, which compiles each per-platform folder only for its own target framework.
///		<c>PlatformCanvasCursor.Unsupported.cs</c> beside this file is selected by its own <c>#if !WINDOWS &amp;&amp; !MACCATALYST</c> guard, so it supplies a no-op body for every target framework that is neither Windows nor MacCatalyst, which today is the plain <c>net10.0</c>.
///		</para>
///		<para>
///		The seam is an extended partial method because a target framework that compiles no implementing declaration of it fails with <c>CS8795</c> rather than silently doing nothing, which is the point of the pattern.
///		Because of that guard, a newly added target framework that is neither Windows nor MacCatalyst compiles the no-op body of <c>PlatformCanvasCursor.Unsupported.cs</c>, and the tripwire instead catches a target framework that loses its implementing declaration.
///		</para>
/// </remarks>
internal static partial class PlatformCanvasCursor
{
	/// <summary>
	///		Applies <paramref name="shape"/> to the cursor over <paramref name="platformView"/>.
	/// </summary>
	/// <param name="platformView">
	///		The canvas's native view, as handed over by <c>Handler?.PlatformView</c>. May be null
	///		while the handler has not been created, and may be a type the platform does not
	///		recognise; either case leaves the cursor alone.
	/// </param>
	/// <param name="shape">
	///		The shape the active tool implies.
	/// </param>
	internal static partial void SetShape(object? platformView, CanvasCursorShape shape);
}
