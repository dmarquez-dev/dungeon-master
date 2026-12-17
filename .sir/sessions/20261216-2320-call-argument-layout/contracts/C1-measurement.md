# C1 — Measurement and layout contract: call argument layout in the test projects

Session `20261216-2320-call-argument-layout`. Base: `main` at `a46cfdf` (`a46cfdfe1a07b5de037f356bcc1e8a08272401a9`).
This contract declares the layout every editing task applies, the instruments that measure it, and the frozen
base and expected values they are judged against. It holds no production code. Every instrument below is a
session instrument: extracted into a task's own scratch directory, run there, never committed. It is the C1
of `20261216-1848-production-call-arguments` (named *the earlier C1* below) carried to the whole of `src`, with
the rules that contract did not need (section 1), two corrections to `ctok.pl` (section 4.0) and fixtures held
as bytes inside `controls.pl` (section 7).

Names used throughout:

- `$C` = `C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261216-2320-call-argument-layout/contracts` (the main checkout; never the worktree).
- `$WT` = `C:/dm-wt/20261216-2320-call-argument-layout` (the worktree the tasks edit).
- `<S>` = the absolute scratch directory the orchestrator hands the task at dispatch.
- *The test-project row* = the `.sir/backlog.md` row filed by `20261207-1958-test-hygiene-follow-ups` that reads
  "Put each argument of every one-line multi-argument call and object construction in the four test projects …
  on its own line".
- *The production-layout row* = the `.sir/backlog.md` row filed by `20261216-1848-production-call-arguments` that
  reads "Finish the layout of the production calls the call-argument pass left"; its part (1) is the 5 partly
  wrapped production calls, its part (2) the 2 misindented ones, its part (3) one-line `=>` bodies outside calls.

All commands are Git Bash commands. None of them is `git`, and none edits a file in place.

## 0. Population and extraction

**0.1 Population.** Every `.cs` file under `src` outside `obj/`, `bin/` and `Migrations/`:

```
find $WT/src -name '*.cs' -not -path '*/obj/*' -not -path '*/bin/*' -not -path '*/Migrations/*' | sed 's#^C:/dm-wt/20261216-2320-call-argument-layout/##' | LC_ALL=C sort
```

At `a46cfdf` it prints the 409 lines of `files-T18.txt` exactly (architect's run: `diff` of that output against
`files-T18.txt` printed nothing). It is the discussion's population (same `find` predicates, run there in the
main checkout).

**0.2 Extraction.** Each instrument sits below between a `# BEGIN <name>` line and a `# END <name>` line, and
is extracted with one command per instrument, for example:

```
perl -ne 'print if /^# BEGIN twoarg2.pl/../^# END twoarg2.pl/' C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261216-2320-call-argument-layout/contracts/C1-measurement.md > <S>/tools/twoarg2.pl
```

The six instruments are `twoarg2.pl` (section 2), `ctok.pl` (4), `fcheck.pl` (5), `snap.pl` and `prove.pl`
(6) and `controls.pl` (7). `controls.pl` proves the extraction: a mis-extracted instrument does not reproduce
`controls-expected.txt`. `twoarg2.pl`, `fcheck.pl` and `snap.pl` are byte for byte the earlier C1's (architect's
check: each block extracted from both contracts, `diff --strip-trailing-cr`, printed nothing).

**0.3 Files in this directory.** `files-T1.txt` … `files-T17.txt` list each editing task's files (paths relative
to `$WT`, one per line); the 17 lists are pairwise disjoint and together hold the 147 files of section 8.1.
`files-T18.txt` lists the whole 409-file population. The frozen data files are described in section 8.

## 1. Layout rules

The discipline: test.md and backend.md carry the same *.NET Format* text. §3 *Method Call Arguments* (test.md
lines 169-192, backend.md lines 174-197): "Any method call or object construction invoked with 2 or more
arguments wraps each argument onto its own line." §7 *Lambda Expressions* (test.md 330-357, backend.md 335-362):
everything after `=>` goes on a new line, indented one level, expression-bodied members included. §5 *Blank
Lines Within Method Bodies* (test.md 222-269, backend.md 227-274). Tabs only, one tab per level, CRLF
(`.editorconfig` lines 4 and 8: `indent_style = tab`, `end_of_line = crlf`). In the examples `→` stands for one
tab; a `before:` line is the line at `a46cfdf`, the `after:` lines are what the task leaves. Every example is
a real site, cited by its base line.

`sites-a46cfdf.txt` lists every site and what each adds (section 8.1). A *census call* is a call or object
construction TWOARG2 (section 2) prints, less the kept lines (K2-K5).

### 1.1 Census wraps (the earlier C1's rules, unchanged)

**L1 — wrap.** Text up to and including the census call's `(` stays where it is. Each argument, trimmed, goes
on its own line, exactly one tab deeper than the line that holds the `(`; every argument but the last ends with
`,`; the last is followed directly by `)` and by everything that followed the `)` on the original line (R-TAIL).

```
before: →→var change = state.SetActiveTool(MapTool.Draw, drawingSessionIsActive: false);
after:  →→var change = state.SetActiveTool(
        →→→MapTool.Draw,
        →→→drawingSessionIsActive: false);
```
(`src/DungeonMaster.Tests/AppCore/Editor/MapEditorStateTests.cs` line 31.)

**L2 — nested.** An argument that itself holds a census call is laid out by L1 relative to the line it lands
on, outermost call first. A census call in a tail (R-TAIL) is wrapped relative to the line the tail lands on.

**L3 — one-argument outer.** A call with one argument is not wrapped (§3: "1 argument — inline"). When that one
argument is a census call, the inner call's `(` stays on the outer call's line and its arguments go one tab
deeper than that line.

```
before: →→drawable.AddGhostArea(MapTestScene.Square(30, 30));
after:  →→drawable.AddGhostArea(MapTestScene.Square(
        →→→30,
        →→→30));
```
(`src/DungeonMaster.App.Tests/Graphics/FloorMapDrawableAllocationTests.cs` line 40.)

**R-TAIL — what follows the `)`.** Everything after the census call's closing `)` on the original line stays
attached to that `)` on the last argument's line: `);`, `))`, `),`, `) ? a : b;`, `); // comment`.

**R-ARROW — a census call inside an expression body.** When the census call's line also holds a `=>` whose body
encloses the call (the body is not a `{` block), the `=>` ends its line and the body starts on the next line one
tab deeper than the `=>` line; L1 then applies to the body line. This covers lambdas (`var act = () =>`),
expression-bodied members and switch-expression arms (39 arrow moves, `arrows=` in `sites-a46cfdf.txt`).

```
before: →→→_ => throw new ArgumentOutOfRangeException(nameof(command), command, "Not a full-reload command."),
after:  →→→_ =>
        →→→→throw new ArgumentOutOfRangeException(
        →→→→→nameof(command),
        →→→→→command,
        →→→→→"Not a full-reload command."),
```
(`src/DungeonMaster.App.UnitTests/ViewModels/FloorScopedRefreshTests.cs` line 329; the arms above it in the same
switch already put their body on the line after `=>`, lines 325-328.)

### 1.2 Collections and initializers holding census calls (new)

**R-COLL — a collection expression with two or more elements, one of which holds a census call.** The `[`
goes on its own line: one tab deeper than the line it leaves when it followed `(`, `,` or `=>`, and at that
line's depth when it followed `=`; when the `[` already starts the line it stays. Each element goes on its own
line one tab deeper than the `[`, every element but the last ends with `,` (a trailing `,` present at the base
stays where it is); the `]` and everything that followed it go on their own line at the `[`'s depth. Census
calls inside elements are then wrapped by L1/L3 relative to the element's line. A collection with **one**
element is not opened: L3 applies to the census call inside it, `[new TilePoint(` staying on one line.

```
before: →→drawable.SetInProgressVertices([new TilePoint(5, 5), new TilePoint(6, 5)]);
after:  →→drawable.SetInProgressVertices(
        →→→[
        →→→→new TilePoint(
        →→→→→5,
        →→→→→5),
        →→→→new TilePoint(
        →→→→→6,
        →→→→→5)
        →→→]);
```
(`src/DungeonMaster.App.Tests/Graphics/FloorMapDrawableStateTests.cs` line 111.) A `=>` body:
`src/DungeonMaster.Tests/AppCore/Map/AreaOutlineGeometryTests.cs` line 314,
`→→[Line(0, 0), Line(4, 0), Line(4, 3), Line(0, 3)];` already one tab below its `=>` line, becomes `→→[`, the
four `Line(` elements at three tabs with their arguments at four, and `→→];`. One element, kept inline:
`FloorMapDrawableAllocationTests.cs` line 138, `drawable.SetInProgressVertices([new TilePoint(0, 0)]);` becomes
`→→drawable.SetInProgressVertices([new TilePoint(` / `→→→0,` / `→→→0)]);`. Precedent at `a46cfdf`, counted over
the 409 files by the architect: 80 lines hold only an opening `[`; 0 lines end in `([`, `= [` or `=> [`. 8 sites
(`coll=1` in `sites-a46cfdf.txt`), all in T3 and T10.

**R-INIT — an object or array initializer holding a census call.** When a census call sits inside the `{ … }` of
an object initializer (`new T { … }`, `new T(…) { … }`) or an array initializer (`new[] { … }`, `= { … }`), the
initializer is opened whatever its member count: the text before `{` stays on its line, `{` goes on its own line
at that line's depth, each member on its own line one tab deeper, and `}` with everything that followed it on
its own line at the `{`'s depth. Census calls inside members are then wrapped by L1 relative to the member's
line.

```
before: →→→var source = new FloorSidebarItem { Floor = Floor(draggedId, 3) };
after:  →→→var source = new FloorSidebarItem
        →→→{
        →→→→Floor = Floor(
        →→→→→draggedId,
        →→→→→3)
        →→→};
```
(`src/DungeonMaster.App.Tests/Views/FloorReorderDropRoundTripTests.cs` line 47.) Array initializer:
`src/DungeonMaster.Tests/AppCore/Map/MapHitTesterTests.cs` line 152, `var areas = new[] { RectangleArea("area", 0, 0, 4, 4) };`
becomes `var areas = new[]`, `{`, `RectangleArea(` one tab deeper with its five arguments one tab deeper again,
and `};`. Why the initializer is opened rather than left inline around the wrapped call: the architect's first
sample tip wrapped the call inside the braces (`new FloorSidebarItem { Floor = Floor(` / arguments / `3) };`)
and the Debug solution build failed with 15 IDE0055 errors in `FloorReorderCommandArgsTests.cs` and
`FloorReorderDropRoundTripTests.cs` (section 3). The layout is §7's own `new ItemDto` / `{` / members / `}`
example (test.md lines 342-349). 8 sites (`init=1`), in T4 and T11.

### 1.3 Repairs of wrapped calls (new; `ctok.pl partwrap` and `wrapind`, section 4)

**R-REWRAP — a wrapped call whose arguments do not each start their own line one tab deeper than its `(`
line.** This covers a partly wrapped call (an argument starting on the `(` line, or two arguments sharing a
line) and over- or under-indented arguments. Every argument starts its own line exactly one tab deeper than the
line holding the `(`; an argument that spans several lines keeps its own internal layout, every continuation
line moved by the same number of tabs as its first line. Nothing else on the lines changes. A partly wrapped
call is split before each argument that does not start its line (40 such splits, `splits=` in
`sites-a46cfdf.txt`); an over- or under-indented argument is moved, adding no line. 75 sites (`REWRAP`).

Partly wrapped, lambda argument (the production-layout row's part (1)):
```
before: →→→ForEachVisualElement(oldContent, element =>
        →→→{
        →→→→element.Focused -= OnTrailingDescendantFocused;
        →→→→element.Unfocused -= OnTrailingDescendantUnfocused;
        →→→});
after:  →→→ForEachVisualElement(
        →→→→oldContent,
        →→→→element =>
        →→→→{
        →→→→→element.Focused -= OnTrailingDescendantFocused;
        →→→→→element.Unfocused -= OnTrailingDescendantUnfocused;
        →→→→});
```
(`src/DungeonMaster.App/Controls/DmCard/DmCard.xaml.cs` line 156; the lambda's block moves one tab with its
first line.) Partly wrapped with an expression-bodied lambda, `src/DungeonMaster.App.Tests/Graphics/FloorMapDrawableDisposalTests.cs`
line 136: `→→Assert.All(harness.Assets.Decoded, image =>` / `→→→Assert.Equal(0, image.DisposeCount));` becomes
`→→Assert.All(` / `→→→harness.Assets.Decoded,` / `→→→image =>` / `→→→→Assert.Equal(` / `→→→→→0,` /
`→→→→→image.DisposeCount));` — R-REWRAP, then L1 on the census call it carries.

Over-indented (two tabs instead of one, before a fluent chain):
```
before: →→XamlPropertyOffenders(
        →→→→ScannedXamlDocuments(),
        →→→→FontSizeProperty,
        →→→→IsBareFontSize)
        →→→.Concat(CSharpOffenders(CSharpBareFontSizePattern))
after:  →→XamlPropertyOffenders(
        →→→ScannedXamlDocuments(),
        →→→FontSizeProperty,
        →→→IsBareFontSize)
        →→→.Concat(CSharpOffenders(CSharpBareFontSizePattern))
```
(`src/DungeonMaster.Tests/App/Theme/ThemeHygieneTests.cs` lines 159-162. The chain line is not an argument and
stays.) The production-layout row's part (2) site `src/DungeonMaster.App/Platforms/Windows/App.xaml.cs` line 132 is the same repair:
`theme,` and `out var existing)` move from four tabs to three under `→→if (!resources.ThemeDictionaries.TryGetValue(`.

Under-indented collection argument:
```
before: →→drawable.SetInProgressVertices(
        →→[
        →→→new TilePoint(0, 0),
        …
        →→]);
after:  →→drawable.SetInProgressVertices(
        →→→[
        →→→→new TilePoint(
        →→→→→0,
        →→→→→0),
        …
        →→→]);
```
(`FloorMapDrawableAllocationTests.cs` lines 41-48: the whole `[ … ]` argument moves one tab, then L1 wraps each
`new TilePoint(`; the trailing `,` after the last element at the base stays.)

**R-ARROWIND — a `=>` ending its line whose body does not start one tab deeper.** The body (from the line after
the `=>` to the line holding the `;` or `,` that ends it, or the line before an unmatched closer) moves as a
block so that its first line is exactly one tab deeper than the `=>` line. No line is added. 20 sites
(`ARROWIND`, with the shift and the number of lines moved).

```
before: →public static IReadOnlyList<PathSegment> Square(int col, int row, int size = 2) =>
        →[
        →→new PathSegment(PathSegmentKind.Line, new TilePoint(col + size, row), null, null),
        …
        →];
after:  →public static IReadOnlyList<PathSegment> Square(int col, int row, int size = 2) =>
        →→[
        →→→new PathSegment(
        →→→→PathSegmentKind.Line,
        →→→→new TilePoint(
        →→→→→col + size,
        →→→→→row),
        →→→→null,
        →→→→null),
        …
        →→];
```
(`src/DungeonMaster.App.Tests/Graphics/MapTestScene.cs` lines 54-60: R-ARROWIND moves the six body lines (55-60) one
tab, then L1 wraps each element's census calls.) The production-layout row's part (2) site `src/DungeonMaster.App.Core/Map/TileCoordinateHelper.cs`
line 52 is the `=>` line `→→float tileSize) =>`; its body on line 53, `→→(tile.Col * tileSize, tile.Row * tileSize);`,
moves to three tabs.

### 1.4 Blank lines

**B1 — blank line after a statement that became multi-line.** §5: "Add a blank line before a statement when …
the preceding statement spans multiple lines due to … 2+ wrapped arguments". Within a method, accessor or
lambda block, after a *simple statement* (an expression statement, a declaration, `return`, `throw`, `await …;`)
that holds a census call wrapped by this session, or a call R-REWRAP split, insert exactly one blank line after
its last line when the next line, skipping preprocessor lines, is neither blank nor starts with `}`. When the
next line is a comment, the blank line goes before the comment (two sites:
`src/DungeonMaster.Tests/Application/Features/Dungeons/Commands/AddFloorCommandHandlerTests.cs` after base line
22 and `RemoveFloorCommandHandlerTests.cs` in the same folder after base line 23, each before `// Act`). B1 does
not apply to member declarations (fields, properties, expression-bodied members), to a compound statement whose
header holds the call (`if`, `while`, `foreach`, `using (…)`, …), nor to a statement that only R-ARROWIND or an
indentation-only R-REWRAP touched. No other blank line is added or removed. The 275 insertion points are the
`B1` entries of `sites-a46cfdf.txt`, each naming the base line of the statement's last line.

```
before: →→drawable.SetInProgressVertices([new TilePoint(0, 0)]);
        →→drawable.PhantomEnd = new PointF(120f, 0f);
after:  →→drawable.SetInProgressVertices([new TilePoint(
        →→→0,
        →→→0)]);

        →→drawable.PhantomEnd = new PointF(
        →→→120f,
        →→→0f);
```
(`FloorMapDrawableAllocationTests.cs` lines 138-139; the blank after 139 is not added because line 140 is
already blank.)

### 1.5 Kept lines (the exceptions)

- **K1.** The `async (…) =>` lambda parameter lists of the earlier C1. TWOARG2 does not print them.
- **K2.** `src/DungeonMaster.Application/DependencyInjection.cs` lines 158 and 179: `string.Join` calls inside
  interpolation holes (the earlier C1's K2). TWOARG2 still prints them; they stay.
- **K3.** `src/DungeonMaster.Infrastructure/Persistence/Repositories/DungeonWriteRepository.cs` line 52
  (`FindAsync([id], cancellationToken)`), the earlier C1's K3: `ConfigureAwaitDisciplineTests` reads
  Infrastructure files line by line and requires every `await ` line to hold `.ConfigureAwait(false)`.
- **K4 — attribute argument lists stay on one line** (Gate 2 decision D1, section 11). The 94 TWOARG2
  lines whose code is an attribute, `[InlineData(` (91) or `[GeneratedRegex(` (3), stay as they are:
  `src/DungeonMaster.App.UiTests/DisplayScaleTests.cs` 94, 95, 106-110; `src/DungeonMaster.App.UiTests/UiaFocus.cs`
  69, 72, 75; `src/DungeonMaster.Tests/App/Layout/FloorDragHandleDropTargetTests.cs` 53-57, 80-86, 116, 117;
  `src/DungeonMaster.Tests/App/Theme/ThemeHygieneTests.cs` 319-324; `src/DungeonMaster.Tests/AppCore/Editor/CanvasRectTests.cs`
  18-21, 28-31, 38-41; `src/DungeonMaster.Tests/AppCore/Editor/MapEditorStateTests.cs` 123-128, 144-149;
  `src/DungeonMaster.Tests/AppCore/Map/AreaOutlineGeometryTests.cs` 233-236; `src/DungeonMaster.Tests/AppCore/Map/MapHitTesterTests.cs`
  162-167, 182-185; `src/DungeonMaster.Tests/AppCore/Map/TileCoordinateHelperTests.cs` 12-16, 74-76;
  `src/DungeonMaster.Tests/AppCore/Map/TileDistanceTests.cs` 22-24, 46-48;
  `src/DungeonMaster.Tests/Domain/Entities/Floors/ObjectScaleTests.cs` 9, 10, 17, 18;
  `src/DungeonMaster.Tests/Domain/ValueObjects/CanvasPointTests.cs` 127-130;
  `src/DungeonMaster.Tests/Infrastructure/Persistence/Configurations/CanvasPointNonFinitePersistenceTests.cs` 59-62
  (base line numbers; 13 files). An `[InlineData]` row is a data-table row, not a call statement.
- **K5 — a `(` inside a string literal or an interpolation hole.** Wrapping it would change a literal token,
  which D6 forbids; it is the reason for K2, carried to the test projects. 25 TWOARG2 lines on 22 base lines.
  Calls inside interpolation holes (13 lines on 10 base lines): `src/DungeonMaster.App.Tests/Graphics/ShippedPackKindsTests.cs`
  48, 49; `src/DungeonMaster.App.UiTests/FloorSidebarAutomationTests.cs` 269 (two calls), 353, 375 (two), 418;
  `src/DungeonMaster.Tests/App/Accessibility/SemanticDescriptionTests.cs` 503;
  `src/DungeonMaster.Tests/App/Theme/ThemeHygieneTests.cs` 512; `src/DungeonMaster.Tests/App/Theme/ThemeTokenParityTests.cs`
  131; `src/DungeonMaster.Tests/Infrastructure/Persistence/MigrationTargetModelTypeNamesTests.cs` 51 (two).
  Call-shaped text inside a string (12 lines on 12 base lines): `src/DungeonMaster.Tests/App/AsyncDiscipline/AsyncVoidIsSignatureForcedTests.cs`
  37; `AsyncVoidUnitsAreGuardedTests.cs` 24, 33, 61 and `DiscardedTasksAreAbsentTests.cs` 25 (same folder);
  `src/DungeonMaster.Tests/App/Theme/TokenNamingTests.cs` 522; `src/DungeonMaster.Tests/App/ViewModels/NavigationLoadIsObservedTests.cs`
  13; `src/DungeonMaster.Tests/App/Views/PlaceVertexOutcomeIsEnsuredTests.cs` 25, 29;
  `src/DungeonMaster.Tests/Infrastructure/Persistence/RenameObjectRotationClockwiseMembersMigrationTests.cs` 178,
  184, 213 (SQL `VALUES (` text in a raw interpolated string).

At the session tip TWOARG2 over the population prints exactly the 122 kept lines: K2 (2), K3 (1), K4 (94) and
K5 (25) (`twoarg2-tip-expected.txt`).

**Unchanged although flagged at the base.** 9 lines the earlier `ctok.pl partwrap` printed are one-argument
calls whose generic type list holds a comma (section 4.0) and are not partly wrapped:
`src/DungeonMaster.Tests/Application/Common/Dispatch/DispatcherTests.cs` 26, 30, 65, 69, 106 (`AddScoped<…, …>(`
with a single lambda argument already laid out by L3 and §7), `src/DungeonMaster.App.UiTests/AppSessionDatabaseTests.cs`
177, `src/DungeonMaster.App.UnitTests/DungeonDetailViewModelMissingDungeonTests.cs` 201,
`src/DungeonMaster.Tests/App/Theme/ThemeSource.cs` 531 and `ThemeTokenParityTests.cs` 161 (same folder). Three
of the discussion's 150 files therefore do not change: `DisplayScaleTests.cs` (K4 only), `ThemeTokenParityTests.cs`
(K5 and a generic false positive) and `DispatcherTests.cs` (generic false positives only). 147 files change.

## 2. TWOARG2 — the census

The earlier C1's TWOARG2, unchanged.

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

**2.1 Fixture.** `fx-twoarg2.cs`, written by `controls.pl` (section 7); TWOARG2 prints exactly the seven lines
under `== TWOARG2` in `controls-expected.txt`.

**2.2 Base figures at `a46cfdf`.** Over the 409 files, TWOARG2 prints 1582 lines (`twoarg2-base-a46cfdf.txt`).
Per project, counted with `sed -E 's#^src/(DungeonMaster[^/:]*)/.*#\1#' twoarg2-base-a46cfdf.txt | sort | uniq -c`:
DungeonMaster.Tests 1046, DungeonMaster.App.Tests 385, DungeonMaster.App.UnitTests 89, DungeonMaster.App.UiTests
59, DungeonMaster.Application 2 (K2), DungeonMaster.Infrastructure 1 (K3). The 1579 test-project lines fall into:

| Class | TWOARG2 lines | Base lines | Disposition |
|---|---|---|---|
| attribute argument list | 94 | 94 | K4, kept |
| `(` inside a literal or interpolation hole | 25 | 22 | K5, kept |
| method call | 873 | | wrapped |
| `new T(` object creation | 501 | | wrapped |
| target-typed `new(` | 86 | | wrapped |
| wrapped, total | 1460 | 1334 | the `CENSUS` sites |

(The three call classes are the architect's split by the text before the census `(`: callee `new`, or text
ending in `new <type name>`, or neither. 1334 base lines hold the 1460 wrapped calls, a line holding up to four.)
No TWOARG2 line is a local-function declaration header.

## 3. What the build does and does not check

`Directory.Build.props` sets `TreatWarningsAsErrors` and `EnforceCodeStyleInBuild`; `.editorconfig` line 65 makes
IDE0055 a warning. `src/DungeonMaster.sln` does not hold `DungeonMaster.App.UiTests` (architect's
`grep -n UiTests src/DungeonMaster.sln` printed nothing), so the solution build neither compiles nor
style-checks App.UiTests: T18 builds its project file separately (section 9).

Architect's runs on transformed trees (section 9.3): IDE0055 failed the solution build on the layout
`new FloorSidebarItem { Floor = Floor(` / arguments / `3) };` (15 errors, `FloorReorderCommandArgsTests.cs` and
`FloorReorderDropRoundTripTests.cs`), which is why R-INIT exists; a space injected before `)` in
`src/DungeonMaster.App.UiTests/AppSession.cs` line 298 of the transformed file failed the App.UiTests build
with `AppSession.cs(298,13): error IDE0055`. IDE0055 does not check argument indentation (the earlier C1,
section 3): `ctok.pl wrapind` does.

## 4. CTOK — token stream, partly wrapped calls, wrap indentation

`ctok.pl hash` is the D6 comparison: the file's tokens with all whitespace outside literals and comments
dropped. Re-wrapping a call leaves the hash unchanged; changing, adding, removing or merging a token, or
changing whitespace inside a string or a comment, changes it. `ctok.pl partwrap` prints partly wrapped calls.
`ctok.pl wrapind` prints wrapped calls whose arguments are not one tab deeper than the `(` line, line-ending
`=>` whose body is not one tab deeper, and (new) line-ending `[` or `{` whose contents are not one tab deeper or
whose closer is not back at the opener line's depth.

**4.0 Corrections to the earlier `ctok.pl`.** (a) A comma inside a generic argument list no longer separates
arguments in `partwrap` and `wrapind`: a `<` directly after an identifier opens a list when the tokens up to its
matching `>` are identifiers, `,`, `.`, `?`, `[`, `]`, `::` or balanced parentheses, and the token after that
`>` is one a C# parser accepts after a type argument list. At `a46cfdf` the earlier `partwrap` printed 34 lines;
the corrected one prints 25, the 9 dropped being exactly the generic lines of section 1.5. `wrapind` prints 71
lines with either version. (b) `wrapind` also checks a `[` that is not an indexer (the token before it is not an
identifier, `)`, `]`, `?` or `!`) and a `{` ending its line's code: it prints `<file>:<line>: [ collind` or
`<file>:<line>: { braceind` when the first enclosed token's line is not exactly one tab deeper than the opener's
line, or when the closer starts its line at another depth. At `a46cfdf` the new check prints nothing over the
409 files; on the architect's tip it prints nothing; on `fx-wrapind.cs` it fires on the two defects written for
it and stays silent on the correct layouts beside them (section 7). The hash mode is unchanged: over the 409
files both versions print identical `hash` output.

```perl
# BEGIN ctok.pl
# CTOK -- C# token stream per file and two layout census modes (C1 section 4).
# Session instrument of 20261216-2320-call-argument-layout; never committed. It is the ctok.pl of
# 20261216-1848-production-call-arguments C1 section 4 with two corrections (C1 section 4.0): a comma
# inside a generic argument list ('<' after an identifier, closed by a '>' that a C# parser would read
# as closing it) no longer separates arguments in partwrap and wrapind; and wrapind also checks a '['
# (collection expression, not an indexer) or '{' that ends its line's code.
# Usage: perl ctok.pl hash <file>...      prints  <file> TOKENS=<n> SHA=<sha256 of the tokens joined by NUL>
#        perl ctok.pl list <file>         prints  <line>\t<token> for every token (diagnosis only)
#        perl ctok.pl partwrap <file>...  prints  <file>:<line>: <callee> args=<n> partwrap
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
else { die "usage: perl ctok.pl hash|list|partwrap|wrapind <file>...\n" }
# END ctok.pl
```

**4.1 Token hash — coverage and controls.** As the earlier C1 sections 4.1-4.2: `controls.pl` writes six variants
of `fx-tokens.cs`; an identifier changed, whitespace added inside a string, two identifiers merged and whitespace
added inside a comment must each change the hash; the call re-wrapped and the indentation doubled must each leave
it equal. `ws-hash` (FCHECK's whitespace-free sha256) is blind to the string, merge and comment controls.

**4.2 partwrap at `a46cfdf`.** 25 lines (`partwrap-base-a46cfdf.txt`): the 5 production lines of the production-layout row's part (1)
(`DmCard.xaml.cs` 156 and 167, `NotebookView.xaml.cs` 306, `FloorMapDrawable.cs` 661 and 998) and 20 test lines
(`FloorMapDrawableDisposalTests.cs` 136, 141, 160, 181, 198; `AppSession.cs` 382; `DungeonListPageInteractionTests.cs`
75, 102; `FloorSidebarAutomationTests.cs` 228, 273, 275, 295, 297, 352, 377, 382, 384, 421, 439; `AppFixtureTests.cs`
101). Every one is an R-REWRAP site. At the tip: none (`partwrap-tip-expected.txt` is empty).

**4.3 wrapind at `a46cfdf`.** 71 lines (`wrapind-base-a46cfdf.txt`): 20 `=> arrowind` (the R-ARROWIND sites,
including the production-layout row's part (2) site `TileCoordinateHelper.cs` 52) and 51 `wrapind` (R-REWRAP sites, including the production-layout row's
part (2) site `App.xaml.cs` 132; `AppSession.cs` 382 is in both censuses). At the tip: none
(`wrapind-tip-expected.txt` is empty).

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

At `a46cfdf` every one of the 409 files prints `loneCR=0 BOM=no SPACELED=0` with `CR`, `LF` and `CRLF` equal
(architect's count: `grep -c 'loneCR=0 BOM=no SPACELED=0'` over the 409 output lines printed `409`).

## 6. PROVE — the per-task proof

`prove.pl` runs `twoarg2.pl`, `ctok.pl hash`, `fcheck.pl`, `ctok.pl partwrap` and `ctok.pl wrapind` over one
file list and compares each output, as a set of lines, with the frozen expected lines for the listed files:

| Check | Expected file | Compares |
|---|---|---|
| TWOARG2 | `twoarg2-tip-expected.txt` | only the kept lines remain (section 1.5); line numbers dropped |
| TOKENS | `ctok-base-a46cfdf.txt` | token count and token sha256 equal the base |
| FCHECK | `fcheck-tip-expected.txt` | CR, LF, CRLF, loneCR, BOM, SPACELED, BLANK and WS hash per file |
| PARTWRAP | `partwrap-tip-expected.txt` (empty) | no partly wrapped call; line numbers dropped |
| WRAPIND | `wrapind-tip-expected.txt` (empty) | argument, arrow-body and bracket indentation; line numbers dropped |

The earlier `prove.pl` compared TWOARG2 lines with their line numbers; this one drops them, because the kept
K4/K5 lines move down as lines above them are wrapped, and their tip numbers depend only on line counts FCHECK
already checks.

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
# PROVE -- runs the five per-file checks of C1 section 6 over one file list and judges each against the
# frozen expected files. Session instrument of 20261216-2320-call-argument-layout; never committed. It is
# the prove.pl of 20261216-1848-production-call-arguments C1 section 6 with two changes: it reads
# ctok-base-a46cfdf.txt, and it drops line numbers from TWOARG2 lines as it already did for PARTWRAP and
# WRAPIND, because the kept TWOARG2 lines of this session move as lines above them are wrapped.
# Usage: perl prove.pl <root> <listfile> <contracts-dir> <tools-dir> <log-dir>
#   <root>          the tree to check, e.g. C:/dm-wt/20261216-2320-call-argument-layout
#   <listfile>      file paths relative to <root>, one per line (contracts/files-T<n>.txt)
#   <contracts-dir> this session's contracts directory in the main checkout (holds the expected files)
#   <tools-dir>     the directory holding twoarg2.pl, ctok.pl and fcheck.pl, extracted from C1
#   <log-dir>       an existing directory; one log per check is written there, each opening with a
#                   CMD: line naming the command it ran, and closing with an EXIT= line
# For each check prints CHECK <name> PASS or CHECK <name> FAIL, then the differing lines prefixed
# 'want: ' (expected, missing from the output) and 'got:  ' (in the output, not expected), then
# TOTAL PASS=<n> FAIL=<n>. A check compares the set of output lines with the expected lines for the
# listed files; line numbers are dropped from TWOARG2, PARTWRAP and WRAPIND lines before comparing.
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
my $rootq = quotemeta $root;
my @tw = map { s/^$rootq\///r =~ s/^([^:]+):\d+:/$1:/r } run('twoarg2.log', 'perl', "$tools/twoarg2.pl", @abs);
judge('TWOARG2', \@tw, [map { s/^([^:]+):\d+:/$1:/r } expected('twoarg2-tip-expected.txt')]);
my @tk = run('ctok-hash.log', 'perl', "$tools/ctok.pl", 'hash', '--root', $root, $list);
judge('TOKENS', \@tk, [expected('ctok-base-a46cfdf.txt')]);
my @fc = run('fcheck.log', 'perl', "$tools/fcheck.pl", '--root', $root, $list);
judge('FCHECK', \@fc, [expected('fcheck-tip-expected.txt')]);
my @pw = map { s/:\d+: /: /r } run('partwrap.log', 'perl', "$tools/ctok.pl", 'partwrap', '--root', $root, $list);
judge('PARTWRAP', \@pw, [map { s/:\d+: /: /r } expected('partwrap-tip-expected.txt')]);
my @wi = map { s/:\d+: /: /r } run('wrapind.log', 'perl', "$tools/ctok.pl", 'wrapind', '--root', $root, $list);
judge('WRAPIND', \@wi, [map { s/:\d+: /: /r } expected('wrapind-tip-expected.txt')]);
print "TOTAL PASS=$pass FAIL=$fail\n";
# END prove.pl
```

**6.1 Procedure for an editing task T1-T17** (`<n>` its number). Each command writes its command line as the first
line of its log (`CMD: …`) and saves its full output there (`.sir/lessons.md` lines 86-87):

1. `mkdir -p <S>/tools <S>/pre <S>/log-pre <S>/log-tip <S>/ctl`, then extract the six instruments (section 0.2).
2. `echo "CMD: perl <S>/tools/controls.pl <S>/tools <S>/ctl" > <S>/controls.log; perl <S>/tools/controls.pl <S>/tools <S>/ctl >> <S>/controls.log 2>&1`,
   then `tail -n +2 <S>/controls.log | diff --strip-trailing-cr - $C/controls-expected.txt` prints nothing.
3. **Before the first edit:** `perl <S>/tools/snap.pl $WT $C/files-T<n>.txt <S>/pre` (prints `COPIED=<count of the list>`),
   then `echo "CMD: perl <S>/tools/prove.pl <S>/pre $C/files-T<n>.txt $C <S>/tools <S>/log-pre" > <S>/prove-pre.log; perl <S>/tools/prove.pl <S>/pre $C/files-T<n>.txt $C <S>/tools <S>/log-pre >> <S>/prove-pre.log 2>&1`.
   Its CHECK and TOTAL lines are exactly the task's row of the table in 6.2: the checks that must move fire on the
   unedited copy, and TOKENS holds there.
4. Edit (section 10), site by site from `sites-a46cfdf.txt`.
5. `echo "CMD: perl <S>/tools/prove.pl $WT $C/files-T<n>.txt $C <S>/tools <S>/log-tip" > <S>/prove-tip.log; perl <S>/tools/prove.pl $WT $C/files-T<n>.txt $C <S>/tools <S>/log-tip >> <S>/prove-tip.log 2>&1`.
   It prints exactly the five `CHECK … PASS` lines and `TOTAL PASS=5 FAIL=0`.

**6.2 Architect's runs at `a46cfdf`.** Step 3's command against the worktree at `a46cfdf`, and step 5's against
a copy of the 409 files holding the transformed 147 (section 8.2), for every list:

| List | Before the edit (step 3): CHECK TWOARG2 / TOKENS / FCHECK / PARTWRAP / WRAPIND, TOTAL | Tip (step 5) |
|---|---|---|
| `files-T1.txt` | PASS / PASS / FAIL / FAIL / FAIL, `TOTAL PASS=2 FAIL=3` | `TOTAL PASS=5 FAIL=0` |
| `files-T2.txt` | FAIL / PASS / FAIL / FAIL / FAIL, `TOTAL PASS=1 FAIL=4` | `TOTAL PASS=5 FAIL=0` |
| `files-T3.txt` | FAIL / PASS / FAIL / PASS / FAIL, `TOTAL PASS=2 FAIL=3` | `TOTAL PASS=5 FAIL=0` |
| `files-T4.txt` | FAIL / PASS / FAIL / PASS / PASS, `TOTAL PASS=3 FAIL=2` | `TOTAL PASS=5 FAIL=0` |
| `files-T5.txt` | FAIL / PASS / FAIL / FAIL / FAIL, `TOTAL PASS=1 FAIL=4` | `TOTAL PASS=5 FAIL=0` |
| `files-T6.txt` | FAIL / PASS / FAIL / FAIL / FAIL, `TOTAL PASS=1 FAIL=4` | `TOTAL PASS=5 FAIL=0` |
| `files-T7.txt` | FAIL / PASS / FAIL / PASS / FAIL, `TOTAL PASS=2 FAIL=3` | `TOTAL PASS=5 FAIL=0` |
| `files-T8.txt` | FAIL / PASS / FAIL / PASS / FAIL, `TOTAL PASS=2 FAIL=3` | `TOTAL PASS=5 FAIL=0` |
| `files-T9.txt` | FAIL / PASS / FAIL / PASS / PASS, `TOTAL PASS=3 FAIL=2` | `TOTAL PASS=5 FAIL=0` |
| `files-T10.txt` | FAIL / PASS / FAIL / PASS / PASS, `TOTAL PASS=3 FAIL=2` | `TOTAL PASS=5 FAIL=0` |
| `files-T11.txt` | FAIL / PASS / FAIL / PASS / FAIL, `TOTAL PASS=2 FAIL=3` | `TOTAL PASS=5 FAIL=0` |
| `files-T12.txt` | FAIL / PASS / FAIL / PASS / PASS, `TOTAL PASS=3 FAIL=2` | `TOTAL PASS=5 FAIL=0` |
| `files-T13.txt` | FAIL / PASS / FAIL / PASS / PASS, `TOTAL PASS=3 FAIL=2` | `TOTAL PASS=5 FAIL=0` |
| `files-T14.txt` | FAIL / PASS / FAIL / PASS / FAIL, `TOTAL PASS=2 FAIL=3` | `TOTAL PASS=5 FAIL=0` |
| `files-T15.txt` | FAIL / PASS / FAIL / PASS / PASS, `TOTAL PASS=3 FAIL=2` | `TOTAL PASS=5 FAIL=0` |
| `files-T16.txt` | FAIL / PASS / FAIL / PASS / PASS, `TOTAL PASS=3 FAIL=2` | `TOTAL PASS=5 FAIL=0` |
| `files-T17.txt` | FAIL / PASS / FAIL / PASS / FAIL, `TOTAL PASS=2 FAIL=3` | `TOTAL PASS=5 FAIL=0` |
| `files-T18.txt` | FAIL / PASS / FAIL / FAIL / FAIL, `TOTAL PASS=1 FAIL=4` | `TOTAL PASS=5 FAIL=0` |

A copy of T3's four tip files carrying four defects (section 9.4) printed `TOTAL PASS=0 FAIL=5`.

## 7. CONTROLS — the instruments against their fixtures

The fixtures are no longer files in this directory. The earlier C1 kept them as `fx-*` files; git stores a
committed text file with LF and checks it out with CRLF here (`* text=auto`, `core.autocrlf=true`; `git ls-files --eol`
shows `i/lf w/crlf` for them), so `fx-blank.txt`, written with mixed CRLF and LF endings, came back CRLF
throughout and the earlier `controls.pl` now prints `fx-blank.txt CR=5 LF=5 CRLF=5` against its expected
`CR=3 LF=5 CRLF=3`. Every FCHECK expectation depends on line-ending bytes. `controls.pl` therefore holds every
fixture as Perl escapes (`\r\n`, `\n`, a lone `\r`, `\xEF\xBB\xBF`) and writes it with `:raw` into its work
directory before measuring it: `fx-le.txt` (a lone CR), `fx-bom.txt` (a BOM and a space-led line),
`fx-blank.txt` (mixed endings, blank lines under both), `fx-tokens.cs` (the token-control base) and the three
census fixtures. No expected value depends on bytes git rewrites; `controls-expected.txt` itself holds no CR
in any line's content (`tail -n +2` and `diff` compare lines). New fixture lines against the earlier C1:
`fx-partwrap.cs` lines 38-48 (generic commas: a one-argument `Add(new Dictionary<int, string>` and
`AddScoped<IB<A, B>>(_ =>` must stay silent; `Foo(new List<int>(), 1,` and `Foo(a < b, c > d,` must print, the
second because `a < b, c > d` is not a generic list); `fx-wrapind.cs` lines 36-61 (a generic one-argument call
silent; a collection with under-indented elements, line 39, `[ collind`; the same collection correctly laid out
silent; an indexer `a[` silent; an initializer with under-indented members, line 51, `{ braceind`; the same
correct, silent; an initializer whose `}` is over-indented, line 59, `{ braceind`).

```perl
# BEGIN controls.pl
# CONTROLS -- writes every fixture of C1 section 7 into a work directory from the byte strings below, runs
# each instrument against them and prints what each produced, so the output can be compared with
# contracts/controls-expected.txt. Session instrument of 20261216-2320-call-argument-layout; never
# committed. The fixtures live here as Perl escapes, not as files in contracts/, because git rewrites the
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
my @fc = (put('fx-le.txt', "a\r\n", "b\rc\n"), put('fx-bom.txt', "\xEF\xBB\xBF x\r\n", "\ty\r\n", " z\r\n"),
	put('fx-blank.txt', "a\r\n", "\n", "b\r\n", "\n", "c\r\n"));
my $tokens = put('fx-tokens.cs', "// No override is set here\r\n", "namespace N;\r\n", "\r\n", "class C\r\n", "{\r\n",
	"\tstring M() => Path.Combine(a, \"is the last argument\");\r\n", "\r\n", "\tint K() { return Path.Length; }\r\n", "}\r\n");
print "== TWOARG2 fx-twoarg2.cs\n", map { "$_\n" } run('perl', "$tools/twoarg2.pl", $twoarg2);
print "== PARTWRAP fx-partwrap.cs\n", map { "$_\n" } run('perl', "$tools/ctok.pl", 'partwrap', $partwrap);
print "== WRAPIND fx-wrapind.cs\n", map { "$_\n" } run('perl', "$tools/ctok.pl", 'wrapind', $wrapind);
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
);
my ($bh) = run('perl', "$tools/ctok.pl", 'hash', $tokens);
my ($bw) = run('perl', "$tools/fcheck.pl", $tokens);
print "== TOKENS fx-tokens.cs\n$bh\n";
for my $name (sort keys %v) {
	my ($want, $edit) = @{$v{$name}};
	my $s = $base;
	$edit->($s) or die "$name: edit did not apply\n";
	open my $o, '>:raw', "$work/$name.cs" or die "$work/$name.cs: $!";
	print $o $s;
	close $o;
	my ($h) = run('perl', "$tools/ctok.pl", 'hash', "$work/$name.cs");
	my ($w) = run('perl', "$tools/fcheck.pl", "$work/$name.cs");
	my $tok = (($h =~ /SHA=(\w+)/)[0] eq ($bh =~ /SHA=(\w+)/)[0]) ? 'EQUAL' : 'DIFFER';
	my $ws = (($w =~ /WS=(\w+)/)[0] eq ($bw =~ /WS=(\w+)/)[0]) ? 'EQUAL' : 'DIFFER';
	my ($le) = $w =~ /(loneCR=\d+)/;
	printf "%s %s token-hash=%s %s ws-hash=%s %s\n", $name, $want, $tok, (substr($want, 5) eq $tok ? 'OK' : 'WRONG'), $ws, $le;
}
# END controls.pl
```

Its full output is `controls-expected.txt` (the fixtures do not depend on the tree). The earlier `ctok.pl`, run
on the same fixtures, also prints `fx-partwrap.cs:38: Add args=2 partwrap`, `fx-partwrap.cs:41: AddScoped args=2 partwrap`
and `fx-wrapind.cs:36: Add args=2 wrapind`, and neither `collind` nor `braceind` line: the controls tell the two
versions apart.

## 8. Frozen data

**8.1 The 147 files and their sites.** Per task (sites and adds from `sites-a46cfdf.txt`; partwrap and wrapind
from the corrected `ctok.pl` at `a46cfdf`):

| Task | Files | Census sites (calls) | partwrap | wrapind | R-REWRAP sites (splits) | R-ARROWIND | Arrow moves | B1 blanks | LF growth |
|---|---|---|---|---|---|---|---|---|---|
| T1 Production: row 42 parts (1) and (2) | 5 | 0 (0) | 5 | 2 | 6 (13) | 1 | 0 | 0 | 13 |
| T2 App.Tests Graphics I | 6 | 84 (98) | 5 | 1 | 6 (10) | 0 | 1 | 18 | 246 |
| T3 App.Tests Graphics II | 4 | 75 (98) | 0 | 2 | 0 (0) | 2 | 0 | 16 | 280 |
| T4 App.Tests Views | 9 | 125 (126) | 0 | 0 | 0 (0) | 0 | 4 | 30 | 343 |
| T5 App.Tests other folders + App.UiTests | 16 | 102 (104) | 14 | 1 | 14 (15) | 0 | 0 | 36 | 274 |
| T6 App.UnitTests | 11 | 89 (89) | 1 | 4 | 5 (2) | 0 | 6 | 9 | 401 |
| T7 Tests App/Theme + App/Accessibility | 15 | 46 (46) | 0 | 41 | 34 (0) | 7 | 1 | 0 | 113 |
| T8 Tests App/AsyncDiscipline, Layout, ViewModels, Views | 12 | 105 (105) | 0 | 12 | 10 (0) | 2 | 2 | 0 | 220 |
| T9 Tests AppCore root + Editor | 5 | 84 (97) | 0 | 0 | 0 (0) | 0 | 1 | 12 | 229 |
| T10 Tests AppCore/Map (not MapHitTester) | 5 | 92 (127) | 0 | 0 | 0 (0) | 0 | 8 | 26 | 334 |
| T11 Tests MapHitTester + AppCore/Presentation | 3 | 89 (98) | 0 | 3 | 0 (0) | 3 | 7 | 18 | 422 |
| T12 Tests Application Common + Commands | 13 | 79 (84) | 0 | 0 | 0 (0) | 0 | 0 | 8 | 226 |
| T13 Tests Application Queries + Validators | 15 | 56 (62) | 0 | 0 | 0 (0) | 0 | 0 | 4 | 179 |
| T14 Tests Domain I | 3 | 84 (100) | 0 | 1 | 0 (0) | 1 | 1 | 30 | 295 |
| T15 Tests Domain II | 9 | 91 (92) | 0 | 0 | 0 (0) | 0 | 7 | 8 | 221 |
| T16 Tests Infrastructure Repositories | 6 | 74 (74) | 0 | 0 | 0 (0) | 0 | 0 | 40 | 223 |
| T17 Tests Infrastructure other | 10 | 59 (60) | 0 | 4 | 0 (0) | 4 | 1 | 20 | 146 |
| All | 147 | 1334 (1460) | 25 | 71 | 75 (40) | 20 | 39 | 275 | 4165 |

`sites-a46cfdf.txt` (1704 lines) holds one line per site, sorted by file and base line:
`<file>:<base line>: CENSUS calls=<n> args=<n> arrows=<n> coll=<n> init=<n> adds=<n>` (a base line holding census
calls), `REWRAP <callee> args=<n> splits=<n> adds=<n>` (the base line of the call's `(`), `ARROWIND delta=+<n>
lines=<n> adds=0` (the base line of the `=>`), and `B1 adds=1` (a blank line after that base line). For every file
the sum of `adds=` equals its LF growth (`fcheck-tip-expected.txt` minus `fcheck.pl` at `a46cfdf`), 4165 in all
(architect's check: 0 mismatches).

**8.2 Expected files.** Produced by the architect from the worktree at `a46cfdf` (base files) and from a copy of
the 409 files in which the 150 were replaced by the output of a scratch transformer applying section 1 (tip
files; 3 of them come out byte-identical). That copy built clean and passed every suite (section 9.3); the
transformer is not part of this contract and nothing judges a task against its bytes.

| File | Lines | Content |
|---|---|---|
| `twoarg2-base-a46cfdf.txt` | 1582 | TWOARG2 over the population at `a46cfdf`, paths relative to `$WT` |
| `twoarg2-tip-expected.txt` | 122 | K2 (2), K3 (1), K4 (94), K5 (25) at their tip positions |
| `ctok-base-a46cfdf.txt` | 409 | `ctok.pl hash` per file at `a46cfdf` (the tip must equal it) |
| `fcheck-tip-expected.txt` | 409 | `fcheck.pl` per file at the tip (262 files unchanged from `a46cfdf`) |
| `partwrap-base-a46cfdf.txt` | 25 | section 4.2 |
| `wrapind-base-a46cfdf.txt` | 71 | section 4.3 |
| `partwrap-tip-expected.txt` | 0 | empty |
| `wrapind-tip-expected.txt` | 0 | empty |
| `controls-expected.txt` | 39 | section 7 |
| `sites-a46cfdf.txt` | 1704 | section 8.1 |
| `files-T1.txt` … `files-T17.txt` | 147 in all | section 0.3 |
| `files-T18.txt` | 409 | section 0.1 |

## 9. Build and test (T18 only)

1. No `DungeonMaster.App.exe` running (`.sir/lessons.md` line 29): a running app locks `bin/` and fails the build.
2. `dotnet build $WT/src/DungeonMaster.sln --no-incremental`, the first build of the task (`.sir/lessons.md`
   line 74): `Build succeeded.`, `    0 Warning(s)`, `    0 Error(s)` (`.sir/lessons.md` line 18).
3. `dotnet build $WT/src/DungeonMaster.App.UiTests/DungeonMaster.App.UiTests.csproj --no-incremental`: the same
   three lines.
4. `dotnet test $WT/src/DungeonMaster.sln --no-build`: `Passed!` for DungeonMaster.App.UnitTests (238),
   DungeonMaster.Tests (1065) and DungeonMaster.App.Tests (152).

**9.1 App.UiTests (D8).** The Appium suite is not run: it needs the packaged app running and a WinAppDriver
session, which no task can provide unattended. App.UiTests is proven by its own `--no-incremental` build (which
style-checks it, section 3) and by `prove.pl` over its files (tokens unchanged, so no test's meaning changed).

**9.2 Tests that read source.** D5 asked whether any test reads source lines in a way a wrap would break. 22
files under `src` name `.cs` paths in a string (architect's `grep -rlE '"\*\.cs"|\.cs"'` over `src`, `obj/` and
`bin/` excluded), the scanners under `DungeonMaster.Tests/App/AsyncDiscipline`, `App/Theme`, `App/ViewModels`,
`App/Views` and `Infrastructure` among them. On the architect's transformed tree every suite passed with the base
totals (9.3), so no scanner breaks on the new layout, and no line beyond K2-K5 is kept.

**9.3 Architect's sample runs** (all edits in the worktree, restored afterwards; section 11 D-restore). With the
150 files transformed: `tasklist` printed `INFO: No tasks are running which match the specified criteria.`; the
solution build printed `Build succeeded.`, `    0 Warning(s)`, `    0 Error(s)`, `EXIT=0` and carried the
`DungeonMaster.App -> …\bin\Debug\net10.0-maccatalyst\maccatalyst-x64\DungeonMaster.App.dll` line; the App.UiTests
build printed the same three lines with `DungeonMaster.App.UiTests -> …\bin\Debug\net10.0\DungeonMaster.App.UiTests.dll`;
`dotnet test` printed `Passed!  - Failed:     0, Passed:   238, Skipped:     0, Total:   238` (App.UnitTests),
`Passed!  - Failed:     0, Passed:  1065, Skipped:     0, Total:  1065` (DungeonMaster.Tests) and
`Passed!  - Failed:     0, Passed:   152, Skipped:     0, Total:   152` (App.Tests), `EXIT=0`. The K4 alternative
(the 94 attribute lines wrapped too, section 11) built clean on both builds and passed 238, 1065 and 152.

**9.4 Defect copy.** On a copy of T3's four tip files, four defects were written into `FloorMapDrawableStateTests.cs` (tip line
numbers): lines 126-128 joined back into `new TilePoint(0, 0),` (a census call unwrapped), lines 129-130 joined
into `new TilePoint(1,` (partly wrapped), line 139 dedented one tab (a collection element under its `[`), and
`var canvas` on line 147 merged to `varcanvas`. `prove.pl` over `files-T3.txt` on that copy printed
`CHECK TWOARG2 FAIL`, `CHECK TOKENS FAIL` (`TOKENS=846` against 847), `CHECK FCHECK FAIL` (`CR=266 LF=266 CRLF=266`
against 269), `CHECK PARTWRAP FAIL`, `CHECK WRAPIND FAIL` (a `[ collind` line and a `TilePoint args=2 wrapind`
line) and `TOTAL PASS=0 FAIL=5`. The same copy before the defects went in printed `TOTAL PASS=5 FAIL=0`. The WS
hash did not move under the merge, which is why TOKENS, not FCHECK, is the token check.

**9.5 Concurrency.** The toolchain cannot build concurrently (one `obj/` and `bin/` per project, shared by every
task in the worktree; `.sir/lessons.md` line 29). Only T18 builds or tests. T1-T17 run no `dotnet` command and no
`git` command, and inject nothing into a worktree file: every must-fire control runs on a copy in the task's own
scratch directory.

## 10. Editing hazards

- Edit only with the Edit tool. Never Write an existing file (it emits LF and converts the whole file), never
  `sed -i` (it rewrites CRLF to LF).
- The Edit tool strips trailing whitespace from `new_string`: end every `new_string` on text, never on tabs.
  A blank line inside `new_string` is an empty line; it survives. Key an edit that only indents a line on that
  line's first text, not on its leading tabs alone.
- None of the 409 files holds a lone CR at `a46cfdf` (section 5), so Edit's lone-CR normalisation has nothing to
  destroy; FCHECK's `loneCR=0` catches one if it appears.
- Change no token: no comment rewording, no `this.` added, no trailing comma added or removed, no reordering.
  TOKENS catches it.
- A kept line (K4, K5) is not edited, even when a line next to it is.

## 11. What Gate 2 decided

- **K4 — attribute argument lists (D1).** Decided: the 94 attribute lines stay on one line (section 1.5), and
  Gate 3 carries a backlog row asking dm-conventions §3 to exempt attribute argument lists (the orchestrator's).
  The alternative the gate declined: wrap them too, by L1. Priced on the architect's tree: 210 argument lines more in 13 files (T5 2
  files / 23 lines, T7 1 / 12, T8 1 / 28, T9 2 / 48, T10 3 / 55, T11 1 / 20, T15 2 / 16, T17 1 / 8; no arrow move,
  no B1 blank), `DisplayScaleTests.cs` joining T5; both builds clean and every suite at its base total. Repo
  precedent cuts both ways: 94 one-line attribute argument lists with 2+ arguments against 5 lines that open an
  attribute and wrap its arguments (`[InlineData(` three times in
  `src/DungeonMaster.Tests/Application/Common/Handlers/MutationOutcomeExtensionsTests.cs` lines 26, 30, 34;
  `[SuppressMessage(` twice in `src/DungeonMaster.App.Tests/Hosting/MauiHostFixture.cs` lines 147, 218). Those 5 are
  left as they are.
- **The orchestrator's rows (D2).** As drafted: the git evidence, the Gate 3 backlog edits and the spec's record
  of K1-K5 are the orchestrator's, not any task's.
- **K5** — `(` inside literals and interpolation holes stays (D6 forbids the literal-token change wrapping it would be).
- **R-COLL, R-INIT, R-REWRAP, R-ARROWIND** — the layouts of section 1.2-1.3 for what the earlier C1 did not cover
  (D4), and B1 extended to calls R-REWRAP splits.
- **`ctok.pl` corrections** (section 4.0) and **fixtures held as bytes** (section 7).
- **D8** — App.UiTests proven by its build and token hash, not by an Appium run (section 9.1).
