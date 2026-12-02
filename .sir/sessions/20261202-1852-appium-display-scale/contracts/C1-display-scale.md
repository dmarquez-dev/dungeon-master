<!-- frozen: 20261202-1852-appium-display-scale, Gate 2 -->

# C1 — Display scale for the floor-sidebar Appium size ratchets

Base: `f7a9bed` (`main`). Every `file:line` below was read with `grep -n` on that single file in the
worktree at that commit. Producer of everything in sections 2-5: **T1**. Reader of sections 3-6: **T2**
(README) and the Gate 3 human check.

## 1. Rules (design inputs; not operations)

R1. **Scale source.** The display scale is `GetDpiForWindow(hwnd)` (user32) on the APP's top-level
window, divided by 96. Microsoft Learn,
<https://learn.microsoft.com/windows/win32/api/winuser/nf-winuser-getdpiforwindow>: the return value
"depends on the DPI_AWARENESS of the window" and is 0 for an invalid handle. Measured in the
architect's scratch build on 2026-12-02 from a plain `net10.0` xunit testhost: `GetDpiForWindow(0)`,
`(1)` and `(-1)` each returned 0; on the desktop window (owned by another process) it returned 120.
No element of the app is used as a size reference (the notebook button pins only a 44-DIU minimum
height, `src/DungeonMaster.App/Resources/Theme/Controls.Base.xaml:111-114`).

R2. **Handle source.** The HWND is the UIA `NativeWindowHandle` attribute of the app window element,
`FindByXPath("/*")` — the element `AppSession.PressTab` sends keys to
(`src/DungeonMaster.App.UiTests/AppSession.cs:405`) — read with `GetAttribute("NativeWindowHandle")`.
The text WinAppDriver returns for it has NOT been observed; the parse in section 2 accepts decimal and
`0x` hexadecimal so either spelling is read, and refuses anything else.

R3. **Fail loudly, never fall back.** A handle that does not parse, a zero handle, or a 0 DPI throws,
naming the raw value read. No code path substitutes a factor of 1.0 or skips the conversion: a silent
1.0 recreates the like-for-unlike comparison this session removes.

R4. **P/Invoke form.** `[DllImport("user32.dll")]`, not `[LibraryImport]`. Measured in the architect's
scratch copy of the project under this repository's `Directory.Build.props` (TreatWarningsAsErrors,
AnalysisLevel 10.0, AnalysisMode Recommended, EnforceCodeStyleInBuild): `DllImport` built with
0 Warning(s) 0 Error(s), with a `CS0219` control file proving the probe was compiled; `LibraryImport`
failed with `SYSLIB1062` and `CS0227` (needs `AllowUnsafeBlocks`). So no `.csproj` or
`packages.lock.json` changes.

R5. **No app code changes; no `.xaml` edits; no `.sir/` path in any shipped file.**

## 2. Declarations T1 ships — `src/DungeonMaster.App.UiTests/DisplayScale.cs` (owner T1)

Consumed only inside T1 (by `AppSession.cs`/`FloorSidebarAutomationTests.cs` and by
`DisplayScaleTests.cs`, all T1-owned). They are recorded here as the design T2 documents, **not** as a
cross-task operation.

```csharp
namespace DungeonMaster.App.UiTests;

internal readonly record struct DisplayScale   // kind (struct/class) is T1's choice
{
	internal const int BaselineDpi = 96;
	internal int Dpi { get; }                   // > 0 always
	internal double Factor { get; }             // Dpi / 96.0, unrounded
	internal static DisplayScale FromDpi(int dpi);
	internal double ToDiu(int pixels);          // pixels / Factor, unrounded; any int, negatives included
	internal static nint ParseNativeWindowHandle(string? nativeWindowHandle);
	internal static DisplayScale ForWindow(nint windowHandle);
}
```

Error cases:

| Member | Input | Throws | ParamName | Message must contain |
| --- | --- | --- | --- | --- |
| `FromDpi` | `dpi <= 0` | `ArgumentOutOfRangeException` | `dpi` | the value |
| `ParseNativeWindowHandle` | `null`, empty, whitespace, non-numeric, `0`, `0x0`, `0x` | `ArgumentException` | `nativeWindowHandle` | the raw text in single quotes; `(null)` for null |
| `ForWindow` | a handle for which `GetDpiForWindow` returns 0 | `InvalidOperationException` | — | the handle as `0x` + hexadecimal digits |

Accepted by `ParseNativeWindowHandle`: an optionally `-`-signed decimal integer, or `0x`/`0X` followed by
hexadecimal digits, non-zero, parsed with the invariant culture.

## 3. Thresholds (DIU), declared `internal const int` in `FloorSidebarAutomationTests`

| Const | Value | Base site |
| --- | --- | --- |
| `MinimumToggleEdge` | 23 | `FloorSidebarAutomationTests.cs:152` |
| `MaximumToggleWidth` | 32 (decided at Gate 2, D1: the 40 pixels the old bound allowed at the measured 1.25 scale) | `:165` (40 pixels at base) |
| `MinimumHandleClearance` | 14 | `:179` |

`MaximumTabPresses = 40` (`:189`) is a press count, not a size, and is unchanged.

Every comparison against these three consts compares a DIU value (a `ToDiu` result) with the const. The
base has 5 such assertion sites, `:252`, `:254`, `:364`, `:366`, `:402`, printed by
`grep -n "(MinimumToggleEdge\|(MaximumToggleWidth\|(MinimumHandleClearance" <file>`; the pixel-with-pixel
comparisons at `:362` (`Width > 0`) and `:278` (viewport wider than card) are not converted.

## 4. Fact surface (names T2 documents)

| Fact | Status |
| --- | --- |
| `FloorExpandToggleMeasuresAtLeast23HighAndAtMost32Wide` | renamed from `...AtMost40Wide` (Gate 2, D1). References at base: `FloorSidebarAutomationTests.cs:238` (cref), `:354` (method), `README.md:151` |
| `ControlTheAppWindowDisplayScaleIsAtLeast1AndAtMost5` | new control: reads the scale, logs it, asserts `1.0 <= Factor <= 5.0` |
| `ControlFloorNotebookButtonMeasuresAtLeast23By23` | name unchanged; compares DIU |
| `FloorDragHandleRightEdgeClearsTheScrollViewportRightEdgeByAtLeast14` | name unchanged; compares DIU |
| the other five facts | unchanged |

Pure (no Appium) test class: `DisplayScaleTests` in `src/DungeonMaster.App.UiTests/DisplayScaleTests.cs`,
run alone with
`dotnet test src/DungeonMaster.App.UiTests/DungeonMaster.App.UiTests.csproj --no-build --filter "FullyQualifiedName~DungeonMaster.App.UiTests.DisplayScaleTests"`.

## 5. Log lines (written to `_output`, invariant culture)

L1. **Scale line**, once per measuring session, before its first size line, in every fact that
compares a size with a const in section 3 and in the new control:
`display scale: source=GetDpiForWindow NativeWindowHandle='<raw>' hwnd=0x<HEX> dpi=<int> factor=<decimal>`.

L2. **Size lines**: every logged measured edge or clearance that meets a section 3 const shows both
units, as `<int> px = <decimal> DIU`.

## 6. Gate 3 human check (the only place the Appium facts run)

State: no `DungeonMaster.App.exe` running (`tasklist`); Windows Developer Mode on; WinAppDriver and the
Appium server per README "Prerequisites"; the app built in the session worktree
(`dotnet build src/DungeonMaster.App/DungeonMaster.App.csproj -f net10.0-windows10.0.19041.0 -c Debug`,
README section 1) so that the harness's default path, which resolves from the worktree's repository
root, finds it — or `DM_UITESTS_APP_PATH` set to
`C:\dm-wt\20261202-1852-appium-display-scale\src\DungeonMaster.App\bin\Debug\net10.0-windows10.0.19041.0\win-x64\DungeonMaster.App.exe`.
Actions: `appium --address 127.0.0.1 --port 4723` (README section 2), then from the worktree
`dotnet build src/DungeonMaster.App.UiTests/DungeonMaster.App.UiTests.csproj -v m` and
`dotnet test src/DungeonMaster.App.UiTests/DungeonMaster.App.UiTests.csproj --no-build --filter "FullyQualifiedName~DungeonMaster.App.UiTests.FloorSidebarAutomationTests" --logger "console;verbosity=detailed"`.
Reads: the L1 line (expected on this machine `dpi=120 factor=1.25`, the figure README `:201` records
for 2026-09-14), each L2 line, and the pass/fail of all 10 facts.
