<!-- frozen at Gate 2: 20261207-1958-test-hygiene-follow-ups -->

# C1 -- Measurement and rules: assertions under `// Act` (row :42) and argument wrapping (row :46)

This contract has no callable operations. It states the session's rules, its instruments and their
controls, and the startRef figures every criterion quotes. A criterion that says "per C1 section N" means:
run the instrument in that section, verbatim, in the session worktree.

- startRef: `2ec3338ad51d3695b3db4b1d359a569357d9fbf6` (session base, branch `main`), worktree
  `C:/dm-wt/20261207-1958-test-hygiene-follow-ups` (Git Bash form `/c/dm-wt/20261207-1958-test-hygiene-follow-ups`).
- Every figure below was measured by the architect in that worktree at startRef on 2026-12-07. Figures
  measured by the orchestrator are marked so.
- The rules this session extends are the 20261104-1726-test-hygiene-sweep rules, read at
  `.sir/sessions/20261104-1726-test-hygiene-sweep/contracts/C1-measurement.md`: PA (its section 2, the
  predicate at its line 69), the AAA checker `aaa.pl` (its section 4, lines 189-271) and amendment A1 (its
  lines 371-374: "a precondition assertion that AAA markers would leave under `// Arrange` is removed where a
  dedicated fact asserts it, otherwise moved into a guard fact of its own").

## 0. How to run these

- Shell is Git Bash. No `cd`; absolute paths only.
- The test-project population is every `.cs` file under the four test projects outside build output:

  ```
  find /c/dm-wt/20261207-1958-test-hygiene-follow-ups/src/DungeonMaster.Tests /c/dm-wt/20261207-1958-test-hygiene-follow-ups/src/DungeonMaster.App.Tests /c/dm-wt/20261207-1958-test-hygiene-follow-ups/src/DungeonMaster.App.UnitTests /c/dm-wt/20261207-1958-test-hygiene-follow-ups/src/DungeonMaster.App.UiTests -name '*.cs' -not -path '*/obj/*' -not -path '*/bin/*' -print0
  ```

  At startRef it lists **195** files (`... -print0` replaced by `| wc -l`, i.e. the same `find` without
  `-print0` piped to `wc -l`). Second count of the same population, by the architect with git (tasks have
  none): `git -C /c/dm-wt/20261207-1958-test-hygiene-follow-ups ls-files -- 'src/DungeonMaster.Tests/*.cs' 'src/DungeonMaster.App.Tests/*.cs' 'src/DungeonMaster.App.UnitTests/*.cs' 'src/DungeonMaster.App.UiTests/*.cs' | wc -l`
  prints **195**. No task in this session adds or deletes a `.cs` file, so the population stays 195.
- The Perl programs here are instruments, not product code, and are **never committed** (discussion.md
  Decisions). Extract each into your **own scratch directory** with the range command given beside it, which
  copies it byte for byte from this file, and run it from there. Never write one into the worktree.
- Every instrument was run against a CRLF fixture before its project figure was trusted. The fixture is
  given as a `printf` so a reviewer can rebuild it.

## 1. PACT -- an assertion line under `// Act` (row :42, the extended PA)

### 1.1 The rule (extended AAA, rule 5)

The AAA rule of 20261104 C1 section 4 (rules 1-4, `aaa.pl`) is unchanged and gains a fifth rule:

> **Rule 5.** No assertion line sits between a `// Act` marker line and the next `// Assert` marker line.
> PACT, below, is its operative definition.

PA (20261104 C1 section 2) checked only the span from `// Arrange` to the next `// Act` or `// Assert`
marker; PACT checks the span from `// Act` to the next `// Assert`. Together they cover every line of a
test body that precedes `// Assert`.

### 1.2 The instrument

Extract: `perl -ne 'print if /^# BEGIN pact\.pl/../^# END pact\.pl/' C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261207-1958-test-hygiene-follow-ups/contracts/C1-measurement.md > <your scratch>/pact.pl`

```perl
# BEGIN pact.pl
# PACT -- an assertion line between a '// Act' marker and the next '// Assert' marker.
# Session instrument of 20261207-1958-test-hygiene-follow-ups (C1 section 1); never committed.
# A marker line is a line whose first non-blank text is // Arrange, // Act or // Assert (word-bounded),
# as aaa.pl (20261104-1726-test-hygiene-sweep C1 section 4) defines it.
# A combined marker (a // Act marker line that also holds the word Assert, e.g. '// Act & Assert')
# opens no Act span. A span closes at // Arrange, // Assert, the next [Fact]/[Theory], or end of file.
# Assertion forms are those of PA (20261104 C1 section 2): .Should()  Assert.  .Throw
# Output: <file>:<line>: <text>
use strict; use warnings;
my $in = 0;
while (my $line = <>) {
	(my $t = $line) =~ s/\r?\n\z//;
	if ($t =~ m{^\s*//\s*Act\b}) { $in = ($t =~ /\bAssert\b/) ? 0 : 1 }
	elsif ($t =~ m{^\s*//\s*(Arrange|Assert)\b}) { $in = 0 }
	elsif ($t =~ /^\s*\[(Fact|Theory)\b/) { $in = 0 }
	elsif ($in && $t =~ /\.Should\(\)|\bAssert\.|\.Throw/) { print "$ARGV:$.: $t\n" }
	if (eof) { close ARGV; $in = 0 }
}
# END pact.pl
```

Run over the population: the section 0 `find ... -print0 | xargs -0 perl <your scratch>/pact.pl`.

### 1.3 Must-fire control (fixture), run

```
printf 'public class FxTests\r\n{\r\n\t[Fact]\r\n\tpublic void Bad_AssertUnderAct()\r\n\t{\r\n\t\t// Arrange\r\n\t\tvar list = new List<int>();\r\n\r\n\t\t// Act\r\n\t\tlist.Add(1);\r\n\t\tlist.Should().ContainSingle();\r\n\t\tFile.Exists("x")\r\n\t\t\t.Should()\r\n\t\t\t.BeTrue();\r\n\r\n\t\t// Assert\r\n\t\tlist.Should().HaveCount(1);\r\n\t}\r\n\r\n\t[Fact]\r\n\tpublic void Good_ThrowAssertedUnderAssert()\r\n\t{\r\n\t\t// Act\r\n\t\tvar act = () => Foo();\r\n\r\n\t\t// Assert\r\n\t\tact.Should().Throw<ArgumentException>();\r\n\t}\r\n\r\n\t[Fact]\r\n\tpublic void Good_CombinedMarker()\r\n\t{\r\n\t\tvar act = () => Foo();\r\n\r\n\t\t// Act & Assert\r\n\t\tact.Should().Throw<ArgumentException>();\r\n\t}\r\n\r\n\t[Fact]\r\n\tpublic void Good_ArrangeOnly()\r\n\t{\r\n\t\t// Arrange\r\n\t\tvar arranged = list.Should().ContainSingle().Which;\r\n\r\n\t\t// Act\r\n\t\tvar result = arranged + 1;\r\n\r\n\t\t// Assert\r\n\t\tresult.Should().Be(2);\r\n\t}\r\n}\r\n' > <your scratch>/FxTests.cs
```

The fixture byte-census (section 6) prints `CR=51 LF=51 CRLF=51 loneCR=0`. `perl <your scratch>/pact.pl <your scratch>/FxTests.cs`
prints **exactly two lines**, ending `FxTests.cs:11: 		list.Should().ContainSingle();` and
`FxTests.cs:13: 			.Should()` (the second is the one-statement-over-three-lines form of the
ConfigureAwait site). Near-misses that must stay silent and do: `:17` and `:27` (under `// Assert`), `:36`
(under a combined marker), `:43` (under `// Arrange`, PA's territory).

### 1.4 What counts as an assertion under `// Act`, with the census at startRef

Every count below is over the section 0 population.

| Form | Counted by PACT? | Census at startRef | Command |
| --- | --- | --- | --- |
| `.Should()` (on its own line or chained) between `// Act` and `// Assert` | yes | 4 lines | PACT, section 1.5 |
| `Assert.` (xUnit) under `// Act` | yes | 0 | PACT |
| `.Throw...` under `// Act` (e.g. `act.Should().Throw...` placed before `// Assert`) | yes | 0 | PACT |
| `var act = () => ...;` under `// Act`, asserted with `act.Should().Throw...` under `// Assert` | no: the assertion is under Assert, which is the conforming AAA form | not counted (that is the form, not a violation) | fixture `Good_ThrowAssertedUnderAssert` |
| NSubstitute `Received`/`DidNotReceive`, `.Invoking(`/`FluentActions`/`.Awaiting(`, `Record.Exception`, `AssertionScope`, `throw new ...Exception`/`Fail(` under `// Act` | not counted by PACT; censused separately | 0 lines | architect scratch census `actforms.pl` (same span rule as PACT, broad pattern set); it printed only the 4 `.Should()` lines PACT prints |
| Combined marker `// Act & Assert`, `// Act/Assert`, `// Act and Assert`, `// Act + Assert` | opens no Act span (aaa.pl already rejects such a method: no `// Assert` marker) | 0 lines | `find ... -print0 \| xargs -0 perl -ne 'print "$ARGV:$.: $_" if m{^\s*//\s*(Given\|When\|Then\|Act\s*(and\|&\|/\|\+)\s*Assert)\b}i; close ARGV if eof' \| wc -l` prints 0 (the `\|` in this cell is a literal `|` in the command) |
| `// Given` / `// When` / `// Then` markers | not markers | 0 lines | same command |
| A marker that is not line-leading (`foo(); // Act`), or lower-case (`// act`) | not a marker (aaa.pl's definition) | 0 | marker census below |

Marker census (every `//` comment holding Arrange, Act or Assert as a word, case-insensitive, classified
line-leading or trailing and single or combined):
`find ... -print0 | xargs -0 perl -ne 'if (m{//\s*(Arrange|Act|Assert)\b}i) { (my $t=$_) =~ s/\r?\n\z//; my $lead = ($t =~ m{^\s*//}) ? "lead" : "trail"; my ($w) = $t =~ m{//\s*(\w+)}; my $comb = ($t =~ m{^\s*//\s*Act\b.*\bAssert\b}i) ? "combined" : "single"; print "$lead $w $comb\n" } close ARGV if eof' | sort | uniq -c`
prints exactly `592 lead Act single`, `504 lead Arrange single`, `593 lead Assert single`.

### 1.5 PACT at startRef, and the second count

PACT over the 195 files prints **4 lines in 3 methods** (paths relative to `src/DungeonMaster.Tests/`):

- `Infrastructure/Async/ConfigureAwaitDisciplineTests.cs:52: 				.Should()` (the statement spans `:51-53`)
- `Infrastructure/Persistence/Configurations/CanvasPointGuardMaterializationTests.cs:60: 		updated.Should().Be(1);`
- `Infrastructure/Persistence/Configurations/CanvasPointGuardMaterializationTests.cs:61: 		(await ReadStoredPositionXAsync(writer)).Should().Be(stored);`
- `Infrastructure/Persistence/Repositories/AreaPersistenceTests.cs:38: 			loaded!.Floors.Single().Areas.Single().Outline.Should().BeEmpty();`

These are exactly the three sites row :42 names; **no site beyond the three exists at startRef.**

Second count, a different walk that could not share PACT's span mistake: a method-bounded parser built on
`aaa.pl`'s body walk (architect scratch `pactm.pl`; it enters a state on each marker line and closes at the
method's closing brace rather than at the next `[Fact]`). It printed the same 4 lines and
`methods=1000 actSpans=592` (1000 test methods walked; 592 Act spans, equal to the 592 line-leading `// Act`
markers of the census above, so every `// Act` marker sits inside a test method body).

Post-condition **P0**: PACT prints nothing over the section 0 population.

## 2. A1-Act -- what happens to each assertion under `// Act`

A1 of 20261104 is extended from Arrange to Act as follows. An assertion that PACT prints is:

1. **moved into the Assert section** when it asserts an effect of a statement inside the Act block (a value
   the Act block returns or writes), the Act block capturing whatever the assertion reads into a local first;
2. otherwise it is a **precondition** (it asserts state the Act block did not produce), and A1 applies
   unchanged: **removed** where a dedicated fact already asserts it, otherwise **moved into a guard fact of
   its own**.

Applied to the three sites (ratified at Gate 2, section 9):

| Site | Classification | Fix | Test-count delta |
| --- | --- | --- | --- |
| S1 `AreaPersistenceTests.cs:38`, in `RemoveArea_WithEmptyOutline_PersistsAcrossReload` | precondition: asserts the outline that `SeedAsync` (`:15-26`) produced, not anything `RemoveArea` did | guard fact: no other fact asserts that an area seeded with no outline reloads through `Dungeons.LoadAsync` with an empty outline (`git grep -n -E "Outline\.Should\(\)\|Outline.*BeEmpty" 2ec3338 -- src/DungeonMaster.Tests`, the `\|` a literal `|`, prints 11 lines; the only other `BeEmpty` among them, `AppCore/Presentation/DungeonDetailPresentationMapperTests.cs:72`, is on a presentation item that never reaches a database, and the only other assertion on a reloaded area's outline, `AreaOutlineChangeTrackingTests.cs:92`, asserts `HaveCount(3)` on an outline its own seed set) | +1 |
| S2 `ConfigureAwaitDisciplineTests.cs:51-53`, in `ScopedFiles_EveryAwait_IsConfiguredFalse` | precondition: asserts that the inputs (`ScopedFiles`, `:28-34`) exist | guard fact: no other fact asserts it (`git grep -n "File\.Exists" 2ec3338 -- src/DungeonMaster.Tests` prints 9 lines, and `:51` is the only one in `Infrastructure/`) | +1 |
| S3 `CanvasPointGuardMaterializationTests.cs:60-61`, in `LoadAsync_ForAStoredInfiniteCoordinate_ThrowsFromTheGuardNamingX` | effect of the Act block: `updated` is the return of the raw-SQL write at `:52-55` and the stored value is what that write landed | move into the Assert section, before the `ThrowExactlyAsync` assertion; the stored value is read into a local in the Act block; the rationale comment `:57-59` moves with them. Precedent: the same file's finite control asserts `updated.Should().Be(1)` under `// Assert` at `:115`, and `CanvasPointNonFinitePersistenceTests.cs:93` reads `var stored = ...` under `// Act` and asserts `updated.Should().Be(1)` under `// Assert` at `:97` | 0 |

Expected DungeonMaster.Tests total after T1: **1053 + 2 = 1055** (1053 is the orchestrator's baseline,
`dotnet test <sln> --no-build` at startRef). The three classes run alone, at startRef:
`dotnet test /c/dm-wt/20261207-1958-test-hygiene-follow-ups/src/DungeonMaster.Tests/DungeonMaster.Tests.csproj --no-build --filter "FullyQualifiedName~AreaPersistenceTests|FullyQualifiedName~ConfigureAwaitDisciplineTests|FullyQualifiedName~CanvasPointGuardMaterializationTests"`
printed `Passed!  - Failed:     0, Passed:     7, Skipped:     0, Total:     7` (run by the architect);
after T1 the same command prints Total 9.

Test-attribute census, `grep -c -E '^\s*\[(Fact|Theory)\b' <file>`, at startRef: AreaPersistenceTests 3,
ConfigureAwaitDisciplineTests 1, CanvasPointGuardMaterializationTests 2 (one `[Theory]` with two
`[InlineData]`, one `[Fact]`). After T1: 4, 2, 2.

## 3. GM -- the marker governing a line

For a literal `<L>` and a file, prints `<line>: <marker>` for each line holding `<L>`, where `<marker>` is the
last marker line above it in the same test method (`Arrange`, `Act`, `Assert`; `none` after a
`[Fact]`/`[Theory]` with no marker yet; empty before the first test). A marker line that itself holds `<L>`
reports its own marker.

```
perl -ne 'BEGIN{$p=q{<L>}} if (m{^\s*//\s*(Arrange|Act|Assert)\b}) {$m=$1} elsif (/^\s*\[(Fact|Theory)\b/) {$m="none"} print "$.: $m\n" if index($_,$p)>=0; if (eof) {close ARGV; $m=""}' <file>
```

At startRef (run): `<L>` = `Outline.Should().BeEmpty()` on AreaPersistenceTests prints `38: Act`;
`.BeTrue(` on ConfigureAwaitDisciplineTests prints `53: Act`; on CanvasPointGuardMaterializationTests,
`updated.Should().Be(1)` prints `60: Act` and `115: Assert`, `.Should().Be(stored)` prints `61: Act`,
`The bypass is itself asserted` prints `57: Act`. The `115: Assert` line is the control: a correct reading
of an already-conforming site.

## 4. Row :46 -- the target layout in FloorMapDrawableAllocationTests.cs

### 4.1 The rule

dotnet-format §3, "Method Call Arguments" (test discipline, `disciplines/test.md:171-194`): "Any method call
or object construction invoked with 2 or more arguments wraps each argument onto its own line." §5
(`test.md:224-232`): "Add a blank line before a statement when ... the preceding statement spans multiple
lines due to method chaining or 2+ wrapped arguments."

The conforming form already in this file (`git grep -n -E "drawable\.Draw\($|^\s*(canvas,|FrameRect\);)$|Math\.Min\(|^\s*moved,$" 2ec3338 -- src/DungeonMaster.App.Tests/Graphics/FloorMapDrawableAllocationTests.cs`):
`:72` `			drawable.Draw(`, `:73` `				canvas,`, `:74` `				FrameRect);` (and the same at `:81-83`):
the call's opening parenthesis ends its line, each argument sits on its own line one tab deeper than the
statement, arguments end in `,` except the last, and the **closing parenthesis and semicolon follow the
last argument on its line** (`FrameRect);`), never on a line of their own. The two wrapped `Math.Min`
statements at `:112-114` and `:116-118` are separated by the blank line `:115`, which is §5's rule in this
file.

### 4.2 The five calls, before and after (indentation in the blocks below is real tabs)

Before, at startRef (`git grep -n -F -e SetPendingMoveOffset -e "Draw(canvas, FrameRect)" 2ec3338 -- src/DungeonMaster.App.Tests/Graphics/FloorMapDrawableAllocationTests.cs` prints `:55`, `:140`, `:141`, `:162`, `:165`):

```
55:				drawable.SetPendingMoveOffset(MapTestScene.AreaId(i), new TilePoint(2, 3));
140:		drawable.Draw(canvas, FrameRect);
141:		drawable.Draw(canvas, FrameRect);
162:		drawable.Draw(canvas, FrameRect);
165:		drawable.Draw(canvas, FrameRect);
```

After. `:55` (four tabs; the inner `new TilePoint(2, 3)` stays on one line, out of scope per section 9):

```
				drawable.SetPendingMoveOffset(
					MapTestScene.AreaId(i),
					new TilePoint(2, 3));
```

`:139-141` (two tabs), with the §5 blank line between the two wrapped calls (section 9); the blank
line already at `:142` stays:

```
		var canvas = new RecordingCanvas();
		drawable.Draw(
			canvas,
			FrameRect);

		drawable.Draw(
			canvas,
			FrameRect);

		Assert.Equal(2, canvas.DrawnStrings.Count);
```

`:162` and `:165` (two tabs) each become, with the blank lines already at `:163` and `:166` unchanged:

```
		drawable.Draw(
			canvas,
			FrameRect);
```

No other line changes. Line count: 169 LF at startRef, **180** after (+2 for each of the five calls, +1
for the blank line): measured on a scratch copy the architect transformed to this layout.

### 4.3 Checks, each run at startRef and on that scratch after-copy

| Check | Command (on the file `F` = `/c/dm-wt/20261207-1958-test-hygiene-follow-ups/src/DungeonMaster.App.Tests/Graphics/FloorMapDrawableAllocationTests.cs`) | startRef | after |
| --- | --- | --- | --- |
| B1 inline Draw | `grep -c -F "Draw(canvas, FrameRect)" F` | 4 | 0 |
| B2 inline SetPendingMoveOffset | `grep -c -E "SetPendingMoveOffset\(.*," F` | 1 | 0 |
| B3 wrapped Draw, two tabs | `perl -0777 -ne '$n=()=/^\t\tdrawable\.Draw\(\r\n\t\t\tcanvas,\r\n\t\t\tFrameRect\);\r$/mg; print "$n\n"' F` | 0 | 4 |
| B4 control: wrapped Draw, three tabs (`:72-74`, `:81-83`) | `perl -0777 -ne '$n=()=/^\t\t\tdrawable\.Draw\(\r\n\t\t\t\tcanvas,\r\n\t\t\t\tFrameRect\);\r$/mg; print "$n\n"' F` | 2 | 2 |
| B5 wrapped SetPendingMoveOffset | `perl -0777 -ne '$n=()=/^\t\t\t\tdrawable\.SetPendingMoveOffset\(\r\n\t\t\t\t\tMapTestScene\.AreaId\(i\),\r\n\t\t\t\t\tnew TilePoint\(2, 3\)\);\r$/mg; print "$n\n"' F` | 0 | 1 |
| B6 §5 blank line between the two wrapped Draws | `perl -0777 -ne '$n=()=/^\t\tdrawable\.Draw\(\r\n\t\t\tcanvas,\r\n\t\t\tFrameRect\);\r\n\r\n\t\tdrawable\.Draw\(\r$/mg; print "$n\n"' F` | 0 | 1 |
| B7 layout-only: whitespace-insensitive hash | `perl -0777 -pe 's/\s+//g' F \| sha256sum` | `3f3036af0df344c13ad503a59985270aea009625b14f5403c277d8a28473550d` | the same |
| B8 line endings | section 6 | `CR=169 LF=169 CRLF=169 loneCR=0` | `CR=180 LF=180 CRLF=180 loneCR=0` |
| B9 no space-led line | `grep -c '^ ' F` | 0 | 0 |
| B10 two-argument census | section 5, `perl <scratch>/twoarg.pl F \| wc -l` | 22 | 17 |

(In B7 and B10 the `\|` is a literal `|` in the command.) B7's hash was also taken on
`git show 2ec3338:<path>` piped through the same `perl ... | sha256sum` and printed the same value, so the
worktree file is the startRef content. B7's must-fail control: the same command over a copy of `F` with one
non-whitespace character changed prints a different hash.

## 5. TWOARG -- calls whose two or more arguments sit on one line

Extract: `perl -ne 'print if /^# BEGIN twoarg\.pl/../^# END twoarg\.pl/' C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261207-1958-test-hygiene-follow-ups/contracts/C1-measurement.md > <your scratch>/twoarg.pl`

```perl
# BEGIN twoarg.pl
# TWOARG -- calls / object constructions whose 2+ arguments open AND close on one line (C1 section 5).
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
			my ($depth, $commas, $q, $closed) = (0, 0, '', 0);
			for (my $i = $p + 1; $i <= $#c; $i++) {
				my $ch = $c[$i];
				if ($q) { if ($ch eq '\\') { $i++; next } $q = '' if $ch eq $q; next }
				if ($ch eq '"' || $ch eq "'") { $q = $ch; next }
				if ($ch =~ /[(\[{]/) { $depth++; next }
				if ($ch =~ /[)\]}]/) { if ($depth == 0) { $closed = 1; last } $depth--; next }
				$commas++ if $ch eq ',' && $depth == 0;
			}
			printf "%s:%d:%d: %s args=%d | %s\n", $file, $n, $p + 1, $callee, $commas + 1, $t if $closed && $commas >= 1;
		}
	}
	close $fh;
}
# END twoarg.pl
```

Control (fixture, run):

```
printf '\tFoo(Bar(1, 2), 3);\r\n\tFoo(Bar(1, 2));\r\n\tFoo("a, b");\r\n\tFoo([1, 2]);\r\n\tFoo(\r\n\t\t1,\r\n\t\t2);\r\n\tvar r = new(0f, 1f);\r\n\tif (a(1) && b) { }\r\n\tpublic void M(int a, int b)\r\n\tvar (a, b) = Seed();\r\n\tvar t = (1, 2);\r\n\tvar r = Foo(1, 2);\r\n' > <your scratch>/TwoArgFx.cs
```

prints exactly five lines: `:1:5: Foo args=2`, `:1:9: Bar args=2`, `:2:9: Bar args=2`, `:8:13: new args=2`,
`:13:13: Foo args=2`. Silent, as they must be: a string holding a comma (`:3`), a one-element collection
argument (`:4`), a wrapped call (`:5-7`), `if` (`:9`), a declaration header (`:10`), a deconstruction
(`:11`) and a tuple literal (`:12`). (The first version of this instrument printed `var args=3` for the
deconstruction `var (dungeonId, floorId, areaId) = await SeedAsync();`; `var` was added to the keyword
list and `:11-:13` were added to the fixture as the new control for the corrected predicate.)

startRef figures (`perl <scratch>/twoarg.pl <file> | wc -l`, run): AreaPersistenceTests **13**,
ConfigureAwaitDisciplineTests **7**, CanvasPointGuardMaterializationTests **4**,
FloorMapDrawableAllocationTests **22**. Over every `.cs` under `src` outside `obj/`, `bin/` and
`Migrations/` (`find /c/dm-wt/20261207-1958-test-hygiene-follow-ups/src -name '*.cs' -not -path '*/obj/*' -not -path '*/bin/*' -not -path '*/Migrations/*' -print0 | xargs -0 perl <scratch>/twoarg.pl | wc -l`): **1896**.

The base lists, as `<line>: <callee> args=<n>` (the text column is the file's line at that number):

- AreaPersistenceTests: `17 Dungeon 2`, `19 AddArea 3`, `37 LoadAsync 2`, `39 RemoveArea 2`, `47 LoadAsync 2`,
  `61 LoadAsync 2`, `62 UpdateArea 5`, `70 LoadAsync 2`, `83 LoadAsync 2`, `84 UpdateArea 5`,
  `92 LoadAsync 2`, `93 UpdateArea 5`, `101 LoadAsync 2`.
- ConfigureAwaitDisciplineTests: `49 Replace 2`, `66 Contains 2`, `71 Contains 2`, `87 Join 2`,
  `94 StartsWith 2`, `95 StartsWith 2`, `107 Combine 4`.
- CanvasPointGuardMaterializationTests: `34 Dungeon 2`, `40 CanvasPoint 2`, `85 Dungeon 2`, `91 CanvasPoint 2`.
- FloorMapDrawableAllocationTests: the five in scope, `55 SetPendingMoveOffset 2`, `140 Draw 2`,
  `141 Draw 2`, `162 Draw 2`, `165 Draw 2`; and **17 not in scope** (section 9):
  `27 new 4` (`FrameRect = new(0f, 0f, 1600f, 1200f)`), `40 Square 2` (inside the one-argument
  `AddGhostArea`), `43`-`47 TilePoint 2` (five collection elements), `49 PointF 2`, `55 TilePoint 2`
  (`new TilePoint(2, 3)`, the second argument of `SetPendingMoveOffset`), `136 TilePoint 2`,
  `137 PointF 2`, `143 Equal 2` (`Assert.Equal(2, canvas.DrawnStrings.Count)`), `144 Same 2`,
  `157 TilePoint 2`, `161 PointF 2`, `164 PointF 2`, `167 Equal 2`.

After row :46's layout (section 4.2) the file prints 17: the 17 not in scope, with `55 TilePoint 2` now on
the line that holds `new TilePoint(2, 3));`, and no line whose callee is `Draw` or `SetPendingMoveOffset`.

## 6. B -- line-ending byte census (unchanged from 20261104 C1 section 6)

```
perl -0777 -ne '$cr=()=/\r/g;$lf=()=/\n/g;$p=()=/\r\n/g;printf "CR=%d LF=%d CRLF=%d loneCR=%d\n",$cr,$lf,$p,$cr-$p' <file>
```

Control (run): `printf 'a\r\nb\rc\n' | perl -0777 -ne '<same>'` prints `CR=2 LF=2 CRLF=1 loneCR=1`.
A file passes when CR = LF = CRLF and loneCR = 0. startRef (run):

| File | Census |
| --- | --- |
| `src/DungeonMaster.Tests/Infrastructure/Persistence/Repositories/AreaPersistenceTests.cs` | `CR=105 LF=105 CRLF=105 loneCR=0` |
| `src/DungeonMaster.Tests/Infrastructure/Async/ConfigureAwaitDisciplineTests.cs` | `CR=109 LF=109 CRLF=109 loneCR=0` |
| `src/DungeonMaster.Tests/Infrastructure/Persistence/Configurations/CanvasPointGuardMaterializationTests.cs` | `CR=142 LF=142 CRLF=142 loneCR=0` |
| `src/DungeonMaster.App.Tests/Graphics/FloorMapDrawableAllocationTests.cs` | `CR=169 LF=169 CRLF=169 loneCR=0` |

Every owned file holds **0 lone CR** at startRef, so `Edit`'s lone-CR normalisation (lessons.md:20-21)
cannot lose one here. Tab indentation: `grep -c '^ ' <file>` prints 0 for each of the four at startRef.

## 7. Build and test

- `dotnet build C:/dm-wt/20261207-1958-test-hygiene-follow-ups/src/DungeonMaster.sln` -- quote the three
  summary lines `Build succeeded.`, `0 Warning(s)`, `0 Error(s)`. Never `grep -icE "warning|error"`,
  which prints 2 on a clean `dotnet build` (lessons.md:18).
- `dotnet test C:/dm-wt/20261207-1958-test-hygiene-follow-ups/src/DungeonMaster.sln --no-build` -- save the
  full output to your scratch before filtering it (lessons.md:38) and quote each assembly's summary line. A
  run that prints no count is "not runnable", not a pass.
- Baseline (orchestrator, at startRef): DungeonMaster.Tests **1053**, App.UnitTests **238**, App.Tests
  **150**. After T1: 1055, 238, 150. T2 changes no count.
- **The toolchain cannot build concurrently.** Every task that runs either command writes the one
  `obj/`/`bin/` tree the whole solution shares (the same fact froze 20261104 C1 section 8, its lines 368-369;
  lessons.md:29 records the file-lock failure codes a concurrent writer produces). The manifest orders the
  two tasks: T2 depends on T1.

## 8. Editing hazards (bind every task and every reviewer who touches a file)

- No `sed -i`, ever (rewrites CRLF to LF). No `Write` on an existing file (emits LF).
- `Edit` keeps CRLF terminators but strips trailing whitespace from `new_string`; never end a
  `new_string` on whitespace, and key a whitespace-bearing edit on the line's first text character
  (lessons.md:20). The blank line T2 adds is added by an `Edit` whose `new_string` ends on `FrameRect);`
  text, not on the empty line.
- C# indentation is tabs.
- Re-run section 6 after every edit.

## 9. What Gate 2 decided

- The fix per site is section 2's: S1 and S2 into guard facts, S3 into the Assert section. DungeonMaster.Tests
  ends at 1055. With S1, the startRef `:39` statement becomes `loaded!.RemoveArea(floorId, areaId);`, because
  deleting `:38` removes the method's only null-forgiving `loaded!` and the build treats warnings as errors.
- No site exists beyond the three at startRef (section 1.5).
- The 17 other single-line multi-argument calls in FloorMapDrawableAllocationTests.cs (section 5), including
  the inner `new TilePoint(2, 3)` of `:55`, are out of scope. Gate 3 files one backlog row for §3 call-site
  wrapping across `src`, citing the 1896 figure and this section's instrument.
- The §5 blank line between the two wrapped `Draw` calls at `:140-141` (section 4.2) is in scope, since §5
  (`test.md:231`) requires it once the first call wraps.
