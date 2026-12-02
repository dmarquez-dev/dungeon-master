<!-- frozen: 20261202-0007-floor-sidebar-test-dungeon, Gate 2 -->

# C1 - the create-dungeon popup's two AutomationIds

The boundary between T1 (the app declares the ids on the popup's controls), T2 (the Appium harness looks them up) and T3 (an in-solution guard compares the two). The app and the harness share no assembly: `src/DungeonMaster.App.UiTests/DungeonMaster.App.UiTests.csproj` at `996513b` lists only `PackageReference` items (`:15-19`) and no `ProjectReference`, and the harness drives `DungeonMaster.App.exe` out of process through UI Automation. So the id string is the whole interface. Gate 1 settled that the harness gains no project reference, so the harness restates each id as a literal, exactly as `AppSession.DatabasePathSwitch` restates the app's launch switch (`src/DungeonMaster.App.UiTests/AppSession.cs:33-43`); T3's guard is what binds the two copies.

Every line number below is at `996513b`, read with `grep -n` on the one file named.

## 1. The ids (operations O1 and O2)

| Op | AutomationId value | Element it sits on | How that element is identified without its id | Declared by (canonical home) |
| --- | --- | --- | --- | --- |
| O1 | `CreateDungeonNameEntry` | the MAUI `Entry` for the dungeon name | the one `Entry` element in the file; its `Text` attribute binds `Name` (`CreateDungeonPopup.xaml:84`, binding at `:86`) | T1, `src/DungeonMaster.App/Views/CreateDungeonPopup/CreateDungeonPopup.xaml` |
| O2 | `CreateDungeonConfirmButton` | the MAUI `Button` whose text is `CREATE` | its `Command` attribute binds `CreateCommand` (`CreateDungeonPopup.xaml:124`, binding at `:128`) | T1, same file |

- Both values are compared ordinally (UI Automation `AutomationId` matching through Appium `MobileBy.AccessibilityId`, as `AppSession.WaitForElement` uses at `AppSession.cs:238-239`).
- Each value occurs as an `AutomationId` attribute value exactly once across `src/DungeonMaster.App/**/*.xaml`. At `996513b` neither value occurs anywhere under `src` (`grep -rn "CreateDungeonNameEntry\|CreateDungeonConfirmButton" src --include=*.cs --include=*.xaml --include=*.md`, excluding `obj/` and `bin/`, printed nothing). The nearest existing id is `CreateDungeonButton` (`DungeonListPage.xaml:155`), the list page's floating action button; it is not either of these and is not changed.
- The CANCEL `Button` (`CreateDungeonPopup.xaml:113`) carries no `AutomationId`. The description `Editor` (`:102`) carries none.
- Declaring these ids changes no visible behaviour: `AutomationId` is not the UI Automation `Name` and is not rendered.

## 2. Harness side: owned by T2, in `src/DungeonMaster.App.UiTests/FloorSidebarAutomationTests.cs`

The harness's restatement, declared as members of `FloorSidebarAutomationTests` beside the existing id constants (`:62-98`):

```csharp
private const string CreateDungeonNameEntryId = "CreateDungeonNameEntry";

private const string CreateDungeonConfirmButtonId = "CreateDungeonConfirmButton";
```

- Each name is declared exactly once in that file, as `const string <name> = "<literal>";` with the literal on the same declaration, so a source reader can match it with the same shape `AppSessionSwitchParityTests.cs:50-52` uses for `DatabasePathSwitch`.
- No other file in `src/DungeonMaster.App.UiTests` declares either name.

## 3. Guard side: owned by T3, in `src/DungeonMaster.App.UnitTests/CreateDungeonPopupAutomationIdParityTests.cs`

T3 reads both files from source at test run time, because the harness project is outside `src/DungeonMaster.sln` and is not built beside the guard. Its failure cases:

| Case | How it surfaces |
| --- | --- |
| either source file missing | the fact fails, and its message names the path it looked for; it never skips or returns early |
| the harness file declares the constant zero times or more than once | the fact fails, naming the file and the constant |
| the popup file has zero or more than one element matching the identification in section 1 | the fact fails, naming the file and the element |
| the harness literal differs from that element's `AutomationId` (including the element having none) | the fact fails, naming both values |

## 4. What a mismatch costs at run time

Nothing in a session observes it: the Appium suite needs a running server, which no session command has. At an Appium run, a mismatch surfaces in `AppSession.WaitForElement` as the driver's `NoSuchElementException` after `AppSession.ElementTimeout` (15 seconds, `AppSession.cs:31`), inside the setup of every `FloorSidebarAutomationTests` fact. That is why section 3 exists.
