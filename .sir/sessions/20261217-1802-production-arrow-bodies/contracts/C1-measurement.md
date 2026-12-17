# C1 — Measurement and layout contract: one-line `=>` bodies in the five production projects

Session `20261217-1802-production-arrow-bodies`. Base: `main` at `3c7bbb3` (`3c7bbb32aa0282a8c6b47cb49370630f8acc7baa`).
This contract declares the layout every editing task applies, the instruments that measure it, and the frozen
base and expected values they are judged against. It holds no production code. Every instrument below is a
session instrument: extracted into a task's own scratch directory, run there, never committed. It is the C1 of
`20261216-2320-call-argument-layout` (named *the earlier C1* below) narrowed to the five production projects,
with two census modes added to `ctok.pl` (section 2), one new instrument `shape.pl` (section 5.1), `prove.pl`
extended by three checks (section 6), and `controls.pl` extended by one fixture and five token-control variants
(section 7). `twoarg2.pl`, `fcheck.pl` and `snap.pl` are byte for byte the earlier C1's once its CR bytes are
dropped (architect's check: each block extracted from both contracts, `diff --strip-trailing-cr`, printed
nothing).

Names used throughout:

- `$C` = `C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261217-1802-production-arrow-bodies/contracts` (the main checkout; never the worktree).
- `$WT` = `C:/dm-wt/20261217-1802-production-arrow-bodies` (the worktree the tasks edit).
- `<S>` = the absolute scratch directory the orchestrator hands the task at dispatch.
- *Row 41* = the `.sir/backlog.md` row filed by `20261216-1848-production-call-arguments` that reads "Put on its own
  line, as dotnet-format §7 requires … each one-line `=>` body in the five production projects" (line 41 at
  `3c7bbb3`).

All commands are Git Bash commands. None of them is `git`, and none edits a file in place. Criteria write every
`$C`, `$WT` and path out in full.

## 0. Population and extraction

**0.1 Population.** Every `.cs` file of the five production projects outside `obj/`, `bin/` and `Migrations/`:

```
find C:/dm-wt/20261217-1802-production-arrow-bodies/src/DungeonMaster.Domain C:/dm-wt/20261217-1802-production-arrow-bodies/src/DungeonMaster.Application C:/dm-wt/20261217-1802-production-arrow-bodies/src/DungeonMaster.Infrastructure C:/dm-wt/20261217-1802-production-arrow-bodies/src/DungeonMaster.App.Core C:/dm-wt/20261217-1802-production-arrow-bodies/src/DungeonMaster.App -name '*.cs' -not -path '*/obj/*' -not -path '*/bin/*' -not -path '*/Migrations/*' | sed 's#^C:/dm-wt/20261217-1802-production-arrow-bodies/##' | LC_ALL=C sort
```

At `3c7bbb3` it prints the 210 lines of `files-T5.txt` exactly (architect's run: `diff` printed nothing). A second
count that cannot share its mistake, `git ls-tree -r --name-only 3c7bbb3` over the same five folders filtered to
`.cs` outside `/Migrations/`, printed the same 210 paths (`diff` empty). Per project: DungeonMaster.App 79,
DungeonMaster.Application 76, DungeonMaster.App.Core 23, DungeonMaster.Domain 21, DungeonMaster.Infrastructure 11
(`sed -E 's#^src/(DungeonMaster[^/]*)/.*#\1#' files-T5.txt | sort | uniq -c`).

**0.2 Extraction.** Each instrument sits below between a `# BEGIN <name>` line and a `# END <name>` line, and is
extracted with one command per instrument, the seven commands being:

```
perl -ne 'print if /^# BEGIN twoarg2.pl/../^# END twoarg2.pl/' C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261217-1802-production-arrow-bodies/contracts/C1-measurement.md > <S>/tools/twoarg2.pl
perl -ne 'print if /^# BEGIN ctok.pl/../^# END ctok.pl/' C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261217-1802-production-arrow-bodies/contracts/C1-measurement.md > <S>/tools/ctok.pl
perl -ne 'print if /^# BEGIN fcheck.pl/../^# END fcheck.pl/' C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261217-1802-production-arrow-bodies/contracts/C1-measurement.md > <S>/tools/fcheck.pl
perl -ne 'print if /^# BEGIN shape.pl/../^# END shape.pl/' C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261217-1802-production-arrow-bodies/contracts/C1-measurement.md > <S>/tools/shape.pl
perl -ne 'print if /^# BEGIN snap.pl/../^# END snap.pl/' C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261217-1802-production-arrow-bodies/contracts/C1-measurement.md > <S>/tools/snap.pl
perl -ne 'print if /^# BEGIN prove.pl/../^# END prove.pl/' C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261217-1802-production-arrow-bodies/contracts/C1-measurement.md > <S>/tools/prove.pl
perl -ne 'print if /^# BEGIN controls.pl/../^# END controls.pl/' C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261217-1802-production-arrow-bodies/contracts/C1-measurement.md > <S>/tools/controls.pl
```

`controls.pl` proves the extraction: a mis-extracted instrument does not reproduce `controls-expected.txt`.

**0.3 Files in this directory.** `files-T1.txt` … `files-T4.txt` list each editing task's files (paths relative to
`$WT`, one per line); the four lists are pairwise disjoint (architect's `cat files-T[1-4].txt | sort | uniq -d`
printed nothing) and together hold exactly the 30 files that hold a census line at `3c7bbb3` (section 2.2).
`files-T5.txt` lists the whole 210-file population. The other frozen data files are described in section 8.

## 1. Layout rules

The discipline: backend.md carries the *.NET Format* text. §7 *Lambda Expressions* (composed backend.md lines
335-362): "Everything after `=>` goes on a new line, indented one level", with a single-line lambda body in a
chain, a multi-line lambda body, and expression-bodied members as its examples. §5 *Blank Lines Within Method
Bodies* (backend.md lines 227-274). Tabs only, one tab per level, CRLF (`.editorconfig` lines 4 and 8). In the
examples `→` stands for one tab; a `before:` line is the line at `3c7bbb3`, the `after:` lines are what the task
leaves. Every example is a real site, cited by its base line. `sites-3c7bbb3.txt` lists every site (section 8.1).

A *site* is a `=>` that `ctok.pl arrow` prints at `3c7bbb3` (section 2): a `=>` in code whose body text sits on
the `=>` line, that is not a switch-expression arm's own `=>`. There are 91, on 89 base lines, in 30 files.

### 1.1 The move

**A1 — the body leaves the `=>` line.** Everything after the `=>` on its line moves to a new line inserted
directly after it, indented exactly one tab deeper than the line that holds the `=>`. The `=>` line keeps
everything up to and including `=>` and ends there, with no trailing whitespace. The moved text keeps its own
spacing. This covers expression-bodied methods, properties and operators, `get`/`set`/`init` accessors, and
lambdas wherever they stand (discussion D3).

```
before: →public DbSet<Dungeon> Dungeons => Set<Dungeon>();
after:  →public DbSet<Dungeon> Dungeons =>
        →→Set<Dungeon>();
```
(`src/DungeonMaster.Infrastructure/Persistence/AppDbContext.cs` line 17, a property. A method:
`src/DungeonMaster.App/ViewModels/CreateDungeonViewModel.cs` line 49, `→private bool CanCreate() => !string.IsNullOrWhiteSpace(Name);`
becomes `→private bool CanCreate() =>` / `→→!string.IsNullOrWhiteSpace(Name);`.)

An accessor (41 sites, all `get`):
```
before: →→get => (AreaItem?)GetValue(AreaProperty);
        →→set =>
        →→→SetValue(
after:  →→get =>
        →→→(AreaItem?)GetValue(AreaProperty);
        →→set =>
        →→→SetValue(
```
(`src/DungeonMaster.App/Controls/AreaSidebarItem/AreaSidebarItem.xaml.cs` lines 100-102; the `set` below it is
already in form and stays.) `src/DungeonMaster.Domain/ValueObjects/CanvasPoint.cs` line 64, `→→get => x;`, becomes
`→→get =>` / `→→→x;` above an `init =>` already in form.

A lambda that is a call argument, in a call that is itself wrapped:
```
before: →→_scrollZoomSubscription ??= new DungeonMaster.App.Core.Interop.CapturedSubscription<Microsoft.UI.Xaml.FrameworkElement>(
        →→→() => MapCanvas.Handler?.PlatformView as Microsoft.UI.Xaml.FrameworkElement,
        →→→element => element.PointerWheelChanged += OnMapScrollWheel,
        →→→element => element.PointerWheelChanged -= OnMapScrollWheel);
after:  →→_scrollZoomSubscription ??= new DungeonMaster.App.Core.Interop.CapturedSubscription<Microsoft.UI.Xaml.FrameworkElement>(
        →→→() =>
        →→→→MapCanvas.Handler?.PlatformView as Microsoft.UI.Xaml.FrameworkElement,
        →→→element =>
        →→→→element.PointerWheelChanged += OnMapScrollWheel,
        →→→element =>
        →→→→element.PointerWheelChanged -= OnMapScrollWheel);
```
(`src/DungeonMaster.App/Views/DungeonDetailPage/DungeonDetailPage.xaml.cs` lines 632-635.) What followed the body on
its line — the `,` or `)` that ends it and anything after that — stays attached to the body's last text.

A lambda in a chain, with the call's tail after it:
```
before: →→→→→→var lastGoodName = _viewModel.FloorList.Items
        →→→→→→→.FirstOrDefault(floorItem => floorItem.Id == e.FloorId.Value)?.Areas
        →→→→→→→.FirstOrDefault(areaItem => areaItem.Id == e.Id)?.Name;
after:  →→→→→→var lastGoodName = _viewModel.FloorList.Items
        →→→→→→→.FirstOrDefault(floorItem =>
        →→→→→→→→floorItem.Id == e.FloorId.Value)?.Areas
        →→→→→→→.FirstOrDefault(areaItem =>
        →→→→→→→→areaItem.Id == e.Id)?.Name;
```
(`DungeonDetailPage.xaml.cs` lines 821-823. The chain lines stay where they are; only the bodies move.) A lambda
elsewhere: `src/DungeonMaster.App/Views/DungeonDetailPage/ControlsPaletteView.xaml.cs` line 74, `→→tap.Tapped += (_, _) => action();`,
becomes `→→tap.Tapped += (_, _) =>` / `→→→action();`; `src/DungeonMaster.App/Behaviors/HoverOrLongPressBehavior.cs`
line 39, in a constructor initializer, `→→: this(static bindable => new DispatcherLongPressTimer(bindable.Dispatcher))`,
becomes `→→: this(static bindable =>` / `→→→new DispatcherLongPressTimer(bindable.Dispatcher))`. Inside an `if`
header, `DungeonDetailPage.xaml.cs` line 1191, `→→if (currentFloor?.Areas.Any(areaItem => areaItem.Id == area.Id) != true)`
becomes `→→if (currentFloor?.Areas.Any(areaItem =>` / `→→→areaItem.Id == area.Id) != true)`.

**A2 — two sites on one line: outermost first.** When a moved body holds a further site, A1 applies to it again
on the line the body landed on, so its body goes one tab deeper than that line.

```
before: →→→.FirstOrDefault(floorItem => floorItem.Areas.Any(areaItem => areaItem.Id == area.Id))
after:  →→→.FirstOrDefault(floorItem =>
        →→→→floorItem.Areas.Any(areaItem =>
        →→→→→areaItem.Id == area.Id))
```
(`DungeonDetailPage.xaml.cs` line 1143, in the expression-bodied member `FloorIdOf`. The other two-site line is
`src/DungeonMaster.App/Assets/ObjectAssets/ObjectPackRegistry.cs` line 59: `→→→→→g => (IReadOnlyList<ObjectKind>)g.Select(kv => kv.Key).ToList());`
becomes `→→→→→g =>` / `→→→→→→(IReadOnlyList<ObjectKind>)g.Select(kv =>` / `→→→→→→→kv.Key).ToList());`.)

**A3 — a multi-line body moves as a block.** When the body continues past the `=>` line, every later line of the
body, up to the line holding the token that ends it (the `;`, `,` or unmatched closer after it), moves by the same
number of tabs as the body's first text moved. Blank lines inside the block stay empty.

```
before: →private Floors.Floor? FindFloor(Guid floorId) => _floors.FirstOrDefault(floor =>
        →→floor.Id == floorId);
after:  →private Floors.Floor? FindFloor(Guid floorId) =>
        →→_floors.FirstOrDefault(floor =>
        →→→floor.Id == floorId);
```
(`src/DungeonMaster.Domain/Entities/Dungeons/DungeonMethods.cs` lines 454-455: the body's first text moves from the
`=>` line to a new line at two tabs, and line 455, a line of the body, moves by one tab with it. This is the only
site at `3c7bbb3` whose body runs past its line apart from the A4 sites.) No moved block holds a line that starts
inside a multi-line string or comment (the architect's transformer stops on one, and stopped on none).

**A4 — a body whose line opens with `=>` (discussion D4).** The `=>` and the whitespace after it leave the body's
line and go to the end of the line before it, after one space. The body stays on its line and, with every later
line of the body, moves to one tab deeper than the line that now holds the `=>`. No line is added.

```
before: →public async Task<DungeonDetailDto?> HandleAsync(
        →→GetDungeonDetailQuery query,
        →→CancellationToken cancellationToken)
        →→=> await readRepository.GetDetailAsync(
        →→→query.Id,
        →→→cancellationToken);
after:  →public async Task<DungeonDetailDto?> HandleAsync(
        →→GetDungeonDetailQuery query,
        →→CancellationToken cancellationToken) =>
        →→→await readRepository.GetDetailAsync(
        →→→→query.Id,
        →→→→cancellationToken);
```
(`src/DungeonMaster.Application/Features/Dungeons/Queries/GetDungeonDetail/GetDungeonDetailQueryHandler.cs` lines
16-19. The same in `GetDungeons/GetDungeonsQueryHandler.cs` lines 16-17 (one body line) and
`GetFloorDetail/GetFloorDetailQueryHandler.cs` lines 17-21 (four), both in the same `Features/Dungeons/Queries`
folder.) The body goes to three tabs because the line holding `=>` is a parameter line at two: "one tab deeper
than the line that holds `=>`" (D3). The repository already has this shape at `3c7bbb3`:
`src/DungeonMaster.Application/Common/Handlers/MutationOutcomeExtensions.cs` lines 32-37 (`→→string notFoundMessage) =>`,
body `→→→outcome.ToResult(`, arguments at four tabs) and `src/DungeonMaster.App.Core/Map/TileCoordinateHelper.cs`
lines 50-53 (repaired to this depth by the earlier session's R-ARROWIND). These three files' LF and blank counts
do not change; their line structure does (section 8.1).

**A5 — shapes the rules cover that do not occur at `3c7bbb3`.** Each is listed so that a reviewer meeting one
knows it is new, not a site: an operator, a `set =>` or an `init =>` with its body on its line (`ctok.pl arrow`
prints 0 `operator`, `set` and `init` lines over the 210 files; A1 would apply); a one-line accessor list
`{ get => x; }` (`git grep -c -E '\{[[:space:]]*(get|set|init)[[:space:]]*=>' 3c7bbb3 -- 'src/*.cs'` printed
nothing over all of `src`, while the same predicate printed 1 on the fixture line `→public int X { get => x; }`);
a body that is itself a switch expression on the `=>` line (none: every such member at `3c7bbb3` already has
`=>` ending its line, as `src/DungeonMaster.App/Behaviors/HandCursorBehavior.cs` lines 145-151 and
`src/DungeonMaster.App/Platforms/Windows/PlatformCanvasCursor.Windows.cs` lines 60-68 show: `=>` / `→→shape switch` /
`→→{` / arms at three tabs / `→→};`, and a body moved onto such a line would take its braces and arms with it by
A3); and a block body opened on the `=>` line (`=> {`, class `block`: 0 lines). None of these is edited by this
session; the census prints any that appears.

### 1.2 Blank lines

**B1 — a blank line after a statement that the move leaves spanning lines (discussion D6).** §5: "Add a blank
line before a statement when … the preceding statement spans multiple lines". Within a method, accessor,
local-function, lambda or `case` block, after a *simple statement* (an expression statement, a local declaration,
`return`, `throw`, `await …;`) that holds a site, insert exactly one blank line after its last line when the next
line, skipping preprocessor lines, is neither blank nor starts with `}`; when the next line is a comment the blank
goes before the comment. B1 does not apply to member declarations (expression-bodied members, accessors,
constructor initializers, field initializers), nor to a compound statement whose header holds the site (`if`,
`while`, `foreach`, `using (…)`, …). No other blank line is added or removed.

20 simple statements hold the 27 statement-level sites. 12 are already followed by a blank line or a `}`; the 8
others take a B1 blank, the `B1` entries of `sites-3c7bbb3.txt`, each naming the base line of the statement's
last line: `src/DungeonMaster.App/MauiProgram.cs` 166, `ControlsPaletteView.xaml.cs` 74, `ObjectPaletteView.xaml.cs`
290 (both in `src/DungeonMaster.App/Views/DungeonDetailPage`), and `DungeonDetailPage.xaml.cs` 186, 855, 1190, 2457,
2801. In none of the 8 is the next line a comment or a preprocessor line. The 4 compound statements (the `if`
headers at `DungeonDetailPage.xaml.cs` 960-961, 1191, 2432 and 2461-2462) are each followed by a blank line already.

```
before: →→builder.Services.AddTransient<Func<CreateDungeonPopup>>(
        →→→sp => sp.GetRequiredService<CreateDungeonPopup>);
        →→builder.Services.AddTransient<DungeonDetailViewModel>();
after:  →→builder.Services.AddTransient<Func<CreateDungeonPopup>>(
        →→→sp =>
        →→→→sp.GetRequiredService<CreateDungeonPopup>);

        →→builder.Services.AddTransient<DungeonDetailViewModel>();
```
(`MauiProgram.cs` lines 165-167. The statement already spanned two lines at the base without a blank after it;
D6 gives it one now that the move touches it. `DungeonDetailPage.xaml.cs` 183-187 is the same case.)

### 1.3 Kept (not moved)

- **K1 — switch-expression arms (discussion D2, Gate 1 E1).** Every arm's own `=>` stays with its body on one
  line, and the arm is not otherwise touched. `ctok.pl arms` prints 78 such lines at `3c7bbb3`, in 5 files:
  `src/DungeonMaster.App/Assets/ObjectAssets/ObjectKindInfo.cs` 61, `src/DungeonMaster.App/Platforms/Windows/PlatformCanvasCursor.Windows.cs`
  5, `DungeonDetailPage.xaml.cs` 5, `src/DungeonMaster.App/Graphics/FloorMapDrawable.cs` 4,
  `src/DungeonMaster.App/Behaviors/HandCursorBehavior.cs` 3 (`cut -d: -f1 arms-base-3c7bbb3.txt | sort | uniq -c`).
  Two of the 30 edited files hold arms: `FloorMapDrawable.cs` (T3) and `DungeonDetailPage.xaml.cs` (T4).
- **K2 — a `=>` inside an interpolation hole (discussion D5).** `src/DungeonMaster.Application/DependencyInjection.cs`
  line 179, `marker => marker.Name` inside `$"… ({string.Join(", ", markers.Select(marker => marker.Name))}) …"`:
  the tokenizer keeps the whole interpolated string as one literal token, so moving the lambda would change a
  literal. It is the only `=>` in a comment or literal in the 210 files: a count over every comment, preprocessor
  and literal token of the 210 files (the section 4 tokenizer) found 1 `=>`, this one, and 0 in comments. The file
  is not edited.

## 2. ARROW and ARMS — the census

`ctok.pl arrow` reads the token stream of section 4, in which comments, preprocessor lines, and string and char
literals (interpolation holes included) are single tokens, so a `=>` inside them is never seen. For every `=>`
code token it prints `<file>:<line>: => <class>` unless (a) the `=>` is the last code token on its line (a
trailing comment does not count), or (b) it is a switch-expression arm's own `=>`: the innermost bracket around
it is a `{` directly preceded by the keyword `switch`, and it is the first `=>` at that level since the `{` or the
last `,` at that level. A second `=>` in the same arm (a lambda as an arm's value) is reported; none occurs at
`3c7bbb3`. `ctok.pl arms` prints `<file>:<line>: => arm` for exactly the arms (b) leaves out whose `=>` does not
end its line.

The class names the shape, for the record and for review; the census's verdict is that a line is printed at all.
`lead` (the `=>` starts its line), `block` (`{` follows on the line), `get`/`set`/`init` (the token before `=>`),
`lambda-arg` (directly inside a call's parentheses, constructor initializers included), `lambda-chain` (the same,
where the call is a member access whose `.` starts its line), `method`, `property`, `operator` (an
expression-bodied member of a type, or a local function), `lambda` (any other lambda: an assignment, a field
initializer) and `other`.

**2.1 Fixture.** `fx-arrow.cs`, written by `controls.pl` (section 7). Must report, one line each: a method (line 3),
a property (4), an operator and a conversion operator (5, 6), `get` (9), `set` (10), `init` in a one-line accessor
list (12), a method whose body is a switch expression (13), a leading-`=>` body (19), a field-initializer lambda
(20), a lambda argument (23), a lambda in a chain (25), an assigned lambda (27), a block lambda opened on its line
(42), a local function (44), two nested lambdas on one line (45, twice), a `static` lambda argument (46). Must not
report: the arms of the switch expression that is a member's body (15, 16) and of one in a statement (30-32, one
with an `or` pattern), a `=>` in a string (34), a verbatim string (35), a comment (36) and an interpolation hole
(37), a lambda whose body is already on the next line (38), and one whose `=>` is followed only by a comment (40).
`ctok.pl arms` prints exactly lines 15, 16, 30, 31 and 32. The 18 ARROW and 5 ARMS lines are in
`controls-expected.txt`.

**2.2 Base figures at `3c7bbb3`.** Over the 210 files `ctok.pl arrow` prints 91 lines (`arrow-base-3c7bbb3.txt`),
on 89 base lines in 30 files. By class (`awk '{print $NF}' arrow-base-3c7bbb3.txt | sort | uniq -c`): `get` 41,
`lambda-arg` 26, `lambda-chain` 8, `method` 6, `property` 6, `lead` 3, `lambda` 1; `set`, `init`, `operator`,
`block` and `other` 0. By project (`sed -E 's#^src/(DungeonMaster[^/]*)/.*#\1#' arrow-base-3c7bbb3.txt | sort | uniq -c`):
DungeonMaster.App 80 lines in 21 files, DungeonMaster.App.Core 4 in 3, DungeonMaster.Application 3 in 3,
DungeonMaster.Domain 3 in 2, DungeonMaster.Infrastructure 1 in 1 (files by the same `sed` over
`cut -d: -f1 arrow-base-3c7bbb3.txt | sort -u`). At the tip it prints nothing (`arrow-tip-expected.txt` is empty),
and `ctok.pl arms` prints the 78 K1 lines, their line numbers moved by the lines added above them
(`arms-tip-expected.txt`).

**2.3 Two counts of the same population.** The discussion's sizing grep (`git grep -n -E '=>[[:space:]]*[^[:space:]]' 3c7bbb3 -- 'src/DungeonMaster.Domain/*.cs' 'src/DungeonMaster.Application/*.cs' 'src/DungeonMaster.Infrastructure/*.cs' 'src/DungeonMaster.App.Core/*.cs' 'src/DungeonMaster.App/*.cs' ':!*/Migrations/*'`)
prints 168 lines over the 210 files. They split, with no line left over and none counted twice, into the 89 base
lines `ctok.pl arrow` prints, the 78 lines `ctok.pl arms` prints, and K2's one line (architect's `comm` of the
three `file:line` key sets against the grep's). The census therefore misses no `=>` the grep can see, and every
line it leaves out is K1 or K2. The grep cannot see a `=>` ending its line, which is out of scope by definition.

## 3. What the build does and does not check

`Directory.Build.props` sets `TreatWarningsAsErrors` and `EnforceCodeStyleInBuild`; `.editorconfig` line 65 makes
IDE0055 a warning. Architect's runs on transformed copies (section 9.2):

- the tree with all 30 files transformed by section 1 built with `0 Warning(s)` and `0 Error(s)`, so no shape of
  section 1 trips IDE0055 or any other analyzer;
- a space injected before the `;` of the moved body `→→→x;` at `src/DungeonMaster.Domain/ValueObjects/CanvasPoint.cs`
  line 65 of the transformed file failed `dotnet build src/DungeonMaster.Domain/DungeonMaster.Domain.csproj --no-incremental`
  with `CanvasPoint.cs(65,5): error IDE0055: Fix formatting`, so the build style-checks these files;
- the same body under-indented to two tabs (`→→get =>` / `→→x;`) built with `0 Warning(s)` and `0 Error(s)`, so the
  build does not check the indentation section 1 prescribes: `ctok.pl wrapind` (its `=> arrowind` line) and
  `shape.pl`'s `IND` hash do.

`src/DungeonMaster.App.UiTests` is not in `src/DungeonMaster.sln` (`grep -c UiTests src/DungeonMaster.sln` printed 0)
and its project file holds no `ProjectReference` (`grep -c ProjectReference` printed 0): no production file is
compiled by its build, and no file of it changes, so this session does not build it.

## 4. CTOK — token stream and census modes

`ctok.pl hash` is the D7 comparison: the file's tokens with all whitespace outside literals and comments dropped.
Moving a body to its own line leaves the hash unchanged; changing, adding, removing or merging a token, or changing
whitespace inside a string or a comment, changes it. `partwrap` and `wrapind` are the earlier C1's census modes,
unchanged; `wrapind`'s `=> arrowind` line is the body-indentation check of A1-A4 (a `=>` ending its line whose
body's first line is not exactly one tab deeper). `arrow` and `arms` are section 2's.

**4.0 Changes to the earlier `ctok.pl`.** Two modes added, `arrow` and `arms` (one block of code before the final
`else`), the header comment rewritten and the usage `die` line extended to name them. Nothing else changed
(architect's `diff --strip-trailing-cr` of the two extracted blocks: 7 lines removed, all comment or the `die`
line; 95 added), and over the 210 files the earlier and the new `ctok.pl` print identical `hash`, `partwrap` and
`wrapind` output (`cmp` of each pair printed nothing).

```perl
# BEGIN ctok.pl
# CTOK -- C# token stream per file and three layout census modes (C1 section 4).
# Session instrument of 20261217-1802-production-arrow-bodies; never committed. It is the ctok.pl of
# 20261216-2320-call-argument-layout C1 section 4 (itself the ctok.pl of 20261216-1848-production-call-
# arguments with its two corrections) with two modes added, arrow and arms (C1 section 2). The modes
# hash, list, partwrap and wrapind are unchanged.
# Usage: perl ctok.pl hash <file>...      prints  <file> TOKENS=<n> SHA=<sha256 of the tokens joined by NUL>
#        perl ctok.pl list <file>         prints  <line>\t<token> for every token (diagnosis only)
#        perl ctok.pl partwrap <file>...  prints  <file>:<line>: <callee> args=<n> partwrap
#        perl ctok.pl arrow <file>...     prints  <file>:<line>: => <class>, for every '=>' in code whose body
#            text sits on the '=>' line: not a switch-expression arm's own '=>', not a '=>' that ends its
#            line's code, and never a '=>' inside a comment, a preprocessor line, a string or char literal
#            or an interpolation hole (the tokenizer keeps those whole). <class> is lead (the '=>' starts
#            its line), block ('{' follows on the line), get, set, init, method, property, operator,
#            lambda-arg (a lambda directly inside a call's parentheses), lambda-chain (the same, the call
#            a member access whose '.' starts its line), lambda (any other lambda) or other.
#        perl ctok.pl arms <file>...      prints  <file>:<line>: => arm, for every switch-expression arm whose
#            body text sits on its '=>' line (the population arrow leaves out; Gate 1 D2)
#        perl ctok.pl wrapind <file>...   prints  <file>:<line>: <callee> args=<n> wrapind, for a call whose
#            '(' ends its line's code and some argument does not start its own line exactly one tab deeper
#            than the '(' line; <file>:<line>: => arrowind, for a '=>' ending its line's code whose body
#            (anything but '{') does not start exactly one tab deeper; and <file>:<line>: [ collind or
#            <file>:<line>: { braceind, for a '[' or '{' ending its line's code whose first enclosed token
#            does not start exactly one tab deeper, or whose closer, when it starts its line, is not at the
#            opener line's depth
# Whitespace (space, tab, CR, LF, FF, VT) outside literals and comments separates tokens and is dropped.
# One token each, kept byte for byte: a // comment (to end of line, CR excluded), a /* */ comment, a
# preprocessor line (# first on its line, to end of line), a string literal of any kind -- regular "..",
# verbatim @".." with "" escapes, interpolated $".." and $@".." / @$".." with every {hole} kept verbatim
# inside the token, raw $*""".."""* -- and a char literal. Identifiers (with an optional leading @),
# numbers, and the multi-character operators listed in @ops are one token each; any other character is
# a token of its own. A leading UTF-8 BOM is not a token (BOM state is checked separately).
use strict; use warnings;
use Digest::SHA qw(sha256_hex);
my @ops = ('>>>=', '>>=', '<<=', '??=', '...', '=>', '==', '!=', '<=', '>=', '&&', '||', '++', '--',
	'+=', '-=', '*=', '/=', '%=', '&=', '|=', '^=', '??', '?.', '::', '->', '..', '<<');
my $opre = join '|', map { quotemeta } @ops;
my ($s, $line);
sub skip_hole {	# at the char after '{' of an interpolation hole; advance past the matching '}'
	my $depth = 0;
	while (pos($s) < length $s) {
		if ($s =~ /\G[^"'{}\/@\$]+/gc) { next }
		if ($s =~ /\G\{/gc) { $depth++; next }
		if ($s =~ /\G\}/gc) { return if $depth == 0; $depth--; next }
		if (lex_literal()) { next }
		$s =~ /\G./gcs;
	}
	die "unterminated interpolation hole\n";
}
sub lex_literal {	# a string or char literal at pos; returns 1 and advances, or 0
	my $start = pos($s);
	if ($s =~ /\G(\$*)("{3,})/gc) {	# raw
		my $q = $2;
		$s =~ /\G.*?\Q$q\E/gcs or die "unterminated raw string at line $line\n";
		return 1;
	}
	if ($s =~ /\G(?:\$+\@|\@\$+)"/gc) {	# interpolated verbatim
		while (1) {
			if ($s =~ /\G[^"{]+/gc) { next }
			if ($s =~ /\G""/gc || $s =~ /\G\{\{/gc) { next }
			if ($s =~ /\G\{/gc) { skip_hole(); next }
			if ($s =~ /\G"/gc) { return 1 }
			die "unterminated verbatim interpolated string at line $line\n";
		}
	}
	if ($s =~ /\G\@"/gc) {	# verbatim
		$s =~ /\G(?:[^"]|"")*"/gc or die "unterminated verbatim string at line $line\n";
		return 1;
	}
	if ($s =~ /\G\$+"/gc) {	# interpolated
		while (1) {
			if ($s =~ /\G[^"\\{\r\n]+/gc) { next }
			if ($s =~ /\G\\./gcs || $s =~ /\G\{\{/gc) { next }
			if ($s =~ /\G\{/gc) { skip_hole(); next }
			if ($s =~ /\G"/gc) { return 1 }
			die "unterminated interpolated string at line $line\n";
		}
	}
	if ($s =~ /\G"(?:[^"\\\r\n]|\\.)*"/gc) { return 1 }
	if ($s =~ /\G'(?:[^'\\\r\n]|\\.)+'/gc) { return 1 }
	pos($s) = $start;
	return 0;
}
sub tokens {	# returns list of [line, text]
	my ($file) = @_;
	open my $fh, '<:raw', $file or die "$file: $!";
	local $/;
	$s = <$fh>;
	close $fh;
	$s =~ s/\A\xEF\xBB\xBF//;
	$line = 1;
	my @t;
	my $bol = 1;
	pos($s) = 0;
	while (pos($s) < length $s) {
		if ($s =~ /\G([ \t\r\n\f\x0B]+)/gc) { my $w = $1; my $n = ($w =~ tr/\n//); $line += $n; $bol = 1 if $n; next }
		my $start = pos($s);
		my $tline = $line;
		if ($bol && $s =~ /\G#[^\r\n]*/gc) { }
		elsif ($s =~ /\G\/\/[^\r\n]*/gc) { }
		elsif ($s =~ /\G\/\*.*?\*\//gcs) { }
		elsif (lex_literal()) { }
		elsif ($s =~ /\G\@?[A-Za-z_][A-Za-z0-9_]*/gc) { }
		elsif ($s =~ /\G[0-9][0-9A-Za-z_]*(?:\.[0-9][0-9A-Za-z_]*)?/gc) { }
		elsif ($s =~ /\G(?:$opre)/gc) { }
		else { $s =~ /\G./gcs }
		my $text = substr($s, $start, pos($s) - $start);
		$line += ($text =~ tr/\n//);
		$bol = 0;
		push @t, [$tline, $text];
	}
	return @t;
}
my %kw = map { $_ => 1 } qw(if for foreach while switch using lock catch when nameof typeof sizeof default return var);
sub gend {	# $tk->[$i] is '<': index of the '>' closing a generic argument list opened there, or -1
	my ($tk, $i) = @_;
	return -1 unless $i > 0 && $tk->[$i - 1][1] =~ /^\@?[A-Za-z_][A-Za-z0-9_]*$/;
	my ($a, $p) = (0, 0);
	for my $j ($i .. $#$tk) {
		my $x = $tk->[$j][1];
		if ($x eq '<') { $a++; next }
		if ($x eq '>') {
			$a--;
			next if $a > 0;
			my $n = $j < $#$tk ? $tk->[$j + 1][1] : ';';
			return $n =~ /^(?:\(|\)|\]|\}|:|;|,|\.|\?|\?\.|==|!=|\||\^|&&|\|\||&|\[|>|\{)$/ ? $j : -1;
		}
		if ($x eq '(') { $p++; next }
		if ($x eq ')') { return -1 if $p == 0; $p--; next }
		next if $x =~ /^(?:\@?[A-Za-z_][A-Za-z0-9_]*|,|\.|\?|\[|\]|::)$/;
		return -1;
	}
	return -1;
}
my $mode = shift @ARGV // '';
my (@files, %show);
if (@ARGV >= 3 && $ARGV[0] eq q{--root}) {	# --root <dir> <listfile>: names in the list are relative to <dir>, and are printed as listed
	my ($root, $list) = @ARGV[1, 2];
	open my $lh, q{<}, $list or die "$list: $!";
	while (my $r = <$lh>) { $r =~ s/\s+\z//; next if $r eq q{}; push @files, "$root/$r"; $show{"$root/$r"} = $r }
	close $lh;
}
else { @files = @ARGV; $show{$_} = $_ for @files }
if ($mode eq 'hash') {
	for my $file (@files) {
		my @t = tokens($file);
		printf "%s TOKENS=%d SHA=%s\n", $show{$file}, scalar @t, sha256_hex(join "\0", map { $_->[1] } @t);
	}
}
elsif ($mode eq 'list') {
	print "$_->[0]\t$_->[1]\n" for tokens($files[0]);
}
elsif ($mode eq 'partwrap') {
	for my $file (@files) {
		my @t = tokens($file);
		open my $fh, '<:raw', $file or die "$file: $!";
		my @src = <$fh>;
		close $fh;
		my @code = grep { $t[$_][1] !~ m{^(?://|/\*|#)} } 0 .. $#t;	# indexes of non-comment tokens
		my @tk = map { $t[$_] } @code;
		for my $k (1 .. $#tk) {
			next unless $tk[$k][1] eq '(';
			my $c = $k - 1;
			if ($tk[$c][1] eq '>') {	# generic argument list: walk back to its '<'
				my $d = 0;
				my $j = $c;
				for (; $j >= 0; $j--) {
					my $x = $tk[$j][1];
					if ($x eq '>') { $d++ } elsif ($x eq '<') { $d--; last if $d == 0 }
					elsif ($x !~ /^(?:[A-Za-z_@][A-Za-z0-9_]*|,|\.|\?|\[|\]|::)$/) { $j = -1; last }
				}
				next if $j < 1;
				$c = $j - 1;
			}
			my $callee = $tk[$c][1];
			next unless $callee =~ /^\@?[A-Za-z_][A-Za-z0-9_]*$/;
			next if $kw{$callee};
			my $l = $tk[$k][0];
			(my $pre = $src[$l - 1]) =~ s/\r?\n\z//;
			my $col = 0;
			if ($pre =~ /^\s*(?:public|private|internal|protected|static|async|override|sealed)\b/) {
				my $upto = substr($pre, 0, index($pre, '(') >= 0 ? index($pre, '(') : length $pre);
				next if $upto !~ /=/;
			}
			my ($d, $m, @commas) = (0, -1);
			for (my $j = $k + 1; $j <= $#tk; $j++) {
				my $x = $tk[$j][1];
				if ($x eq '<') { my $g = gend(\@tk, $j); if ($g > 0) { $j = $g; next } }
				if ($x eq '(' || $x eq '[' || $x eq '{') { $d++ }
				elsif ($x eq ')' || $x eq ']' || $x eq '}') { if ($d == 0) { $m = $j; last } $d-- }
				elsif ($x eq ',' && $d == 0) { push @commas, $j }
			}
			next if $m < 0 || !@commas;
			next if $callee eq 'async' && $m < $#tk && $tk[$m + 1][1] eq '=>';
			next if $tk[$m][0] == $l;	# opens and closes on one line: TWOARG2's population
			my $partial = $tk[$k + 1][0] == $l;
			for my $j (@commas) { $partial = 1 if $tk[$j + 1][0] == $tk[$j][0] }
			printf "%s:%d: %s args=%d partwrap\n", $show{$file}, $l, $callee, @commas + 1 if $partial;
		}
	}
}
elsif ($mode eq 'wrapind') {
	for my $file (@files) {
		my @t = tokens($file);
		open my $fh, '<:raw', $file or die "$file: $!";
		my @src = <$fh>;
		close $fh;
		my @ind = map { /^(\t*)/; length $1 } @src;
		my @tk = grep { $_->[1] !~ m{^(?://|/\*|#)} } @t;	# code tokens only
		my (%first, %last, %close, @open);
		for my $j (reverse 0 .. $#tk) { $first{$tk[$j][0]} = $j }
		for my $j (0 .. $#tk) { $last{$tk[$j][0]} = $j }
		for my $j (0 .. $#tk) {	# matching closer of every '(', '[' and '{'
			my $y = $tk[$j][1];
			if ($y eq '(' || $y eq '[' || $y eq '{') { push @open, $j }
			elsif ($y eq ')' || $y eq ']' || $y eq '}') { my $o = pop @open; $close{$o} = $j if defined $o }
		}
		for my $k (1 .. $#tk - 1) {
			my $x = $tk[$k][1];
			my $l = $tk[$k][0];
			next unless $last{$l} == $k;	# only a token that ends its line's code
			if ($x eq '[' || $x eq '{') {	# collection expression or brace: contents one tab deeper, closer at the opener line's depth
				next if $x eq '[' && $tk[$k - 1][1] =~ /^(?:\@?[A-Za-z_][A-Za-z0-9_]*|\)|\]|\?|!)$/;	# an indexer
				my $c = $close{$k};
				next if !defined $c || $c == $k + 1;
				my $bad = $ind[$tk[$k + 1][0] - 1] != $ind[$l - 1] + 1;
				$bad = 1 if $first{$tk[$c][0]} == $c && $ind[$tk[$c][0] - 1] != $ind[$l - 1];
				printf "%s:%d: %s %s\n", $show{$file}, $l, $x, $x eq '[' ? 'collind' : 'braceind' if $bad;
				next;
			}
			if ($x eq '=>') {
				my $n = $tk[$k + 1];
				next if $n->[1] eq '{';
				printf "%s:%d: => arrowind\n", $show{$file}, $l if $ind[$n->[0] - 1] != $ind[$l - 1] + 1;
				next;
			}
			next unless $x eq '(';
			my $c = $k - 1;
			if ($tk[$c][1] eq '>') {
				my $d = 0;
				my $j = $c;
				for (; $j >= 0; $j--) {
					my $y = $tk[$j][1];
					if ($y eq '>') { $d++ } elsif ($y eq '<') { $d--; last if $d == 0 }
					elsif ($y !~ /^(?:[A-Za-z_@][A-Za-z0-9_]*|,|\.|\?|\[|\]|::)$/) { $j = -1; last }
				}
				next if $j < 1;
				$c = $j - 1;
			}
			my $callee = $tk[$c][1];
			next unless $callee =~ /^\@?[A-Za-z_][A-Za-z0-9_]*$/;
			next if $kw{$callee};
			next if $src[$l - 1] =~ /^\s*(?:public|private|internal|protected|static|async|override|sealed)\b/ && substr($src[$l - 1], 0, index($src[$l - 1], '(')) !~ /=/;
			my ($d, $m, @starts) = (0, -1, $k + 1);
			for (my $j = $k + 1; $j <= $#tk; $j++) {
				my $y = $tk[$j][1];
				if ($y eq '<') { my $g = gend(\@tk, $j); if ($g > 0) { $j = $g; next } }
				if ($y eq '(' || $y eq '[' || $y eq '{') { $d++ }
				elsif ($y eq ')' || $y eq ']' || $y eq '}') { if ($d == 0) { $m = $j; last } $d-- }
				elsif ($y eq ',' && $d == 0) { push @starts, $j + 1 }
			}
			next if $m < 0 || $m == $k + 1;
			my $bad = 0;
			for my $s (@starts) {
				my $sl = $tk[$s][0];
				$bad = 1 if $first{$sl} != $s || $ind[$sl - 1] != $ind[$l - 1] + 1;
			}
			printf "%s:%d: %s args=%d wrapind\n", $show{$file}, $l, $callee, scalar @starts if $bad;
		}
	}
}
elsif ($mode eq 'arrow' || $mode eq 'arms') {
	for my $file (@files) {
		my @t = tokens($file);
		my @tk = grep { $_->[1] !~ m{^(?://|/\*|#)} } @t;	# code tokens only: comments, preprocessor lines and every literal's inside are invisible
		my (%first, %last, @par, @stack, %arm, %close);
		for my $j (reverse 0 .. $#tk) { $first{$tk[$j][0]} = $j }
		for my $j (0 .. $#tk) { $last{$tk[$j][0]} = $j }
		for my $j (0 .. $#tk) {	# innermost enclosing opener of every token, and each opener's closer
			my $y = $tk[$j][1];
			$par[$j] = @stack ? $stack[-1] : -1;
			if ($y eq '(' || $y eq '[' || $y eq '{') { push @stack, $j }
			elsif ($y eq ')' || $y eq ']' || $y eq '}') { my $o = pop @stack; $close{$o} = $j if defined $o }
		}
		my $isid = sub { $_[0] =~ /^\@?[A-Za-z_][A-Za-z0-9_]*$/ };
		my $typebody = sub {	# is the '{' at index $o the body of a class, struct, record, interface or enum
			my ($o) = @_;
			for (my $j = $o - 1; $j >= 0; $j--) {
				my $y = $tk[$j][1];
				last if $y eq ';' || $y eq '{' || $y eq '}';
				return 1 if $y =~ /^(?:class|struct|record|interface|enum)$/;
			}
			return 0;
		};
		my $match = sub {	# index of the '(' matching the ')' at $c
			my ($c) = @_;
			my $d = 0;
			for (my $j = $c; $j >= 0; $j--) {
				my $y = $tk[$j][1];
				if ($y eq ')') { $d++ } elsif ($y eq '(') { $d--; return $j if $d == 0 }
			}
			return -1;
		};
		for my $j (0 .. $#tk) {
			my $y = $tk[$j][1];
			my $o = $par[$j];
			if ($y eq ',' && $o >= 0) { delete $arm{$o}; next }	# a new switch arm starts after a top-level ','
			next unless $y eq '=>';
			my $l = $tk[$j][0];
			my $sw = $o > 0 && $tk[$o][1] eq '{' && $tk[$o - 1][1] eq 'switch';	# directly inside a switch expression's braces
			if ($sw && !$arm{$o}) {	# the arm's own '=>': kept on one line (Gate 1 D2); the arms mode prints it
				$arm{$o} = 1;
				printf "%s:%d: => arm\n", $show{$file}, $l if $mode eq 'arms' && $last{$l} != $j;
				next;
			}
			next if $last{$l} == $j;	# the '=>' already ends its line's code
			next if $mode eq 'arms';
			my $p = $j > 0 ? $tk[$j - 1][1] : '';
			my $class;
			if ($first{$l} == $j) { $class = 'lead' }
			elsif ($tk[$j + 1][1] eq '{' && $tk[$j + 1][0] == $l) { $class = 'block' }
			elsif ($p =~ /^(?:get|set|init)$/ && $j > 1 && $tk[$j - 2][1] =~ /^(?:\{|;|\}|\]|private|protected|internal|readonly)$/) { $class = $p }
			elsif ($o >= 0 && $tk[$o][1] eq '(' && $o > 0 && ($isid->($tk[$o - 1][1]) || $tk[$o - 1][1] eq '>') && $tk[$o - 1][1] !~ /^(?:if|while|for|foreach|switch|using|lock|catch|when|return|await)$/) {
				my $c = $o - 1;	# the callee; a member-access '.' that starts its line makes it a chain call
				if ($tk[$c][1] eq '>') { my $d = 0; for (; $c >= 0; $c--) { my $x = $tk[$c][1]; if ($x eq '>') { $d++ } elsif ($x eq '<') { $d--; last if $d == 0 } } $c--; }
				$class = ($c > 0 && $tk[$c - 1][1] eq '.' && $first{$tk[$c - 1][0]} == $c - 1) ? 'lambda-chain' : 'lambda-arg';
			}
			elsif ($o >= 0 && $tk[$o][1] eq '{' && $typebody->($o)) {	# member level: an expression-bodied member, or a field initializer's lambda
				if ($p eq ')') {
					my $m = $match->($j - 1);
					my $b = $m > 0 ? $tk[$m - 1][1] : '';
					my $bb = $m > 1 ? $tk[$m - 2][1] : '';
					if ($b eq 'operator' || $bb eq 'operator') { $class = 'operator' }
					elsif ($isid->($b) || $b eq '>') { $class = 'method' }
					else { $class = 'lambda' }
				}
				elsif ($p eq ']') { $class = 'property' }
				elsif ($isid->($p)) { $class = ($j > 1 && $tk[$j - 2][1] =~ /^(?:=|static|async)$/) ? 'lambda' : 'property' }
				else { $class = 'other' }
			}
			elsif ($p eq ')') {	# inside a block: a local function or a parenthesized lambda
				my $m = $match->($j - 1);
				my $b = $m > 0 ? $tk[$m - 1][1] : '';
				my $bb = $m > 1 ? $tk[$m - 2][1] : '';
				$class = ($isid->($b) && $b !~ /^(?:async|static|return|await)$/ && ($isid->($bb) || $bb =~ /^(?:>|\?|\])$/) && $bb !~ /^(?:return|await|new)$/) ? 'method' : 'lambda';
			}
			else { $class = 'lambda' }
			printf "%s:%d: => %s\n", $show{$file}, $l, $class;
		}
	}
}
else { die "usage: perl ctok.pl hash|list|partwrap|wrapind|arrow|arms <file>...\n" }
# END ctok.pl
```

**4.1 Token hash — coverage and controls.** As the earlier C1 section 4.1: `controls.pl` writes variants of
`fx-tokens.cs`; an identifier changed, whitespace added inside a string, two identifiers merged and whitespace
added inside a comment must each change the hash; a call re-wrapped, indentation doubled, an arrow body moved to
its own line, a blank line moved, a trailing space added, one line's indentation changed, and a line joined to the
next while another is split must each leave it equal.

**4.2 partwrap and wrapind at `3c7bbb3`.** Each prints nothing over the 210 files (the earlier session's T1 left
production clean), and each must print nothing at the tip (`partwrap-tip-expected.txt`, `wrapind-tip-expected.txt`,
both empty). Their discrimination: the earlier fixtures `fx-partwrap.cs` and `fx-wrapind.cs` (section 7), and the
defect copy C of section 6.3.

## 5. FCHECK — byte facts per file

The earlier C1's FCHECK, unchanged.

```perl
# BEGIN fcheck.pl
# FCHECK -- per-file byte facts (C1 section 5). Session instrument of 20261216-1848-production-call-arguments;
# never committed. Usage: perl fcheck.pl <file>...   or   perl fcheck.pl --root <dir> <listfile>
# Prints one line per file: <file> CR=<n> LF=<n> CRLF=<n> loneCR=<n> BOM=<yes|no> SPACELED=<n> BLANK=<n> WS=<sha256>
#   CR, LF, CRLF and loneCR (= CR - CRLF) are the byte census of 20261207-1958 C1 section 6;
#   BOM is whether the first three bytes are EF BB BF; SPACELED counts lines whose first byte is a space
#   (as grep -c '^ ' does); BLANK counts empty lines (nothing, or a lone CR, before LF); WS is the sha256 of the file with every whitespace character removed, the
#   B7 hash of 20261207-1958 C1 section 4.3 (perl -0777 -pe 's/\s+//g' <file> | sha256sum).
use strict; use warnings;
use Digest::SHA qw(sha256_hex);
my (@files, %show);
if (@ARGV >= 3 && $ARGV[0] eq '--root') {
	my ($root, $list) = @ARGV[1, 2];
	open my $lh, '<', $list or die "$list: $!";
	while (my $r = <$lh>) { $r =~ s/\s+\z//; next if $r eq ''; push @files, "$root/$r"; $show{"$root/$r"} = $r }
	close $lh;
}
else { @files = @ARGV; $show{$_} = $_ for @files }
for my $file (@files) {
	open my $fh, '<:raw', $file or die "$file: $!";
	local $/;
	my $s = <$fh>;
	close $fh;
	my $cr = () = $s =~ /\r/g;
	my $lf = () = $s =~ /\n/g;
	my $crlf = () = $s =~ /\r\n/g;
	my $bom = substr($s, 0, 3) eq "\xEF\xBB\xBF" ? 'yes' : 'no';
	my $sp = () = $s =~ /^ /mg;
	my $bl = grep { $_ eq q{} || $_ eq qq{\r} } split /\n/, $s;
	(my $ws = $s) =~ s/\s+//g;
	printf "%s CR=%d LF=%d CRLF=%d loneCR=%d BOM=%s SPACELED=%d BLANK=%d WS=%s\n", $show{$file}, $cr, $lf, $crlf, $cr - $crlf, $bom, $sp, $bl, sha256_hex($ws);
}
# END fcheck.pl
```

At `3c7bbb3` every one of the 210 files prints `loneCR=0 BOM=no SPACELED=0` with `CR`, `LF` and `CRLF` equal
(architect's count: `grep -vc 'loneCR=0 BOM=no SPACELED=0'` over the 210 lines printed `0`; the per-file CR=LF
comparison found no exception). `fcheck-tip-expected.txt` holds the same for the tip; 27 of its lines differ from
the base run (the 30 edited files less the three A4 files, whose LF and blank counts and whitespace-free hash do
not move).

**5.1 SHAPE — line structure.** New in this session. FCHECK's whitespace-free hash and line counts cannot see a
blank line moved from one place to another, or a line joined to the next while another is split: both keep `LF`,
`BLANK` and `WS` (the controls `cs1` and `ct5`, and defect copy B, section 6.3). `shape.pl` hashes each file's
lines, each with its whitespace removed (`SHAPE`), and each line's leading tabs and spaces (`IND`), and counts lines
ending in a space or tab (`TRAIL`). Every line break, blank line and indentation in an edited file is fixed by
sections 1.1-1.2, so the tip's `SHAPE` and `IND` are those of the layout those rules produce; `TRAIL` is 0 in all
210 files at `3c7bbb3` and at the tip (also 0 over the 199 test-project files).

```perl
# BEGIN shape.pl
# SHAPE -- per-file line structure (C1 section 5.1). Session instrument of 20261217-1802-production-arrow-bodies;
# never committed. Usage: perl shape.pl <file>...   or   perl shape.pl --root <dir> <listfile>
# Prints one line per file: <file> LINES=<n> TRAIL=<n> SHAPE=<sha256> IND=<sha256>
#   LINES counts LF bytes; TRAIL counts lines whose last byte before LF (and before a CR there) is a space or
#   a tab; SHAPE is the sha256 of the file's lines, each with every whitespace character removed, joined by
#   LF (so it moves when a line break moves, a blank line moves, or a line's text changes, and not when
#   only indentation or spacing changes); IND is the sha256 of each line's leading run of tabs and spaces,
#   joined by LF (so it moves when any line's indentation changes).
use strict; use warnings;
use Digest::SHA qw(sha256_hex);
my (@files, %show);
if (@ARGV >= 3 && $ARGV[0] eq '--root') {
	my ($root, $list) = @ARGV[1, 2];
	open my $lh, '<', $list or die "$list: $!";
	while (my $r = <$lh>) { $r =~ s/\s+\z//; next if $r eq ''; push @files, "$root/$r"; $show{"$root/$r"} = $r }
	close $lh;
}
else { @files = @ARGV; $show{$_} = $_ for @files }
for my $file (@files) {
	open my $fh, '<:raw', $file or die "$file: $!";
	local $/;
	my $s = <$fh>;
	close $fh;
	my $lf = () = $s =~ /\n/g;
	my @l = split /\n/, $s, -1;
	my $trail = grep { /[ \t]\r?\z/ } @l;
	my $shape = sha256_hex(join "\n", map { s/\s+//gr } @l);
	my $ind = sha256_hex(join "\n", map { /^([ \t]*)/; $1 } @l);
	printf "%s LINES=%d TRAIL=%d SHAPE=%s IND=%s\n", $show{$file}, $lf, $trail, $shape, $ind;
}
# END shape.pl
```

## 6. PROVE — the per-task proof

`prove.pl` runs eight checks over one file list and compares each output with the frozen expected lines for the
listed files, distinct line by distinct line with its count (`judge`, a multiset compare: `.sir/lessons.md` line 91):

| Check | Expected file | Compares |
|---|---|---|
| ARROW | `arrow-tip-expected.txt` (empty) | no `=>` body left on its `=>` line; line numbers dropped |
| ARMS | `arms-tip-expected.txt` | the 78 K1 arms still one-line, each file's count kept; line numbers dropped |
| TOKENS | `ctok-base-3c7bbb3.txt` | token count and token sha256 equal the base |
| FCHECK | `fcheck-tip-expected.txt` | CR, LF, CRLF, loneCR, BOM, SPACELED, BLANK and WS hash per file |
| SHAPE | `shape-tip-expected.txt` | LINES, TRAIL, the SHAPE and IND hashes per file |
| TWOARG2 | `twoarg2-tip-expected.txt` | the 3 kept one-line calls of the earlier sessions only; line numbers dropped |
| PARTWRAP | `partwrap-tip-expected.txt` (empty) | no partly wrapped call; line numbers dropped |
| WRAPIND | `wrapind-tip-expected.txt` (empty) | argument, arrow-body and bracket indentation; line numbers dropped |

With line numbers dropped, `arms-tip-expected.txt` holds 5 keys more than once (one per file: `sed -E 's/:[0-9]+: /: /' | sort | uniq -d | wc -l`
printed 5); every other expected file holds 0. A set compare would pass an arm lost from `ObjectKindInfo.cs` while
60 others remain; `judge` counts, and defect copy A (section 6.3) shows it failing on one arm moved.

TWOARG2 is the earlier C1's, unchanged:

```perl
# BEGIN twoarg2.pl
# TWOARG2 -- calls / object constructions whose 2+ arguments open AND close on one line.
# Session instrument of 20261216-1848-production-call-arguments (C1 section 2); never committed.
# It is TWOARG (20261207-1958-test-hygiene-follow-ups C1 section 5) with one correction: a '(' whose
# callee is 'async' and whose matching ')' is followed, after optional whitespace, by '=>' is a lambda
# parameter list, not a call, and is not reported. A call to a method named 'async' is still reported.
# For every '(' preceded by an identifier (optionally a generic argument list) or 'new', walks to its
# matching ')' on the same line, counting top-level commas (outside nested (), [], {}, and string/char
# literals). Keywords below are skipped (control flow, deconstruction 'var (a, b)'), and a line that
# opens with a member modifier and holds no '=' is treated as a declaration header and skipped.
# Output: <file>:<line>:<col>: <callee> args=<n> | <text>
use strict; use warnings;
my %kw = map { $_ => 1 } qw(if for foreach while switch using lock catch when nameof typeof sizeof default return var);
for my $file (@ARGV) {
	open my $fh, '<', $file or die "$file: $!";
	my $n = 0;
	while (my $t = <$fh>) {
		$n++;
		$t =~ s/\r?\n\z//;
		next if $t =~ m{^\s*//};
		my @c = split //, $t;
		for my $p (0 .. $#c) {
			next unless $c[$p] eq '(';
			my $pre = substr($t, 0, $p);
			next unless $pre =~ /([A-Za-z_][A-Za-z0-9_]*)\s*(?:<[^()]*>)?\s*$/ ;
			my $callee = $1;
			next if $kw{$callee};
			next if $pre =~ /^\s*(?:public|private|internal|protected|static|async|override|sealed)\b/ && $pre !~ /=/;
			my ($depth, $commas, $q, $closed, $i) = (0, 0, '', 0, 0);
			for ($i = $p + 1; $i <= $#c; $i++) {
				my $ch = $c[$i];
				if ($q) { if ($ch eq '\\') { $i++; next } $q = '' if $ch eq $q; next }
				if ($ch eq '"' || $ch eq "'") { $q = $ch; next }
				if ($ch =~ /[(\[{]/) { $depth++; next }
				if ($ch =~ /[)\]}]/) { if ($depth == 0) { $closed = 1; last } $depth--; next }
				$commas++ if $ch eq ',' && $depth == 0;
			}
			next if $closed && $callee eq 'async' && substr($t, $i + 1) =~ /^\s*=>/;
			printf "%s:%d:%d: %s args=%d | %s\n", $file, $n, $p + 1, $callee, $commas + 1, $t if $closed && $commas >= 1;
		}
	}
	close $fh;
}
# END twoarg2.pl
```

The TWOARG2 lines are `src/DungeonMaster.Application/DependencyInjection.cs` 158 and 179 and
`src/DungeonMaster.Infrastructure/Persistence/Repositories/DungeonWriteRepository.cs` 52 (the earlier C1's K2 and
K3), in files no task edits; over the 30 edited files TWOARG2 prints nothing at the base and at the tip.

```perl
# BEGIN snap.pl
# SNAP -- copies every file of a list, byte for byte, from one root to another, keeping relative paths
# (C1 section 6). Session instrument of 20261216-1848-production-call-arguments; never committed.
# Usage: perl snap.pl <from-root> <listfile> <to-root>   prints  copied <file>  per file, then  COPIED=<n>
use strict; use warnings;
use File::Copy qw(copy);
use File::Path qw(make_path);
use File::Basename qw(dirname);
my ($from, $list, $to) = @ARGV;
die "usage: perl snap.pl <from-root> <listfile> <to-root>\n" unless defined $to;
open my $lh, '<', $list or die "$list: $!";
my $n = 0;
while (my $r = <$lh>) {
	$r =~ s/\s+\z//;
	next if $r eq '';
	make_path(dirname("$to/$r"));
	copy("$from/$r", "$to/$r") or die "$r: $!";
	print "copied $r\n";
	$n++;
}
close $lh;
print "COPIED=$n\n";
# END snap.pl
```

```perl
# BEGIN prove.pl
# PROVE -- runs the eight per-file checks of C1 section 6 over one file list and judges each against the
# frozen expected files. Session instrument of 20261217-1802-production-arrow-bodies; never committed. It
# is the prove.pl of 20261216-2320-call-argument-layout C1 section 6 with four changes: it reads
# ctok-base-3c7bbb3.txt, and it adds the checks ARROW (ctok.pl arrow), ARMS (ctok.pl arms), both with line
# numbers dropped, and SHAPE (shape.pl). judge() compares line counts, not only line presence (a multiset compare).
# Usage: perl prove.pl <root> <listfile> <contracts-dir> <tools-dir> <log-dir>
#   <root>          the tree to check, e.g. C:/dm-wt/20261217-1802-production-arrow-bodies
#   <listfile>      file paths relative to <root>, one per line (contracts/files-T<n>.txt)
#   <contracts-dir> this session's contracts directory in the main checkout (holds the expected files)
#   <tools-dir>     the directory holding twoarg2.pl, ctok.pl, fcheck.pl and shape.pl, extracted from C1
#   <log-dir>       an existing directory; one log per check is written there, each opening with a
#                   CMD: line naming the command it ran, and closing with an EXIT= line
# For each check prints CHECK <name> PASS or CHECK <name> FAIL, then the differing lines prefixed
# 'want: ' (expected, missing from the output) and 'got:  ' (in the output, not expected), then
# TOTAL PASS=<n> FAIL=<n>. A check compares the output lines with the expected lines for the listed
# files, each distinct line by its count; line numbers are dropped from ARROW, ARMS, TWOARG2, PARTWRAP and
# WRAPIND lines before comparing.
use strict; use warnings;
my ($root, $list, $cdir, $tools, $logs) = @ARGV;
die "usage: perl prove.pl <root> <listfile> <contracts-dir> <tools-dir> <log-dir>\n" unless defined $logs;
open my $lh, '<', $list or die "$list: $!";
my @rel = grep { $_ ne '' } map { s/\s+\z//r } <$lh>;
close $lh;
my %in = map { $_ => 1 } @rel;
my @abs = map { "$root/$_" } @rel;
sub expected {	# lines of an expected file whose path (up to the first ' ' or ':') is listed
	my ($name) = @_;
	open my $fh, '<', "$cdir/$name" or die "$cdir/$name: $!";
	my @e = grep { /^([^ :]+)/ && $in{$1} } map { s/\s+\z//r } <$fh>;
	close $fh;
	return @e;
}
sub run {	# runs a command, writes CMD:/output/EXIT= to the log, returns the output lines
	my ($log, @cmd) = @_;
	my $line = join ' ', map { /[\s'"]/ ? "'$_'" : $_ } @cmd;
	open my $out, '>', "$logs/$log" or die "$logs/$log: $!";
	print $out "CMD: $line\n";
	open my $p, '-|', @cmd or die "cannot run $cmd[0]: $!";
	my @o = map { s/\s+\z//r } <$p>;
	close $p;
	my $exit = $? >> 8;
	print $out "$_\n" for @o;
	print $out "EXIT=$exit\n";
	close $out;
	return @o;
}
my ($pass, $fail) = (0, 0);
sub judge {
	my ($name, $got, $want) = @_;
	my (%g, %w);
	$g{$_}++ for @$got;
	$w{$_}++ for @$want;
	my @miss = grep { ($w{$_} // 0) > ($g{$_} // 0) } sort keys %w;
	my @extra = grep { ($g{$_} // 0) > ($w{$_} // 0) } sort keys %g;
	if (!@miss && !@extra) { print "CHECK $name PASS\n"; $pass++ }
	else { print "CHECK $name FAIL\n"; print "want: $_\n" for @miss; print "got:  $_\n" for @extra; $fail++ }
}
my $nol = sub { s/:\d+: /: /r };
my @ar = map { $nol->($_) } run('arrow.log', 'perl', "$tools/ctok.pl", 'arrow', '--root', $root, $list);
judge('ARROW', \@ar, [map { $nol->($_) } expected('arrow-tip-expected.txt')]);
my @am = map { $nol->($_) } run('arms.log', 'perl', "$tools/ctok.pl", 'arms', '--root', $root, $list);
judge('ARMS', \@am, [map { $nol->($_) } expected('arms-tip-expected.txt')]);
my @tk = run('ctok-hash.log', 'perl', "$tools/ctok.pl", 'hash', '--root', $root, $list);
judge('TOKENS', \@tk, [expected('ctok-base-3c7bbb3.txt')]);
my @fc = run('fcheck.log', 'perl', "$tools/fcheck.pl", '--root', $root, $list);
judge('FCHECK', \@fc, [expected('fcheck-tip-expected.txt')]);
my @sh = run('shape.log', 'perl', "$tools/shape.pl", '--root', $root, $list);
judge('SHAPE', \@sh, [expected('shape-tip-expected.txt')]);
my $rootq = quotemeta $root;
my @tw = map { s/^$rootq\///r =~ s/^([^:]+):\d+:/$1:/r } run('twoarg2.log', 'perl', "$tools/twoarg2.pl", @abs);
judge('TWOARG2', \@tw, [map { s/^([^:]+):\d+:/$1:/r } expected('twoarg2-tip-expected.txt')]);
my @pw = map { $nol->($_) } run('partwrap.log', 'perl', "$tools/ctok.pl", 'partwrap', '--root', $root, $list);
judge('PARTWRAP', \@pw, [map { $nol->($_) } expected('partwrap-tip-expected.txt')]);
my @wi = map { $nol->($_) } run('wrapind.log', 'perl', "$tools/ctok.pl", 'wrapind', '--root', $root, $list);
judge('WRAPIND', \@wi, [map { $nol->($_) } expected('wrapind-tip-expected.txt')]);
print "TOTAL PASS=$pass FAIL=$fail\n";
# END prove.pl
```

**6.1 Procedure for an editing task T1-T4** (`<n>` its number). Each command writes its command line as the
first line of its log (`CMD: …`) and saves its full output there (`.sir/lessons.md` lines 86-87):

1. `mkdir -p <S>/tools <S>/ctl <S>/pre <S>/log-pre <S>/log-tip`, then the seven extraction commands of section 0.2.
2. `echo "CMD: perl <S>/tools/controls.pl <S>/tools <S>/ctl" > <S>/controls.log; perl <S>/tools/controls.pl <S>/tools <S>/ctl >> <S>/controls.log 2>&1`,
   then `tail -n +2 <S>/controls.log | diff --strip-trailing-cr - $C/controls-expected.txt` prints nothing.
3. **Before the first edit:** `perl <S>/tools/snap.pl $WT $C/files-T<n>.txt <S>/pre > <S>/snap.log 2>&1` (its last
   line is `COPIED=<count of the list>`), then
   `echo "CMD: perl <S>/tools/prove.pl <S>/pre $C/files-T<n>.txt $C <S>/tools <S>/log-pre" > <S>/prove-pre.log; perl <S>/tools/prove.pl <S>/pre $C/files-T<n>.txt $C <S>/tools <S>/log-pre >> <S>/prove-pre.log 2>&1`.
   Its CHECK and TOTAL lines are exactly the task's row of 6.2: the checks that must move fire on the unedited copy.
4. Edit (section 10), site by site from `sites-3c7bbb3.txt`.
5. `echo "CMD: perl <S>/tools/prove.pl $WT $C/files-T<n>.txt $C <S>/tools <S>/log-tip" > <S>/prove-tip.log; perl <S>/tools/prove.pl $WT $C/files-T<n>.txt $C <S>/tools <S>/log-tip >> <S>/prove-tip.log 2>&1`.
   It prints exactly the eight `CHECK … PASS` lines and `TOTAL PASS=8 FAIL=0`.

**6.2 Architect's runs.** Step 3's command against a copy of the 210 files at `3c7bbb3`, and step 5's against a
copy of the 210 files holding the 30 transformed files (section 8.2), for every list:

| List | Before the edit (step 3): ARROW / ARMS / TOKENS / FCHECK / SHAPE / TWOARG2 / PARTWRAP / WRAPIND, TOTAL | Tip (step 5) |
|---|---|---|
| `files-T1.txt` | FAIL / PASS / PASS / FAIL / FAIL / PASS / PASS / PASS, `TOTAL PASS=5 FAIL=3` | `TOTAL PASS=8 FAIL=0` |
| `files-T2.txt` | FAIL / PASS / PASS / FAIL / FAIL / PASS / PASS / PASS, `TOTAL PASS=5 FAIL=3` | `TOTAL PASS=8 FAIL=0` |
| `files-T3.txt` | FAIL / PASS / PASS / FAIL / FAIL / PASS / PASS / PASS, `TOTAL PASS=5 FAIL=3` | `TOTAL PASS=8 FAIL=0` |
| `files-T4.txt` | FAIL / PASS / PASS / FAIL / FAIL / PASS / PASS / PASS, `TOTAL PASS=5 FAIL=3` | `TOTAL PASS=8 FAIL=0` |
| `files-T5.txt` | FAIL / PASS / PASS / FAIL / FAIL / PASS / PASS / PASS, `TOTAL PASS=5 FAIL=3` | `TOTAL PASS=8 FAIL=0` |

ARMS, TOKENS, TWOARG2, PARTWRAP and WRAPIND hold on the unedited copy by design (they assert what the edit must
preserve); their must-fire evidence is the fixtures of section 7 and the defect copies of 6.3.

**6.3 Defect copies.** Four copies of T4's tip file `DungeonDetailPage.xaml.cs`, one defect each, `prove.pl` over
`files-T4.txt` (tip line numbers):

| Copy | Defect | Result |
|---|---|---|
| A | the arm `→→→MapTool.Draw => CanvasCursorShape.Crosshair,` (tip line 1276) split after its `=>` | `CHECK ARMS FAIL` (`want:` one `DungeonDetailPage.xaml.cs: => arm`, 4 of 5 left), FCHECK FAIL (`LF=2912` against 2911), SHAPE FAIL; `TOTAL PASS=5 FAIL=3` |
| B | the B1 blank after `var draggedIndex = …` (tip lines 2828-2830) moved to before that statement | only `CHECK SHAPE FAIL` (FCHECK passes: same LF, BLANK and WS); `TOTAL PASS=7 FAIL=1` |
| C | the body `placedObj.Id == objectId);` (tip line 2424) one tab short | `CHECK WRAPIND FAIL` (`got:  … => arrowind`) and SHAPE FAIL (IND); `TOTAL PASS=6 FAIL=2` |
| E | the body of tip line 2828 joined back to its `=>` line, and `var landing` merged to `varlanding` | ARROW FAIL (`got:  … => lambda-arg`), TOKENS FAIL (`TOKENS=10414` against 10415), FCHECK FAIL, SHAPE FAIL; `TOTAL PASS=4 FAIL=4` |

The same copy without a defect printed `TOTAL PASS=8 FAIL=0`.

## 7. CONTROLS — the instruments against their fixtures

As in the earlier C1, `controls.pl` holds every fixture as Perl escapes and writes it with `:raw` into its work
directory before measuring it, because git rewrites the line endings of a committed text file
(`* text=auto`, `core.autocrlf=true`). New against the earlier `controls.pl`: the fixture `fx-arrow.cs` (section
2.1) run through `ctok.pl arrow` and `ctok.pl arms`; `shape.pl` run on the base and on every variant of
`fx-tokens.cs`, printing `shape=`, `ind=`, `LF=` and `TRAIL=` beside the earlier columns; and five variants:
`cp3-arrow-body-moved`, `cs1-blank-line-moved`, `cs2-trailing-space`, `cs3-indent-only` and
`ct5-line-joined-and-split`, each of which must leave the token hash equal. In `controls-expected.txt`: `cs1` and
`ct5` print `shape=DIFFER` with the same `LF=9` as the base (what FCHECK cannot see), `cs2` prints `TRAIL=1`, and
`cs3` and `cp2` print `shape=EQUAL ind=DIFFER`. Lines 1-27 of `controls-expected.txt` (the TWOARG2, PARTWRAP, WRAPIND
and FCHECK sections and the first TOKENS line) are the earlier `controls-expected.txt` lines 1-27 exactly
(`diff --strip-trailing-cr`).

```perl
# BEGIN controls.pl
# CONTROLS -- writes every fixture of C1 section 7 into a work directory from the byte strings below, runs
# each instrument against them and prints what each produced, so the output can be compared with
# contracts/controls-expected.txt. Session instrument of 20261217-1802-production-arrow-bodies; never
# committed. It is the controls.pl of 20261216-2320-call-argument-layout with the fixture fx-arrow.cs (the
# arrow and arms modes of ctok.pl) and five token-control variants added, and shape.pl run on every
# variant. The fixtures live here as Perl escapes, not as files in contracts/, because git rewrites the
# line endings of a committed text file ('* text=auto', core.autocrlf=true) and every FCHECK expectation
# depends on them (C1 section 7).
# Usage: perl controls.pl <tools-dir> <work-dir>
#   <tools-dir> holds the extracted instruments; <work-dir> is an existing scratch directory: the fixtures
#   and the six token-control variants are written there.
# Output names files by their basename only, so it does not depend on where the directories are.
use strict; use warnings;
my ($tools, $work) = @ARGV;
die "usage: perl controls.pl <tools-dir> <work-dir>\n" unless defined $work;
sub run { open my $p, '-|', @_ or die "cannot run $_[0]: $!"; my @o = map { s/\s+\z//r } <$p>; close $p; return map { s{^.*/}{}r } @o }
sub put { my ($name, @lines) = @_; open my $o, '>:raw', "$work/$name" or die "$work/$name: $!"; print $o join('', @lines); close $o; return "$work/$name" }
my $twoarg2 = put('fx-twoarg2.cs',
	"\tFoo(Bar(1, 2), 3);\r\n", "\tFoo(Bar(1, 2));\r\n", "\tFoo(\"a, b\");\r\n", "\tFoo([1, 2]);\r\n",
	"\tFoo(\r\n", "\t\t1,\r\n", "\t\t2);\r\n", "\tvar r = new(0f, 1f);\r\n", "\tif (a(1) && b) { }\r\n",
	"\tpublic void M(int a, int b)\r\n", "\tvar (a, b) = Seed();\r\n", "\tvar t = (1, 2);\r\n",
	"\tvar r = Foo(1, 2);\r\n", "\tx.E += async (_, _) =>\r\n", "\tFoo(async (a, b) => a, 2);\r\n",
	"\tvar r = async(1, 2);\r\n", "\tx.E += async (a, b)=>\r\n");
my $partwrap = put('fx-partwrap.cs',
	"\tFoo(\r\n", "\t\t1,\r\n", "\t\t2);\r\n", "\tFoo(1,\r\n", "\t\t2);\r\n", "\tFoo(\r\n", "\t\t1, 2,\r\n",
	"\t\t3);\r\n", "\tFoo(1, 2);\r\n", "\tFoo(x =>\r\n", "\t\tx.Y);\r\n", "\tFoo(\r\n", "\t\t\"a, b\",\r\n",
	"\t\tc);\r\n", "\tFoo(\r\n", "\t\tBar(1,\r\n", "\t\t\t2),\r\n", "\t\t3);\r\n", "\tFoo(\r\n",
	"\t\t1, // one, two\r\n", "\t\t2);\r\n", "\tpublic void M(int a,\r\n", "\t\tint b)\r\n",
	"\tFoo(a, () =>\r\n", "\t{\r\n", "\t});\r\n", "\tFoo<int>(1,\r\n", "\t\t2);\r\n", "\tif (Foo(1,\r\n",
	"\t\t2))\r\n", "\tx.E += async (a,\r\n", "\t\tb) =>\r\n", "\tFoo(\$\"{a}, {b}\",\r\n", "\t\tc);\r\n",
	"\tFoo(\@\"x,\r\n", " y\", 1,\r\n", "\t\t2);\r\n",
	"\tAdd(new Dictionary<int, string>\r\n", "\t{\r\n", "\t});\r\n",
	"\tAddScoped<IB<A, B>>(_ =>\r\n", "\t\tnew R<A, B>(\r\n", "\t\t\t1,\r\n", "\t\t\t2));\r\n",
	"\tFoo(new List<int>(), 1,\r\n", "\t\t2);\r\n", "\tFoo(a < b, c > d,\r\n", "\t\te);\r\n");
my $wrapind = put('fx-wrapind.cs',
	"\tFoo(\r\n", "\t\t1,\r\n", "\t\t2);\r\n", "\tFoo(\r\n", "\t\t\t1,\r\n", "\t\t2);\r\n", "\tFoo(\r\n",
	"\t\t1, 2,\r\n", "\t\t3);\r\n", "\tFoo(\r\n", "\t1,\r\n", "\t2);\r\n", "\tset =>\r\n", "\t\tSetValue(\r\n",
	"\t\t\tP,\r\n", "\t\t\tvalue);\r\n", "\tset =>\r\n", "\tSetValue(\r\n", "\t\tP,\r\n", "\t\tvalue);\r\n",
	"\tx += (a, b) =>\r\n", "\t{\r\n", "\t};\r\n", "\tif (Foo(\r\n", "\t\ta,\r\n", "\t\tb)\r\n",
	"\t\t|| Bar(\r\n", "\t\t\tc,\r\n", "\t\t\td))\r\n", "\tFoo(\r\n", "\t\t1, // one\r\n", "\t\t2);\r\n",
	"\tpublic void M(\r\n", "\t\t\tint a,\r\n", "\t\tint b)\r\n",
	"\tAdd(\r\n", "\t\tnew Dictionary<int, string>());\r\n",
	"\tFoo(\r\n", "\t\t[\r\n", "\t\t1,\r\n", "\t\t2\r\n", "\t\t]);\r\n",
	"\tFoo(\r\n", "\t\t[\r\n", "\t\t\t1,\r\n", "\t\t\t2\r\n", "\t\t]);\r\n",
	"\tvar y = a[\r\n", "\t1];\r\n",
	"\tvar x = new X\r\n", "\t{\r\n", "\tA = 1\r\n", "\t};\r\n",
	"\tvar x = new X\r\n", "\t{\r\n", "\t\tA = 1\r\n", "\t};\r\n",
	"\tvar z = new X\r\n", "\t{\r\n", "\t\tA = 1\r\n", "\t\t};\r\n");
my $arrow = put('fx-arrow.cs',
	"class C\r\n", "{\r\n", "\tint M() => 1;\r\n", "\tint P => 2;\r\n",
	"\tpublic static C operator +(C a, C b) => a;\r\n", "\tpublic static implicit operator int(C c) => 0;\r\n",
	"\tint Q\r\n", "\t{\r\n", "\t\tget => q;\r\n", "\t\tset => q = value;\r\n", "\t}\r\n",
	"\tint R { get; init => r = value; }\r\n", "\tint S(int k) => k switch\r\n", "\t{\r\n", "\t\t1 => 2,\r\n",
	"\t\t_ => 3,\r\n", "\t};\r\n", "\tint Z(int a)\r\n", "\t\t=> a;\r\n", "\tFunc<int, int> F = x => x;\r\n",
	"\tvoid N()\r\n", "\t{\r\n", "\t\tFoo(x => x.Y);\r\n", "\t\tvar a = items\r\n", "\t\t\t.Where(x => x.Y)\r\n",
	"\t\t\t.ToList();\r\n", "\t\th += (s, e) => Go();\r\n", "\t\tvar k = kind switch\r\n", "\t\t{\r\n",
	"\t\t\tA => 1,\r\n", "\t\t\tB or C => 2,\r\n", "\t\t\t_ => 0\r\n", "\t\t};\r\n", "\t\tvar s = \"a => b\";\r\n",
	"\t\tvar v = \@\"c => d\";\r\n", "\t\t// e => f\r\n", "\t\tvar t = \$\"{xs.Select(x => x.Y)}\";\r\n",
	"\t\tFoo(x =>\r\n", "\t\t\tx.Y);\r\n", "\t\tFoo(x => // why\r\n", "\t\t\tx.Y);\r\n", "\t\tBar(x => {\r\n",
	"\t\t});\r\n", "\t\tint L(int y) => y;\r\n", "\t\tvar m = list.Select(y => y.Items.Any(z => z.On));\r\n",
	"\t\tvar w = Baz(static q => q, 1);\r\n", "\t}\r\n", "}\r\n");
my @fc = (put('fx-le.txt', "a\r\n", "b\rc\n"), put('fx-bom.txt', "\xEF\xBB\xBF x\r\n", "\ty\r\n", " z\r\n"),
	put('fx-blank.txt', "a\r\n", "\n", "b\r\n", "\n", "c\r\n"));
my $tokens = put('fx-tokens.cs', "// No override is set here\r\n", "namespace N;\r\n", "\r\n", "class C\r\n", "{\r\n",
	"\tstring M() => Path.Combine(a, \"is the last argument\");\r\n", "\r\n", "\tint K() { return Path.Length; }\r\n", "}\r\n");
print "== TWOARG2 fx-twoarg2.cs\n", map { "$_\n" } run('perl', "$tools/twoarg2.pl", $twoarg2);
print "== PARTWRAP fx-partwrap.cs\n", map { "$_\n" } run('perl', "$tools/ctok.pl", 'partwrap', $partwrap);
print "== WRAPIND fx-wrapind.cs\n", map { "$_\n" } run('perl', "$tools/ctok.pl", 'wrapind', $wrapind);
print "== ARROW fx-arrow.cs\n", map { "$_\n" } run('perl', "$tools/ctok.pl", 'arrow', $arrow);
print "== ARMS fx-arrow.cs\n", map { "$_\n" } run('perl', "$tools/ctok.pl", 'arms', $arrow);
print "== FCHECK fixtures\n", map { "$_\n" } run('perl', "$tools/fcheck.pl", @fc);
open my $fh, '<:raw', $tokens or die "$tokens: $!";
my $base = do { local $/; <$fh> };
close $fh;
my %v = (	# name => [ expected relation to the base, edit ]; MUST-DIFFER controls must change the token hash
	'ct1-identifier-changed'   => [ 'MUST-DIFFER', sub { $_[0] =~ s/Path\.Combine\(/Path.Combino(/ } ],
	'ct2-string-whitespace'    => [ 'MUST-DIFFER', sub { $_[0] =~ s/is the last/is  the last/ } ],
	'ct3-identifiers-merged'   => [ 'MUST-DIFFER', sub { $_[0] =~ s/return Path/returnPath/ } ],
	'ct4-comment-whitespace'   => [ 'MUST-DIFFER', sub { $_[0] =~ s/No override/No  override/ } ],
	'cp1-call-rewrapped'       => [ 'MUST-EQUAL',  sub { $_[0] =~ s/=> Path\.Combine\(a, "is/=>\r\n\t\tPath.Combine(\r\n\t\t\ta,\r\n\t\t\t"is/ } ],
	'cp2-indentation-doubled'  => [ 'MUST-EQUAL',  sub { $_[0] =~ s/^(\t+)/$1$1/mg } ],
	'cp3-arrow-body-moved'     => [ 'MUST-EQUAL',  sub { $_[0] =~ s/=> Path/=>\r\n\t\tPath/ } ],
	'cs1-blank-line-moved'     => [ 'MUST-EQUAL',  sub { $_[0] =~ s/\{\r\n\tstring/{\r\n\r\n\tstring/ && $_[0] =~ s/;\r\n\r\n\tint K/;\r\n\tint K/ } ],
	'cs2-trailing-space'       => [ 'MUST-EQUAL',  sub { $_[0] =~ s/namespace N;/namespace N; / } ],
	'cs3-indent-only'          => [ 'MUST-EQUAL',  sub { $_[0] =~ s/\tint K/\t\tint K/ } ],
	'ct5-line-joined-and-split' => [ 'MUST-EQUAL', sub { $_[0] =~ s/class C\r\n\{/class C {/ && $_[0] =~ s/=> Path/=>\r\n\t\tPath/ } ],
);
my ($bh) = run('perl', "$tools/ctok.pl", 'hash', $tokens);
my ($bw) = run('perl', "$tools/fcheck.pl", $tokens);
my ($bs) = run('perl', "$tools/shape.pl", $tokens);
print "== TOKENS fx-tokens.cs\n$bh\n$bs\n";
for my $name (sort keys %v) {
	my ($want, $edit) = @{$v{$name}};
	my $s = $base;
	$edit->($s) or die "$name: edit did not apply\n";
	open my $o, '>:raw', "$work/$name.cs" or die "$work/$name.cs: $!";
	print $o $s;
	close $o;
	my ($h) = run('perl', "$tools/ctok.pl", 'hash', "$work/$name.cs");
	my ($w) = run('perl', "$tools/fcheck.pl", "$work/$name.cs");
	my ($sh) = run('perl', "$tools/shape.pl", "$work/$name.cs");
	my $shp = (($sh =~ /SHAPE=(\w+)/)[0] eq ($bs =~ /SHAPE=(\w+)/)[0]) ? 'EQUAL' : 'DIFFER';
	my $ind = (($sh =~ /IND=(\w+)/)[0] eq ($bs =~ /IND=(\w+)/)[0]) ? 'EQUAL' : 'DIFFER';
	my ($lf) = $w =~ /(LF=\d+)/;
	my ($tr) = $sh =~ /(TRAIL=\d+)/;
	my $tok = (($h =~ /SHA=(\w+)/)[0] eq ($bh =~ /SHA=(\w+)/)[0]) ? 'EQUAL' : 'DIFFER';
	my $ws = (($w =~ /WS=(\w+)/)[0] eq ($bw =~ /WS=(\w+)/)[0]) ? 'EQUAL' : 'DIFFER';
	my ($le) = $w =~ /(loneCR=\d+)/;
	printf "%s %s token-hash=%s %s ws-hash=%s %s shape=%s ind=%s %s %s\n", $name, $want, $tok, (substr($want, 5) eq $tok ? 'OK' : 'WRONG'), $ws, $le, $shp, $ind, $lf, $tr;
}
# END controls.pl
```

Its full output is `controls-expected.txt` (70 lines; the fixtures do not depend on the tree).

## 8. Frozen data

**8.1 The 30 files and their sites.** Base lines of the sites; class counts from `arrow-base-3c7bbb3.txt`; LF and
blank-line growth from `fcheck.pl` at `3c7bbb3` against `fcheck-tip-expected.txt`; arms from `arms-base-3c7bbb3.txt`.
For every file LF growth equals the sum of its `adds=` in `sites-3c7bbb3.txt` (each move 1, each A4 move 0, each B1
blank 1; architect's check: 0 mismatches, 96 in all).

| Task | File | Site base lines | Classes | B1 after | LF growth | Blank growth | K1 arms |
|---|---|---|---|---|---|---|---|
| T1 | `src/DungeonMaster.App.Core/Editor/FloorReorderDrop.cs` | 27 | property 1 | - | 1 | 0 | 0 |
| T1 | `src/DungeonMaster.App.Core/Editor/FloorReorderKeys.cs` | 21 | property 1 | - | 1 | 0 | 0 |
| T1 | `src/DungeonMaster.App.Core/Editor/MapEditorState.cs` | 51, 73 | get 2 | - | 2 | 0 | 0 |
| T1 | `src/DungeonMaster.Application/Features/Dungeons/Queries/GetDungeonDetail/GetDungeonDetailQueryHandler.cs` | 17 | lead 1 | - | 0 | 0 | 0 |
| T1 | `src/DungeonMaster.Application/Features/Dungeons/Queries/GetDungeons/GetDungeonsQueryHandler.cs` | 17 | lead 1 | - | 0 | 0 | 0 |
| T1 | `src/DungeonMaster.Application/Features/Dungeons/Queries/GetFloorDetail/GetFloorDetailQueryHandler.cs` | 18 | lead 1 | - | 0 | 0 | 0 |
| T1 | `src/DungeonMaster.Domain/Entities/Dungeons/DungeonMethods.cs` | 454 | method 1 | - | 1 | 0 | 0 |
| T1 | `src/DungeonMaster.Domain/ValueObjects/CanvasPoint.cs` | 64, 79 | get 2 | - | 2 | 0 | 0 |
| T1 | `src/DungeonMaster.Infrastructure/Persistence/AppDbContext.cs` | 17 | property 1 | - | 1 | 0 | 0 |
| T2 | `src/DungeonMaster.App/Controls/AreaSidebarItem/AreaSidebarItem.xaml.cs` | 100, 112, 125, 137, 149, 161, 173 | get 7 | - | 7 | 0 | 0 |
| T2 | `src/DungeonMaster.App/Controls/DmCard/DmCard.xaml.cs` | 67, 79, 91 | get 3 | - | 3 | 0 | 0 |
| T2 | `src/DungeonMaster.App/Controls/DmDivider/DmDivider.xaml.cs` | 26 | get 1 | - | 1 | 0 | 0 |
| T2 | `src/DungeonMaster.App/Controls/DmFlagBanner/DmFlagBanner.xaml.cs` | 23 | get 1 | - | 1 | 0 | 0 |
| T2 | `src/DungeonMaster.App/Controls/DmInlineEditor/DmInlineEditor.xaml.cs` | 141, 153, 165, 177, 189, 201, 213, 226 | get 8 | - | 8 | 0 | 0 |
| T2 | `src/DungeonMaster.App/Controls/DmPopup/DmPopup.xaml.cs` | 100, 112, 125, 138, 151 | get 5 | - | 5 | 0 | 0 |
| T2 | `src/DungeonMaster.App/Controls/DmSearchBar/DmSearchBar.xaml.cs` | 27 | get 1 | - | 1 | 0 | 0 |
| T2 | `src/DungeonMaster.App/Controls/FloorSidebarItem/FloorSidebarItem.xaml.cs` | 160, 181, 191, 204, 219, 231, 243, 255, 267 | get 8, property 1 | - | 9 | 0 | 0 |
| T2 | `src/DungeonMaster.App/Controls/NotebookView/NotebookView.xaml.cs` | 137 | property 1 | - | 1 | 0 | 0 |
| T3 | `src/DungeonMaster.App/Assets/ObjectAssets/ObjectAssetCatalogue.cs` | 17 | property 1 | - | 1 | 0 | 0 |
| T3 | `src/DungeonMaster.App/Assets/ObjectAssets/ObjectPackRegistry.cs` | 56, 58, 59, 63, 64 | lambda-arg 2, lambda-chain 4 | - | 6 | 0 | 0 |
| T3 | `src/DungeonMaster.App/Behaviors/HoverOrLongPressBehavior.cs` | 39 | lambda-arg 1 | - | 1 | 0 | 0 |
| T3 | `src/DungeonMaster.App/Graphics/FloorMapDrawable.cs` | 75 | lambda-arg 1 | - | 1 | 0 | 4 |
| T3 | `src/DungeonMaster.App/MauiProgram.cs` | 166 | lambda-arg 1 | 166 | 2 | 1 | 0 |
| T3 | `src/DungeonMaster.App/Platforms/MacCatalyst/AppDelegate.cs` | 12 | method 1 | - | 1 | 0 | 0 |
| T3 | `src/DungeonMaster.App/Platforms/Windows/App.xaml.cs` | 28 | method 1 | - | 1 | 0 | 0 |
| T3 | `src/DungeonMaster.App/ViewModels/CreateDungeonViewModel.cs` | 49 | method 1 | - | 1 | 0 | 0 |
| T3 | `src/DungeonMaster.App/Views/DungeonDetailPage/ControlsPaletteView.xaml.cs` | 62, 67, 74 | lambda 1, method 2 | 74 | 4 | 1 | 0 |
| T3 | `src/DungeonMaster.App/Views/DungeonDetailPage/ObjectPaletteView.xaml.cs` | 290 | lambda-arg 1 | 290 | 2 | 1 | 0 |
| T3 | `src/DungeonMaster.App/Views/DungeonDetailPage/ToolTileView.xaml.cs` | 67, 79, 91 | get 3 | - | 3 | 0 | 0 |
| T4 | `src/DungeonMaster.App/Views/DungeonDetailPage/DungeonDetailPage.xaml.cs` | 186, 190, 633, 634, 635, 793, 822, 823, 855, 961, 1143, 1190, 1191, 1496, 2010, 2232, 2330, 2402, 2432, 2457, 2462, 2503, 2801 | lambda-arg 20, lambda-chain 4 | 186, 855, 1190, 2457, 2801 | 29 | 5 | 5 |
| All | 30 files | 91 sites | | 8 | 96 | 8 | 9 |

`sites-3c7bbb3.txt` (99 lines) holds one line per site and one per B1 blank, sorted by file and base line:
`<file>:<line>: => <class> adds=<0|1> ctx=<member|statement=<first>-<last>|compound=if@<line>>` (the base line of
the `=>`; `ctx` names the statement whose last line B1 looks after, or why B1 does not apply), and
`<file>:<line>: B1 adds=1` (a blank line after that base line).

**8.2 Expected files.** Produced by the architect from copies of the 210 files at `3c7bbb3` (base files) and from a
copy of the 210 in which the 30 were replaced by the output of a scratch transformer applying section 1 (tip
files). That copy built clean and passed every suite (section 9.2); the transformer is not part of this contract.

| File | Lines | Content |
|---|---|---|
| `files-T1.txt` … `files-T4.txt` | 9, 9, 11, 1 | section 0.3 |
| `files-T5.txt` | 210 | section 0.1 |
| `arrow-base-3c7bbb3.txt` | 91 | section 2.2 |
| `arrow-tip-expected.txt` | 0 | empty |
| `arms-base-3c7bbb3.txt` | 78 | K1 at `3c7bbb3` |
| `arms-tip-expected.txt` | 78 | K1 at the tip |
| `ctok-base-3c7bbb3.txt` | 210 | `ctok.pl hash` per file at `3c7bbb3` (the tip must equal it) |
| `fcheck-tip-expected.txt` | 210 | `fcheck.pl` per file at the tip (183 files as at `3c7bbb3`) |
| `shape-tip-expected.txt` | 210 | `shape.pl` per file at the tip (180 files as at `3c7bbb3`) |
| `twoarg2-tip-expected.txt` | 3 | section 6 |
| `partwrap-tip-expected.txt`, `wrapind-tip-expected.txt` | 0 | empty |
| `sites-3c7bbb3.txt` | 99 | section 8.1 |
| `controls-expected.txt` | 70 | section 7 |
| `files-tests-3c7bbb3.txt` | 199 | the four test projects' `.cs` files (section 12) |
| `arrow-tests-3c7bbb3.txt` | 249 | `ctok.pl arrow` over them at `3c7bbb3` (section 12) |
| `arms-tests-3c7bbb3.txt` | 40 | `ctok.pl arms` over them at `3c7bbb3` (section 12) |

## 9. Build and test (T5 only)

1. No `DungeonMaster.App.exe` running (`.sir/lessons.md` line 29): a running app locks `bin/` and fails the build.
2. `dotnet build $WT/src/DungeonMaster.sln --no-incremental`, the first build of the task (`.sir/lessons.md` line
   74): `Build succeeded.`, `    0 Warning(s)`, `    0 Error(s)` (`.sir/lessons.md` line 18).
3. `dotnet test $WT/src/DungeonMaster.sln --no-build`: `Passed!` for DungeonMaster.App.UnitTests (238),
   DungeonMaster.Tests (1065) and DungeonMaster.App.Tests (152).

**9.1 Tests that read source.** 22 files under `src` name `.cs` paths in a string (architect's
`grep -rlE '\.cs"' --include=*.cs` over `$WT/src`, `obj/` and `bin/` excluded), the scanners under
`src/DungeonMaster.Tests/App/AsyncDiscipline`, `App/Theme`, `App/ViewModels`, `App/Views` and `Infrastructure`
among them (`Infrastructure/Async/ConfigureAwaitDisciplineTests.cs` reads Infrastructure files line by line; the one
Infrastructure site, `AppDbContext.cs` 17, holds no `await`). On the architect's transformed tree every suite passed
with the base totals (9.2), so no test reads production source in a way the new layout breaks, and no site is kept
for a scanner's sake.

**9.2 Architect's sample runs** (the 30 transformed files copied into the worktree, restored afterwards with
`git checkout --` and compared byte for byte with the pre-copy, `git status --porcelain` printing nothing). Before
the first build `tasklist //FI "IMAGENAME eq DungeonMaster.App.exe"` printed
`INFO: No tasks are running which match the specified criteria.`; the solution build printed `Build succeeded.`,
`    0 Warning(s)`, `    0 Error(s)`, `EXIT=0`, with `DungeonMaster.App ->` lines for `net10.0`,
`net10.0-maccatalyst` and `net10.0-windows10.0.19041.0` (so `Platforms/MacCatalyst/AppDelegate.cs` and the
Windows-only files compiled); `dotnet test` printed
`Passed!  - Failed:     0, Passed:   238, Skipped:     0, Total:   238` (DungeonMaster.App.UnitTests.dll),
`Passed!  - Failed:     0, Passed:  1065, Skipped:     0, Total:  1065` (DungeonMaster.Tests.dll) and
`Passed!  - Failed:     0, Passed:   152, Skipped:     0, Total:   152` (DungeonMaster.App.Tests.dll), `EXIT=0`. The two
Domain builds of section 3 followed, the second injection replacing the first in the same file, which was then
restored to its transformed bytes (`cmp` printed nothing) before the worktree was restored.

**9.3 Concurrency.** The toolchain cannot build concurrently: one `obj/` and `bin/` per project, shared by every
task in the worktree (`.sir/lessons.md` line 29). Only T5 builds or tests, and it runs after T1-T4. T1-T4 run no
`dotnet` command and no `git` command, and inject nothing into a worktree file: every must-fire control they run is
on a copy in their own scratch directory (6.1 step 3, section 7). T5 injects nothing.

## 10. Editing hazards

- Edit only with the Edit tool. Never Write an existing file (it emits LF and converts the whole file), never
  `sed -i` (it rewrites CRLF to LF).
- The Edit tool strips trailing whitespace from `new_string`: end every `new_string` on text, never on tabs. A
  blank line inside `new_string` is an empty line; it survives. Key an edit that only indents a line (A3, A4) on
  that line's first text, not on its leading tabs alone.
- None of the 210 files holds a lone CR at `3c7bbb3` (section 5), so Edit's lone-CR normalisation has nothing to
  destroy; FCHECK's `loneCR=0` catches one if it appears.
- Change no token: no comment rewording, no `this.` added, no trailing comma added or removed, no reordering, no
  chain re-wrapped. TOKENS catches a token change; SHAPE catches a line break or blank line anywhere section 1 does
  not put one.
- A kept line (K1, K2) is not edited, even when a line next to it is.

## 11. What Gate 2 is asked

- **G1 — lambdas inside one-line call chains.** A1 moves only the body, so at three sites the moved body carries
  the rest of a one-line chain with it: `ObjectPackRegistry.cs` 59 (`→→→→→→(IReadOnlyList<ObjectKind>)g.Select(kv =>` /
  `→→→→→→→kv.Key).ToList());`), 64 (`→→→→.Concat(byCat.Keys.Except(manifest.CategoryOrder).OrderBy(c =>` / `→→→→→c))`)
  and `ObjectPaletteView.xaml.cs` 290 (`→→var available = objects.Where(kind =>` /
  `→→→ObjectAssetCatalogue.Paths.ContainsKey(kind)).ToList();`). Decided at Gate 2 (D1): the literal §7 layout of A1
  stands, as drafted (D3; it builds clean and changes no token). The chains are not split per §8 *Method Chaining*,
  and no backlog row is filed for them.

## 12. Figures for the Gate 3 rows (the orchestrator's)

- **D2's row** (dotnet-format §7 to say switch-expression arms stay on one line): `ctok.pl arms` prints 78 arm lines
  in 5 files over the 210 production files (`arms-base-3c7bbb3.txt`, K1) and 40 in 4 files over the 199 files of
  the four test projects (`arms-tests-3c7bbb3.txt`), at `3c7bbb3`.
- **D8's row** (the four test projects' one-line `=>` bodies): `ctok.pl arrow --root $WT files-tests-3c7bbb3.txt`
  prints 249 lines in 62 files at `3c7bbb3` (`arrow-tests-3c7bbb3.txt`): DungeonMaster.Tests 102 in 31,
  DungeonMaster.App.Tests 85 in 21, DungeonMaster.App.UnitTests 33 in 5, DungeonMaster.App.UiTests 29 in 5. By class:
  `lambda-arg` 101, `lambda` 84, `lambda-chain` 25, `method` 24, `property` 12, `block` 1, `get` 1, `set` 1. The
  file list is `git ls-tree -r --name-only 3c7bbb3 -- src/DungeonMaster.Tests src/DungeonMaster.App.Tests src/DungeonMaster.App.UnitTests src/DungeonMaster.App.UiTests | grep '\.cs$' | grep -v '/Migrations/' | LC_ALL=C sort`.
  These replace the discussion's sizing figures (297 lines in 67 files), which count switch arms too.
- **D9 (row 41).** At the tip `ctok.pl arrow` prints nothing over the 210 files; what stays is K1 (D2's row) and K2
  (code inside a literal, D5).
