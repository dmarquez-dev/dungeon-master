namespace DungeonMaster.App.Tests.Hosting;

/// <summary>
///		Proves that <see cref="MauiHostFixture.HandledExceptions"/> records an exception raised on
///		the WinUI dispatcher, and that the host keeps serving work after it.
/// </summary>
/// <remarks>
///		<para>
///			The raise comes from a <c>Microsoft.UI.Xaml.DispatcherTimer</c> <c>Tick</c> handler,
///			because that path reaches <c>Application.UnhandledException</c>. A raise from a
///			DispatcherQueue-posted callback - <c>Dispatcher.Dispatch</c> or an <c>async void</c>
///			continuation - fail-fasts the test host instead and never reaches the recorder
///			(spike-parallelism-report.md, Q5, for <c>Dispatcher.Dispatch</c>; measured on
///			2026-12-01 for the <c>async void</c> case).
///		</para>
///		<para>
///			The recorder is shared by the whole collection, so the fact compares counts taken before
///			and after its own raise rather than asserting the recorder was empty.
///		</para>
/// </remarks>
[Collection(MauiHostCollection.Name)]
public sealed class HandledExceptionsRecorderTests(MauiHostFixture host)
{
	/// <summary>
	///		How long the fact waits for its exception to be recorded before failing. Wall-clock only
	///		as a failure bound: the wait ends as soon as the recorder grows.
	/// </summary>
	private static readonly TimeSpan RecordedTimeout = TimeSpan.FromSeconds(30);

	/// <summary>
	///		An exception thrown from a <c>Microsoft.UI.Xaml.DispatcherTimer</c> <c>Tick</c> handler is
	///		recorded in <see cref="MauiHostFixture.HandledExceptions"/> exactly once, as the exception
	///		that was thrown, and the host still runs work dispatched through
	///		<see cref="MauiHostFixture.Invoke{T}(Func{T})"/> afterwards. Deleting the fixture's
	///		<c>Enqueue</c> turns this fact red; deleting its <c>args.Handled = true</c> crashes the
	///		test host.
	/// </summary>
	[Fact]
	public void AThrowingDispatcherTimerTickIsRecordedAsHandledAndTheHostStillServesInvoke()
	{
		var marker = FormattableString.Invariant($"handled-exceptions-recorder-{Guid.NewGuid():N}");
		var before = host.HandledExceptions.Count;

		Microsoft.UI.Xaml.DispatcherTimer? timer = null;

		try
		{
			// The timer is armed on the dispatcher thread and the wait happens off it: the Tick
			// cannot run while its own thread is blocked waiting for the recorder.
			host.Invoke(() =>
			{
				var created = new Microsoft.UI.Xaml.DispatcherTimer
				{
					Interval = TimeSpan.FromMilliseconds(1),
				};

				timer = created;

				created.Tick += (_, _) =>
				{
					created.Stop();

					throw new System.InvalidOperationException(marker);
				};

				created.Start();
			});

			var recorded = SpinWait.SpinUntil(
				() => host.HandledExceptions.Count > before,
				RecordedTimeout);

			Assert.True(recorded, $"No exception was recorded within {RecordedTimeout}.");

			var handled = host.HandledExceptions;

			Assert.Equal(before + 1, handled.Count);

			var exception = Assert.IsType<System.InvalidOperationException>(handled[before]);

			Assert.Contains(marker, exception.Message, StringComparison.Ordinal);

			Assert.True(host.Invoke(() => new ContentPage() is not null));
		}
		finally
		{
			if (timer is not null)
			{
				host.Invoke(timer.Stop);
			}
		}
	}
}
