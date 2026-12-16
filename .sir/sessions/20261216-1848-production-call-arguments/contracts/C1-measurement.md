# C1 — Measurement and layout contract: production call arguments

Session `20261216-1848-production-call-arguments`. Base: `main` at `ecf933b` (`ecf933b66688f626bb5a872df9991feec9af320c`).
This contract declares the layout every editing task applies, the instruments that measure it, and the frozen
base and expected values they are judged against. It holds no production code. Every instrument below is a
session instrument: extracted into a task's own scratch directory, run there, never committed.

Names used throughout:

- `$C` = `C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261216-1848-production-call-arguments/contracts` (the main checkout; never the worktree).
- `$WT` = `C:/dm-wt/20261216-1848-production-call-arguments` (the worktree the tasks edit).
- `<S>` = the absolute scratch directory the orchestrator hands the task at dispatch.

All commands are Git Bash commands. None of them is `git`, and none edits a file in place.

## 0. Population and extraction

**0.1 Population.** The five production projects, `.cs` files outside `obj/`, `bin/` and `Migrations/`:

```
find $WT/src/DungeonMaster.Domain $WT/src/DungeonMaster.Application $WT/src/DungeonMaster.Infrastructure $WT/src/DungeonMaster.App.Core $WT/src/DungeonMaster.App -name '*.cs' -not -path '*/obj/*' -not -path '*/bin/*' -not -path '*/Migrations/*' | sed 's#^C:/dm-wt/20261216-1848-production-call-arguments/##' | LC_ALL=C sort
```

At `ecf933b` it prints the 210 lines of `files-T7.txt` exactly (architect's run: `diff` of that output against
`files-T7.txt` printed nothing). `find` under `src/DungeonMaster.App` does not descend into
`src/DungeonMaster.App.Core`, which is a sibling directory.

**0.2 Extraction.** Each instrument sits below between a `# BEGIN <name>` line and a `# END <name>` line, and
is extracted with one command per instrument, for example:

```
perl -ne 'print if /^# BEGIN twoarg2.pl/../^# END twoarg2.pl/' C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261216-1848-production-call-arguments/contracts/C1-measurement.md > <S>/tools/twoarg2.pl
```

The six instruments are `twoarg2.pl` (section 2), `ctok.pl` (4), `fcheck.pl` (5), `snap.pl` and `prove.pl`
(6) and `controls.pl` (7). `controls.pl` (section 7) proves the extraction: a mis-extracted instrument does
not reproduce `controls-expected.txt`.

**0.3 Files in this directory.** `files-T1.txt` … `files-T6.txt` list each editing task's files (paths relative
to `$WT`, one per line, LF); the six lists are pairwise disjoint and together hold the 47 files of section 8.1.
`files-T7.txt` lists the whole 210-file population. The frozen data files are described in section 8.

## 1. Layout rules

The discipline: backend.md §3 *Method Call Arguments* (composed discipline lines 174-197): "Any method call or
object construction invoked with 2 or more arguments wraps each argument onto its own line." §7 *Lambda
Expressions* (lines 335-362): everything after `=>` goes on a new line, indented one level, expression-bodied
members included. §5 *Blank Lines Within Method Bodies* (lines 227-274). The rules below are how this session
applies them to the 303 census lines of section 8.1; `sites-ecf933b.txt` lists every site with the rules that
fire on it. Tabs only, one tab per level, CRLF (`.editorconfig` lines 4 and 8: `indent_style = tab`,
`end_of_line = crlf`). In the examples below `→` stands for one tab; a `before:` line is the line at `ecf933b`,
the `after:` lines are what the task leaves.

**L1 — wrap.** Text up to and including the census call's `(` stays where it is. Each argument, trimmed, goes
on its own line, exactly one tab deeper than the line that holds the `(`; every argument but the last ends with
`,`; the last is followed directly by `)` and by everything that followed the `)` on the original line (R-TAIL).

```
before: →public PathSegmentKind Kind { get; init; } = ValidateControlPoints(Kind, Ctrl1, Ctrl2);
after:  →public PathSegmentKind Kind { get; init; } = ValidateControlPoints(
        →→Kind,
        →→Ctrl1,
        →→Ctrl2);
```
(`src/DungeonMaster.Domain/ValueObjects/PathSegment.cs` line 36. Precedent: the discipline's own
`var error = new Error(` example, backend.md lines 188-191.)

**L2 — nested.** An argument that itself holds a census call is laid out by L1 relative to the line it lands
on, outermost call first. A census call in a tail (R-TAIL) is wrapped relative to the line the tail lands on.

```
before: →→→→new TilePoint(segment.End.Col + delta.Col, segment.End.Row + delta.Row),
after:  →→→→new TilePoint(
        →→→→→segment.End.Col + delta.Col,
        →→→→→segment.End.Row + delta.Row),
```
(`src/DungeonMaster.App.Core/Map/AreaOutlineGeometry.cs` line 51, the second argument of the `new PathSegment(`
opened on line 49.)

**L3 — one-argument outer.** A call with one argument is not wrapped (backend.md §3: "1 argument — inline").
When that one argument is a census call, the inner call's `(` stays on the outer call's line and its arguments
go one tab deeper than that line.

```
before: →→var canvasPoint = _drawable.ScreenToCanvas(new PointF(point.X, point.Y));
after:  →→var canvasPoint = _drawable.ScreenToCanvas(new PointF(
        →→→point.X,
        →→→point.Y));
```
(`src/DungeonMaster.App/Views/DungeonDetailPage/DungeonDetailPage.xaml.cs` line 1650. Precedent at `ecf933b`:
the same file's line 2608 `bands.Add(new FloorListBand(` and `AreaOutlineGeometry.cs` line 49
`translated.Add(new PathSegment(`.)

**R-TAIL — what follows the `)`.** Everything after the census call's closing `)` on the original line stays
attached to that `)` on the last argument's line: `);`, `))`, `).ConfigureAwait(false);`, `) ? cached : null;`,
`) && cached is not null)`, `) || !Guid.TryParse(...)`, `); // comment`. The four sites where the tail is more
than punctuation are, at `ecf933b`: `src/DungeonMaster.App/ViewModels/DungeonDetailViewModel.cs` line 130,
`src/DungeonMaster.App/Graphics/FloorMapDrawable.cs` lines 199 and 604, and
`src/DungeonMaster.App/Views/DungeonDetailPage/DungeonDetailPage.xaml.cs` line 2610.

```
before: →→if (!query.TryGetValue(ShellRoutes.IdQueryKey, out var val) || !Guid.TryParse(val?.ToString(), out var id))
after:  →→if (!query.TryGetValue(
        →→→ShellRoutes.IdQueryKey,
        →→→out var val) || !Guid.TryParse(
        →→→→val?.ToString(),
        →→→→out var id))
```
(`DungeonDetailViewModel.cs` line 130: the tail `|| !Guid.TryParse(…)` lands on the line `→→→out var val)`, and
its own census call is wrapped one tab deeper than that line, L2.)

**R-ARROW — a census call inside an expression body.** When the census call's line also holds a `=>` whose
body encloses the call, the `=>` ends its line and the body starts on the next line one tab deeper than the
`=>` line; L1 then applies to the body line. This covers `set =>`, `init =>`, expression-bodied methods and
lambdas passed as arguments (46 arrow moves; `sites-ecf933b.txt` column `arrow-moves`). backend.md §7 is the
rule; precedent at `ecf933b`: 387 production lines end in `=>` (architect's count: `grep -c -E '=>\s*$'`
summed over the 210 files of `files-T7.txt`), and 0 lines match `=> [A-Za-z_][A-Za-z0-9_.?!<>]*\(\s*$`.

```
before: →→set => SetValue(IconFontSizeProperty, value);
after:  →→set =>
        →→→SetValue(
        →→→→IconFontSizeProperty,
        →→→→value);
```
(`src/DungeonMaster.App/Controls/DmDivider/DmDivider.xaml.cs` line 27.) A lambda whose body is a block (`=> {`)
is not moved. Where the `=>` belongs to a one-argument outer call (L3), the arrow moves and the outer `(` stays:
`new UIKit.UIHoverGestureRecognizer(_ =>` then `ApplyNSCursor(` one tab deeper
(`src/DungeonMaster.App/Behaviors/HandCursorBehavior.cs` line 82).

**B1 — blank line after a statement that became multi-line.** backend.md §5. Within a method, accessor or
lambda block, after a *simple statement* (an expression statement, a declaration, `return`, `throw`, `await …;`,
`return;`) that holds a wrapped census call, insert exactly one blank line after its last line when the next
line, skipping preprocessor lines, is neither blank nor starts with `}`. When the next line is a comment, the
blank line goes before the comment. B1 does not apply to member declarations (fields, properties,
expression-bodied members, accessors themselves) — §5 is about method bodies — nor to a compound statement
whose header holds the call (`if`, `else if`, `while`, `for`, `foreach`, `switch`, `using`, `lock`). No other
blank line is added or removed. The 82 insertion points are the `blank-after=<n>` entries of
`sites-ecf933b.txt`, `<n>` being the base line number of the statement's last line.

```
before: →→Header = new DungeonHeaderViewModel(dispatcher, this);
        →→FloorList = new FloorListViewModel(dispatcher, this);
after:  →→Header = new DungeonHeaderViewModel(
        →→→dispatcher,
        →→→this);

        →→FloorList = new FloorListViewModel(
```
(`src/DungeonMaster.App/ViewModels/DungeonDetailViewModel.cs` lines 62-63.)

**K — kept on one line (the exceptions).**

- K1. The four `async (…) =>` lambda parameter lists in
  `src/DungeonMaster.App/Views/DungeonDetailPage/DungeonDetailPage.xaml.cs` lines 148, 188, 217 and 2155
  (`+= async (_, _) =>`, `+= async (_, dir) =>`). They are parameter lists, not calls; TWOARG2 does not print them.
- K2. `src/DungeonMaster.Application/DependencyInjection.cs` lines 158 and 179: `string.Join` calls inside
  interpolation holes. TWOARG2 still prints them; they stay as they are. Of the 310 TWOARG lines at `ecf933b`,
  16 hold a `"` (`grep -c -F '"'` over the TWOARG output); read one by one, only these two are calls inside a
  hole.
- K3. `src/DungeonMaster.Infrastructure/Persistence/Repositories/DungeonWriteRepository.cs` line 52
  (`FindAsync([id], cancellationToken)`), kept on one line by Gate 2 decision D1 (section 11). The guard test
  `src/DungeonMaster.Tests/Infrastructure/Async/ConfigureAwaitDisciplineTests.cs` lines 51-73 reads
  Infrastructure files line by line and requires every line holding `await ` to hold `.ConfigureAwait(false)`;
  wrapping this call moves `.ConfigureAwait(false)` off the `await` line and fails
  `ScopedFiles_EveryAwait_IsConfiguredFalse` (architect's sample build, section 9.3).

At the session tip TWOARG2 over the population prints exactly the three K2 and K3 lines (section 8.2).

## 2. TWOARG2 — the census

TWOARG of `20261207-1958-test-hygiene-follow-ups` C1 section 5, with one correction: it no longer reports an
`async` lambda parameter list. Compared with TWOARG (`diff --strip-trailing-cr`), it differs only in its header
comments, in declaring `$i` outside the inner loop, and in the added `next if $closed && $callee eq 'async'` line.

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

**2.1 Fixture.** `fx-twoarg2.cs` (17 lines, CRLF; `fcheck.pl` prints `CR=17 LF=17 CRLF=17 loneCR=0`): the 13
lines of the TWOARG fixture plus `x.E += async (_, _) =>` (must stay silent), `Foo(async (a, b) => a, 2);`
(the `async` list silent, `Foo` printed), `var r = async(1, 2);` (a call to a method named `async`: must print)
and `x.E += async (a, b)=>` (silent). TWOARG2 prints exactly the seven lines under `== TWOARG2` in
`controls-expected.txt`; TWOARG prints those seven plus `:14:15: async`, `:15:12: async` and `:17:15: async`.

**2.2 Base figures at `ecf933b`.** Over the 210 files of section 0.1, TWOARG2 prints 306 lines (299 distinct
file:line pairs, since a line can hold two census calls) in 49 files; TWOARG prints 310, the difference being
exactly K1. The 306 lines are `twoarg2-base-ecf933b.txt`. Per project (lines / files), counted with
`sed -E 's#^src/(DungeonMaster[^/]*)/.*#\1#' twoarg2-base-ecf933b.txt | sort | uniq -c`:

| Project | Lines | Files |
|---|---|---|
| DungeonMaster.App | 263 | 31 |
| DungeonMaster.App.Core | 26 | 8 |
| DungeonMaster.Application | 2 | 1 |
| DungeonMaster.Domain | 14 | 8 |
| DungeonMaster.Infrastructure | 1 | 1 |

Test projects at `ecf933b` (not edited by this session; for the Gate 3 backlog row), TWOARG2 over
`find $WT/src -name '*.cs' -not -path '*/obj/*' -not -path '*/bin/*' -not -path '*/Migrations/*'`, 1885 lines
over all of `src`, of which 1579 lines in 138 files are in the four test projects: DungeonMaster.Tests 1046 lines / 93 files, DungeonMaster.App.Tests 385 / 28,
DungeonMaster.App.UnitTests 89 / 9, DungeonMaster.App.UiTests 59 / 8.

## 3. What the build does and does not check

`Directory.Build.props` sets `TreatWarningsAsErrors` and `EnforceCodeStyleInBuild`; `.editorconfig` line 65
makes IDE0055 a warning. The Debug solution build compiles `DungeonMaster.App` for `net10.0`,
`net10.0-windows10.0.19041.0` and `net10.0-maccatalyst` on this machine (`DungeonMaster.App.csproj` line 9;
the build log carries a `DungeonMaster.App -> …\bin\Debug\net10.0-maccatalyst\maccatalyst-x64\DungeonMaster.App.dll`
line). So code under `#if MACCATALYST` and `Platforms/MacCatalyst/Program.cs` is compiled and style-checked here.

Architect's injections on a fully wrapped tree (section 9.3): a space before `)` in
`Platforms/MacCatalyst/Program.cs` and in `Theme/DmTheme.cs` each failed the build with IDE0055; an argument
line dedented by one tab in `Domain/Entities/Entity.cs` did **not** fail it. The build does not check argument
indentation: `ctok.pl wrapind` (section 4) does.

## 4. CTOK — token stream, partly wrapped calls, wrap indentation

`ctok.pl hash` is the D6 comparison: the file's tokens with all whitespace outside literals and comments
dropped. Re-wrapping a call leaves the hash unchanged; changing, adding, removing or merging a token, or
changing whitespace inside a string or a comment, changes it. `ctok.pl partwrap` prints the partly wrapped
calls (D7). `ctok.pl wrapind` prints wrapped calls whose arguments are not one tab deeper than the `(` line,
and line-ending `=>` whose body is not one tab deeper.

```perl
# BEGIN ctok.pl
# CTOK -- C# token stream per file and two layout census modes (C1 section 4).
# Session instrument of 20261216-1848-production-call-arguments; never committed.
# Usage: perl ctok.pl hash <file>...      prints  <file> TOKENS=<n> SHA=<sha256 of the tokens joined by NUL>
#        perl ctok.pl list <file>         prints  <line>\t<token> for every token (diagnosis only)
#        perl ctok.pl partwrap <file>...  prints  <file>:<line>: <callee> args=<n> partwrap
#        perl ctok.pl wrapind <file>...   prints  <file>:<line>: <callee> args=<n> wrapind, for a call whose
#            '(' ends its line's code and some argument does not start its own line exactly one tab deeper
#            than the '(' line; and <file>:<line>: => arrowind, for a '=>' ending its line's code whose body
#            (anything but '{') does not start exactly one tab deeper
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
			for my $j ($k + 1 .. $#tk) {
				my $x = $tk[$j][1];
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
		my (%first, %last);
		for my $j (reverse 0 .. $#tk) { $first{$tk[$j][0]} = $j }
		for my $j (0 .. $#tk) { $last{$tk[$j][0]} = $j }
		for my $k (1 .. $#tk - 1) {
			my $x = $tk[$k][1];
			my $l = $tk[$k][0];
			next unless $last{$l} == $k;	# only a token that ends its line's code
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
			for my $j ($k + 1 .. $#tk) {
				my $y = $tk[$j][1];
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

**4.1 Token hash — coverage.** Over all 418 `.cs` files under `src` outside `obj/`, `bin/` and `Migrations/`,
the tokens concatenated equal the file with whitespace removed for every file (architect's check, 0
mismatches): no character is lost or invented by the tokenizer.

**4.2 Token hash — controls.** `controls.pl` (section 7) writes six variants of `fx-tokens.cs` and compares
their hashes with the base: an identifier changed, whitespace added inside a string, two identifiers merged
(`return Path` to `returnPath`) and whitespace added inside a comment must each change the hash; the call
re-wrapped across lines and the indentation doubled must each leave it equal. The `ws-hash` column is the
whitespace-free sha256 of `fcheck.pl`: it is blind to the string, merge and comment controls, which is why the
token hash is the comparison and the WS hash only a second witness.

**4.3 partwrap at `ecf933b`.** Over the 210 files, 5 lines in 3 files, all in DungeonMaster.App:
`Controls/DmCard/DmCard.xaml.cs` 139 and 150 (`ForEachVisualElement args=2`),
`Controls/NotebookView/NotebookView.xaml.cs` 300 (`Invoke args=2`), `Graphics/FloorMapDrawable.cs` 592
(`new args=2`) and 832 (`DrawString args=7`). This session does not change them (D7: they go to a backlog row at
Gate 3); at the tip they sit at DmCard 156 and 167, NotebookView 306, FloorMapDrawable 661 and 998
(`partwrap-tip-expected.txt`). Fixture: `fx-partwrap.cs`, output in `controls-expected.txt`.

**4.4 wrapind at `ecf933b`.** Over the 210 files, 2 lines: `src/DungeonMaster.App.Core/Map/TileCoordinateHelper.cs:50: => arrowind`
and `src/DungeonMaster.App/Platforms/Windows/App.xaml.cs:132: TryGetValue args=2 wrapind`. Both predate this
session and neither line is a census site; at the tip they are TileCoordinateHelper 52 and App.xaml.cs 132
(`wrapind-tip-expected.txt`). Every line a task wraps must leave `wrapind` silent. Fixture: `fx-wrapind.cs`.

## 5. FCHECK — byte facts per file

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

Fixtures `fx-le.txt`, `fx-bom.txt` and `fx-blank.txt` (output in `controls-expected.txt`): a lone CR is counted
(`loneCR=1`), a BOM is seen (`BOM=yes`), a space-led line is counted (`SPACELED=1`, as `grep -c '^ '` prints
`1` for the same file), and empty lines are counted under both CRLF and LF (`BLANK=2`).

At `ecf933b` every one of the 210 files prints `loneCR=0 BOM=no SPACELED=0` and `CR`, `LF` and `CRLF` equal
(architect's count: `grep -c -v 'loneCR=0 BOM=no SPACELED=0'` over the 210 output lines printed `0`).

## 6. PROVE — the per-task proof

`prove.pl` runs `twoarg2.pl`, `ctok.pl hash`, `fcheck.pl`, `ctok.pl partwrap` and `ctok.pl wrapind` over one
file list and compares each output, as a set of lines, with the frozen expected lines for the listed files:

| Check | Expected file | Compares |
|---|---|---|
| TWOARG2 | `twoarg2-tip-expected.txt` | every census line; only K2 and K3 may remain |
| TOKENS | `ctok-base-ecf933b.txt` | token count and token sha256 equal the base |
| FCHECK | `fcheck-tip-expected.txt` | CR, LF, CRLF, loneCR, BOM, SPACELED, BLANK, WS hash |
| PARTWRAP | `partwrap-tip-expected.txt` | partly wrapped calls, line numbers dropped |
| WRAPIND | `wrapind-tip-expected.txt` | argument and arrow-body indentation, line numbers dropped |

`fcheck-tip-expected.txt` carries each file's predicted tip LF count (base LF + one per argument line, arrow
move and B1 blank line) and BLANK count (base + its B1 insertions); WS equals the base WS for every file, since
the session moves only whitespace.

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
# frozen expected files. Session instrument of 20261216-1848-production-call-arguments; never committed.
# Usage: perl prove.pl <root> <listfile> <contracts-dir> <tools-dir> <log-dir>
#   <root>          the tree to check, e.g. C:/dm-wt/20261216-1848-production-call-arguments
#   <listfile>      file paths relative to <root>, one per line (contracts/files-T<n>.txt)
#   <contracts-dir> this session's contracts directory in the main checkout (holds the expected files)
#   <tools-dir>     the directory holding twoarg2.pl, ctok.pl and fcheck.pl, extracted from C1
#   <log-dir>       an existing directory; one log per check is written there, each opening with a
#                   CMD: line naming the command it ran, and closing with an EXIT= line
# For each check prints CHECK <name> PASS or CHECK <name> FAIL, then the differing lines prefixed
# 'want: ' (expected, missing from the output) and 'got:  ' (in the output, not expected), then
# TOTAL PASS=<n> FAIL=<n>. A check compares the set of output lines with the expected lines for the
# listed files; line numbers are dropped from PARTWRAP and WRAPIND lines before comparing.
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
my @tw = map { s/^$rootq\///r } run('twoarg2.log', 'perl', "$tools/twoarg2.pl", @abs);
judge('TWOARG2', \@tw, [expected('twoarg2-tip-expected.txt')]);
my @tk = run('ctok-hash.log', 'perl', "$tools/ctok.pl", 'hash', '--root', $root, $list);
judge('TOKENS', \@tk, [expected('ctok-base-ecf933b.txt')]);
my @fc = run('fcheck.log', 'perl', "$tools/fcheck.pl", '--root', $root, $list);
judge('FCHECK', \@fc, [expected('fcheck-tip-expected.txt')]);
my @pw = map { s/:\d+: /: /r } run('partwrap.log', 'perl', "$tools/ctok.pl", 'partwrap', '--root', $root, $list);
judge('PARTWRAP', \@pw, [map { s/:\d+: /: /r } expected('partwrap-tip-expected.txt')]);
my @wi = map { s/:\d+: /: /r } run('wrapind.log', 'perl', "$tools/ctok.pl", 'wrapind', '--root', $root, $list);
judge('WRAPIND', \@wi, [map { s/:\d+: /: /r } expected('wrapind-tip-expected.txt')]);
print "TOTAL PASS=$pass FAIL=$fail\n";
# END prove.pl
```

**6.1 Procedure for an editing task T1-T6** (`<n>` its number). Each command writes its command line as the
first line of its log (`CMD: …`) and saves its full output there (`.sir/lessons.md` lines 86-87):

1. `mkdir -p <S>/tools <S>/pre <S>/log-pre <S>/log-tip <S>/ctl`, then extract the six instruments (section 0.2).
2. `echo "CMD: perl <S>/tools/controls.pl $C <S>/tools <S>/ctl" > <S>/controls.log; perl <S>/tools/controls.pl $C <S>/tools <S>/ctl >> <S>/controls.log 2>&1`,
   then `tail -n +2 <S>/controls.log | diff - $C/controls-expected.txt` prints nothing.
3. **Before the first edit:** `perl <S>/tools/snap.pl $WT $C/files-T<n>.txt <S>/pre` (prints `COPIED=<count of the list>`),
   then `echo "CMD: perl <S>/tools/prove.pl <S>/pre $C/files-T<n>.txt $C <S>/tools <S>/log-pre" > <S>/prove-pre.log; perl <S>/tools/prove.pl <S>/pre $C/files-T<n>.txt $C <S>/tools <S>/log-pre >> <S>/prove-pre.log 2>&1`.
   Its CHECK and TOTAL lines are exactly `CHECK TWOARG2 FAIL`, `CHECK TOKENS PASS`, `CHECK FCHECK FAIL`,
   `CHECK PARTWRAP PASS`, `CHECK WRAPIND PASS`, `TOTAL PASS=3 FAIL=2`: the checks that must move fire on the
   unedited copy, and the three that must not move hold there.
4. Edit (section 10).
5. `echo "CMD: perl <S>/tools/prove.pl $WT $C/files-T<n>.txt $C <S>/tools <S>/log-tip" > <S>/prove-tip.log; perl <S>/tools/prove.pl $WT $C/files-T<n>.txt $C <S>/tools <S>/log-tip >> <S>/prove-tip.log 2>&1`.
   It prints exactly the five `CHECK … PASS` lines and `TOTAL PASS=5 FAIL=0`.

The architect ran steps 3 and 5 for every task: step 3 against the worktree at `ecf933b` printed
`TOTAL PASS=3 FAIL=2` with the CHECK lines above for each of T1-T7, and step 5 against a copy of the 210 files
holding the transformed 47 printed `TOTAL PASS=5 FAIL=0` for each of T1-T7. A copy of T1's 16 files with four
defects — one call unwrapped, one call partly wrapped, one argument dedented, `return new` merged to
`returnnew` — printed `TOTAL PASS=0 FAIL=5`.

## 7. CONTROLS — the instruments against their fixtures

```perl
# BEGIN controls.pl
# CONTROLS -- runs every instrument of C1 against its fixtures and prints what each produced, so the
# output can be compared with contracts/controls-expected.txt. Session instrument of
# 20261216-1848-production-call-arguments; never committed.
# Usage: perl controls.pl <contracts-dir> <tools-dir> <work-dir>
#   <contracts-dir> holds fx-twoarg2.cs, fx-partwrap.cs, fx-wrapind.cs, fx-tokens.cs, fx-le.txt,
#                   fx-bom.txt and fx-blank.txt; <tools-dir> holds the extracted instruments;
#   <work-dir>      an existing scratch directory: the six token-control variants are written there.
# Output names files by their basename only, so it does not depend on where the directories are.
use strict; use warnings;
my ($cdir, $tools, $work) = @ARGV;
die "usage: perl controls.pl <contracts-dir> <tools-dir> <work-dir>\n" unless defined $work;
sub run { open my $p, '-|', @_ or die "cannot run $_[0]: $!"; my @o = map { s/\s+\z//r } <$p>; close $p; return map { s{^.*/}{}r } @o }
print "== TWOARG2 fx-twoarg2.cs\n", map { "$_\n" } run('perl', "$tools/twoarg2.pl", "$cdir/fx-twoarg2.cs");
print "== PARTWRAP fx-partwrap.cs\n", map { "$_\n" } run('perl', "$tools/ctok.pl", 'partwrap', "$cdir/fx-partwrap.cs");
print "== WRAPIND fx-wrapind.cs\n", map { "$_\n" } run('perl', "$tools/ctok.pl", 'wrapind', "$cdir/fx-wrapind.cs");
print "== FCHECK fixtures\n", map { "$_\n" } run('perl', "$tools/fcheck.pl", map { "$cdir/$_" } qw(fx-le.txt fx-bom.txt fx-blank.txt));
open my $fh, '<:raw', "$cdir/fx-tokens.cs" or die "$cdir/fx-tokens.cs: $!";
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
my ($bh) = run('perl', "$tools/ctok.pl", 'hash', "$cdir/fx-tokens.cs");
my ($bw) = run('perl', "$tools/fcheck.pl", "$cdir/fx-tokens.cs");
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

Its full output at `ecf933b` is `controls-expected.txt` (the fixtures do not depend on the tree).

## 8. Frozen data

**8.1 The 47 files and their sites.** The 306 TWOARG2 lines minus K2 (2) and K3 (1) are 303 census lines in 47
files: 707 arguments, 46 arrow moves, 82 B1 blank lines; predicted LF growth 835 = 707 + 46 + 82. Per task:

| Task | Files | Census lines | Arguments | Arrow moves | B1 blanks | LF growth |
|---|---|---|---|---|---|---|
| T1 Domain + App.Core | 16 | 40 | 89 | 4 | 4 | 97 |
| T2 DungeonDetailPage.xaml.cs | 1 | 57 | 135 | 0 | 30 | 165 |
| T3 FloorMapDrawable + BookmarkTabShape | 2 | 55 | 162 | 0 | 21 | 183 |
| T4 App Controls | 9 | 75 | 157 | 34 | 8 | 199 |
| T5 DungeonDetailPage folder views | 6 | 43 | 92 | 7 | 14 | 113 |
| T6 rest of App | 13 | 33 | 72 | 1 | 5 | 78 |

`sites-ecf933b.txt` (296 lines, one per base line holding a census call): `<file>:<line>: <callee>/<args>,…
| statement=<stmt|header|member> | arrow-moves=<n> | blank-after=<base line|none>`.

**8.2 Expected files.** Produced by the architect from the worktree at `ecf933b` (base files) and from a copy
of the 210 files in which the 47 were replaced by the output of a scratch transformer applying section 1
(tip files). That copy built clean and passed every suite (section 9.3); the transformer is not part of this
contract and nothing judges a task against its bytes.

| File | Lines | Content |
|---|---|---|
| `twoarg2-base-ecf933b.txt` | 306 | TWOARG2 over the population at `ecf933b`, paths relative to `$WT` |
| `twoarg2-tip-expected.txt` | 3 | K2 (2) and K3 (1) |
| `ctok-base-ecf933b.txt` | 210 | `ctok.pl hash` per file at `ecf933b` (the tip must equal it) |
| `fcheck-tip-expected.txt` | 210 | `fcheck.pl` per file at the tip (163 files unchanged from `ecf933b`) |
| `partwrap-tip-expected.txt` | 5 | section 4.3 |
| `wrapind-tip-expected.txt` | 2 | section 4.4 |
| `controls-expected.txt` | 34 | section 7 |
| `sites-ecf933b.txt` | 296 | section 8.1 |

## 9. Build and test (T7 only)

1. No `DungeonMaster.App.exe` running (`.sir/lessons.md` line 29): a running app locks `bin/` and fails the build.
2. `dotnet build $WT/src/DungeonMaster.sln --no-incremental`, the first build of the task: `Build succeeded.`,
   `    0 Warning(s)`, `    0 Error(s)`.
3. `dotnet test $WT/src/DungeonMaster.sln --no-build`: `Passed!` for DungeonMaster.App.UnitTests (238),
   DungeonMaster.Tests (1065) and DungeonMaster.App.Tests (152).

**9.3 Architect's sample build** (all in the architect's scratch; the worktree was restored afterwards). With
all 48 files transformed (K3 wrapped too): build clean, App.UnitTests 238/238, DungeonMaster.Tests
`Failed: 1, Passed: 1064, Total: 1065` (`ConfigureAwaitDisciplineTests.ScopedFiles_EveryAwait_IsConfiguredFalse`),
App.Tests 152/152. With K3 kept (the 47 of this contract): build clean, 238/238, 1065/1065, 152/152.

**9.4 Concurrency.** The toolchain cannot build concurrently (one `obj/` and `bin/` per project, shared by every
task in the worktree; `.sir/lessons.md` line 29). Only T7 builds or tests. T1-T6 run no `dotnet` command and no
`git` command, and inject nothing into a worktree file: every must-fire control runs on a copy in the task's
own scratch directory.

## 10. Editing hazards

- Edit only with the Edit tool. Never Write an existing file (it emits LF and converts the whole file), never
  `sed -i` (it rewrites CRLF to LF).
- The Edit tool strips trailing whitespace from `new_string`: end every `new_string` on text, never on tabs.
  A blank line inside `new_string` is an empty line; it survives.
- None of the 210 files holds a lone CR at `ecf933b` (section 5), so Edit's lone-CR normalisation has nothing to
  destroy; FCHECK's `loneCR=0` catches one if it appears.
- Change no token: no comment rewording, no `this.` added, no trailing comma, no reordering. TOKENS catches it.

## 11. What Gate 2 decided

- **D1 — K3.** `DungeonWriteRepository.cs` line 52 stays on one line (rule K3). It is not wrapped, the guard
  test is not changed, and the line is not restructured.
- **D2 — R-ARROW and B1.** Both rules stand as section 1 states them: a `=>` body holding a census call moves to
  its own line (46 moves, backend.md §7), and B1 blank lines go only after simple statements in blocks (82),
  never between member declarations nor after compound-statement headers.
- **D3 — the orchestrator's rows.** The git evidence (only the 47 files change, each in its own task's commit),
  the Gate 3 backlog row for the layout gaps (the 5 partly wrapped calls of section 4.3, the 2 `wrapind` lines of
  section 4.4, and one-line `=>` bodies outside the census sites), the trim of the call-site wrapping row with the
  test-project figures of section 2.2 re-stated at the tip, and the record of K1-K3 in spec.md are the
  orchestrator's, not any task's.
