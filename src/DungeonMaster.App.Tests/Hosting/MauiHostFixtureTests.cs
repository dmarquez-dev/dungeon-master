using DungeonMaster.App.Controls;
using DungeonMaster.App.Views;

using Xunit.Abstractions;

namespace DungeonMaster.App.Tests.Hosting;

/// <summary>
///		Proves the application host is genuinely up, by behaviour rather than by inspection. Every
///		assertion here is something that fails without a started WinUI application: anything
///		deriving from <c>Microsoft.Maui.Controls.Element</c> cannot be constructed without one, and
///		a XAML <c>StaticResource</c> lookup needs the application's merged resource dictionaries
///		(spike-host-report.md, sections 2b, 2c and 3).
/// </summary>
[Collection(MauiHostCollection.Name)]
public sealed class MauiHostFixtureTests(MauiHostFixture host, ITestOutputHelper output)
{
	/// <summary>
	///		<see cref="DmCard"/> is a <c>ContentView</c> whose XAML resolves <c>StaticResource</c>
	///		keys from the application's resources, so constructing one exercises both the
	///		<c>Element</c> type initializer and the loaded resource dictionaries. Without the host
	///		this throws <c>TypeInitializationException</c>; with the host but without the
	///		application's resources it throws <c>XamlParseException: StaticResource not found for
	///		key DmStrokeHairline</c>.
	/// </summary>
	[Fact]
	public void ConstructingADmCardUnderTheHostReturnsANonNullContentView()
	{
		DmCard? card = null;

		host.Invoke(() => card = new DmCard());

		Assert.NotNull(card);
	}

	/// <summary>
	///		A bare <c>ContentPage</c> is the simplest <c>Element</c> subclass in the tree the pages
	///		are built from; it constructs only under a started application.
	/// </summary>
	[Fact]
	public void ConstructingAContentPageUnderTheHostReturnsANonNullPage()
	{
		ContentPage? page = null;

		host.Invoke(() => page = new ContentPage());

		Assert.NotNull(page);
	}

	/// <summary>
	///		The host is the real application entry point, so its DI container is the real one and
	///		<see cref="DungeonDetailPage"/> - a registered transient - resolves from it. The
	///		resolution happens inside <c>Invoke</c> because the resolved page is an <c>Element</c>.
	/// </summary>
	[Fact]
	public void ResolvingDungeonDetailPageFromTheHostContainerReturnsANonNullPage()
	{
		DungeonDetailPage? page = null;

		host.Invoke(() => page = host.Resolve<DungeonDetailPage>());

		Assert.NotNull(page);
	}

	/// <summary>
	///		Any exception the fixture recorded as marked handled on the WinUI dispatcher carries a
	///		type and a message. Whatever the recorder holds is written to the test output, with its
	///		type and its message, so a startup regression is diagnosable instead of silent.
	/// </summary>
	/// <remarks>
	///		<para>
	///			The old name - <c>EveryExceptionTheHostMarksHandledIsRecordedWithATypeAndAMessage</c> -
	///			promised a guarantee this test does not give. Its assertions sit inside a loop over
	///			whatever <c>HandledExceptions</c> holds when this fact runs. The recorder is shared by
	///			the whole collection and cumulative, so it includes the deliberate raise of
	///			<see cref="HandledExceptionsRecorderTests.AThrowingDispatcherTimerTickIsRecordedAsHandledAndTheHostStillServesInvoke"/>
	///			whenever that fact ran earlier in the collection. The order of facts within the
	///			collection is not fixed, so the recorder can also be empty here, and then the loop
	///			executes no assertion at all. The name states only the conditional claim it can
	///			establish.
	///		</para>
	///		<para>
	///			It deliberately does NOT assert the recorder is non-empty. Such a guard would pass
	///			only when <see cref="HandledExceptionsRecorderTests"/> happened to run earlier in the
	///			shared collection, so it would depend on another test's leftovers; that fact proves
	///			the recorder fires instead. The parallelism spike measured (Q5, 3 of 3 runs) that an
	///			exception raised from a DispatcherQueue-posted callback (<c>Dispatcher.Dispatch</c>)
	///			fail-fasts the whole test host process and never reaches the recorder; that finding
	///			is confined to such callbacks, and a <c>Microsoft.UI.Xaml.DispatcherTimer</c>
	///			<c>Tick</c> raise does reach the recorder. contracts/anti-vacuity.md section 4.2.
	///		</para>
	/// </remarks>
	[Fact(DisplayName =
		"Any exception the host recorded as handled carries a type and a message "
		+ "(inert while the recorder is empty)")]
	public void AnyExceptionTheHostRecordedAsHandledCarriesATypeAndAMessage()
	{
		var handled = host.HandledExceptions;

		foreach (var exception in handled)
		{
			output.WriteLine(
				FormattableString.Invariant(
					$"Handled on the WinUI dispatcher: {exception.GetType().FullName}: {exception.Message}"));

			Assert.False(string.IsNullOrWhiteSpace(exception.GetType().FullName));
			Assert.False(string.IsNullOrWhiteSpace(exception.Message));
		}

		output.WriteLine(
			FormattableString.Invariant($"Handled exception count: {handled.Count}"));
	}
}
