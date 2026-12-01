# handled-exceptions-recorder

Prove by a test that `MauiHostFixture.HandledExceptions` records an exception raised on the WinUI dispatcher, and make the fixture's remarks say truthfully when the `args.Handled = true` mask matters.

## Context

`MauiHostFixture` (`src/DungeonMaster.App.Tests/Hosting/MauiHostFixture.cs` at `3719f6f`) records every exception its `Application.UnhandledException` handler marks handled (`:268-275`, Enqueue at `:270-272`, mask at `:274`) and exposes them as `HandledExceptions` (`:144`). Nothing has ever shown that recorder fire, yet `DungeonDetailPageFloorListTests` asserts its count is unchanged across two facts (`:240`/`:256`, `:266`/`:284`). If the recorder never received anything, those assertions would also pass on an exception that is never recorded. The remark at `:131-137` says the 2026-09-01 run raised nothing and that removing the mask left the host tests passing, and it calls the mask a safety net "rather than as something observed to be load-bearing". `MauiHostFixtureTests.cs:66-86` says the recorder is empty in a healthy run and that a non-empty guard "would be a test that cannot pass", citing the parallelism spike's Q5 (a raw `Dispatcher.Dispatch` throw fail-fasts the host, 3 of 3).

This session's spec-phase probe (`probe.md` in this session directory) measured a raise path that survives the host, a `Microsoft.UI.Xaml.DispatcherTimer` Tick handler that throws:

- The exception was recorded and the host stayed up, 3 of 3 runs alone and 2 of 2 inside the full App.Tests run (150/150).
- With the Enqueue deleted, the probe failed and the host stayed up.
- With `args.Handled = true` deleted, the host crashed.
- An `async void` continuation also crashed the host, like `Dispatcher.Dispatch`.

So the path exists, and the discussion's fallback (document the limit and keep the row open) is not needed.

The work closes the backlog row filed by 2026-09-01-teardown-and-lifetime, "Show by a test that `MauiHostFixture.HandledExceptions` ... records an exception raised on the WinUI dispatcher".

## Definition of done

1. A new fact, `HandledExceptionsRecorderTests.AThrowingDispatcherTimerTickIsRecordedAsHandledAndTheHostStillServesInvoke` in `src/DungeonMaster.App.Tests/Hosting/`, joins the MauiHost collection. Inside `host.Invoke` it arms a `Microsoft.UI.Xaml.DispatcherTimer` whose Tick stops the timer and throws an `InvalidOperationException` carrying a unique marker. It waits with a bound (no sleep) until the recorder has grown, then asserts:
   - `HandledExceptions` grew by exactly one;
   - the new entry is exactly that type and its message contains the marker;
   - the host still serves `Invoke`.

   It passes three separate filtered runs.
2. Deleting the `_handledExceptions.Enqueue(` statement turns that fact red while the host stays up (no `Test host process crashed`). This is demonstrated by injection, revert and rebuild, with the file's sha256 equal before the injection and after the revert.
3. `dotnet build src/DungeonMaster.sln` reports 0 Warning(s) and 0 Error(s). `dotnet test src/DungeonMaster.sln --no-build` passes App.Tests 150 of 150, App.UnitTests 217 of 217 and DungeonMaster.Tests 1047 of 1047 with no host crash, and both `DungeonDetailPageFloorListTests` Chevron count facts still pass.
4. The `HandledExceptions` remark paragraph in `MauiHostFixture.cs` makes four points:
   - the 2026-09-01 run raised nothing, so the mask was never exercised, and that is why removing it then left the host tests passing;
   - the mask is load-bearing once an exception reaches the handler, because without it the new fact's raise crashes the host (re-measured by a second injection);
   - a DispatcherQueue-posted raise (`Dispatcher.Dispatch`, an `async void` continuation) fail-fasts the process and never reaches the handler;
   - the new fact is the proof that the recorder fires.

   No other line of the fixture changes.
5. `MauiHostFixtureTests.AnyExceptionTheHostRecordedAsHandledCarriesATypeAndAMessage` keeps its body. Its DisplayName, summary and remarks change:
   - they no longer call an empty recorder the healthy state;
   - they no longer say the host survives startup only because of the mask;
   - they no longer say a non-empty guard cannot pass;
   - they say why the fact still asserts nothing about non-emptiness (that would depend on another fact's leftovers).
6. No source line this session adds carries a `.sir/` or `.dir-sdlc/` path.
7. At Gate 3 the backlog row filed by 2026-09-01-teardown-and-lifetime that opens "Show by a test that `MauiHostFixture.HandledExceptions`" is removed from `.sir/backlog.md` as done. No other backlog row is removed by this item.

## Scope

Two serial `sir-test-engineer` tasks:

- **T1** owns the new `HandledExceptionsRecorderTests.cs` and `MauiHostFixture.cs`. It covers items 1-4 and 6, plus both injections.
- **T2** owns `MauiHostFixtureTests.cs`, covering items 5 and 6.

Item 7 is the orchestrator's, at Gate 3.

### Not in scope

- `DungeonDetailPageFloorListTests.cs` is not changed. The recorder is now proven, so its count assertions need no caveat. No task owns that file, so no task commit can carry a change to it.
- Any production code under `src/DungeonMaster.App` or elsewhere. No task owns a production file.
- A test that raises through `Dispatcher.Dispatch` or `async void`. Both fail-fast the test host (probe.md; spike Q5), so a test of them could not pass.
- The other three "Test coverage and test strength" backlog rows: the Appium database redirect, the Appium DIU size ratchets, and the drag-handle ratchet run.

## Assumptions

| Question | Answer | Rung | Evidence |
|---|---|---|---|
| Does any raise path reach the recorder without killing the host? | Yes: a `Microsoft.UI.Xaml.DispatcherTimer` Tick handler that throws. It was recorded with the host up, 3 of 3 runs alone and 2 of 2 in the full App.Tests run. | 1 | `probe.md` results table (this session) |
| Which raise paths must the new fact avoid? | `Dispatcher.Dispatch` and `async void` continuations, because both fail-fast the test host. | 1 | `probe.md` finding 2; `.dir-sdlc/sessions/2026-09-02-app-sub-suite-rebuild/spike-parallelism-report.md:315-348` |
| Is the `args.Handled = true` mask load-bearing? | Yes, whenever an exception reaches the handler. Without it the timer raise crashed the host. 2026-09-01 survived only because nothing was raised. | 1 | `probe.md` results, the `args.Handled` row; `MauiHostFixture.cs:132-134` at `3719f6f` |
| Can T1 and T2 build or test concurrently? | No. They share one worktree's App.Tests `bin/`/`obj/` and one WinUI host per testhost, so T2 depends on T1 and the run is serial. | 1 | lessons.md:74-75 (bin lock failing the solution build); architect's report |
| Should the type-and-message fact gain a non-empty guard, or change only its wording? | Wording only. A non-empty guard would pass only when the recorder fact ran earlier in the shared collection. That is a dependence on another test's leftovers, and the new fact already proves the recorder fires. | 4 | composed `disciplines/test.md`, Isolation: "A test depending on another's leftovers fails alone" |
| Does any source fix the order of facts within the App.Tests collection? | No. The only `CollectionBehavior` in `src` is in the UiTests project, and no orderer exists, so no remark may claim the recorder always holds the deliberate raise. | 1 | `grep` for `TestCaseOrderer\|TestCollectionOrderer\|CollectionBehavior` over the worktree's `src` prints only `src/DungeonMaster.App.UiTests/AssemblyInfo.cs:14` |
| How does the fact wait for the asynchronous Tick? | A bounded condition wait (for example `SpinWait.SpinUntil`, at most 30 s), not a TaskCompletionSource. A signal set inside the Tick handler would fire before the handler's Enqueue runs. | 4 | judgment (architect); composed `disciplines/test.md`, Determinism |
| Is `MauiHostFixtureTests.cs:66`'s "survives startup only because" claim in scope? | Yes. It falls within item 5's span, and the 2026-09-01 measurement contradicts it. | 1 | `MauiHostFixture.cs:132-134` and `MauiHostFixtureTests.cs:66` at `3719f6f` |
| How do remarks cite the spikes? | By short file name, the house style (`spike-host-report.md` at `MauiHostFixture.cs:17`, `:128`). Session paths are never used in source. | 1 | `.sir/lessons.md:46` |
| Where does the worktree live? | `C:/dm-wt/20261201-1720-handled-exceptions-recorder`, from the configured root. | 1 | `.sir/config.json` `git.worktreeRoot` |

## Contracts

None. The only thing T2 takes from T1 is the new class and method name, which the manifest's criteria fix verbatim. No operation crosses a task boundary.

## Open questions

None.
