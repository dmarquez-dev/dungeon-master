# Measurements

Session `20261222-0005-final-backlog-rows`, Gate 3 human checks H1 and H2 (`spec.md` definition of done items 11 and 12).

## H1: FloorNameLabel width

- Build: the Release executable T3 left in the session worktree at `e5e136e`, `src/DungeonMaster.App/bin/Release/net10.0-windows10.0.19041.0/win-x64/DungeonMaster.App.exe`, launched by the orchestrator.
- Instrument: Inspect, `C:/Program Files (x86)/Windows Kits/10/bin/10.0.26100.0/x64/inspect.exe`, launched by the orchestrator after the first ask found it not open.
- Element: the floor name's text element, Name "Super Long Floor Name", confirmed by the user in Inspect; its card was the selected one, with its buttons shown.
- Label `BoundingRectangle`: `{l:1551 t:875 r:1760 b:902}`, 209 px wide and 27 px high.
- Its "Floor card" group: `{l:1528 t:861 r:1862 b:992}`, 334 px wide.
- Display scale: 125%. The orchestrator read `AppliedDPI` 120 from `HKCU\Control Panel\Desktop\WindowMetrics`. `System.Windows.Forms.Screen` lists one display, `DISPLAY1`, primary, at 1536x960 DIU (1920x1200 px).
- DIU width: 209 / 1.25 = 167 DIU for the label, and 334 / 1.25 = 267 DIU for the card.
- Visible text: "Super Long Floor...", so the name ends in an ellipsis.
- Against the prediction: the spec predicted about 93 DIU (80 to 105), from the 99-DIU column that the comment in `FloorSidebarItem.xaml` (lines 170-176 at `e5e136e`) records as measured at 900x640 with 11 floors. The reading is outside that range on the element whose Name the user confirmed, so the prediction is what failed, not the element. At Gate 3 the user dropped the follow-up of re-measuring that comment.

## H2: Release-build stalls

Not taken. The user found the profiler's duration reading hard to use. They observed no lag or slowness in the Release build, and chose at Gate 3 to drop the profiling. No action has a measured duration, so none warrants a register entry, and the backlog row is removed on that decision rather than on a measurement.
