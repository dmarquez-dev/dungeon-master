# Raise-path probe (spec phase, 2026-12-01)

Run by the orchestrator in the worktree `C:/dm-wt/20261201-1720-handled-exceptions-recorder` at `3719f6f`, before any task. The probe file was temporary (`src/DungeonMaster.App.Tests/Hosting/SirRaisePathProbe.cs`, deleted afterwards; `git status --porcelain` empty). Every injection into `MauiHostFixture.cs` was reverted, and the file's sha256 after the revert, `7581a9afbe095fe1fbefbc622454b27057a8b3063e2122e987b4f4d4855a0e9d`, equals its sha256 before the first injection.

## The probe

Each fact armed a raise inside `host.Invoke`, outside `Invoke`'s own try/catch because the throw happens later, on a later dispatcher turn. It then polled `host.HandledExceptions.Count` for up to 10 s, proved the host still alive with `host.Invoke(() => new ContentPage() is not null)`, and asserted that an exception whose message contains a GUID marker was recorded.

- **timer**: `new Microsoft.UI.Xaml.DispatcherTimer { Interval = TimeSpan.FromMilliseconds(1) }`. Its `Tick` handler calls `timer.Stop()` and then throws `InvalidOperationException(marker)`.
- **asyncvoid**: an `async void` method that runs `await Task.Yield();` and then throws `InvalidOperationException(marker)`.

Each fact was run alone with `dotnet test src/DungeonMaster.App.Tests/DungeonMaster.App.Tests.csproj --no-build --filter "FullyQualifiedName~SirRaisePathProbe.<fact>" --logger "console;verbosity=detailed"`.

## Results

| Run | Fixture state | Observed |
|---|---|---|
| timer, x3 | as at `3719f6f` | `PROBE timer: before=0 after=1 alive=True`, `Passed: 1`, all 3 runs. The recorded exception is `System.InvalidOperationException` and its message is the marker. |
| asyncvoid, x1 | as at `3719f6f` | `The active test run was aborted. Reason: Test host process crashed : Unhandled exception. System.InvalidOperationException: sir-probe-asyncvoid-...` |
| timer | `_handledExceptions.Enqueue(...)` statement (`MauiHostFixture.cs:270-272`) deleted, `args.Handled = true` kept | `Assert.Contains() Failure: Filter not matched in collection`, `PROBE timer: before=0 after=0 alive=True`, `Failed: 1`. Red, and the host stays up. |
| timer | `args.Handled = true;` (`:274`) deleted, Enqueue kept | `The active test run was aborted. Reason: Test host process crashed` |
| full App.Tests, x2 | as at `3719f6f`, with the async-void fact excluded (`--filter "FullyQualifiedName!~ProbeAsyncVoid"`) | `Total tests: 150`, `Passed: 150`, both runs. `PROBE timer: before=0 after=1 alive=True`. `MauiHostFixtureTests`' type-and-message fact logged `Handled exception count: 1`. |

## What it establishes

1. A raise path that survives the host exists: a XAML `Microsoft.UI.Xaml.DispatcherTimer` `Tick` handler. Its exception reaches `Application.UnhandledException`, the fixture records it, and the host stays up.
2. Raises from a DispatcherQueue-posted callback do not survive. That covers the spike's `Dispatcher.Dispatch` (Q5, `.dir-sdlc/sessions/2026-09-02-app-sub-suite-rebuild/spike-parallelism-report.md:315-348`) and the `async void` continuation measured here. Both fail-fast the process.
3. The `args.Handled = true` mask is load-bearing whenever an exception reaches the handler, because without it the timer raise crashes the host. The 2026-09-01 measurement left all four host tests passing without the mask only because nothing was raised in that run (`MauiHostFixture.cs:132-134`).
4. Deleting the Enqueue turns a recorder test red without killing the host. That is the backlog row's check (`.sir/backlog.md:26`).
5. The recorder is shared and cumulative across the collection. Once a fact raises deliberately, `HandledExceptions` is no longer empty for the facts that run after it. `MauiHostFixtureTests.AnyExceptionTheHostRecordedAsHandledCarriesATypeAndAMessage` then iterates and asserts, so its display name ("inert while the recorder is empty, which is the healthy state") and its remark (`MauiHostFixtureTests.cs:78-81`, "a non-empty guard here would be a test that cannot pass") no longer describe the suite. `DungeonDetailPageFloorListTests` compares counts taken before and after each fact, so it is unaffected as long as the raising fact waits until its exception is recorded before it returns.
