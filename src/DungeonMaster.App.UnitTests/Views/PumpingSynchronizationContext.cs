namespace DungeonMaster.App.UnitTests.Views;

/// <summary>
///		A single-threaded synchronization context that queues every posted callback until a test pumps it, and records what a pumped callback throws instead of letting it escape.
/// </summary>
/// <remarks>
///		<para>
///		An <c>async void</c> method captures the current context when it starts, resumes its awaits on it, and hands any exception that escapes its body to that context's <see cref="Post"/>.
///		Installed while a page's <c>async void</c> lifecycle override is invoked, this context therefore runs the override's continuations when the test pumps it, and turns an escaping exception into an entry in <see cref="Escaped"/> rather than an unhandled exception that would end the test process.
///		</para>
///		<para>
///		It also counts the operations an <c>async void</c> method reports, so a test can read that the override has run to its end.
///		</para>
/// </remarks>
internal sealed class PumpingSynchronizationContext : SynchronizationContext
{
	private readonly Queue<(SendOrPostCallback Callback, object? State)> _posted = new();
	private readonly List<Exception> _escaped = [];
	private int _outstandingOperations;

	/// <summary>
	///		Gets every exception a pumped callback threw, in the order the callbacks ran.
	///		An exception escaping an <c>async void</c> method arrives here, because the method posts it to this context to be rethrown.
	/// </summary>
	public IReadOnlyList<Exception> Escaped =>
		_escaped;

	/// <summary>
	///		Gets the number of <c>async void</c> operations that started on this context and have not yet completed.
	/// </summary>
	public int OutstandingOperations =>
		_outstandingOperations;

	/// <summary>
	///		Queues <paramref name="d"/> to run on the next <see cref="Pump"/>.
	/// </summary>
	/// <param name="d">
	///		The callback to queue.
	/// </param>
	/// <param name="state">
	///		The object passed to the callback.
	/// </param>
	public override void Post(
		SendOrPostCallback d,
		object? state)
	{
		ArgumentNullException.ThrowIfNull(d);

		_posted.Enqueue((d, state));
	}

	/// <summary>
	///		Runs <paramref name="d"/> at once, on the calling thread.
	/// </summary>
	/// <param name="d">
	///		The callback to run.
	/// </param>
	/// <param name="state">
	///		The object passed to the callback.
	/// </param>
	public override void Send(
		SendOrPostCallback d,
		object? state)
	{
		ArgumentNullException.ThrowIfNull(d);

		d(state);
	}

	/// <summary>
	///		Records that an <c>async void</c> operation started on this context.
	/// </summary>
	public override void OperationStarted() =>
		_outstandingOperations++;

	/// <summary>
	///		Records that an <c>async void</c> operation started on this context has completed.
	/// </summary>
	public override void OperationCompleted() =>
		_outstandingOperations--;

	/// <summary>
	///		Runs <paramref name="action"/> with this context installed as the current one, and restores the previous context afterwards.
	/// </summary>
	/// <param name="action">
	///		The work to run, for example the invocation of a page's lifecycle override.
	/// </param>
	public void RunInside(Action action)
	{
		ArgumentNullException.ThrowIfNull(action);

		var previous = Current;
		SetSynchronizationContext(this);

		try
		{
			action();
		}
		finally
		{
			SetSynchronizationContext(previous);
		}
	}

	/// <summary>
	///		Runs every queued callback, including any a running callback queues, with this context installed, and records what each one throws in <see cref="Escaped"/>.
	/// </summary>
	public void Pump() =>
		RunInside(() =>
		{
			while (_posted.TryDequeue(out var posted))
			{
				try
				{
					posted.Callback(posted.State);
				}
				catch (Exception exception)
				{
					_escaped.Add(exception);
				}
			}
		});
}
