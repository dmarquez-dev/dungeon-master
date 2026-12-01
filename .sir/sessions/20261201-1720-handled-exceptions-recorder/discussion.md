# handled-exceptions-recorder

Prove by a test that `MauiHostFixture.HandledExceptions` records an exception raised on the WinUI dispatcher. Without that proof, the two exception-count assertions in `DungeonDetailPageFloorListTests` would still pass on an exception that never gets recorded. Also make the fixture's remark explain why removing `args.Handled = true` left the host up. If no raise path survives the host, bring a fallback to Gate 2 as a decision.

## Context

- Source row: `.sir/backlog.md:26` at `3719f6f`, filed by 2026-09-01-teardown-and-lifetime under "Test coverage and test strength" (source `.dir-sdlc/backlog.md:251`, xref `.dir-sdlc/backlog.md:247`). Its check: deleting the `_handledExceptions.Enqueue(` call turns the new test red.
- Re-measured at `3719f6f` with `grep -n` in the main checkout. Every anchor still stands:
  - `src/DungeonMaster.App.Tests/Hosting/MauiHostFixture.cs:144`: `public IReadOnlyList<Exception> HandledExceptions => [.. _handledExceptions];`
  - `:268-275`: the `app.UnhandledException` handler inside `RunHost`, with the Enqueue at `:270` and `args.Handled = true;` at `:274`
  - `:132-137`: the remark paragraph. It says that on 2026-09-01 nothing was raised, and that removing `args.Handled = true` left all four host tests passing. Lines `:132-134` are the part the row cites.
  - `:115`: `_startupFailure = _handledExceptions.FirstOrDefault();`, the only production read of the queue apart from the `HandledExceptions` property
  - `src/DungeonMaster.App.Tests/Views/DungeonDetailPageFloorListTests.cs:240`/`:256` and `:266`/`:284`: two before/after `HandledExceptions.Count` pairs, asserted equal
- The feasibility risk sits at `src/DungeonMaster.App.Tests/Hosting/MauiHostFixtureTests.cs:78-81`, which reads at `3719f6f`: "The parallelism spike measured (Q5, 3 of 3 runs) that an exception raised from a dispatcher callback fail-fasts the whole test host process and never reaches the recorder, so a non-empty guard here would be a test that cannot pass. contracts/anti-vacuity.md section 4.2." So a naive `Dispatcher.Dispatch(() => throw ...)` may crash the App.Tests run. Any probe has to run in isolation, never inside the full suite, until it is shown to be safe.
- `Invoke<T>` (`MauiHostFixture.cs:164-210`) catches every exception inside the dispatched work and rethrows it on the caller. An exception raised through `Invoke` therefore never reaches `UnhandledException`. The raise path the test needs has to escape that catch.
- Backlog rows passed over at Gate 1: line 25 (the Appium database redirect) changes production startup and the UiTests launcher, and lines 27 and 28 need an Appium server and a live display.

## Decisions

- Track: Standard (Gate 1, user confirmed). Reason: the spec phase has to establish by probe whether a raise path reaches `Application.UnhandledException` without killing the host.
- Branch: `test/handled-exceptions-recorder`, branch type `test`.
- If a path exists: add an App.Tests fact that raises through it and asserts `HandledExceptions` grows by one, with a demonstration that deleting the `_handledExceptions.Enqueue(` call at `MauiHostFixture.cs:270` turns the fact red. Then rewrite the `:132-134` remark so it explains, consistently with the spike's findings, why the host survived without the mask.
- If no path survives the host: do not close the row. Gate 2 offers the fallback as a decision: document the limit in the remark and on the two `DungeonDetailPageFloorListTests` assertions, and keep the row open with what was measured.
- Dispatch models: implementer and reviewer on opus, sir-git on haiku (Gate 1 default, unchanged).
- Closeout: PR mode, gh ready, and no CLAUDE.md or auto-memory override lines from preflight.
