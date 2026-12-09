# C2: target text of the 145 summary elements

Session 20261209-1756-app-summary-docs. Frozen at Gate 2. Generated from the worktree at `14c8570` by the architect; every element below is a `<summary>` element that `summary_shape.py` counts in NOTFORM at the base.

Each entry is `<file under src/DungeonMaster.App>:<first line>-<last line>` at `14c8570` (the opener and closer lines included), then its base lines and its target lines. A line is shown as the text after `///`, with each TAB written `<TAB>`: so `<TAB><TAB>Text.` is the line `<indent>///<TAB><TAB>Text.`, and ` <summary>` is the line `<indent>/// <summary>`. `<indent>` is the element's own leading tabs at the base, unchanged. The line delta is target lines minus base lines; the sum over a file is that file's LF delta in section 5 of C1.

The target lines are the rules of section 1 of C1 applied: the text lines joined with one space, then broken after every sentence-ending period, words, punctuation and inline tags unchanged; a `<para>` inside a summary moves, with its closer, into a new `<remarks>` element placed directly after `</summary>` (Gate 2 decision D1, default).


## T1 (28 elements in 12 files)


### T1.1 `App.xaml.cs:26-30` (5 lines to 4, delta -1)


Base:

```text
 <summary>
<TAB><TAB>Creates the main application window hosting the <see cref="AppShell"/>. The window
<TAB><TAB>takes its title from the app's display name (<c>AppInfo.Current.Name</c>, which the
<TAB><TAB>csproj <c>ApplicationTitle</c> sets).
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Creates the main application window hosting the <see cref="AppShell"/>.
<TAB><TAB>The window takes its title from the app's display name (<c>AppInfo.Current.Name</c>, which the csproj <c>ApplicationTitle</c> sets).
 </summary>
```

### T1.2 `Behaviors/CanvasLongPressDetector.cs:5-8` (4 lines to 3, delta -1)


Base:

```text
 <summary>
<TAB><TAB>Raises <see cref="LongPressed"/> for a canvas press held past the long-press delay and not
<TAB><TAB>yet released.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Raises <see cref="LongPressed"/> for a canvas press held past the long-press delay and not yet released.
 </summary>
```

### T1.3 `Behaviors/CanvasLongPressDetector.cs:33-37` (5 lines to 4, delta -1)


Base:

```text
 <summary>
<TAB><TAB>Whether a press is down. Written by <see cref="TouchStarted"/> / <see cref="TouchEnded"/>
<TAB><TAB>on the UI thread and read in <see cref="OnElapsed"/>, which the timer raises on that same
<TAB><TAB>thread - one thread, both accesses.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Whether a press is down.
<TAB><TAB>Written by <see cref="TouchStarted"/> / <see cref="TouchEnded"/> on the UI thread and read in <see cref="OnElapsed"/>, which the timer raises on that same thread - one thread, both accesses.
 </summary>
```

### T1.4 `Behaviors/CanvasLongPressDetector.cs:42-45` (4 lines to 3, delta -1)


Base:

```text
 <summary>
<TAB><TAB>Initializes a new instance of the <see cref="CanvasLongPressDetector"/> class over the
<TAB><TAB>supplied timer, which it owns and disposes.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Initializes a new instance of the <see cref="CanvasLongPressDetector"/> class over the supplied timer, which it owns and disposes.
 </summary>
```

### T1.5 `Behaviors/DispatcherLongPressTimer.cs:7-10` (4 lines to 4, delta +0)


Base:

```text
 <summary>
<TAB><TAB><see cref="ILongPressTimer"/> over <c>IDispatcher.CreateTimer()</c>. The tick arrives on the
<TAB><TAB>UI thread, so the pressed flag its consumers guard is written and read on one thread.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB><see cref="ILongPressTimer"/> over <c>IDispatcher.CreateTimer()</c>.
<TAB><TAB>The tick arrives on the UI thread, so the pressed flag its consumers guard is written and read on one thread.
 </summary>
```

### T1.6 `Behaviors/DispatcherLongPressTimer.cs:32-35` (4 lines to 3, delta -1)


Base:

```text
 <summary>
<TAB><TAB>Initializes a new instance of the <see cref="DispatcherLongPressTimer"/> class over the
<TAB><TAB>supplied dispatcher's timer.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Initializes a new instance of the <see cref="DispatcherLongPressTimer"/> class over the supplied dispatcher's timer.
 </summary>
```

### T1.7 `Behaviors/HandCursorBehavior.cs:11-15` (5 lines to 4, delta -1)


Base:

```text
 <summary>
<TAB><TAB>Selects which system cursor is shown while the pointer is over the attached view.
<TAB><TAB>Defaults to <see cref="BehaviorCursorShape.Hand"/>; set <see cref="BehaviorCursorShape.IBeam"/>
<TAB><TAB>for text inputs or <see cref="BehaviorCursorShape.Arrow"/> to show the ordinary arrow.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Selects which system cursor is shown while the pointer is over the attached view.
<TAB><TAB>Defaults to <see cref="BehaviorCursorShape.Hand"/>; set <see cref="BehaviorCursorShape.IBeam"/> for text inputs or <see cref="BehaviorCursorShape.Arrow"/> to show the ordinary arrow.
 </summary>
```

### T1.8 `Behaviors/HandCursorBehavior.cs:114-119` (6 lines to 4, delta -2)


Base:

```text
 <summary>
<TAB><TAB>The non-public <c>Microsoft.UI.Xaml.UIElement.ProtectedCursor</c> property, resolved once for the
<TAB><TAB>process rather than on every pointer event. Null when the running WinUI version does not expose it;
<TAB><TAB><see cref="SetCursor"/> then returns without setting a cursor, and because the lookup lives here it
<TAB><TAB>is performed once and never retried per pointer event.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>The non-public <c>Microsoft.UI.Xaml.UIElement.ProtectedCursor</c> property, resolved once for the process rather than on every pointer event.
<TAB><TAB>Null when the running WinUI version does not expose it; <see cref="SetCursor"/> then returns without setting a cursor, and because the lookup lives here it is performed once and never retried per pointer event.
 </summary>
```

### T1.9 `Behaviors/HandCursorBehavior.cs:128-132` (5 lines to 4, delta -1)


Base:

```text
 <summary>
<TAB><TAB>One system cursor per <see cref="BehaviorCursorShape"/>, created once and shared by every view
<TAB><TAB>carrying this behavior. System cursors are immutable, process-lifetime resources; they are never
<TAB><TAB>closed here and the same instance may be assigned to any number of elements.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>One system cursor per <see cref="BehaviorCursorShape"/>, created once and shared by every view carrying this behavior.
<TAB><TAB>System cursors are immutable, process-lifetime resources; they are never closed here and the same instance may be assigned to any number of elements.
 </summary>
```

### T1.10 `Behaviors/HoverOrLongPressBehavior.cs:5-8` (4 lines to 3, delta -1)


Base:

```text
 <summary>
<TAB><TAB>Raises <see cref="HoverEntered"/> / <see cref="HoverExited"/> for a pointer, and
<TAB><TAB><see cref="LongPressed"/> for a press held past <see cref="LongPressDelay"/>.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Raises <see cref="HoverEntered"/> / <see cref="HoverExited"/> for a pointer, and <see cref="LongPressed"/> for a press held past <see cref="LongPressDelay"/>.
 </summary>
```

### T1.11 `Behaviors/HoverOrLongPressBehavior.cs:41-45` (5 lines to 4, delta -1)


Base:

```text
 <summary>
<TAB><TAB>Initializes a new instance of the <see cref="HoverOrLongPressBehavior"/> class whose
<TAB><TAB>long-press delay runs on the attached view's dispatcher. This is the constructor XAML and
<TAB><TAB><c>DmCard</c> use.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Initializes a new instance of the <see cref="HoverOrLongPressBehavior"/> class whose long-press delay runs on the attached view's dispatcher.
<TAB><TAB>This is the constructor XAML and <c>DmCard</c> use.
 </summary>
```

### T1.12 `Behaviors/HoverOrLongPressBehavior.cs:51-54` (4 lines to 3, delta -1)


Base:

```text
 <summary>
<TAB><TAB>Initializes a new instance of the <see cref="HoverOrLongPressBehavior"/> class over an
<TAB><TAB>injected timer source, so the press lifecycle can be driven without a wall clock.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Initializes a new instance of the <see cref="HoverOrLongPressBehavior"/> class over an injected timer source, so the press lifecycle can be driven without a wall clock.
 </summary>
```

### T1.13 `Converters/GuidEqualityConverter.cs:5-10` (6 lines to 4, delta -2)


Base:

```text
 <summary>
<TAB><TAB>Converts two bound values to a <see cref="bool"/> indicating whether they are the same
<TAB><TAB><see cref="Guid"/>. Used by the sidebar's multi-bindings that derive a row's expanded or
<TAB><TAB>selected state from the editor state, so that state is computed from its one owner rather
<TAB><TAB>than stored on the row (MASTER-098).
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Converts two bound values to a <see cref="bool"/> indicating whether they are the same <see cref="Guid"/>.
<TAB><TAB>Used by the sidebar's multi-bindings that derive a row's expanded or selected state from the editor state, so that state is computed from its one owner rather than stored on the row (MASTER-098).
 </summary>
```

### T1.14 `Converters/GuidEqualityConverter.cs:13-19` (7 lines to 4, delta -3)


Base:

```text
 <summary>
<TAB><TAB>Converts the bound values to <see langword="true"/> when there are exactly two and both
<TAB><TAB>are equal <see cref="Guid"/> values; otherwise <see langword="false"/>. A
<TAB><TAB><see langword="null"/>, a <see cref="BindableProperty.UnsetValue"/> or any non-Guid value
<TAB><TAB>is never equal to anything, so an unresolved path or a cleared selection reads as not
<TAB><TAB>selected.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Converts the bound values to <see langword="true"/> when there are exactly two and both are equal <see cref="Guid"/> values; otherwise <see langword="false"/>.
<TAB><TAB>A <see langword="null"/>, a <see cref="BindableProperty.UnsetValue"/> or any non-Guid value is never equal to anything, so an unresolved path or a cleared selection reads as not selected.
 </summary>
```

### T1.15 `Converters/GuidEqualityConverter.cs:45-48` (4 lines to 3, delta -1)


Base:

```text
 <summary>
<TAB><TAB>Back-conversion is not meaningful for this converter, which is used only in one-way
<TAB><TAB>bindings, so it is inert rather than throwing.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Back-conversion is not meaningful for this converter, which is used only in one-way bindings, so it is inert rather than throwing.
 </summary>
```

### T1.16 `Converters/NotNullConverter.cs:5-10` (6 lines to 5, delta -1)


Base:

```text
 <summary>
<TAB><TAB>Converts a value to a <see cref="bool"/> indicating whether the value is present.
<TAB><TAB>Returns <see langword="true"/> when the bound value is not null and is not the sentinel the
<TAB><TAB>binding engine supplies for a path that did not resolve; otherwise <see langword="false"/>.
<TAB><TAB>Typically used in XAML bindings to show or hide elements based on the presence of a value.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Converts a value to a <see cref="bool"/> indicating whether the value is present.
<TAB><TAB>Returns <see langword="true"/> when the bound value is not null and is not the sentinel the binding engine supplies for a path that did not resolve; otherwise <see langword="false"/>.
<TAB><TAB>Typically used in XAML bindings to show or hide elements based on the presence of a value.
 </summary>
```

### T1.17 `Converters/NotNullConverter.cs:13-18` (6 lines to 4, delta -2)


Base:

```text
 <summary>
<TAB><TAB>Converts a value to <see langword="true"/> if it is present; otherwise <see langword="false"/>.
<TAB><TAB><see cref="BindableProperty.UnsetValue"/>, the sentinel the binding engine supplies when a
<TAB><TAB>binding path does not resolve, is a non-null object and is rejected explicitly, so a typo
<TAB><TAB>or rename in a bound path fails quietly rather than showing an empty element.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Converts a value to <see langword="true"/> if it is present; otherwise <see langword="false"/>.
<TAB><TAB><see cref="BindableProperty.UnsetValue"/>, the sentinel the binding engine supplies when a binding path does not resolve, is a non-null object and is rejected explicitly, so a typo or rename in a bound path fails quietly rather than showing an empty element.
 </summary>
```

### T1.18 `Converters/NotNullConverter.cs:44-47` (4 lines to 3, delta -1)


Base:

```text
 <summary>
<TAB><TAB>Back-conversion is not meaningful for this converter, which is used only in one-way
<TAB><TAB>bindings, so it is inert rather than throwing.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Back-conversion is not meaningful for this converter, which is used only in one-way bindings, so it is inert rather than throwing.
 </summary>
```

### T1.19 `DatabasePathSelection.cs:3-6` (4 lines to 3, delta -1)


Base:

```text
 <summary>
<TAB><TAB>Selects the SQLite file the application migrates and opens, from the in-process override,
<TAB><TAB>the <c>--database-path</c> launch switch, or the default location, in that order.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Selects the SQLite file the application migrates and opens, from the in-process override, the <c>--database-path</c> launch switch, or the default location, in that order.
 </summary>
```

### T1.20 `DatabasePathSelection.cs:21-24` (4 lines to 4, delta +0)


Base:

```text
 <summary>
<TAB><TAB>The launch switch whose following argument is the database path. Compared
<TAB><TAB><see cref="StringComparison.OrdinalIgnoreCase"/>.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>The launch switch whose following argument is the database path.
<TAB><TAB>Compared <see cref="StringComparison.OrdinalIgnoreCase"/>.
 </summary>
```

### T1.21 `MauiProgram.cs:18-24` (7 lines to 5, delta -2)


Base:

```text
 <summary>
<TAB><TAB>Overrides, in process, the SQLite file the application migrates and opens. Set before the
<TAB><TAB>WinUI application starts; read once, inside <see cref="CreateMauiApp"/>. Null, empty or
<TAB><TAB>whitespace defers to the <see cref="DatabasePathSelection.SwitchName"/> launch switch,
<TAB><TAB>and the default location under <see cref="Environment.SpecialFolder.LocalApplicationData"/>
<TAB><TAB>applies only when that switch is absent.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Overrides, in process, the SQLite file the application migrates and opens.
<TAB><TAB>Set before the WinUI application starts; read once, inside <see cref="CreateMauiApp"/>.
<TAB><TAB>Null, empty or whitespace defers to the <see cref="DatabasePathSelection.SwitchName"/> launch switch, and the default location under <see cref="Environment.SpecialFolder.LocalApplicationData"/> applies only when that switch is absent.
 </summary>
```

### T1.22 `MauiProgram.cs:201-205` (5 lines to 4, delta -1)


Base:

```text
 <summary>
<TAB><TAB>Applies the <c>DmNativeStyle</c> chrome removal to one WinUI text box.
<TAB><TAB>It strips the native border, focus ring and background so the themed MAUI
<TAB><TAB><c>Border</c> wrapper is the only visible frame.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Applies the <c>DmNativeStyle</c> chrome removal to one WinUI text box.
<TAB><TAB>It strips the native border, focus ring and background so the themed MAUI <c>Border</c> wrapper is the only visible frame.
 </summary>
```

### T1.23 `Platforms/Windows/App.xaml.cs:13-15` (3 lines to 3, delta +0)


Base:

```text
 <summary>
 Provides application-specific behavior to supplement the default Application class.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Provides application-specific behavior to supplement the default Application class.
 </summary>
```

### T1.24 `Platforms/Windows/App.xaml.cs:18-21` (4 lines to 4, delta +0)


Base:

```text
 <summary>
 Initializes the singleton application object.  This is the first line of authored code
 executed, and as such is the logical equivalent of main() or WinMain().
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Initializes the singleton application object.
<TAB><TAB>This is the first line of authored code executed, and as such is the logical equivalent of main() or WinMain().
 </summary>
```

### T1.25 `Platforms/Windows/App.xaml.cs:30-35` (6 lines to 4, delta -2)


Base:

```text
 <summary>
<TAB><TAB>Overrides the WinUI system brushes that the parchment theme replaces.
<TAB><TAB>These live in code rather than in App.xaml because that file is parsed by WinUI:
<TAB><TAB>MAUI's merged theme dictionaries are not in scope there, so the tokens have to
<TAB><TAB>arrive through <see cref="DmTheme"/> and <see cref="DmTheme.ToPlatform"/>.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Overrides the WinUI system brushes that the parchment theme replaces.
<TAB><TAB>These live in code rather than in App.xaml because that file is parsed by WinUI: MAUI's merged theme dictionaries are not in scope there, so the tokens have to arrive through <see cref="DmTheme"/> and <see cref="DmTheme.ToPlatform"/>.
 </summary>
```

### T1.26 `Platforms/Windows/App.xaml.cs:141-144` (4 lines to 4, delta +0)


Base:

```text
 <summary>
<TAB><TAB>Copies every entry of each source into the named theme dictionary, creating it only if
<TAB><TAB>it is absent. Nothing already present under that theme is discarded.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Copies every entry of each source into the named theme dictionary, creating it only if it is absent.
<TAB><TAB>Nothing already present under that theme is discarded.
 </summary>
```

### T1.27 `Platforms/Windows/PlatformCanvasCursor.Windows.cs:10-13` (4 lines to 3, delta -1)


Base:

```text
 <summary>
<TAB><TAB>The non-public <c>Microsoft.UI.Xaml.UIElement.ProtectedCursor</c> property, resolved
<TAB><TAB>ONCE for the process rather than on every pointer event.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>The non-public <c>Microsoft.UI.Xaml.UIElement.ProtectedCursor</c> property, resolved ONCE for the process rather than on every pointer event.
 </summary>
```

### T1.28 `Services/Navigation/INavigationService.cs:3-6` (4 lines to 3, delta -1)


Base:

```text
 <summary>
<TAB><TAB>Shell navigation, behind an interface so a view model can be exercised without a live
<TAB><TAB>Shell.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Shell navigation, behind an interface so a view model can be exercised without a live Shell.
 </summary>
```

## T2 (35 elements in 10 files)


### T2.1 `Controls/AreaSidebarItem/AreaSidebarItem.xaml.cs:30-36` (7 lines to 4, delta -3)


Base:

```text
 <summary>
<TAB><TAB>Identifies the <see cref="IsSelected"/> bindable property.
<TAB><TAB>This replaces the private <c>_isSelected</c> field the appearance used to hang off
<TAB><TAB>(MASTER-098): a bindable property is a valid binding target, is settable through a style,
<TAB><TAB>and is monitorable for change, which is what lets the SelectionStates group in the XAML
<TAB><TAB>own the selected appearance instead of six assignments in code.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Identifies the <see cref="IsSelected"/> bindable property.
<TAB><TAB>This replaces the private <c>_isSelected</c> field the appearance used to hang off (MASTER-098): a bindable property is a valid binding target, is settable through a style, and is monitorable for change, which is what lets the SelectionStates group in the XAML own the selected appearance instead of six assignments in code.
 </summary>
```

### T2.2 `Controls/AreaSidebarItem/AreaSidebarItem.xaml.cs:107-110` (4 lines to 3, delta -1)


Base:

```text
 <summary>
<TAB><TAB>Gets or sets a value indicating whether this area is the one currently being edited,
<TAB><TAB>which the SelectionStates group paints with the gold border and the selected tint.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Gets or sets a value indicating whether this area is the one currently being edited, which the SelectionStates group paints with the gold border and the selected tint.
 </summary>
```

### T2.3 `Controls/AreaSidebarItem/AreaSidebarItem.xaml.cs:117-122` (6 lines to 4, delta -2)


Base:

```text
 <summary>
<TAB><TAB>Gets or sets the command invoked with this item's <see cref="Area"/> when the user taps it.
<TAB><TAB>These five commands are what replaced the five events this control used to raise and
<TAB><TAB><see cref="FloorSidebarItem"/> used to republish unchanged (MASTER-099): the owner sets
<TAB><TAB>them straight through the area list's item template, so nothing in between re-raises them.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Gets or sets the command invoked with this item's <see cref="Area"/> when the user taps it.
<TAB><TAB>These five commands are what replaced the five events this control used to raise and <see cref="FloorSidebarItem"/> used to republish unchanged (MASTER-099): the owner sets them straight through the area list's item template, so nothing in between re-raises them.
 </summary>
```

### T2.4 `Controls/AreaSidebarItem/AreaSidebarItem.xaml.cs:240-244` (5 lines to 4, delta -1)


Base:

```text
 <summary>
<TAB><TAB>Selects the visual state that the current selection and hover flags together mean.
<TAB><TAB>This method is the ONE owner of that decision: the states themselves say what each looks
<TAB><TAB>like, and nothing else in this control writes a colour.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Selects the visual state that the current selection and hover flags together mean.
<TAB><TAB>This method is the ONE owner of that decision: the states themselves say what each looks like, and nothing else in this control writes a colour.
 </summary>
```

### T2.5 `Controls/BookmarkTabShape.cs:3-6` (4 lines to 3, delta -1)


Base:

```text
 <summary>
<TAB><TAB>An <see cref="IShape"/> that draws a bookmark ribbon: a rectangle with an
<TAB><TAB>upward triangular notch cut into the centre of its bottom edge.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>An <see cref="IShape"/> that draws a bookmark ribbon: a rectangle with an upward triangular notch cut into the centre of its bottom edge.
 </summary>
```

### T2.6 `Controls/DmCard/DmCard.xaml.cs:83-86` (4 lines to 3, delta -1)


Base:

```text
 <summary>
<TAB><TAB>Gets or sets a <see cref="View"/> placed in the card's trailing area, revealed while the
<TAB><TAB>pointer is over the card or the keyboard focus is inside that area.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Gets or sets a <see cref="View"/> placed in the card's trailing area, revealed while the pointer is over the card or the keyboard focus is inside that area.
 </summary>
```

### T2.7 `Controls/DmCard/DmCard.xaml.cs:138-141` (4 lines to 3, delta -1)


Base:

```text
 <summary>
<TAB><TAB>Subscribes focus tracking to every descendant of the trailing content, so the region
<TAB><TAB>reveals itself for a keyboard user exactly as hover reveals it for a pointer user.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Subscribes focus tracking to every descendant of the trailing content, so the region reveals itself for a keyboard user exactly as hover reveals it for a pointer user.
 </summary>
```

### T2.8 `Controls/DmCard/DmCard.xaml.cs:187-190` (4 lines to 3, delta -1)


Base:

```text
 <summary>
<TAB><TAB>Reveals the trailing region while the pointer is over the card or the keyboard focus is
<TAB><TAB>inside it, and hides it when neither holds.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Reveals the trailing region while the pointer is over the card or the keyboard focus is inside it, and hides it when neither holds.
 </summary>
```

### T2.9 `Controls/DmDivider/DmDivider.xaml.cs:8-14` (7 lines to 5, delta -2)


Base:

```text
 <summary>
<TAB><TAB>Identifies the <see cref="IconFontSize"/> bindable property.
<TAB><TAB>The default mirrors <c>DmIconSizeMedium</c> and stays a literal deliberately: a bindable
<TAB><TAB>default is evaluated in this static field initialiser, which can run before
<TAB><TAB><c>Application.Current.Resources</c> exists, so it cannot read <c>DmTheme</c>.
<TAB><TAB><c>BindablePropertyDefaultsMatchTokensTests</c> fails if the two drift apart.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Identifies the <see cref="IconFontSize"/> bindable property.
<TAB><TAB>The default mirrors <c>DmIconSizeMedium</c> and stays a literal deliberately: a bindable default is evaluated in this static field initialiser, which can run before <c>Application.Current.Resources</c> exists, so it cannot read <c>DmTheme</c>.
<TAB><TAB><c>BindablePropertyDefaultsMatchTokensTests</c> fails if the two drift apart.
 </summary>
```

### T2.10 `Controls/DmDivider/DmDivider.xaml.cs:22-25` (4 lines to 4, delta +0)


Base:

```text
 <summary>
<TAB><TAB>Gets or sets the font size of the centred crossed-swords icon. Defaults to 16; callers in
<TAB><TAB>tighter spaces (e.g. the 300px sidebar) can shrink it so the rule doesn't read too heavy.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Gets or sets the font size of the centred crossed-swords icon.
<TAB><TAB>Defaults to 16; callers in tighter spaces (e.g. the 300px sidebar) can shrink it so the rule doesn't read too heavy.
 </summary>
```

### T2.11 `Controls/DmInlineEditor/DmInlineEditor.xaml.cs:45-51` (7 lines to 5, delta -2)


Base:

```text
 <summary>
<TAB><TAB>Identifies the <see cref="FontFamily"/> bindable property.
<TAB><TAB>The default mirrors <c>DmFontBody</c> and stays a literal deliberately: a bindable default
<TAB><TAB>is evaluated in this static field initialiser, which can run before
<TAB><TAB><c>Application.Current.Resources</c> exists, so it cannot read <c>DmTheme</c>.
<TAB><TAB><c>BindablePropertyDefaultsMatchTokensTests</c> fails if the two drift apart.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Identifies the <see cref="FontFamily"/> bindable property.
<TAB><TAB>The default mirrors <c>DmFontBody</c> and stays a literal deliberately: a bindable default is evaluated in this static field initialiser, which can run before <c>Application.Current.Resources</c> exists, so it cannot read <c>DmTheme</c>.
<TAB><TAB><c>BindablePropertyDefaultsMatchTokensTests</c> fails if the two drift apart.
 </summary>
```

### T2.12 `Controls/DmInlineEditor/DmInlineEditor.xaml.cs:59-63` (5 lines to 4, delta -1)


Base:

```text
 <summary>
<TAB><TAB>Identifies the <see cref="FontSize"/> bindable property.
<TAB><TAB>The default mirrors <c>DmFontSizeBody</c> and stays a literal for the same reason given on
<TAB><TAB><see cref="FontFamilyProperty"/>.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Identifies the <see cref="FontSize"/> bindable property.
<TAB><TAB>The default mirrors <c>DmFontSizeBody</c> and stays a literal for the same reason given on <see cref="FontFamilyProperty"/>.
 </summary>
```

### T2.13 `Controls/DmInlineEditor/DmInlineEditor.xaml.cs:71-77` (7 lines to 5, delta -2)


Base:

```text
 <summary>
<TAB><TAB>Identifies the <see cref="TextColor"/> bindable property.
<TAB><TAB>Defaults to the dark-tavern primary text gold; parchment-hosted editors override it with an ink colour.
<TAB><TAB>The default arrives through <c>defaultValueCreator</c> rather than as a constant because a
<TAB><TAB>constant is evaluated in this static field initialiser, which can run before
<TAB><TAB><c>Application.Current.Resources</c> exists; the creator runs on first read of an instance.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Identifies the <see cref="TextColor"/> bindable property.
<TAB><TAB>Defaults to the dark-tavern primary text gold; parchment-hosted editors override it with an ink colour.
<TAB><TAB>The default arrives through <c>defaultValueCreator</c> rather than as a constant because a constant is evaluated in this static field initialiser, which can run before <c>Application.Current.Resources</c> exists; the creator runs on first read of an instance.
 </summary>
```

### T2.14 `Controls/DmInlineEditor/DmInlineEditor.xaml.cs:91-95` (5 lines to 4, delta -1)


Base:

```text
 <summary>
<TAB><TAB>Identifies the <see cref="PlaceholderColor"/> bindable property.
<TAB><TAB>Defaults to the dark-tavern muted text colour, resolved lazily for the reason given on
<TAB><TAB><see cref="TextColorProperty"/>.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Identifies the <see cref="PlaceholderColor"/> bindable property.
<TAB><TAB>Defaults to the dark-tavern muted text colour, resolved lazily for the reason given on <see cref="TextColorProperty"/>.
 </summary>
```

### T2.15 `Controls/DmPopup/DmPopup.xaml.cs:56-62` (7 lines to 5, delta -2)


Base:

```text
 <summary>
<TAB><TAB>Identifies the <see cref="BodyPadding"/> bindable property.
<TAB><TAB>The default arrives through <c>defaultValueCreator</c> rather than as a constant
<TAB><TAB>because a constant is evaluated in this static field initialiser, which can run before
<TAB><TAB><c>Application.Current.Resources</c> exists; the creator runs on first read of an
<TAB><TAB>instance. See the remarks on <see cref="DmTheme"/>.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Identifies the <see cref="BodyPadding"/> bindable property.
<TAB><TAB>The default arrives through <c>defaultValueCreator</c> rather than as a constant because a constant is evaluated in this static field initialiser, which can run before <c>Application.Current.Resources</c> exists; the creator runs on first read of an instance.
<TAB><TAB>See the remarks on <see cref="DmTheme"/>.
 </summary>
```

### T2.16 `Controls/DmPopup/DmPopup.xaml.cs:119-122` (4 lines to 4, delta +0)


Base:

```text
 <summary>
<TAB><TAB>Gets or sets the inset around the popup body. Defaults to the panel padding role,
<TAB><TAB>which is the same inset the title header uses.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Gets or sets the inset around the popup body.
<TAB><TAB>Defaults to the panel padding role, which is the same inset the title header uses.
 </summary>
```

### T2.17 `Controls/DmPopup/DmPopup.xaml.cs:129-133` (5 lines to 4, delta -1)


Base:

```text
 <summary>
<TAB><TAB>Gets or sets the gap between the sections of the popup body.
<TAB><TAB>Applied to <see cref="Body"/> when it is a stack layout that has not set its own
<TAB><TAB><c>Spacing</c>; see the remarks on this class.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Gets or sets the gap between the sections of the popup body.
<TAB><TAB>Applied to <see cref="Body"/> when it is a stack layout that has not set its own <c>Spacing</c>; see the remarks on this class.
 </summary>
```

### T2.18 `Controls/DmPopup/DmPopup.xaml.cs:140-144` (5 lines to 4, delta -1)


Base:

```text
 <summary>
<TAB><TAB>Gets or sets the gap between the buttons of the popup's action row.
<TAB><TAB>Offered for the host to bind; see the remarks on this class for why it cannot be
<TAB><TAB>applied from here.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Gets or sets the gap between the buttons of the popup's action row.
<TAB><TAB>Offered for the host to bind; see the remarks on this class for why it cannot be applied from here.
 </summary>
```

### T2.19 `Controls/DmSearchBar/DmSearchBar.xaml.cs:3-8` (6 lines to 5, delta -1)


Base:

```text
 <summary>
<TAB><TAB>A themed search bar control that wraps a native entry.
<TAB><TAB>Focus and blur are painted declaratively in DmSearchBar.xaml, not from here; see the
<TAB><TAB>comment there for why not a visual state. This class carries the
<TAB><TAB><see cref="SearchText"/> binding and nothing else.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>A themed search bar control that wraps a native entry.
<TAB><TAB>Focus and blur are painted declaratively in DmSearchBar.xaml, not from here; see the comment there for why not a visual state.
<TAB><TAB>This class carries the <see cref="SearchText"/> binding and nothing else.
 </summary>
```

### T2.20 `Controls/FloorSidebarItem/FloorSidebarItem.xaml.cs:8-11` (4 lines to 3, delta -1)


Base:

```text
 <summary>
<TAB><TAB>A sidebar list item that represents a dungeon floor, supporting inline name editing, area management,
<TAB><TAB>expand/collapse toggling, and drag-and-drop reordering.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>A sidebar list item that represents a dungeon floor, supporting inline name editing, area management, expand/collapse toggling, and drag-and-drop reordering.
 </summary>
```

### T2.21 `Controls/FloorSidebarItem/FloorSidebarItem.xaml.cs:34-40` (7 lines to 4, delta -3)


Base:

```text
 <summary>
<TAB><TAB>Identifies the <see cref="IsExpanded"/> bindable property.
<TAB><TAB>This replaces the private <c>_isExpanded</c> field the appearance used to hang off
<TAB><TAB>(MASTER-098): a bindable property is a valid binding target, is settable through a style,
<TAB><TAB>and is monitorable for change, which is what lets the FloorStates group in the XAML own
<TAB><TAB>the expanded appearance and the three IsVisible bindings own the disclosure.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Identifies the <see cref="IsExpanded"/> bindable property.
<TAB><TAB>This replaces the private <c>_isExpanded</c> field the appearance used to hang off (MASTER-098): a bindable property is a valid binding target, is settable through a style, and is monitorable for change, which is what lets the FloorStates group in the XAML own the expanded appearance and the three IsVisible bindings own the disclosure.
 </summary>
```

### T2.22 `Controls/FloorSidebarItem/FloorSidebarItem.xaml.cs:130-133` (4 lines to 3, delta -1)


Base:

```text
 <summary>
<TAB><TAB>Raised on every drag-over of this item's drop zone, carrying the platform's drag
<TAB><TAB>arguments so the page can read the pointer position and the dragged floor's payload.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Raised on every drag-over of this item's drop zone, carrying the platform's drag arguments so the page can read the pointer position and the dragged floor's payload.
 </summary>
```

### T2.23 `Controls/FloorSidebarItem/FloorSidebarItem.xaml.cs:136-139` (4 lines to 3, delta -1)


Base:

```text
 <summary>
<TAB><TAB>Raised first thing on every drop on this item, before the reorder is decided and
<TAB><TAB>whatever the decision is, so the page can end the drag's visual state.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Raised first thing on every drop on this item, before the reorder is decided and whatever the decision is, so the page can end the drag's visual state.
 </summary>
```

### T2.24 `Controls/FloorSidebarItem/FloorSidebarItem.xaml.cs:170-189` (20 lines to 14, delta -6)


Base:

```text
 <summary>
<TAB><TAB>Gets a value indicating whether any focusable descendant of this floor card currently
<TAB><TAB>holds keyboard focus — the chevron, the notebook and delete buttons, the name entry, or
<TAB><TAB>anything in the area list below them.
<TAB><TAB><para>
<TAB><TAB>Walked on every read off each descendant's own IsFocused, so it cannot go stale against
<TAB><TAB>them. A stored copy would be two owners of one fact — the defect MASTER-098 took out of
<TAB><TAB>this file — and the frontend discipline requires derived values to be computed, never
<TAB><TAB>stored. DmCard tracks the same fact with a counter fed by Focused/Unfocused events; that
<TAB><TAB>shape is deliberately NOT copied here, because the counter is the stored copy this
<TAB><TAB>control must not have.
<TAB><TAB></para>
<TAB><TAB><para>
<TAB><TAB><c>DungeonDetailPage</c> reads this to gate its Ctrl+Up / Ctrl+Down reorder route, which
<TAB><TAB>fires only while exactly one floor card reports focus. The gate is the CARD and not the
<TAB><TAB>drag handle because the handle is a Label again (contract C1 amendment A1) and a Label
<TAB><TAB>takes no keyboard focus on WinUI; MASTER-164 already made every card reachable by Tab
<TAB><TAB>through ExpandToggle, which is what the route rests on now.
<TAB><TAB></para>
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Gets a value indicating whether any focusable descendant of this floor card currently holds keyboard focus — the chevron, the notebook and delete buttons, the name entry, or anything in the area list below them.
 </summary>
 <remarks>
<TAB><TAB><para>
<TAB><TAB>Walked on every read off each descendant's own IsFocused, so it cannot go stale against them.
<TAB><TAB>A stored copy would be two owners of one fact — the defect MASTER-098 took out of this file — and the frontend discipline requires derived values to be computed, never stored.
<TAB><TAB>DmCard tracks the same fact with a counter fed by Focused/Unfocused events; that shape is deliberately NOT copied here, because the counter is the stored copy this control must not have.
<TAB><TAB></para>
<TAB><TAB><para>
<TAB><TAB><c>DungeonDetailPage</c> reads this to gate its Ctrl+Up / Ctrl+Down reorder route, which fires only while exactly one floor card reports focus.
<TAB><TAB>The gate is the CARD and not the drag handle because the handle is a Label again (contract C1 amendment A1) and a Label takes no keyboard focus on WinUI; MASTER-164 already made every card reachable by Tab through ExpandToggle, which is what the route rests on now.
<TAB><TAB></para>
 </remarks>
```

### T2.25 `Controls/FloorSidebarItem/FloorSidebarItem.xaml.cs:192-199` (8 lines to 6, delta -2)


Base:

```text
 <summary>
<TAB><TAB>Gets or sets a value indicating whether this floor's area list is shown.
<TAB><TAB>Expanding is the only route to a floor's areas, so this is also what the page means by
<TAB><TAB>selecting a floor. Nothing in this control writes it: <c>DungeonDetailPage</c>'s floor
<TAB><TAB>row template binds it one way to whether this floor is the editor state's selected floor,
<TAB><TAB>and a local write would displace that binding. A tap or a chevron click raises
<TAB><TAB><see cref="SelectRequested"/> instead and lets the owner decide.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Gets or sets a value indicating whether this floor's area list is shown.
<TAB><TAB>Expanding is the only route to a floor's areas, so this is also what the page means by selecting a floor.
<TAB><TAB>Nothing in this control writes it: <c>DungeonDetailPage</c>'s floor row template binds it one way to whether this floor is the editor state's selected floor, and a local write would displace that binding.
<TAB><TAB>A tap or a chevron click raises <see cref="SelectRequested"/> instead and lets the owner decide.
 </summary>
```

### T2.26 `Controls/FloorSidebarItem/FloorSidebarItem.xaml.cs:206-211` (6 lines to 4, delta -2)


Base:

```text
 <summary>
<TAB><TAB>Gets or sets the identifier of the area the editor state has focused, or
<TAB><TAB><see langword="null"/> when none is. Each area row's <see cref="AreaSidebarItem.IsSelected"/>
<TAB><TAB>is bound one way to whether its own area carries this identifier, so this value is the
<TAB><TAB>only input to that appearance and no method here pushes it into a row.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Gets or sets the identifier of the area the editor state has focused, or <see langword="null"/> when none is.
<TAB><TAB>Each area row's <see cref="AreaSidebarItem.IsSelected"/> is bound one way to whether its own area carries this identifier, so this value is the only input to that appearance and no method here pushes it into a row.
 </summary>
```

### T2.27 `Controls/FloorSidebarItem/FloorSidebarItem.xaml.cs:218-225` (8 lines to 6, delta -2)


Base:

```text
 <summary>
<TAB><TAB>Gets or sets the command each area row invokes with its own area when the user taps it.
<TAB><TAB>These five commands are what replaced the five Area* events this control used to declare
<TAB><TAB>(MASTER-099). Each was a pass-through republication of an identically-shaped event on
<TAB><TAB><see cref="AreaSidebarItem"/>, re-wired as five closures per child on every
<TAB><TAB><see cref="Floor"/> assignment. The area rows now read these straight off this control
<TAB><TAB>through the item template, so nothing here forwards anything.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Gets or sets the command each area row invokes with its own area when the user taps it.
<TAB><TAB>These five commands are what replaced the five Area* events this control used to declare (MASTER-099).
<TAB><TAB>Each was a pass-through republication of an identically-shaped event on <see cref="AreaSidebarItem"/>, re-wired as five closures per child on every <see cref="Floor"/> assignment.
<TAB><TAB>The area rows now read these straight off this control through the item template, so nothing here forwards anything.
 </summary>
```

### T2.28 `Controls/FloorSidebarItem/FloorSidebarItem.xaml.cs:313-334` (22 lines to 17, delta -5)


Base:

```text
 <summary>
<TAB><TAB>Moves keyboard focus to this floor card's reorder affordance — the expand chevron, which
<TAB><TAB>is the element on this card that reliably takes keyboard focus on WinUI.
<TAB><TAB>Focus is an ACTION, not appearance state, so it is a method and not a bindable property —
<TAB><TAB>and the chevron lives inside this control's template, so the page has no other handle on
<TAB><TAB>it. It is the one public method this control keeps, and it does not reopen MASTER-098,
<TAB><TAB>whose direction is that APPEARANCE state be bindable rather than driven by imperative
<TAB><TAB>setters: it moves focus and sets no appearance state.
<TAB><TAB><para>
<TAB><TAB>The page calls this after a keyboard reorder completes. A reorder is a full reload, which
<TAB><TAB>empties and refills the floor list's templated BindableLayout, so every card is a new
<TAB><TAB>instance and the element that held focus is destroyed by the very reorder the user just
<TAB><TAB>performed; without this the route would work exactly once. It worked on repeat in
<TAB><TAB>observation pass O1 and must not regress.
<TAB><TAB></para>
<TAB><TAB><para>
<TAB><TAB>It targets the chevron and NOT the drag handle, which contract C1 amendment A1 reverted
<TAB><TAB>to a Label. A1 discloses the behaviour change this carries: a user who pressed Ctrl+arrow
<TAB><TAB>with focus on the delete button lands on the chevron afterwards rather than back on
<TAB><TAB>delete. Predictable and announced beats focus lost to the top of the page.
<TAB><TAB></para>
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Moves keyboard focus to this floor card's reorder affordance — the expand chevron, which is the element on this card that reliably takes keyboard focus on WinUI.
<TAB><TAB>Focus is an ACTION, not appearance state, so it is a method and not a bindable property — and the chevron lives inside this control's template, so the page has no other handle on it.
<TAB><TAB>It is the one public method this control keeps, and it does not reopen MASTER-098, whose direction is that APPEARANCE state be bindable rather than driven by imperative setters: it moves focus and sets no appearance state.
 </summary>
 <remarks>
<TAB><TAB><para>
<TAB><TAB>The page calls this after a keyboard reorder completes.
<TAB><TAB>A reorder is a full reload, which empties and refills the floor list's templated BindableLayout, so every card is a new instance and the element that held focus is destroyed by the very reorder the user just performed; without this the route would work exactly once.
<TAB><TAB>It worked on repeat in observation pass O1 and must not regress.
<TAB><TAB></para>
<TAB><TAB><para>
<TAB><TAB>It targets the chevron and NOT the drag handle, which contract C1 amendment A1 reverted to a Label.
<TAB><TAB>A1 discloses the behaviour change this carries: a user who pressed Ctrl+arrow with focus on the delete button lands on the chevron afterwards rather than back on delete.
<TAB><TAB>Predictable and announced beats focus lost to the top of the page.
<TAB><TAB></para>
 </remarks>
```

### T2.29 `Controls/FloorSidebarItem/FloorSidebarItem.xaml.cs:404-408` (5 lines to 4, delta -1)


Base:

```text
 <summary>
<TAB><TAB>Selects the visual state that the current expanded, drag-over and hover flags together
<TAB><TAB>mean. This method is the ONE owner of that decision: the states themselves say what each
<TAB><TAB>looks like, and nothing else in this control writes a colour.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Selects the visual state that the current expanded, drag-over and hover flags together mean.
<TAB><TAB>This method is the ONE owner of that decision: the states themselves say what each looks like, and nothing else in this control writes a colour.
 </summary>
```

### T2.30 `Controls/NotebookAffordance.cs:5-8` (4 lines to 3, delta -1)


Base:

```text
 <summary>
<TAB><TAB>Paints a sidebar row's notebook button to show whether the entity behind it has authored
<TAB><TAB>content, and writes the matching screen-reader description.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Paints a sidebar row's notebook button to show whether the entity behind it has authored content, and writes the matching screen-reader description.
 </summary>
```

### T2.31 `Controls/NotebookView/NotebookView.xaml.cs:5-8` (4 lines to 3, delta -1)


Base:

```text
 <summary>
<TAB><TAB>A draggable parchment notebook for authoring a dungeon, floor, or area's name,
<TAB><TAB>read-aloud description, and DM-only notes.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>A draggable parchment notebook for authoring a dungeon, floor, or area's name, read-aloud description, and DM-only notes.
 </summary>
```

### T2.32 `Controls/NotebookView/NotebookView.xaml.cs:59-62` (4 lines to 3, delta -1)


Base:

```text
 <summary>
<TAB><TAB>One ribbon's two fold gradients — selected and unselected — built on first use and
<TAB><TAB>reused for every later selection change.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>One ribbon's two fold gradients — selected and unselected — built on first use and reused for every later selection change.
 </summary>
```

### T2.33 `Controls/NotebookView/NotebookView.xaml.cs:147-150` (4 lines to 3, delta -1)


Base:

```text
 <summary>
<TAB><TAB>Gets the identifier of the entity the notebook is currently open on,
<TAB><TAB>or <see langword="null"/> when the notebook is closed.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Gets the identifier of the entity the notebook is currently open on, or <see langword="null"/> when the notebook is closed.
 </summary>
```

### T2.34 `Controls/NotebookView/NotebookView.xaml.cs:402-405` (4 lines to 3, delta -1)


Base:

```text
 <summary>
<TAB><TAB>Moves a ribbon to its new height, sliding when the user drove the change and snapping
<TAB><TAB>when the notebook is being set up.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Moves a ribbon to its new height, sliding when the user drove the change and snapping when the notebook is being set up.
 </summary>
```

### T2.35 `Controls/NotebookView/NotebookView.xaml.cs:427-430` (4 lines to 3, delta -1)


Base:

```text
 <summary>
<TAB><TAB>Builds one ribbon's fold gradient from the theme colour named by
<TAB><TAB><paramref name="colorKey"/>, darkened toward its foot by <paramref name="foldFactor"/>.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Builds one ribbon's fold gradient from the theme colour named by <paramref name="colorKey"/>, darkened toward its foot by <paramref name="foldFactor"/>.
 </summary>
```

## T3 (29 elements in 3 files)


### T3.1 `Graphics/FloorMapDrawable.cs:13-16` (4 lines to 3, delta -1)


Base:

```text
 <summary>
<TAB><TAB>Renders the tile grid, area outlines, in-progress draw vertices, and phantom segment
<TAB><TAB>for the currently selected dungeon floor.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Renders the tile grid, area outlines, in-progress draw vertices, and phantom segment for the currently selected dungeon floor.
 </summary>
```

### T3.2 `Graphics/FloorMapDrawable.cs:64-67` (4 lines to 3, delta -1)


Base:

```text
 <summary>
<TAB><TAB>Initializes a new instance that reads its colours from <paramref name="paletteSource"/> and
<TAB><TAB>loads its object images from the app package.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Initializes a new instance that reads its colours from <paramref name="paletteSource"/> and loads its object images from the app package.
 </summary>
```

### T3.3 `Graphics/FloorMapDrawable.cs:81-85` (5 lines to 4, delta -1)


Base:

```text
 <summary>
<TAB><TAB>Initializes a new instance from all three of its seams. The palette source is invoked once
<TAB><TAB>per <see cref="Draw"/> call; the other two are invoked once per kind by
<TAB><TAB><see cref="PreloadObjectImagesAsync"/>.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Initializes a new instance from all three of its seams.
<TAB><TAB>The palette source is invoked once per <see cref="Draw"/> call; the other two are invoked once per kind by <see cref="PreloadObjectImagesAsync"/>.
 </summary>
```

### T3.4 `Graphics/FloorMapDrawable.cs:123-126` (4 lines to 4, delta +0)


Base:

```text
 <summary>
<TAB><TAB>Releases every cached object image. This is the teardown half of UIKIT-001 / MASTER-013:
<TAB><TAB>the handles this drawable decoded are owned by it, and nothing else releases them.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Releases every cached object image.
<TAB><TAB>This is the teardown half of UIKIT-001 / MASTER-013: the handles this drawable decoded are owned by it, and nothing else releases them.
 </summary>
```

### T3.5 `Graphics/FloorMapDrawable.cs:148-152` (5 lines to 4, delta -1)


Base:

```text
 <summary>
<TAB><TAB>Raised when a change to this drawable's state means the painted frame is now out of
<TAB><TAB>date. The host subscribes once and calls <c>Invalidate()</c> on the view it is drawn
<TAB><TAB>into; nothing else has to remember to.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Raised when a change to this drawable's state means the painted frame is now out of date.
<TAB><TAB>The host subscribes once and calls <c>Invalidate()</c> on the view it is drawn into; nothing else has to remember to.
 </summary>
```

### T3.6 `Graphics/FloorMapDrawable.cs:272-275` (4 lines to 4, delta +0)


Base:

```text
 <summary>
<TAB><TAB>When set, this area renders highlighted and all others render dimmed. It outranks
<TAB><TAB><see cref="ActiveAreaId"/>.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>When set, this area renders highlighted and all others render dimmed.
<TAB><TAB>It outranks <see cref="ActiveAreaId"/>.
 </summary>
```

### T3.7 `Graphics/FloorMapDrawable.cs:288-291` (4 lines to 3, delta -1)


Base:

```text
 <summary>
<TAB><TAB>Records a committed move offset for one area (not yet saved to the database), so the
<TAB><TAB>area keeps rendering at its new position while the write completes.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Records a committed move offset for one area (not yet saved to the database), so the area keeps rendering at its new position while the write completes.
 </summary>
```

### T3.8 `Graphics/FloorMapDrawable.cs:318-321` (4 lines to 3, delta -1)


Base:

```text
 <summary>
<TAB><TAB>Adds a newly drawn outline that has not yet been persisted, so it is visible from the
<TAB><TAB>moment it is closed rather than from the reload that follows the write.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Adds a newly drawn outline that has not yet been persisted, so it is visible from the moment it is closed rather than from the reload that follows the write.
 </summary>
```

### T3.9 `Graphics/FloorMapDrawable.cs:336-339` (4 lines to 3, delta -1)


Base:

```text
 <summary>
<TAB><TAB>Drops every unpersisted outline, normally because the reload that now carries them has
<TAB><TAB>completed.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Drops every unpersisted outline, normally because the reload that now carries them has completed.
 </summary>
```

### T3.10 `Graphics/FloorMapDrawable.cs:406-410` (5 lines to 4, delta -1)


Base:

```text
 <summary>
<TAB><TAB>Target position for the object being drag-moved, in canvas-space pixels (same coordinate space as
<TAB><TAB>the bounding-box center stored on <see cref="PlacedObjectItem.Position"/>: absolute floor pixels).
<TAB><TAB>Null when no drag is in progress.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Target position for the object being drag-moved, in canvas-space pixels (same coordinate space as the bounding-box center stored on <see cref="PlacedObjectItem.Position"/>: absolute floor pixels).
<TAB><TAB>Null when no drag is in progress.
 </summary>
```

### T3.11 `Graphics/FloorMapDrawable.cs:521-524` (4 lines to 4, delta +0)


Base:

```text
 <summary>
<TAB><TAB>The total tile offset an area renders at: its committed pending move plus, if it is the
<TAB><TAB>one being dragged, the live drag delta. (0, 0) when neither applies.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>The total tile offset an area renders at: its committed pending move plus, if it is the one being dragged, the live drag delta.
<TAB><TAB>(0, 0) when neither applies.
 </summary>
```

### T3.12 `Graphics/FloorMapDrawable.cs:605-609` (5 lines to 4, delta -1)


Base:

```text
 <summary>
<TAB><TAB>Reads an already-decoded object image out of the cache. This is a pure dictionary lookup:
<TAB><TAB>it opens no file, decodes nothing and starts no task, because it runs on the Draw path and
<TAB><TAB>Draw runs on the UI thread for every frame.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Reads an already-decoded object image out of the cache.
<TAB><TAB>This is a pure dictionary lookup: it opens no file, decodes nothing and starts no task, because it runs on the Draw path and Draw runs on the UI thread for every frame.
 </summary>
```

### T3.13 `Graphics/FloorMapPalette.cs:6-9` (4 lines to 3, delta -1)


Base:

```text
 <summary>
<TAB><TAB>The colours and the one font size a single map frame is painted with, resolved together
<TAB><TAB>rather than read one at a time from the draw path.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>The colours and the one font size a single map frame is painted with, resolved together rather than read one at a time from the draw path.
 </summary>
```

### T3.14 `Theme/DmTheme.cs:3-9` (7 lines to 5, delta -2)


Base:

```text
 <summary>
<TAB><TAB>Provides typed access to the theme resources defined under Resources/Theme.
<TAB><TAB>Every member resolves its value from the application's merged resource dictionaries
<TAB><TAB>at the moment it is read, so the dictionaries remain the single source of truth.
<TAB><TAB>Resolution throws on a missing or mistyped key rather than falling back, because a
<TAB><TAB>silent fallback would render a transparent brush that is hard to trace to its cause.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Provides typed access to the theme resources defined under Resources/Theme.
<TAB><TAB>Every member resolves its value from the application's merged resource dictionaries at the moment it is read, so the dictionaries remain the single source of truth.
<TAB><TAB>Resolution throws on a missing or mistyped key rather than falling back, because a silent fallback would render a transparent brush that is hard to trace to its cause.
 </summary>
```

### T3.15 `Theme/DmTheme.cs:30-39` (10 lines to 6, delta -4)


Base:

```text
 <summary>
<TAB><TAB>Gets the active tool and focus highlight gold.
<TAB><TAB>Also used as the hover stroke on object-palette thumbnails and as the WinUI
<TAB><TAB>scrollbar thumb fill on pointer-over. <see cref="ScrollGoldLight"/> resolves a
<TAB><TAB>DIFFERENT key holding the same value, so the two can be moved apart by editing
<TAB><TAB>Tokens.xaml alone. Shares its value with
<TAB><TAB><see cref="AreaSelectedBorder"/>, <see cref="DragPlaceholderStroke"/>,
<TAB><TAB><see cref="MapAreaStroke"/> and <see cref="MapObjectPlaceholder"/> today; see the
<TAB><TAB>shared-colour list at the top of Tokens.xaml.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Gets the active tool and focus highlight gold.
<TAB><TAB>Also used as the hover stroke on object-palette thumbnails and as the WinUI scrollbar thumb fill on pointer-over.
<TAB><TAB><see cref="ScrollGoldLight"/> resolves a DIFFERENT key holding the same value, so the two can be moved apart by editing Tokens.xaml alone.
<TAB><TAB>Shares its value with <see cref="AreaSelectedBorder"/>, <see cref="DragPlaceholderStroke"/>, <see cref="MapAreaStroke"/> and <see cref="MapObjectPlaceholder"/> today; see the shared-colour list at the top of Tokens.xaml.
 </summary>
```

### T3.16 `Theme/DmTheme.cs:55-61` (7 lines to 4, delta -3)


Base:

```text
 <summary>
<TAB><TAB>Gets the selected area border gold.
<TAB><TAB>Shares its value with <see cref="Gold"/>, <see cref="ScrollGoldLight"/>,
<TAB><TAB><see cref="DragPlaceholderStroke"/>, <see cref="MapAreaStroke"/> and
<TAB><TAB><see cref="MapObjectPlaceholder"/> today; see the shared-colour list at the top of
<TAB><TAB>Tokens.xaml.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Gets the selected area border gold.
<TAB><TAB>Shares its value with <see cref="Gold"/>, <see cref="ScrollGoldLight"/>, <see cref="DragPlaceholderStroke"/>, <see cref="MapAreaStroke"/> and <see cref="MapObjectPlaceholder"/> today; see the shared-colour list at the top of Tokens.xaml.
 </summary>
```

### T3.17 `Theme/DmTheme.cs:101-107` (7 lines to 4, delta -3)


Base:

```text
 <summary>
<TAB><TAB>Gets the drag-and-drop placeholder stroke colour.
<TAB><TAB>Shares its value with <see cref="Gold"/>, <see cref="ScrollGoldLight"/>,
<TAB><TAB><see cref="AreaSelectedBorder"/>, <see cref="MapAreaStroke"/> and
<TAB><TAB><see cref="MapObjectPlaceholder"/> today; see the shared-colour list at the top of
<TAB><TAB>Tokens.xaml.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Gets the drag-and-drop placeholder stroke colour.
<TAB><TAB>Shares its value with <see cref="Gold"/>, <see cref="ScrollGoldLight"/>, <see cref="AreaSelectedBorder"/>, <see cref="MapAreaStroke"/> and <see cref="MapObjectPlaceholder"/> today; see the shared-colour list at the top of Tokens.xaml.
 </summary>
```

### T3.18 `Theme/DmTheme.cs:123-132` (10 lines to 5, delta -5)


Base:

```text
 <summary>
<TAB><TAB>Gets the authored-content indicator gold: the notebook icon of an entity that has
<TAB><TAB>content, and the name label of a floor that has been named.
<TAB><TAB>Resolves its own key, <c>DmScrollGoldLight</c>, which holds the same VALUE as
<TAB><TAB><see cref="Gold"/>'s <c>DmAccentGoldLight</c> and is a different KEY — so the two can
<TAB><TAB>now be moved apart by editing one line in Tokens.xaml. Also equal in value to
<TAB><TAB><see cref="AreaSelectedBorder"/>, <see cref="DragPlaceholderStroke"/>,
<TAB><TAB><see cref="MapAreaStroke"/> and <see cref="MapObjectPlaceholder"/> today; see the
<TAB><TAB>shared-colour list at the top of Tokens.xaml.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Gets the authored-content indicator gold: the notebook icon of an entity that has content, and the name label of a floor that has been named.
<TAB><TAB>Resolves its own key, <c>DmScrollGoldLight</c>, which holds the same VALUE as <see cref="Gold"/>'s <c>DmAccentGoldLight</c> and is a different KEY — so the two can now be moved apart by editing one line in Tokens.xaml.
<TAB><TAB>Also equal in value to <see cref="AreaSelectedBorder"/>, <see cref="DragPlaceholderStroke"/>, <see cref="MapAreaStroke"/> and <see cref="MapObjectPlaceholder"/> today; see the shared-colour list at the top of Tokens.xaml.
 </summary>
```

### T3.19 `Theme/DmTheme.cs:136-140` (5 lines to 4, delta -1)


Base:

```text
 <summary>
<TAB><TAB>Gets the muted parchment ink used for de-emphasised glyphs and labels.
<TAB><TAB>Its uses are the notebook icon when an entity has no authored content, the
<TAB><TAB>notebook close button at rest, and the object-palette expander ellipsis.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Gets the muted parchment ink used for de-emphasised glyphs and labels.
<TAB><TAB>Its uses are the notebook icon when an entity has no authored content, the notebook close button at rest, and the object-palette expander ellipsis.
 </summary>
```

### T3.20 `Theme/DmTheme.cs:144-149` (6 lines to 5, delta -1)


Base:

```text
 <summary>
<TAB><TAB>Gets the dark-tavern primary text gold.
<TAB><TAB>Also used as the WinUI scrollbar thumb fill in its pressed state, which is the
<TAB><TAB>brightest step of that control's three-stop ramp. Shares its value with
<TAB><TAB><see cref="MapVertex"/> today; see the shared-colour list at the top of Tokens.xaml.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Gets the dark-tavern primary text gold.
<TAB><TAB>Also used as the WinUI scrollbar thumb fill in its pressed state, which is the brightest step of that control's three-stop ramp.
<TAB><TAB>Shares its value with <see cref="MapVertex"/> today; see the shared-colour list at the top of Tokens.xaml.
 </summary>
```

### T3.21 `Theme/DmTheme.cs:168-171` (4 lines to 3, delta -1)


Base:

```text
 <summary>
<TAB><TAB>Gets the button style for a destructive confirmation, used when
<TAB><TAB><c>DmConfirmPopup</c> is opened in destructive mode.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Gets the button style for a destructive confirmation, used when <c>DmConfirmPopup</c> is opened in destructive mode.
 </summary>
```

### T3.22 `Theme/DmTheme.cs:175-178` (4 lines to 3, delta -1)


Base:

```text
 <summary>
<TAB><TAB>Gets the button style for an affirmative confirmation, used when
<TAB><TAB><c>DmConfirmPopup</c> is opened in its default mode.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Gets the button style for an affirmative confirmation, used when <c>DmConfirmPopup</c> is opened in its default mode.
 </summary>
```

### T3.23 `Theme/DmTheme.cs:230-236` (7 lines to 5, delta -2)


Base:

```text
 <summary>
<TAB><TAB>Gets the WinUI scrollbar thumb fill.
<TAB><TAB>Shares its value with <see cref="SurfaceTextSelection"/> today, but is deliberately a
<TAB><TAB>separate member: the scrollbar thumb and the text-selection wash are independent
<TAB><TAB>design decisions that a future restyle may want to move apart. Tokens.xaml lists
<TAB><TAB>the pair under "colours shared across tokens".
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Gets the WinUI scrollbar thumb fill.
<TAB><TAB>Shares its value with <see cref="SurfaceTextSelection"/> today, but is deliberately a separate member: the scrollbar thumb and the text-selection wash are independent design decisions that a future restyle may want to move apart.
<TAB><TAB>Tokens.xaml lists the pair under "colours shared across tokens".
 </summary>
```

### T3.24 `Theme/DmTheme.cs:246-250` (5 lines to 4, delta -1)


Base:

```text
 <summary>
<TAB><TAB>Gets the WinUI text selection highlight.
<TAB><TAB>Shares its value with <see cref="ScrollbarThumb"/> today, but is deliberately a
<TAB><TAB>separate member for the same reason given there.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Gets the WinUI text selection highlight.
<TAB><TAB>Shares its value with <see cref="ScrollbarThumb"/> today, but is deliberately a separate member for the same reason given there.
 </summary>
```

### T3.25 `Theme/DmTheme.cs:302-309` (8 lines to 4, delta -4)


Base:

```text
 <summary>
<TAB><TAB>Gets the map canvas committed area outline colour.
<TAB><TAB>Shares its value with <see cref="Gold"/>, <see cref="ScrollGoldLight"/>,
<TAB><TAB><see cref="AreaSelectedBorder"/>, <see cref="DragPlaceholderStroke"/> and
<TAB><TAB><see cref="MapObjectPlaceholder"/> today, but is deliberately a separate member:
<TAB><TAB>the map's area colour and the UI accent gold are independent design decisions
<TAB><TAB>that a future restyle may want to move apart.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Gets the map canvas committed area outline colour.
<TAB><TAB>Shares its value with <see cref="Gold"/>, <see cref="ScrollGoldLight"/>, <see cref="AreaSelectedBorder"/>, <see cref="DragPlaceholderStroke"/> and <see cref="MapObjectPlaceholder"/> today, but is deliberately a separate member: the map's area colour and the UI accent gold are independent design decisions that a future restyle may want to move apart.
 </summary>
```

### T3.26 `Theme/DmTheme.cs:313-317` (5 lines to 4, delta -1)


Base:

```text
 <summary>
<TAB><TAB>Gets the map canvas outline vertex handle colour.
<TAB><TAB>Shares its value with <see cref="TextTavern"/> today; see the shared-colour list at
<TAB><TAB>the top of Tokens.xaml.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Gets the map canvas outline vertex handle colour.
<TAB><TAB>Shares its value with <see cref="TextTavern"/> today; see the shared-colour list at the top of Tokens.xaml.
 </summary>
```

### T3.27 `Theme/DmTheme.cs:333-341` (9 lines to 5, delta -4)


Base:

```text
 <summary>
<TAB><TAB>Gets the stand-in rendering colour for an object with no drawable image.
<TAB><TAB>It paints the "?" fallback glyph and outline and the dashed ghost-placement
<TAB><TAB>outline. Shares its value with <see cref="Gold"/>, <see cref="ScrollGoldLight"/>,
<TAB><TAB><see cref="AreaSelectedBorder"/>, <see cref="DragPlaceholderStroke"/> and
<TAB><TAB><see cref="MapAreaStroke"/> today, but is deliberately separate because these are
<TAB><TAB>object-placeholder renderings, not area outlines or UI affordances, and a restyle
<TAB><TAB>may want to move them apart.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Gets the stand-in rendering colour for an object with no drawable image.
<TAB><TAB>It paints the "?" fallback glyph and outline and the dashed ghost-placement outline.
<TAB><TAB>Shares its value with <see cref="Gold"/>, <see cref="ScrollGoldLight"/>, <see cref="AreaSelectedBorder"/>, <see cref="DragPlaceholderStroke"/> and <see cref="MapAreaStroke"/> today, but is deliberately separate because these are object-placeholder renderings, not area outlines or UI affordances, and a restyle may want to move them apart.
 </summary>
```

### T3.28 `Theme/DmTheme.cs:468-480` (13 lines to 11, delta -2)


Base:

```text
 <summary>
<TAB><TAB>Gets the tightest corner radius, used by icon buttons and palette thumbnails.
<TAB><TAB><para>
<TAB><TAB>This accessor returns <c>int</c>, not <c>double</c>, because the radius tokens are
<TAB><TAB>declared <c>x:Int32</c> — <c>Button.CornerRadius</c> is <c>System.Int32</c> and
<TAB><TAB>silently rejects a double. <see cref="Resolve{T}"/> matches on <c>value is T</c>, so
<TAB><TAB>widening it back to <c>double</c> makes every read throw. The full reasoning,
<TAB><TAB>and the measurements behind it, are recorded beside the tokens in Tokens.xaml.
<TAB><TAB>Assigning it to a <c>CornerRadius</c>-typed property still compiles and still
<TAB><TAB>renders: C# widens the int to double and then applies CornerRadius's implicit
<TAB><TAB>conversion.
<TAB><TAB></para>
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Gets the tightest corner radius, used by icon buttons and palette thumbnails.
 </summary>
 <remarks>
<TAB><TAB><para>
<TAB><TAB>This accessor returns <c>int</c>, not <c>double</c>, because the radius tokens are declared <c>x:Int32</c> — <c>Button.CornerRadius</c> is <c>System.Int32</c> and silently rejects a double.
<TAB><TAB><see cref="Resolve{T}"/> matches on <c>value is T</c>, so widening it back to <c>double</c> makes every read throw.
<TAB><TAB>The full reasoning, and the measurements behind it, are recorded beside the tokens in Tokens.xaml.
<TAB><TAB>Assigning it to a <c>CornerRadius</c>-typed property still compiles and still renders: C# widens the int to double and then applies CornerRadius's implicit conversion.
<TAB><TAB></para>
 </remarks>
```

### T3.29 `Theme/DmTheme.cs:484-496` (13 lines to 9, delta -4)


Base:

```text
 <summary>
<TAB><TAB>Gets the lightest weight on the stroke ladder, used for incidental separators and for
<TAB><TAB>the frame of a palette thumbnail built in code.
<TAB><TAB><para>
<TAB><TAB>This one returns <c>double</c> where <see cref="RadiusTight"/> returns <c>int</c>, and
<TAB><TAB>the difference is not a style choice: <c>DmStrokeHairline</c> is declared
<TAB><TAB><c>x:Double</c> because <c>Border.StrokeThickness</c> and <c>Button.BorderWidth</c> are
<TAB><TAB>both <c>System.Double</c>, while the radius ladder is <c>x:Int32</c> for
<TAB><TAB><c>Button.CornerRadius</c>. <see cref="Resolve{T}"/> matches on <c>value is T</c> and
<TAB><TAB>does no numeric conversion at all, so <c>Resolve&lt;int&gt;</c> here would throw at
<TAB><TAB>runtime rather than fail to compile.
<TAB><TAB></para>
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Gets the lightest weight on the stroke ladder, used for incidental separators and for the frame of a palette thumbnail built in code.
 </summary>
 <remarks>
<TAB><TAB><para>
<TAB><TAB>This one returns <c>double</c> where <see cref="RadiusTight"/> returns <c>int</c>, and the difference is not a style choice: <c>DmStrokeHairline</c> is declared <c>x:Double</c> because <c>Border.StrokeThickness</c> and <c>Button.BorderWidth</c> are both <c>System.Double</c>, while the radius ladder is <c>x:Int32</c> for <c>Button.CornerRadius</c>.
<TAB><TAB><see cref="Resolve{T}"/> matches on <c>value is T</c> and does no numeric conversion at all, so <c>Resolve&lt;int&gt;</c> here would throw at runtime rather than fail to compile.
<TAB><TAB></para>
 </remarks>
```

## T4 (28 elements in 10 files)


### T4.1 `ViewModels/CreateDungeonViewModel.cs:38-42` (5 lines to 3, delta -2)


Base:

```text
 <summary>
<TAB><TAB>Gets or sets the form's outcome: <see langword="null"/> while the form is still open,
<TAB><TAB><see langword="true"/> once a dungeon has been created, and <see langword="false"/>
<TAB><TAB>once the user has cancelled.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Gets or sets the form's outcome: <see langword="null"/> while the form is still open, <see langword="true"/> once a dungeon has been created, and <see langword="false"/> once the user has cancelled.
 </summary>
```

### T4.2 `ViewModels/CreateDungeonViewModel.cs:54-58` (5 lines to 4, delta -1)


Base:

```text
 <summary>
<TAB><TAB>Sends <see cref="CreateDungeonCommand"/> and states <see cref="Outcome"/> as
<TAB><TAB><see langword="true"/> on success.
<TAB><TAB>A create clears the previous error when it starts, so a stale message from an earlier failed create is not shown while this one is pending or after it succeeds.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Sends <see cref="CreateDungeonCommand"/> and states <see cref="Outcome"/> as <see langword="true"/> on success.
<TAB><TAB>A create clears the previous error when it starts, so a stale message from an earlier failed create is not shown while this one is pending or after it succeeds.
 </summary>
```

### T4.3 `ViewModels/CreateDungeonViewModel.cs:80-83` (4 lines to 3, delta -1)


Base:

```text
 <summary>
<TAB><TAB>States <see cref="Outcome"/> as <see langword="false"/> to signal the popup should be
<TAB><TAB>closed without saving.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>States <see cref="Outcome"/> as <see langword="false"/> to signal the popup should be closed without saving.
 </summary>
```

### T4.4 `ViewModels/DungeonDetailViewModel.cs:73-76` (4 lines to 3, delta -1)


Base:

```text
 <summary>
<TAB><TAB>Gets the editor's interaction state, including the observable selection facts the
<TAB><TAB>sidebar rows bind to: which floor is selected and which area is focused.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Gets the editor's interaction state, including the observable selection facts the sidebar rows bind to: which floor is selected and which area is focused.
 </summary>
```

### T4.5 `ViewModels/DungeonDetailViewModel.cs:90-93` (4 lines to 3, delta -1)


Base:

```text
 <summary>
<TAB><TAB>Gets or sets the message describing the most recent failed operation, or
<TAB><TAB><see langword="null"/> when the most recent operation succeeded.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Gets or sets the message describing the most recent failed operation, or <see langword="null"/> when the most recent operation succeeded.
 </summary>
```

### T4.6 `ViewModels/DungeonDetailViewModel.cs:228-231` (4 lines to 3, delta -1)


Base:

```text
 <summary>
<TAB><TAB>Loads the dungeon detail for the specified <paramref name="id"/> and repopulates the
<TAB><TAB>three children.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Loads the dungeon detail for the specified <paramref name="id"/> and repopulates the three children.
 </summary>
```

### T4.7 `ViewModels/DungeonHeaderViewModel.cs:41-45` (5 lines to 4, delta -1)


Base:

```text
 <summary>
<TAB><TAB>Sets the three editable fields from a loaded detail projection. Called by the
<TAB><TAB>composition root during load, before it publishes the projection itself, so a handler
<TAB><TAB>reacting to the projection reads fields that already carry the new values.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Sets the three editable fields from a loaded detail projection.
<TAB><TAB>Called by the composition root during load, before it publishes the projection itself, so a handler reacting to the projection reads fields that already carry the new values.
 </summary>
```

### T4.8 `ViewModels/DungeonHeaderViewModel.cs:56-59` (4 lines to 3, delta -1)


Base:

```text
 <summary>
<TAB><TAB>Persists the current values of <see cref="DungeonName"/>, <see cref="DungeonDescription"/>,
<TAB><TAB>and <see cref="DungeonNotes"/>, then reloads the dungeon detail.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Persists the current values of <see cref="DungeonName"/>, <see cref="DungeonDescription"/>, and <see cref="DungeonNotes"/>, then reloads the dungeon detail.
 </summary>
```

### T4.9 `ViewModels/FloorListViewModel.cs:33-36` (4 lines to 4, delta +0)


Base:

```text
 <summary>
<TAB><TAB>Clears and refills <see cref="Items"/> from a loaded detail projection. Called by the
<TAB><TAB>composition root during load.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Clears and refills <see cref="Items"/> from a loaded detail projection.
<TAB><TAB>Called by the composition root during load.
 </summary>
```

### T4.10 `ViewModels/FloorListViewModel.cs:88-92` (5 lines to 4, delta -1)


Base:

```text
 <summary>
<TAB><TAB>Replaces the element of <see cref="Items"/> at <paramref name="index"/> with a new item
<TAB><TAB>mapped from <paramref name="floor"/>. Called by the composition root when it refreshes
<TAB><TAB>one floor in place.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Replaces the element of <see cref="Items"/> at <paramref name="index"/> with a new item mapped from <paramref name="floor"/>.
<TAB><TAB>Called by the composition root when it refreshes one floor in place.
 </summary>
```

### T4.11 `ViewModels/FloorListViewModel.cs:190-193` (4 lines to 3, delta -1)


Base:

```text
 <summary>
<TAB><TAB>Updates the name, description, and notes of an existing floor, then refreshes that
<TAB><TAB>floor in place so its cached projection carries the new values.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Updates the name, description, and notes of an existing floor, then refreshes that floor in place so its cached projection carries the new values.
 </summary>
```

### T4.12 `ViewModels/IDungeonEditingContext.cs:5-8` (4 lines to 3, delta -1)


Base:

```text
 <summary>
<TAB><TAB>What a child view model needs from the dungeon-detail composition root: which dungeon is
<TAB><TAB>loaded, how to refresh one floor of it or reload all of it, and where to put a failure.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>What a child view model needs from the dungeon-detail composition root: which dungeon is loaded, how to refresh one floor of it or reload all of it, and where to put a failure.
 </summary>
```

### T4.13 `ViewModels/IDungeonEditingContext.cs:33-38` (6 lines to 4, delta -2)


Base:

```text
 <summary>
<TAB><TAB>Gets the identifier of the loaded dungeon, or <see cref="Guid.Empty"/> when none is
<TAB><TAB>loaded. This is the single source of the dungeon identifier: no command argument
<TAB><TAB>record carries one, so no caller can hand a command an identifier that disagrees with
<TAB><TAB>the dungeon actually on screen.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Gets the identifier of the loaded dungeon, or <see cref="Guid.Empty"/> when none is loaded.
<TAB><TAB>This is the single source of the dungeon identifier: no command argument record carries one, so no caller can hand a command an identifier that disagrees with the dungeon actually on screen.
 </summary>
```

### T4.14 `ViewModels/IDungeonEditingContext.cs:41-44` (4 lines to 4, delta +0)


Base:

```text
 <summary>
<TAB><TAB>Reports whether no dungeon is loaded. When this returns <see langword="true"/> the
<TAB><TAB>caller must abandon the operation; the error message has already been set.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Reports whether no dungeon is loaded.
<TAB><TAB>When this returns <see langword="true"/> the caller must abandon the operation; the error message has already been set.
 </summary>
```

### T4.15 `ViewModels/IDungeonEditingContext.cs:51-55` (5 lines to 3, delta -2)


Base:

```text
 <summary>
<TAB><TAB>Sets the error message from a failed <paramref name="result"/> through
<TAB><TAB><c>ResultMessage.ForFailure</c>, which is the single mapping that reads
<TAB><TAB><c>ErrorCategory</c>.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Sets the error message from a failed <paramref name="result"/> through <c>ResultMessage.ForFailure</c>, which is the single mapping that reads <c>ErrorCategory</c>.
 </summary>
```

### T4.16 `ViewModels/IDungeonEditingContext.cs:61-64` (4 lines to 3, delta -1)


Base:

```text
 <summary>
<TAB><TAB>Clears the error message, so a new operation does not run under the previous
<TAB><TAB>operation's failure text.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Clears the error message, so a new operation does not run under the previous operation's failure text.
 </summary>
```

### T4.17 `ViewModels/IDungeonEditingContext.cs:67-70` (4 lines to 3, delta -1)


Base:

```text
 <summary>
<TAB><TAB>Re-runs the dungeon detail query for <see cref="DungeonId"/> and repopulates every
<TAB><TAB>child view model.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Re-runs the dungeon detail query for <see cref="DungeonId"/> and repopulates every child view model.
 </summary>
```

### T4.18 `ViewModels/IDungeonEditingContext.cs:82-86` (5 lines to 3, delta -2)


Base:

```text
 <summary>
<TAB><TAB>Re-reads the one floor identified by <paramref name="floorId"/> and replaces it in
<TAB><TAB>place, both in the floor list and in the loaded detail projection, leaving every other
<TAB><TAB>floor untouched.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Re-reads the one floor identified by <paramref name="floorId"/> and replaces it in place, both in the floor list and in the loaded detail projection, leaving every other floor untouched.
 </summary>
```

### T4.19 `ViewModels/MapCanvasViewModel.cs:18-21` (4 lines to 3, delta -1)


Base:

```text
 <summary>
<TAB><TAB>Canvas content and the tool state the dungeon detail page's gestures drive: the active
<TAB><TAB>tool, the in-progress drawing session, and the area and placed-object commands.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Canvas content and the tool state the dungeon detail page's gestures drive: the active tool, the in-progress drawing session, and the area and placed-object commands.
 </summary>
```

### T4.20 `ViewModels/MapCanvasViewModel.cs:128-131` (4 lines to 3, delta -1)


Base:

```text
 <summary>
<TAB><TAB>Updates the name, description, and notes of an existing area, then refreshes the floor
<TAB><TAB>that holds it so the cached area projections carry the new values.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Updates the name, description, and notes of an existing area, then refreshes the floor that holds it so the cached area projections carry the new values.
 </summary>
```

### T4.21 `ViewModels/MapCanvasViewModel.cs:168-171` (4 lines to 3, delta -1)


Base:

```text
 <summary>
<TAB><TAB>Creates a new area on the specified floor and immediately writes the outline the user
<TAB><TAB>has just drawn, then refreshes that floor.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Creates a new area on the specified floor and immediately writes the outline the user has just drawn, then refreshes that floor.
 </summary>
```

### T4.22 `ViewModels/MapCanvasViewModel.cs:228-231` (4 lines to 4, delta +0)


Base:

```text
 <summary>
<TAB><TAB>Persists a moved area outline and refreshes the floor that holds it. Placed objects
<TAB><TAB>belong to the floor and are deliberately not repositioned when an area outline moves.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Persists a moved area outline and refreshes the floor that holds it.
<TAB><TAB>Placed objects belong to the floor and are deliberately not repositioned when an area outline moves.
 </summary>
```

### T4.23 `ViewModels/MapCanvasViewModel.cs:266-269` (4 lines to 3, delta -1)


Base:

```text
 <summary>
<TAB><TAB>Places a new object with the specified kind, position, rotation, and scale on the
<TAB><TAB>specified floor and refreshes that floor.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Places a new object with the specified kind, position, rotation, and scale on the specified floor and refreshes that floor.
 </summary>
```

### T4.24 `ViewModels/MapCanvasViewModel.cs:342-345` (4 lines to 3, delta -1)


Base:

```text
 <summary>
<TAB><TAB>Updates the position, rotation, and scale of a placed object and refreshes the floor
<TAB><TAB>that holds it.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Updates the position, rotation, and scale of a placed object and refreshes the floor that holds it.
 </summary>
```

### T4.25 `ViewModels/RemovePlacedObjectArgs.cs:3-6` (4 lines to 4, delta +0)


Base:

```text
 <summary>
<TAB><TAB>Arguments for removing a placed object. There is no dungeon identifier: the editing
<TAB><TAB>context holds the one identifier that is correct.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Arguments for removing a placed object.
<TAB><TAB>There is no dungeon identifier: the editing context holds the one identifier that is correct.
 </summary>
```

### T4.26 `ViewModels/UpdateAreaArgs.cs:3-6` (4 lines to 4, delta +0)


Base:

```text
 <summary>
<TAB><TAB>Arguments for renaming or re-describing an area. All three text fields are written as
<TAB><TAB>supplied, so a caller editing only one of them passes the current values of the other two.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Arguments for renaming or re-describing an area.
<TAB><TAB>All three text fields are written as supplied, so a caller editing only one of them passes the current values of the other two.
 </summary>
```

### T4.27 `ViewModels/UpdateFloorArgs.cs:3-6` (4 lines to 4, delta +0)


Base:

```text
 <summary>
<TAB><TAB>Arguments for renaming or re-describing a floor. All three text fields are written as
<TAB><TAB>supplied, so a caller editing only one of them passes the current values of the other two.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Arguments for renaming or re-describing a floor.
<TAB><TAB>All three text fields are written as supplied, so a caller editing only one of them passes the current values of the other two.
 </summary>
```

### T4.28 `ViewModels/UpdatePlacedObjectArgs.cs:6-9` (4 lines to 4, delta +0)


Base:

```text
 <summary>
<TAB><TAB>Arguments for moving, rotating, or rescaling a placed object. There is no dungeon
<TAB><TAB>identifier: the editing context holds the one identifier that is correct.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Arguments for moving, rotating, or rescaling a placed object.
<TAB><TAB>There is no dungeon identifier: the editing context holds the one identifier that is correct.
 </summary>
```

## T5 (25 elements in 6 files)


### T5.1 `Views/CreateDungeonPopup/CreateDungeonPopup.xaml.cs:7-10` (4 lines to 3, delta -1)


Base:

```text
 <summary>
<TAB><TAB>A themed popup that hosts the create-dungeon form, closing with <see langword="true"/> on success
<TAB><TAB>or <see langword="false"/> on cancellation.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>A themed popup that hosts the create-dungeon form, closing with <see langword="true"/> on success or <see langword="false"/> on cancellation.
 </summary>
```

### T5.2 `Views/CreateDungeonPopup/CreateDungeonPopup.xaml.cs:23-26` (4 lines to 3, delta -1)


Base:

```text
 <summary>
<TAB><TAB>Initializes a new instance of <see cref="CreateDungeonPopup"/>, binds to the provided view model,
<TAB><TAB>and watches its outcome so the popup closes once the form states one.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Initializes a new instance of <see cref="CreateDungeonPopup"/>, binds to the provided view model, and watches its outcome so the popup closes once the form states one.
 </summary>
```

### T5.3 `Views/DungeonDetailPage/DrawSessionResultGuard.cs:5-9` (5 lines to 3, delta -2)


Base:

```text
 <summary>
<TAB><TAB>Rejects a <see cref="DrawSessionResult"/> that does not describe a placement attempt the
<TAB><TAB>drawing session performed, so a leaked value is detected at the consumer rather than
<TAB><TAB>silently falling through the page's equality comparisons (MASTER-179).
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Rejects a <see cref="DrawSessionResult"/> that does not describe a placement attempt the drawing session performed, so a leaked value is detected at the consumer rather than silently falling through the page's equality comparisons (MASTER-179).
 </summary>
```

### T5.4 `Views/DungeonDetailPage/DungeonDetailPage.xaml.cs:23-27` (5 lines to 4, delta -1)


Base:

```text
 <summary>
<TAB><TAB>Displays the detail view for a single dungeon, including floors, areas, and the map canvas.
<TAB><TAB>Supports inline editing, floor reordering via drag-and-drop, area management,
<TAB><TAB>and a floor-level editing state machine for drawing and moving area outlines.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Displays the detail view for a single dungeon, including floors, areas, and the map canvas.
<TAB><TAB>Supports inline editing, floor reordering via drag-and-drop, area management, and a floor-level editing state machine for drawing and moving area outlines.
 </summary>
```

### T5.5 `Views/DungeonDetailPage/DungeonDetailPage.xaml.cs:59-62` (4 lines to 3, delta -1)


Base:

```text
 <summary>
<TAB><TAB>Gets the command every floor row's area rows invoke with their own area when tapped:
<TAB><TAB>focuses that area, or clears the focus when it is already the focused one.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Gets the command every floor row's area rows invoke with their own area when tapped: focuses that area, or clears the focus when it is already the focused one.
 </summary>
```

### T5.6 `Views/DungeonDetailPage/DungeonDetailPage.xaml.cs:91-95` (5 lines to 4, delta -1)


Base:

```text
 <summary>
<TAB><TAB>Initializes a new instance of <see cref="DungeonDetailPage"/>, wires the map drawable,
<TAB><TAB>and subscribes to view model property changes. The floor list needs no subscription: it
<TAB><TAB>is a templated BindableLayout over <c>FloorList.Items</c>, declared in the XAML.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Initializes a new instance of <see cref="DungeonDetailPage"/>, wires the map drawable, and subscribes to view model property changes.
<TAB><TAB>The floor list needs no subscription: it is a templated BindableLayout over <c>FloorList.Items</c>, declared in the XAML.
 </summary>
```

### T5.7 `Views/DungeonDetailPage/DungeonDetailPage.xaml.cs:709-712` (4 lines to 3, delta -1)


Base:

```text
 <summary>
<TAB><TAB>Re-applies the dungeon row's notebook icon colour, matching how the floor and area rows
<TAB><TAB>colour theirs when they repopulate: gold once the entity has authored text, dim before.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Re-applies the dungeon row's notebook icon colour, matching how the floor and area rows colour theirs when they repopulate: gold once the entity has authored text, dim before.
 </summary>
```

### T5.8 `Views/DungeonDetailPage/DungeonDetailPage.xaml.cs:997-1000` (4 lines to 3, delta -1)


Base:

```text
 <summary>
<TAB><TAB>Starts a floor drag's visual state: clears whatever a lost earlier drag left behind,
<TAB><TAB>then dims the dragged card in its own slot.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Starts a floor drag's visual state: clears whatever a lost earlier drag left behind, then dims the dragged card in its own slot.
 </summary>
```

### T5.9 `Views/DungeonDetailPage/DungeonDetailPage.xaml.cs:1016-1019` (4 lines to 3, delta -1)


Base:

```text
 <summary>
<TAB><TAB>Ends a floor drag's visual state when the platform reports the drag finished, wherever
<TAB><TAB>it was released.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Ends a floor drag's visual state when the platform reports the drag finished, wherever it was released.
 </summary>
```

### T5.10 `Views/DungeonDetailPage/DungeonDetailPage.xaml.cs:1029-1032` (4 lines to 3, delta -1)


Base:

```text
 <summary>
<TAB><TAB>Ends a floor drag's visual state as soon as a card receives the drop, before that card
<TAB><TAB>decides whether the drop reorders anything.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Ends a floor drag's visual state as soon as a card receives the drop, before that card decides whether the drop reorders anything.
 </summary>
```

### T5.11 `Views/DungeonDetailPage/DungeonDetailPage.xaml.cs:2356-2359` (4 lines to 3, delta -1)


Base:

```text
 <summary>
<TAB><TAB>Closes the notebook when the entity it is open on no longer exists after a reload,
<TAB><TAB>so it cannot keep offering to author something that has been deleted.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Closes the notebook when the entity it is open on no longer exists after a reload, so it cannot keep offering to author something that has been deleted.
 </summary>
```

### T5.12 `Views/DungeonDetailPage/DungeonDetailPage.xaml.cs:2457-2460` (4 lines to 3, delta -1)


Base:

```text
 <summary>
<TAB><TAB>Moves keyboard focus to the reorder affordance of the floor card carrying
<TAB><TAB><paramref name="floorId"/>, or does nothing if no card carries it.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Moves keyboard focus to the reorder affordance of the floor card carrying <paramref name="floorId"/>, or does nothing if no card carries it.
 </summary>
```

### T5.13 `Views/DungeonDetailPage/DungeonDetailPage.xaml.cs:2475-2478` (4 lines to 3, delta -1)


Base:

```text
 <summary>
<TAB><TAB>Accepts a floor drag anywhere over the floor list, including the gaps between cards,
<TAB><TAB>and moves the drop indicator line to the gap the floor would land in.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Accepts a floor drag anywhere over the floor list, including the gaps between cards, and moves the drop indicator line to the gap the floor would land in.
 </summary>
```

### T5.14 `Views/DungeonDetailPage/DungeonDetailPage.xaml.cs:2590-2593` (4 lines to 3, delta -1)


Base:

```text
 <summary>
<TAB><TAB>The element inside <paramref name="child"/> that actually carries a drop target, or
<TAB><TAB><paramref name="child"/> itself when none does.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>The element inside <paramref name="child"/> that actually carries a drop target, or <paramref name="child"/> itself when none does.
 </summary>
```

### T5.15 `Views/DungeonDetailPage/DungeonDetailPage.xaml.cs:2621-2624` (4 lines to 3, delta -1)


Base:

```text
 <summary>
<TAB><TAB>Measures <c>FloorListContainer</c>'s floor cards into the bands the drop resolvers read,
<TAB><TAB>with the card each band belongs to at the same index.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Measures <c>FloorListContainer</c>'s floor cards into the bands the drop resolvers read, with the card each band belongs to at the same index.
 </summary>
```

### T5.16 `Views/DungeonDetailPage/DungeonDetailPage.xaml.cs:2659-2662` (4 lines to 3, delta -1)


Base:

```text
 <summary>
<TAB><TAB>Shows the drop indicator line at the gap a drag over the floor list would land the
<TAB><TAB>dragged floor in, or hides it when there is no such gap.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Shows the drop indicator line at the gap a drag over the floor list would land the dragged floor in, or hides it when there is no such gap.
 </summary>
```

### T5.17 `Views/DungeonDetailPage/DungeonDetailPage.xaml.cs:2709-2712` (4 lines to 3, delta -1)


Base:

```text
 <summary>
<TAB><TAB>Ends a floor drag's visual state: hides the drop indicator line and draws every floor
<TAB><TAB>card at full opacity.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Ends a floor drag's visual state: hides the drop indicator line and draws every floor card at full opacity.
 </summary>
```

### T5.18 `Views/DungeonDetailPage/PaletteThumb.cs:8-14` (7 lines to 4, delta -3)


Base:

```text
 <summary>
<TAB><TAB>The 48x48 object thumbnail rendered by both <see cref="ObjectPaletteView"/> and
<TAB><TAB><see cref="SecondaryPaletteView"/>. The two palettes show the same chip in two places, so
<TAB><TAB>its frame, its image-or-initial content, its two text alternatives and its hover treatment
<TAB><TAB>live here rather than being restated per view, where they had already drifted apart twice
<TAB><TAB>— once in the hover colours, and once in a one-unit image inset.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>The 48x48 object thumbnail rendered by both <see cref="ObjectPaletteView"/> and <see cref="SecondaryPaletteView"/>.
<TAB><TAB>The two palettes show the same chip in two places, so its frame, its image-or-initial content, its two text alternatives and its hover treatment live here rather than being restated per view, where they had already drifted apart twice — once in the hover colours, and once in a one-unit image inset.
 </summary>
```

### T5.19 `Views/DungeonDetailPage/PaletteThumb.cs:33-36` (4 lines to 3, delta -1)


Base:

```text
 <summary>
<TAB><TAB>Adds the hand cursor and the pointer-enter/exit surface and stroke swap to a
<TAB><TAB>thumbnail chip.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Adds the hand cursor and the pointer-enter/exit surface and stroke swap to a thumbnail chip.
 </summary>
```

### T5.20 `Views/DungeonDetailPage/PaletteThumb.cs:72-76` (5 lines to 3, delta -2)


Base:

```text
 <summary>
<TAB><TAB>Builds the empty 48x48 chip both palettes frame their content with: the surface, the
<TAB><TAB>hairline stroke and the tight corner radius, and nothing that depends on what is
<TAB><TAB>inside it.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Builds the empty 48x48 chip both palettes frame their content with: the surface, the hairline stroke and the tight corner radius, and nothing that depends on what is inside it.
 </summary>
```

### T5.21 `Views/DungeonDetailPage/PaletteThumb.cs:104-107` (4 lines to 3, delta -1)


Base:

```text
 <summary>
<TAB><TAB>Builds the object thumbnail chip: the shared frame, the object's image or its initial,
<TAB><TAB>both text alternatives, the tap target and the hover treatment.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Builds the object thumbnail chip: the shared frame, the object's image or its initial, both text alternatives, the tap target and the hover treatment.
 </summary>
```

### T5.22 `Views/DungeonDetailPage/ToolTileView.xaml.cs:6-9` (4 lines to 3, delta -1)


Base:

```text
 <summary>
<TAB><TAB>A single tool chip of the designer's map toolbar: an icon glyph, its keyboard-shortcut
<TAB><TAB>letter, and an outline that lights up while its tool is active.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>A single tool chip of the designer's map toolbar: an icon glyph, its keyboard-shortcut letter, and an outline that lights up while its tool is active.
 </summary>
```

### T5.23 `Views/DungeonDetailPage/ToolTileView.xaml.cs:86-89` (4 lines to 3, delta -1)


Base:

```text
 <summary>
<TAB><TAB>Gets or sets a value indicating whether this tile's tool is the active one, which
<TAB><TAB>outlines the tile and lifts both of its Labels from muted gold to full gold.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Gets or sets a value indicating whether this tile's tool is the active one, which outlines the tile and lifts both of its Labels from muted gold to full gold.
 </summary>
```

### T5.24 `Views/DungeonDetailPage/ToolTileView.xaml.cs:96-99` (4 lines to 3, delta -1)


Base:

```text
 <summary>
<TAB><TAB>Initializes a new instance of <see cref="ToolTileView"/> and wires its tap and cursor
<TAB><TAB>behaviour.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Initializes a new instance of <see cref="ToolTileView"/> and wires its tap and cursor behaviour.
 </summary>
```

### T5.25 `Views/DungeonDetailPage/ZoomLevelGuard.cs:24-29` (6 lines to 4, delta -2)


Base:

```text
 <summary>
<TAB><TAB>Returns the zoom level that follows <paramref name="current"/> when <paramref name="raw"/> is requested.
<TAB><TAB>A non-finite request is rejected and leaves the level where it is, as <c>CanvasPoint</c> and
<TAB><TAB><c>FloorReorderNearest.Resolve</c> reject non-finite coordinates: a NaN would otherwise pass
<TAB><TAB>through the clamp unchanged and an infinity would land on a bound the user never asked for.
 </summary>
```

Target:

```text
 <summary>
<TAB><TAB>Returns the zoom level that follows <paramref name="current"/> when <paramref name="raw"/> is requested.
<TAB><TAB>A non-finite request is rejected and leaves the level where it is, as <c>CanvasPoint</c> and <c>FloorReorderNearest.Resolve</c> reject non-finite coordinates: a NaN would otherwise pass through the clamp unchanged and an infinity would land on a bound the user never asked for.
 </summary>
```
