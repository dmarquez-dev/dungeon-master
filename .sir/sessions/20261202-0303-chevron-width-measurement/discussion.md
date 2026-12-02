# Chevron width measurement

Measure the floor expand chevron's real width with the Appium fact `FloorExpandToggleMeasuresAtLeast23HighAndAtMost40Wide`, record it with its display scale, and reword the three places that state its predicted width as fact. Closes `.sir/backlog.md` rows at lines 70 and 71 (read at `3bded2a`), both from 20261112-0153-floor-name-tooltip.

## Context

- PR mode · gh ready. Preflight found no CLAUDE.md or auto-memory line overriding the PR closeout.
- `git diff --stat e43017c 3bded2a -- src` prints nothing, so every `src` anchor the two rows give "at `e43017c`" holds at `3bded2a`.
- The fact is at `src/DungeonMaster.App.UiTests/FloorSidebarAutomationTests.cs:351` and logs `FloorExpandToggle[0] size = WxH` at `:357`; its width assertion against `MaximumToggleWidth` is at `:361-362`, and the because-string at `:362` says the toggle is "the 14-DIU glyph plus 4 DIU of padding, at most 23 pixels at 1.25 scale".
- The `MaximumToggleWidth` summary is `:154-161` (const at `:162`, value 40). It states the derived "44 at 1.0" at `:157` and the predicted "14-DIU chevron glyph plus 2 + 2 DIU of padding, at most 18 DIU ... 18 pixels at 1.0 and 23 at 1.25" at `:158-160`.
- `src/DungeonMaster.App.UiTests/README.md:150-157` describes the fact: the 55x55 measured 2026-09-14 before the change (`:152`), "its width is the glyph plus 4 DIU of padding, below 23" (`:153-154`), and "The narrowed width's figure has not been recorded: the 2026-12-01 run reports only that this fact passed" (`:156-157`).
- `src/DungeonMaster.App/Controls/FloorSidebarItem/FloorSidebarItem.xaml:129-130` says "With it zeroed, the width is the glyph plus the 2 + 2 of horizontal padding"; the chevron is sized by `MinimumWidthRequest="0"` (`:144`) and `Padding="{StaticResource DmPaddingIconToggle}"` (`:143`), which is `2,4` (`src/DungeonMaster.App/Resources/Theme/Tokens.xaml:682`).
- Appium is installed on this machine: `appium --version` prints 3.7.0 and `appium driver list --installed` lists `windows@6.1.1`. The run steps are `README.md` sections 1-3 (build the app, `appium --address 127.0.0.1 --port 4723` at `:49`, `dotnet test ... --logger "console;verbosity=detailed"`).
- 20261202-0007-floor-sidebar-test-dungeon gave the floor-sidebar facts their own seeded dungeon; its Gate 3 user run passed 9 of 9 (`.sir/log.md`, that session's line).
- Lesson `.sir/lessons.md:117`: a criterion about a human check's outcome must not be frozen while that outcome is unknown; E1 below avoids this by measuring before Gate 2.
- Lesson `.sir/lessons.md:74`: check `tasklist` for a running `DungeonMaster.App.exe` before building, since a leftover instance locks `bin`.

## Decisions

- Track: Standard (Gate 1).
- Branch type `docs`; proposed branch `docs/chevron-width-measurement`.
- E1 (ambiguous, raised and answered at Gate 1): "Who runs the Appium measurement the rewording depends on?" Options: (1) session runs it during spec, before Gate 2; (2) user runs it and pastes the size line; (3) user runs it at Gate 3 with conditional criteria. Answer: the session runs it during spec, before Gate 2, so the criteria quote the measured figure. The spec phase carries E1 into `state.json`'s `escalations`, resolved.
- The spec phase records the measurement in a durable session file (the full detailed-console output of the run, the `FloorExpandToggle[0] size = WxH` line, and the display scale with how it was read), not only in scratch.
- Scope is comments, the width assertion's because-string, the `MaximumToggleWidth` summary and README prose only. No assertion bound, padding, token or `MinimumWidthRequest` changes. If the measured width exceeds the 40-pixel bound or the fact fails, that is a finding for Gate 2, not a silent bound change. (Gate 1 default, not rejected.)
- Each of the three predicted-width statements (README, the summary and because-string, the XAML comment) either states the measured figure with its scale or labels its figure predicted.
- The display-scale row (`.sir/backlog.md:25`, DIU-vs-pixel ratchets) stays open and out of scope.
- Behaviour change for users: none.
- Human check at Gate 3: re-run the fact over the final diff; it passes and logs a size.
- At Gate 3 the two closed rows (lines 70 and 71 at `3bded2a`) are removed from `.sir/backlog.md`.
- Dispatch models: implementer and reviewer on opus; sir-git on haiku.
