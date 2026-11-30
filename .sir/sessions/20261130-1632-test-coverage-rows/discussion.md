# Test coverage rows

Close five in-process test-coverage rows from the `## Test coverage and test strength` heading of `.sir/backlog.md`, each re-measured open at `6008052` (main at session start, after `preflight`).

## Context

- PR mode, `gh` ready; `preflight` printed no `CLAUDE.md` override (`claudeMd: []`).
- The five rows, by their line in `.sir/backlog.md` at `6008052`, and what was measured in the discuss phase:
  1. `:25` (2026-08-18-make-failure-observable) — `problems.Add(markerViolation);` is at `src/DungeonMaster.Application/DependencyInjection.cs:114`, the private `ScannedTypes` at `:137`, `internal static string? MarkerViolationFor` at `:148`; `src/DungeonMaster.Application/AssemblyInfo.cs:3` grants `InternalsVisibleTo("DungeonMaster.Tests")`. Existing tests: `src/DungeonMaster.Tests/Application/Common/Dispatch/ApplicationServiceRegistrationTests.cs:29`, `:46`, `:73`, `:88`; none drives a two-marker type through `ValidateHandlerRegistrations`' problem list.
  2. `:26` (2026-08-18-settle-the-data-access-lifetime) — `git grep -n "DateTime\.Now" -- "src/*.cs"` prints nothing at `6008052`; control `git grep -c "DateTime\.UtcNow" -- "src/*.cs"` prints 4 files (`MauiHostFixture.cs`, `Entity.cs`, `GetDungeonDetailQueryHandlerTests.cs`, `GetDungeonsQueryHandlerTests.cs`). The rule is `docs/persistence-contract.md:51` (per the row, not re-read here).
  3. `:29` (2026-09-01-teardown-and-lifetime) — `ObjectCatalogueScope.ShippedPackKinds` is declared in `src/DungeonMaster.App.Tests/Graphics/FakeAssetSource.cs:138`, its literal at `:140-168` (29 entries, one per line); the manifest is `src/DungeonMaster.App/Resources/Raw/packs/2_Minute_Tabletop/pack.json`. Consumers: `FloorMapDrawableDisposalTests.cs:39`, `:145`, `:231`, `:235`, `:282`.
  4. `:31` (2026-09-14-pluralise-entity-namespaces) — migrations' `BuildTargetModel` overrides are in the four `*.Designer.cs` files under `src/DungeonMaster.Infrastructure/Migrations/`, the latest `20261105195218_RenameObjectRotationClockwiseMembers.Designer.cs:18`; `git grep GetEntityTypes` finds no test use at `6008052`. Lesson `.sir/lessons.md:83` (65 type-name strings, hand re-verification) is what this test retires.
  5. `:32` (2026-09-16-floor-sidebar-keyboard-route) — `public bool ContainsKeyboardFocus => HasFocusedDescendant(this);` at `src/DungeonMaster.App/Controls/FloorSidebarItem/FloorSidebarItem.xaml.cs:190`, the walk described at `:348`; no App.Tests test names it at `6008052` (the hits are doc comments in `DungeonMaster.Tests`).
- Passed over at Gate 1: `:27` (Appium database redirect, a production launch change), `:28` (MauiHostFixture dispatcher exceptions, needs the 6b-i spike re-run), `:30` and `:33` (Appium-only, outside `src/DungeonMaster.sln`), `:34` (RepoPaths shared reader, a refactor across several scanning tests).

## Decisions

- Track Standard, branch `test/test-coverage-rows` (Gate 1, approved as recommended).
- `:29` is closed by one fact comparing the `ShippedPackKinds` literal against `pack.json`, not by deriving the list; the literal stays.
- `:25`'s seam is the smallest `internal` overload of the validation that takes the scanned type list, reached through the existing `InternalsVisibleTo`; no public API change, and production behaviour is unchanged.
- Every new test is demonstrated red by a defect injected into the code or data under test (not by perturbing the test's expectation) and green after the revert.
- Implementers and reviewers dispatch on opus; `sir-git` on haiku.
- Gate 3 removes the five rows from `.sir/backlog.md`.
- No human checks are expected.
