# Test coverage rows

Close five in-process test-coverage rows from `.sir/backlog.md`'s `## Test coverage and test strength` heading, each with a new test that is shown red by an injected defect and green after the revert.

## Context

All five rows were re-measured open at `6008052` (main at session start). Each row describes a guarantee that no test checks today:

- **Row 2026-08-18-make-failure-observable**: `ValidateHandlerRegistrations` reports a type that implements two request markers through its problem list (`problems.Add(markerViolation);`, `DependencyInjection.cs:114`). The existing tests call `MarkerViolationFor` around that statement, never through it. The scan is the private `ScannedTypes` (`:137`), so a test needs a seam.
- **Row 2026-08-18-settle-the-data-access-lifetime**: `docs/persistence-contract.md:51` says nothing may introduce `DateTime.Now`, and no test enforces it. There are 0 sites at `6008052`.
- **Row 2026-09-01-teardown-and-lifetime**: `ObjectCatalogueScope.ShippedPackKinds` is a hand-kept 29-entry literal (`FakeAssetSource.cs:140-168`). Adding a kind to `pack.json` would silently narrow the disposal tests.
- **Row 2026-09-14-pluralise-entity-namespaces**: `has-pending-model-changes` pairs entity types by table, so it cannot see a consistent namespace rename in a migration's type-name strings. `.sir/lessons.md` still asks for a hand re-check of those strings because of it.
- **Row 2026-09-16-floor-sidebar-keyboard-route**: `FloorSidebarItem.ContainsKeyboardFocus` (`FloorSidebarItem.xaml.cs:190`) gates the whole keyboard reorder route, and App.Tests has no test of it.

## Definition of done

- [ ] D1. A `DungeonMaster.Tests` fact drives `ValidateHandlerRegistrations` with a two-marker type through an internal overload. The fact asserts that the thrown message carries `MarkerViolationFor`'s exact string, and it goes red when `problems.Add(markerViolation);` is deleted.
- [ ] D2. A `DungeonMaster.Tests` source scan fails on any `DateTime.Now` in the `src` C# files (bin and obj excluded, its own file excluded). It reports a must-fail inline fixture, stays silent on a `DateTime.UtcNow` near miss, and proves it read a non-empty population. It goes red when `Entity.cs:33` is changed to `DateTime.Now`.
- [ ] D3. An `App.Tests` fact compares `ShippedPackKinds` with the shipped `pack.json`'s kinds as multisets. It goes red when a kind is added to either side. The literal stays.
- [ ] D4. A `DungeonMaster.Tests` fact compares the last migration's `TargetModel` entity-type names with `context.Model.GetEntityTypes()` CLR names. An owned type is read after `#`. The fact goes red on a consistent namespace rename in the latest designer.
- [ ] D5. `App.Tests` facts show that `ContainsKeyboardFocus` is false with no focus and true for a focused descendant at least 2 visual levels down. Focus is set through the public `VisualElement.IsFocusedPropertyKey`, with no reflection. The facts go red when the walk's recursion is removed.
- [ ] D6. Production behaviour is unchanged. The only production edit is C1's internal overload, and the public method delegates to it. Every other file a task injects into ends byte-identical to its startRef.
- [ ] D7. After the last task, `dotnet build src/DungeonMaster.sln` reports 0 warnings and 0 errors. `dotnet test src/DungeonMaster.sln --no-build` reports 0 failed with 217 / 1028 / 149 tests passed (App.UnitTests / Tests / App.Tests), which is 9 new facts.
- [ ] D8. At Gate 3 the five rows are removed from `.sir/backlog.md` and nothing else in that heading changes. Each row's needle, listed in `coverage.md`, prints nothing afterwards.

## Scope

Six tasks run in one serial chain: T1 adds the seam, then T2 through T6 add one row's test each. Tests and one internal overload are the only changes. The other files are edited only temporarily, for the injections.

### Not in scope

- The other rows under the heading, which were passed over at Gate 1. Row 2026-09-08 (the Appium database redirect) and row 2026-09-02 (the dispatcher exception) are out. So are the two Appium-only rows and the `RepoPaths` shared-reader row.
- Comparing `AppDbContextModelSnapshot` or the three older designers. Row 2026-09-14 names the last migration's `TargetModel` only (see Gate 2 D2).
- Deriving `ShippedPackKinds` from `pack.json` (Gate 1).

## Assumptions

| Question | Answer | Rung | Evidence |
|---|---|---|---|
| Can two tasks build at once in one worktree? | No. All tasks run in one chain, T1 to T6. | repo | Both test projects build the shared Domain, Application and Infrastructure `obj/` and `bin/` directories. `.sir/lessons.md` records file-lock build failures (MSB3021/MSB3027). |
| Why does row 2026-08-18-make-failure-observable take two tasks? | T1 adds the C1 overload and T2 consumes it, so the contract operation has a consumer in another task. | judgment | `sir-contracts`: a contract holds operations another task calls. |
| What does a `TargetModel` entity type's CLR name mean? | Every `TargetModel` type is a property bag, so its name is the designated CLR name. For an owned type, the designated name is the part after the last `#`. | repo | The architect ran an EF 10.0.11 probe on the built DLLs: 5 types, among them `...PlacedObject.Position#DungeonMaster.Domain.ValueObjects.CanvasPoint`. The live model has 5 CLR names. |
| Is `VisualElement.IsFocusedPropertyKey` public? | Yes. | repo | A scratch compile of `descendant.SetValue(VisualElement.IsFocusedPropertyKey, true)` against Maui.Controls 10.0.41 succeeded. A misspelled member failed with CS0117. |
| Does `pack.json` reach the App.Tests output? | Yes, at `bin/Debug/net10.0-windows10.0.19041.0/packs/2_Minute_Tabletop/pack.json`. A rebuild after an edit is expected to re-copy it; T5 escalates if it does not. | repo + judgment | `ls` of the output at `6008052` after the probe build. |
| Which files does the `DateTime.Now` scan read? | Filesystem `*.cs` under `src`, excluding bin and obj, minus the test's own file. In a clean tree this equals the tracked set. | repo | `find` printed 393 and `git ls-files 'src/*.cs' \| wc -l` printed 393 at `6008052`. |
| How does the scan prove it read files? | It asserts the exclusion removed exactly one path and the population is non-empty, and it runs a positive control: `DateTime.UtcNow` must be found in `Entity.cs`. | judgment | Backlog row 2026-09-28 (the `RepoPaths` row) and `.sir/lessons.md` on scanning tests. The test follows the inline-fixture pattern of `SyncOverAsyncIsAbsentTests`. |
| Do the injections compile cleanly? | They are planned as deletions or same-shape replacements. None was compiled at Gate 2, so a build error is escalated and is never counted as red. | repo | `TreatWarningsAsErrors`; `.editorconfig:64` (IDE0055). |
| What does each task's full-solution count start from? | Its own startRef, using the predecessors' stated deltas: Tests 1023 → 1024 (T2) → 1027 (T3) → 1028 (T4); App.Tests 146 → 147 (T5) → 149 (T6). | repo | The probe at `6008052` recorded 217 / 1023 / 146. |

## Contracts

- [C1 — handler-registration validation seam](contracts/C1-validation-seam.md)

## Open questions

None.
