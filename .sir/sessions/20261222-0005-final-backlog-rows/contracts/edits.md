# Edit texts E1-E7 (generated; the source of truth is `fbr_check.py` beside this file)

Each edit is one `Edit` call on the named file: `old_string` is the first block and `new_string` the second, byte for byte. Every line break inside a block is a CRLF in the file; the `Edit` tool writes it so when the file is CRLF. Indentation shown is real tab characters where the file has tabs. No block ends in whitespace.

## E1 -- `src/DungeonMaster.App/Views/DungeonDetailPage/DungeonDetailPage.xaml.cs` (task T1, `fbr_check.py` key `palette`)

old_string:

````text
// Main palette: 8px left margin + 216px wide = 224px right edge; 8px gap before secondary.
````

new_string:

````text
// Main palette: 8px left margin + 220px wide (DmWidthPalette) = 228px right edge; 4px gap before secondary.
````

## E2 -- `docs/audit/00-master-index.md` (task T2, `fbr_check.py` key `register`)

old_string:

````text
expose no bindable surface at all | UIKIT-027 | |
````

new_string:

````text
expose no bindable surface at all | UIKIT-027 | **DELIBERATELY UNCHANGED** (20261222-0005-final-backlog-rows, 2026-12-22) -- **closed with no code change: `DmConfirmPopup` and `NotebookView` keep their non-bindable surfaces, as `UIKIT-027`'s own Suggested direction recommends ("No action recommended today").** The closure was decided at this session's Gate 1, escalation E2. Re-measured at `62adb4a`, this session's base: `git grep -c BindableProperty 62adb4a -- src/DungeonMaster.App/Controls/DmConfirmPopup src/DungeonMaster.App/Controls/NotebookView` prints nothing, while the same command over `src/DungeonMaster.App/Controls` lists 9 files, so it can match. The entry is revisited if the host page moves to declarative binding, `NotebookView` first, as `UIKIT-027` says. The full record is the `AMENDED 20261222-0005-final-backlog-rows` block on `UIKIT-027` in `04-app-controls-and-theme.md`. **No commit hash for this session is cited:** no code changed for this row, and this session's tasks run without git; the orchestrator makes the commit. |
````

## E3 -- `docs/audit/00-master-index.md` (task T2, `fbr_check.py` key `register`)

old_string:

````text
without consuming the pointer press. |
````

new_string:

````text
without consuming the pointer press. **[AMENDED 20261222-0005-final-backlog-rows, 2026-12-22 -- 2026-09-16-floor-sidebar-keyboard-route, the drag handle as its own tab stop: the carried item is closed as the accepted cost this row already discloses.** The item carried above, a way to make the handle focusable without consuming the pointer press, was closed at this session's Gate 1, escalation E3, with no code change. Its evidence at `62adb4a`: `src/DungeonMaster.App/Controls/FloorSidebarItem/FloorSidebarItem.xaml:106-110` records that the card body takes no focus and cannot be made to, because `IsTabStop`, `TabIndex` and `ITabStopElement` are absent from the public API of .NET MAUI 10 (`:109`), and `:257-279` records the 6b-vi `Button` handle that broke the pointer drag and was reverted, and the keyboard route that now gates on focus anywhere within the floor card. The requirement this row closed on, that a keyboard-only user can reorder floors, stands; the handle stays a `Label` that is not its own tab stop. Every line number in this note is as numbered at `62adb4a`. No existing wording in this cell is changed.**]** |
````

## E4 -- `docs/audit/04-app-controls-and-theme.md` (task T2, `fbr_check.py` key `uikit`)

old_string:

````text
`Target` bindable property whose `propertyChanged` runs the same sequence.
````

new_string:

````text
`Target` bindable property whose `propertyChanged` runs the same sequence.

**[AMENDED 20261222-0005-final-backlog-rows, 2026-12-22 -- 2026-08-17-code-quality-audit, the
permanent deferral of `MASTER-158`: closed as DELIBERATELY UNCHANGED, with no code change.
Classification: CONFIRMED.** This session's Gate 1 closed the entry (escalation E2), adopting its own
Suggested direction above: "No action recommended today". The finding was re-measured at `62adb4a`,
this session's base. Neither control declares a bindable property:
`git grep -c BindableProperty 62adb4a -- src/DungeonMaster.App/Controls/DmConfirmPopup src/DungeonMaster.App/Controls/NotebookView`
prints nothing, while the same command over `src/DungeonMaster.App/Controls` lists 9 files, so it
can match. The "ten types under `Controls/`" are the 10 directories that
`git ls-tree -d --name-only 62adb4a src/DungeonMaster.App/Controls/` lists, and
`git grep -c 'BindableProperty[.]Create' 62adb4a -- src/DungeonMaster.App/Controls` lists 8 files,
one in each of the other eight, so "eight declare bindable properties" still holds. `DmConfirmPopup`'s
five inputs are still constructor parameters (`DmConfirmPopup.xaml.cs:30-35`), and `NotebookView`'s
surface is still `SaveRequested` (`NotebookView.xaml.cs:120`), `CurrentId` (`:137`), `Open` (`:172`),
`Close` (`:218`) and `SyncName` (`:239`); its constructor is at `:143`, and the `locations:` above
are as the audit numbered them. Closing the entry changes no code, so no other entry's claim about
either control moves. The entry is revisited if the host page moves to declarative binding,
`NotebookView` first, as the Suggested direction says. The register row is `MASTER-158` in
`00-master-index.md`. Every line number in this note is as numbered at `62adb4a`.
**Nothing above is changed.**]
````

## E5 -- `src/DungeonMaster.App/DungeonMaster.App.csproj` (task T3, `fbr_check.py` key `csproj`)

old_string:

````text
		<!-- Note for MacCatalyst:
		The default runtime is maccatalyst-x64, except in Release config, in which case the default is maccatalyst-x64;maccatalyst-arm64.
		When specifying both architectures, use the plural <RuntimeIdentifiers> instead of the singular <RuntimeIdentifier>.
		The Mac App Store will NOT accept apps with ONLY maccatalyst-arm64 indicated;
		either BOTH runtimes must be indicated or ONLY macatalyst-x64. -->
		<!-- For example: <RuntimeIdentifiers>maccatalyst-x64;maccatalyst-arm64</RuntimeIdentifiers> -->
````

new_string:

````text
		<!-- Mac Catalyst restores and builds both Mac architectures in every configuration.
		     Left to its defaults, the Mac Catalyst SDK picks one RuntimeIdentifier in Debug
		     (maccatalyst-x64, or maccatalyst-arm64 on an arm64 machine) and RuntimeIdentifiers
		     maccatalyst-x64;maccatalyst-arm64 in Release. NuGet restores one runtime set for
		     the whole project, so a Release restore added maccatalyst-arm64 sections under
		     every target framework in packages.lock.json, and a locked restore failed with
		     NU1004. Naming the set here gives every configuration and machine the same lock
		     file. The Mac App Store accepts both architectures, or maccatalyst-x64 alone,
		     never maccatalyst-arm64 alone. -->
		<RuntimeIdentifiers Condition="$([MSBuild]::GetTargetPlatformIdentifier('$(TargetFramework)')) == 'maccatalyst'">maccatalyst-x64;maccatalyst-arm64</RuntimeIdentifiers>
````

## E6 -- `.github/workflows/release.yml` (task T3, `fbr_check.py` key `release`)

old_string:

````text
      # package identity version (v0.2.0 on run 7 gives Identity Version 0.2.0.7).
      #
      # The restore is not locked (no RestoreLockedMode): a Release restore of the App adds
      # maccatalyst-arm64 runtime-identifier sections to packages.lock.json, so locked mode
      # fails with NU1004 (measured on a copy of the tree at 2487792). The runner's checkout is
      # discarded after the job, so the rewritten lock file reaches nothing.
      - name: Publish
````

new_string:

````text
      # package identity version (v0.2.0 on run 7 gives Identity Version 0.2.0.7).
      - name: Publish
````

## E7 -- `.github/workflows/release.yml` (task T3, `fbr_check.py` key `release`)

old_string:

````text
            -p:WindowsAppSDKSelfContained=true `
            -p:ApplicationDisplayVersion=$env:RELEASE_VERSION `
````

new_string:

````text
            -p:WindowsAppSDKSelfContained=true `
            -p:RestoreLockedMode=true `
            -p:ApplicationDisplayVersion=$env:RELEASE_VERSION `
````
