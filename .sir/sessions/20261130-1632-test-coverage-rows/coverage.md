# Coverage

<!-- Definition of done: one row per spec.md item. `Item`, `Covering task`, and
     `Gate 2` are written at Gate 2; `End state` is written at Gate 3. -->

| Item | Covering task | Gate 2 | End state |
|---|---|---|---|
| D1 two-marker type reported through the problem list | T2 (seam: T1) | covered | met: T2 9/9 met, T1 8/8 met |
| D2 `DateTime.Now` source scan with must-fail fixture | T3 | covered | met: T3 12/12 met |
| D3 `ShippedPackKinds` matches `pack.json` | T5 | covered | met: T5 10/10 met |
| D4 last migration `TargetModel` names match the live model by CLR name | T4 | covered | met: T4 9/9 met |
| D5 `ContainsKeyboardFocus` with a focused descendant at depth | T6 | covered | met: T6 10/10 met |
| D6 production behaviour unchanged | T1 (delegation, public surface, 11 existing facts), T2-T6 (byte-identical injected files) | covered | met: T1 8/8 met; byte-identity criteria T2 7, T3 10, T4 7, T5 8, T6 8 all met |
| D7 full solution green, 217 / 1028 / 149 | T6 (each task checks its own count too) | covered | met: T6 criterion 9, reviewer-reproduced, 0 failed, 217 / 1028 / 149 |
| D8 five rows removed from `.sir/backlog.md` at Gate 3 | orchestrator | uncovered: orchestrator's (Gate 2 D3), evidence the five needles below print nothing in the main checkout after the Gate 3 edit | met: after the Gate 3 edit each needle's `grep -c -F` printed 0 in the main checkout (1 each at `6008052`); `git diff -- .sir/backlog.md` shows 5 removed lines and no other change; control row `Call the ValidateHandlerRegistrations self-check` still prints 1 |

<!-- D8 evidence (Gate 2 D3): after the Gate 3 edit, each needle below, run as
     `grep -n -F -- '<needle>' .sir/backlog.md` in the main checkout, prints nothing.
     At 6008052 each printed exactly one line, the row it names:
     - 2026-08-18-make-failure-observable: ApplicationServiceCollectionExtensions.ValidateHandlerRegistrations
     - 2026-08-18-settle-the-data-access-lifetime: that fails on any `DateTime.Now`
     - 2026-09-01-teardown-and-lifetime: Derive `ObjectCatalogueScope.ShippedPackKinds`
     - 2026-09-14-pluralise-entity-namespaces: last EF migration's `TargetModel`
     - 2026-09-16-floor-sidebar-keyboard-route: test for `FloorSidebarItem.ContainsKeyboardFocus`
     The result is recorded in this row's End state. -->

<!-- Contract operations: one row per declared contract operation. `Operation`,
     `Consuming task`, and `Gate 2` are written at Gate 2; `Implementing task`
     and `End state` are written at Gate 3. -->

| Operation | Implementing task | Consuming task | Gate 2 | End state |
|---|---|---|---|---|
| C1 `internal static void ValidateHandlerRegistrations(IServiceProvider, IReadOnlyList<Type>)` | T1 | T2 | covered (predicted: called) | called (test seam): `src/DungeonMaster.Tests/Application/Common/Dispatch/ApplicationServiceRegistrationTests.cs:98`; the only other caller, `DependencyInjection.cs:95`, is T1's own public overload; prediction confirmed, as a test seam |
| C1 `public static void ValidateHandlerRegistrations(IServiceProvider)`, unchanged | T1 | existing tests (`ApplicationServiceRegistrationTests.cs:36`, `:60`); no production caller in `src` | covered (predicted: called) | not called: `git grep -n -w ValidateHandlerRegistrations test/test-coverage-rows -- src` finds only test callers (`:36`, `:60`, both at base `6008052`) and a doc comment; control `MarkerViolationFor` found its caller `DependencyInjection.cs:133`; prediction refuted; unchanged from base, and the App-section backlog row 2026-08-18-make-failure-observable is the work that adds a startup caller |
