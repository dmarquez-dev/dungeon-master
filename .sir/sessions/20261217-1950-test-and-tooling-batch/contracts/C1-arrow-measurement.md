# C1 — One-line `=>` bodies in the four test projects: layout, instruments, frozen figures (backlog row :44)

Session `20261217-1950-test-and-tooling-batch`. Base: `main` at `9c173b9` (`9c173b9d26dfac370f81a8f5af5b53c2c9e637fb`).
This contract declares the layout T2-T5 apply, the instruments that measure it and the frozen values they are judged
against (discussion D7, D8). It holds no production code. Every instrument is a session instrument: extracted into a
task's scratch directory, run there, never committed. It reuses the instruments of
`20261217-1802-production-arrow-bodies` (named *the 1802 C1* below:
`C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261217-1802-production-arrow-bodies/contracts/C1-measurement.md`)
unchanged, except `prove.pl`, which section 5 replaces.

Names used throughout:

- `$C` = `C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261217-1950-test-and-tooling-batch/contracts` (the main checkout; never the worktree).
- `$P` = `C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261217-1802-production-arrow-bodies/contracts`.
- `$WT` = `C:/dm-wt/20261217-1950-test-and-tooling-batch` (the worktree the tasks edit).
- `<S>` = the absolute scratch directory the orchestrator hands the task at dispatch.

All commands are Git Bash commands. None is `git`, and none edits a worktree file in place. Every figure was measured
by the architect at `9c173b9` (on the worktree, read only, and on copies in the scratch build worktree
`C:/dm-wt/20261217-1950-arch`), each with the command named beside it.

## 0. Population and extraction

**0.1 Population.** Every `.cs` file of the four test projects outside `obj/`, `bin/` and `Migrations/`:

```
find C:/dm-wt/20261217-1950-test-and-tooling-batch/src/DungeonMaster.Tests C:/dm-wt/20261217-1950-test-and-tooling-batch/src/DungeonMaster.App.Tests C:/dm-wt/20261217-1950-test-and-tooling-batch/src/DungeonMaster.App.UnitTests C:/dm-wt/20261217-1950-test-and-tooling-batch/src/DungeonMaster.App.UiTests -name '*.cs' -not -path '*/obj/*' -not -path '*/bin/*' -not -path '*/Migrations/*' | sed 's#^C:/dm-wt/20261217-1950-test-and-tooling-batch/##' | LC_ALL=C sort
```

At `9c173b9` it prints the 199 lines of `files-tests-9c173b9.txt`, and `diff --strip-trailing-cr` of that file against
`$P/files-tests-3c7bbb3.txt` (the 1802 session's `git ls-tree` list at `3c7bbb3`) prints nothing, which agrees with
the discussion's `git diff --stat 3c7bbb3 HEAD` over the four projects printing nothing.

**0.2 Extraction.** Six instruments come from the 1802 C1 and one from this contract, one command each:

```
perl -ne 'print if /^# BEGIN twoarg2.pl/../^# END twoarg2.pl/' C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261217-1802-production-arrow-bodies/contracts/C1-measurement.md > <S>/tools/twoarg2.pl
perl -ne 'print if /^# BEGIN ctok.pl/../^# END ctok.pl/' C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261217-1802-production-arrow-bodies/contracts/C1-measurement.md > <S>/tools/ctok.pl
perl -ne 'print if /^# BEGIN fcheck.pl/../^# END fcheck.pl/' C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261217-1802-production-arrow-bodies/contracts/C1-measurement.md > <S>/tools/fcheck.pl
perl -ne 'print if /^# BEGIN shape.pl/../^# END shape.pl/' C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261217-1802-production-arrow-bodies/contracts/C1-measurement.md > <S>/tools/shape.pl
perl -ne 'print if /^# BEGIN snap.pl/../^# END snap.pl/' C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261217-1802-production-arrow-bodies/contracts/C1-measurement.md > <S>/tools/snap.pl
perl -ne 'print if /^# BEGIN controls.pl/../^# END controls.pl/' C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261217-1802-production-arrow-bodies/contracts/C1-measurement.md > <S>/tools/controls.pl
perl -ne 'print if /^# BEGIN prove.pl/../^# END prove.pl/' C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261217-1950-test-and-tooling-batch/contracts/C1-arrow-measurement.md > <S>/tools/prove.pl
```

`controls.pl` proves the first six: `perl <S>/tools/controls.pl <S>/tools <S>/ctl` reproduces `$P/controls-expected.txt`
exactly (architect's run: `diff --strip-trailing-cr` printed nothing; 70 lines). `twoarg2.pl` is extracted only
because `controls.pl` runs it; no check of this session uses it.

## 1. Layout rules

The discipline: the composed test.md carries the *.NET Format* text. §7 *Lambda Expressions* (test.md lines 335-364):
"Everything after `=>` goes on a new line, indented one level". §5 *Blank Lines Within Method Bodies* (lines
227-277). §3 *Method Call Arguments* (lines 174-199). §8 *Method Chaining* (lines 366-409). Tabs only, one tab per
level, CRLF (`.editorconfig` lines 4 and 8).

**Adopted unchanged from the 1802 C1:** rules A1-A5 (its section 1.1, lines 72-206), B1 (section 1.2, lines
208-237) and K1-K2 (section 1.3, lines 239-252), with "site" meaning a line `ctok.pl arrow` prints over this
contract's population. That session's Gate 2 decision D1 (its section 11: the literal §7 layout of A1 stands for a
lambda inside a one-line chain; chains are not split per §8) applies here too. Two rules are added, each for a
shape the test projects hold and production did not:

**A6 — a wrapped call whose `(` lands on the moved body's line.** When A1 moves a body whose line continues with a
call that wraps its arguments (the line ends on that call's `(`), every argument line of that call, through the line
holding its matching `)`, moves one tab deeper, so the arguments stay one tab deeper than the line holding the `(`
(§3, lines 174-199). Nine sites, the `A6` lines of `sites-9c173b9.txt`:
`src/DungeonMaster.Tests/AppCore/Presentation/DungeonDetailPresentationMapperTests.cs` base lines 199, 204, 222,
317, 322, 344, 348 and `src/DungeonMaster.Tests/Domain/Entities/Dungeons/DungeonAggregateTests.cs` 38, 58.

```
before: →→item.Areas.Select(area => area.Name).Should().ContainInOrder(
        →→→"first",
        →→→"second",
        →→→"third");
after:  →→item.Areas.Select(area =>
        →→→area.Name).Should().ContainInOrder(
        →→→→"first",
        →→→→"second",
        →→→→"third");
```

(DungeonDetailPresentationMapperTests.cs base lines 199-202.) Without A6, `ctok.pl wrapind` prints a `wrapind` line
for each of the nine (architect's run on the A1-only transform: 9 lines, 0 at the base).

**A7 — a block body opened on the `=>` line.** The block moves to its own line at the depth of the line holding the
`=>`, as §8's `.AddCookie(options =>` / `{` example sets it (test.md lines 366-409), not one tab deeper. One site:
`src/DungeonMaster.Tests/AppCore/OptimisticGhostSequenceTests.cs` base line 84, `→→→() => { });`, inside a lambda
body that A3 moves one tab deeper, becomes `→→→→() =>` / `→→→→{ });`. The build accepts four or five tabs there
(architect's runs: both `0 Warning(s)`); `shape.pl`'s `IND` hash is what pins four.

**K2 here.** Nine lines of the four projects hold a `=>` only inside a comment or a string literal (section 2.3); none
is a site, and the token hash keeps them unchanged.

## 2. Census at `9c173b9`

**2.1** `perl <S>/tools/ctok.pl arrow --root $WT $C/files-tests-9c173b9.txt` prints 249 lines
(`arrow-base-9c173b9.txt`, byte-identical once CR is stripped to `$P/arrow-tests-3c7bbb3.txt`), on 248 distinct lines
(`src/DungeonMaster.App.UiTests/AppSession.cs:170` holds two sites), in 62 files. By project
(`sed -E 's#^src/(DungeonMaster[^/]*)/.*#\1#' arrow-base-9c173b9.txt | sort | uniq -c`): DungeonMaster.Tests 102 in 31
files, DungeonMaster.App.Tests 85 in 21, DungeonMaster.App.UnitTests 33 in 5, DungeonMaster.App.UiTests 29 in 5. By
class (`awk '{print $NF}' arrow-base-9c173b9.txt | sort | uniq -c`): `lambda-arg` 101, `lambda` 84, `lambda-chain` 25,
`method` 24, `property` 12, `block` 1, `get` 1, `set` 1; `lead`, `init`, `operator`, `other` 0.

**2.2** `ctok.pl arms` prints 40 lines in 4 files (`arms-base-9c173b9.txt`, equal to `$P/arms-tests-3c7bbb3.txt`):
`src/DungeonMaster.App.UnitTests/Theme/MauiConversionMatrixTests.cs` 26,
`src/DungeonMaster.Tests/App/Accessibility/SemanticDescriptionTests.cs` 6,
`src/DungeonMaster.Tests/App/Theme/TokenBindingFixture.cs` 5, `src/DungeonMaster.Tests/AppCore/Map/MapHitTesterTests.cs` 3.
None of the four holds a site, so no file of T2-T5 holds an arm; all four are T1 files (their `using` line changes).

**2.3 A second count.** The sizing grep run per file without git,
`grep -n -E '=>[[:space:]]*[^[:space:]]' <file>` over the 199 files, keyed `file:line`, gives 297 keys, the
discussion's figure. They split with none left over and none twice into the 248 site lines, the 40 arm lines and 9
lines whose `=>` is in a comment or string (architect's `comm` of the key sets: census keys not in the grep 0, grep
keys not in the census 9): `src/DungeonMaster.Tests/App/AsyncDiscipline/AsyncDisciplineScanner.cs:118`,
`AsyncVoidUnitsAreGuardedTests.cs:51`, `DiscardedTasksAreAbsentTests.cs:53`, `:56`, `:57` (the three in
`src/DungeonMaster.Tests/App/AsyncDiscipline`), and `src/DungeonMaster.Tests/App/Theme/DmThemeKeysResolveTests.cs:184`,
`:186`, `:187`, `:192`.

**2.4 Base indentation census.** `ctok.pl partwrap` and `ctok.pl wrapind` each print nothing over the 199 files at
`9c173b9`, and must print nothing at the tip (`partwrap-tip-expected.txt`, `wrapind-tip-expected.txt`, both empty).

## 3. Ordering against T1 and the token compare (discussion D8)

T1 (C2) rewrites a `using` line in 142 of the 199 files; 38 of them are also site files (14 of T2's, 16 of T3's,
none of T4's, 8 of T5's; `comm -12` of each `files-T<n>.txt` with `files-T1.txt`). The two kinds of edit are
ordered, not split: T2-T5 depend on T1 and start from its committed tip. The token compare therefore runs against
`ctok-prime-9c173b9.txt`: `ctok.pl hash` of every one of the 199 files with C2's `using` change applied and nothing
else, which T1's tip equals byte for byte (C2 section 6). The 57 files T1 does not touch keep their base hash
(`ctok-base-9c173b9.txt`, for reference: the two files differ on exactly the 142 lines of the T1 files). C2's compile
fix list is empty, so no API fix enters the prime streams. An arrow move then changes no token, so a T2-T5 file at its
tip has exactly its `ctok-prime-9c173b9.txt` line.

## 4. Task lists and sites

`files-T2.txt` … `files-T5.txt` partition the 62 site files (pairwise disjoint: `cat files-T[2-5].txt | sort | uniq -d`
printed nothing; their union equals the 62 files of `arrow-base-9c173b9.txt`). `sites-9c173b9.txt` (269 lines) holds
the 249 census lines, 11 `B1 adds=1` lines (the base line of the statement after which B1 inserts a blank) and 9
`A6 args+1` lines, sorted by file and line.

| Task | List | Files | Sites | Classes | B1 | A6 | A7 | LF growth |
|---|---|---|---|---|---|---|---|---|
| T2 | DungeonMaster.Tests `Domain/`, `Application/`, `Infrastructure/` | 14 | 45 | lambda 29, lambda-arg 14, lambda-chain 2 | 2 | 2 | 0 | 47 |
| T3 | DungeonMaster.Tests `App/`, `AppCore/` | 17 | 57 | lambda 20, lambda-arg 18, lambda-chain 18, block 1 | 1 | 7 | 1 | 58 |
| T4 | DungeonMaster.App.Tests | 21 | 85 | lambda-arg 41, lambda 18, method 12, property 8, lambda-chain 4, get 1, set 1 | 2 | 0 | 0 | 87 |
| T5 | DungeonMaster.App.UnitTests, DungeonMaster.App.UiTests | 10 | 62 | lambda-arg 28, lambda 17, method 12, property 4, lambda-chain 1 | 6 | 0 | 0 | 68 |

LF growth = sites + B1 blanks for every list (A6 and A7 move no line break). The B1 lines:
`src/DungeonMaster.App.Tests/Behaviors/HoverOrLongPressBehaviorTests.cs` 310,
`src/DungeonMaster.App.Tests/Graphics/ShippedPackKindsTests.cs` 43,
`src/DungeonMaster.App.UiTests/FloorSidebarAutomationTests.cs` 248, 464, 538, 545,
`src/DungeonMaster.App.UnitTests/Assets/ObjectAssets/ObjectKindInfoTests.cs` 417,
`src/DungeonMaster.App.UnitTests/ViewModels/FloorScopedRefreshTests.cs` 431,
`src/DungeonMaster.Tests/AppCore/Editor/MapEditorStateTests.cs` 721,
`src/DungeonMaster.Tests/Domain/Entities/Dungeons/DungeonAggregateTests.cs` 93,
`src/DungeonMaster.Tests/Infrastructure/Persistence/Repositories/DungeonReadRepositoryTests.cs` 41.

## 5. PROVE

`prove.pl` runs seven checks over one file list and compares each output with the frozen expected lines for the
listed files, each distinct line by its count (`judge`, a multiset compare: `.sir/lessons.md` line 91):

| Check | Expected file | Compares |
|---|---|---|
| ARROW | `arrow-tip-expected.txt` (empty) | no `=>` body left on its `=>` line; line numbers dropped |
| ARMS | `arms-tip-expected.txt` (40 lines) | the 40 arms still one-line, each file's count kept; line numbers dropped |
| TOKENS | `ctok-prime-9c173b9.txt` | token count and token sha256 equal the prime stream (section 3) |
| FCHECK | `fcheck-tip-expected.txt` | CR, LF, CRLF, loneCR, BOM, SPACELED, BLANK and WS hash per file |
| SHAPE | `shape-tip-expected.txt` | LINES, TRAIL and the SHAPE and IND hashes per file |
| PARTWRAP | `partwrap-tip-expected.txt` (empty) | no partly wrapped call; line numbers dropped |
| WRAPIND | `wrapind-tip-expected.txt` (empty) | argument, arrow-body and bracket indentation; line numbers dropped |

The 1802 `prove.pl`'s TWOARG2 check is dropped: moving a lambda body off a one-line call legitimately removes that
call from TWOARG2's population. With line numbers dropped, `arms-tip-expected.txt` repeats a key once per arm of a file,
so a set compare would pass a duplicated or lost arm while one copy remains; defect copy A (5.2) shows `judge` failing it.

```perl
# BEGIN prove.pl
# PROVE -- runs the seven per-file checks of C1 section 5 over one file list and judges each against the
# frozen expected files. Session instrument of 20261217-1950-test-and-tooling-batch; never committed. It is
# the prove.pl of 20261217-1802-production-arrow-bodies C1 section 6 with three changes: TOKENS reads
# ctok-prime-9c173b9.txt (the base token streams with the C2 using change applied), the TWOARG2 check is
# dropped (moving a body off a one-line call is allowed to change it), and it needs no twoarg2.pl.
# judge() compares each distinct line by its count (a multiset compare, .sir/lessons.md line 91).
# Usage: perl prove.pl <root> <listfile> <contracts-dir> <tools-dir> <log-dir>
#   <root>          the tree to check, e.g. C:/dm-wt/20261217-1950-test-and-tooling-batch
#   <listfile>      file paths relative to <root>, one per line (contracts/files-T<n>.txt)
#   <contracts-dir> this session's contracts directory in the main checkout (holds the expected files)
#   <tools-dir>     the directory holding ctok.pl, fcheck.pl and shape.pl
#   <log-dir>       an existing directory; one log per check is written there, each opening with a
#                   CMD: line naming the command it ran, and closing with an EXIT= line
# For each check prints CHECK <name> PASS or CHECK <name> FAIL, then the differing lines prefixed
# 'want: ' (expected, missing from the output) and 'got:  ' (in the output, not expected), then
# TOTAL PASS=<n> FAIL=<n>. Line numbers are dropped from ARROW, ARMS, PARTWRAP and WRAPIND lines.
use strict; use warnings;
my ($root, $list, $cdir, $tools, $logs) = @ARGV;
die "usage: perl prove.pl <root> <listfile> <contracts-dir> <tools-dir> <log-dir>\n" unless defined $logs;
open my $lh, '<', $list or die "$list: $!";
my @rel = grep { $_ ne '' } map { s/\s+\z//r } <$lh>;
close $lh;
my %in = map { $_ => 1 } @rel;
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
judge('TOKENS', \@tk, [expected('ctok-prime-9c173b9.txt')]);
my @fc = run('fcheck.log', 'perl', "$tools/fcheck.pl", '--root', $root, $list);
judge('FCHECK', \@fc, [expected('fcheck-tip-expected.txt')]);
my @sh = run('shape.log', 'perl', "$tools/shape.pl", '--root', $root, $list);
judge('SHAPE', \@sh, [expected('shape-tip-expected.txt')]);
my @pw = map { $nol->($_) } run('partwrap.log', 'perl', "$tools/ctok.pl", 'partwrap', '--root', $root, $list);
judge('PARTWRAP', \@pw, [map { $nol->($_) } expected('partwrap-tip-expected.txt')]);
my @wi = map { $nol->($_) } run('wrapind.log', 'perl', "$tools/ctok.pl", 'wrapind', '--root', $root, $list);
judge('WRAPIND', \@wi, [map { $nol->($_) } expected('wrapind-tip-expected.txt')]);
print "TOTAL PASS=$pass FAIL=$fail\n";
# END prove.pl
```

**5.1 Procedure for T2-T5** (`<n>` the task's number). Each command writes its command line as the first line of
its log and saves its full output there (`.sir/lessons.md` lines 86-87):

1. `mkdir -p <S>/tools <S>/ctl <S>/pre <S>/log-pre <S>/log-tip`, then the seven commands of 0.2.
2. `echo "CMD: perl <S>/tools/controls.pl <S>/tools <S>/ctl" > <S>/controls.log; perl <S>/tools/controls.pl <S>/tools <S>/ctl >> <S>/controls.log 2>&1`,
   then `tail -n +2 <S>/controls.log | diff --strip-trailing-cr - $P/controls-expected.txt` prints nothing.
3. **Before the first edit:** `perl <S>/tools/snap.pl $WT $C/files-T<n>.txt <S>/pre > <S>/snap.log 2>&1`, then
   `echo "CMD: perl <S>/tools/prove.pl <S>/pre $C/files-T<n>.txt $C <S>/tools <S>/log-pre" > <S>/prove-pre.log; perl <S>/tools/prove.pl <S>/pre $C/files-T<n>.txt $C <S>/tools <S>/log-pre >> <S>/prove-pre.log 2>&1`.
4. Edit with the Edit tool, site by site from `sites-9c173b9.txt` (section 8).
5. `echo "CMD: perl <S>/tools/prove.pl $WT $C/files-T<n>.txt $C <S>/tools <S>/log-tip" > <S>/prove-tip.log; perl <S>/tools/prove.pl $WT $C/files-T<n>.txt $C <S>/tools <S>/log-tip >> <S>/prove-tip.log 2>&1`.

**Architect's runs** (step 3 against a copy of the 199 files as T1 leaves them, step 5 against a copy holding the
transformed files):

| List | Step 3: ARROW / ARMS / TOKENS / FCHECK / SHAPE / PARTWRAP / WRAPIND, TOTAL | ARROW lines in `arrow.log` | Step 5 |
|---|---|---|---|
| `files-T2.txt` | FAIL / PASS / PASS / FAIL / FAIL / PASS / PASS, `TOTAL PASS=4 FAIL=3` | 45 | `TOTAL PASS=7 FAIL=0` |
| `files-T3.txt` | same | 57 | `TOTAL PASS=7 FAIL=0` |
| `files-T4.txt` | same | 85 | `TOTAL PASS=7 FAIL=0` |
| `files-T5.txt` | same | 62 | `TOTAL PASS=7 FAIL=0` |
| `files-tests-9c173b9.txt` | same | 249 | `TOTAL PASS=7 FAIL=0` |

Over the same 199 files at `9c173b9` itself (before T1) `prove.pl` prints `CHECK TOKENS FAIL` as well,
`TOTAL PASS=3 FAIL=4`: the token check sees the `using` change. ARMS, TOKENS, PARTWRAP and WRAPIND pass before the
edit by design (they assert what the edit preserves); for T2-T5's lists ARMS is vacuous (no arm in them, 2.2) and is
exercised on the full list in T9. Their must-fire evidence is the controls of step 2 and the defect copies of 5.2.

**5.2 Defect copies** (architect's runs; T9 repeats them). Each is a copy of the 199 tip files with one defect, run
through `prove.pl` with `files-tests-9c173b9.txt`; tip line numbers:

| Copy | Defect | Result |
|---|---|---|
| A | `src/DungeonMaster.App.UnitTests/Theme/MauiConversionMatrixTests.cs` line 283 (`→→→"int" => Probe,`) duplicated | `CHECK ARMS FAIL` with one `got:  src/DungeonMaster.App.UnitTests/Theme/MauiConversionMatrixTests.cs: => arm` (a key already expected 26 times: a set compare passes it), TOKENS, FCHECK, SHAPE FAIL; `TOTAL PASS=3 FAIL=4` |
| B | `src/DungeonMaster.App.UiTests/FloorSidebarAutomationTests.cs` line 250 (`→→→session.FocusedAutomationId() != entry);`) one tab short | `CHECK SHAPE FAIL` (IND), `CHECK WRAPIND FAIL` (`got:  … => arrowind`); `TOTAL PASS=5 FAIL=2` |
| C | the same body joined back to line 249 after one space | `CHECK ARROW FAIL` (`got:  … => lambda-arg`), FCHECK FAIL (`LF=608` against 609), SHAPE FAIL; TOKENS PASS; `TOTAL PASS=4 FAIL=3` |
| D | the B1 blank at line 251 moved to before line 249 | only `CHECK SHAPE FAIL`; `TOTAL PASS=6 FAIL=1` |

The copy without a defect printed `TOTAL PASS=7 FAIL=0`.

## 6. Build and test of the transformed tree

On the architect's copy holding C2's change and all 62 transformed files (A7 as above):
`dotnet build <tree>/src/DungeonMaster.sln --no-incremental` printed `Build succeeded.`, `    0 Warning(s)`,
`    0 Error(s)`; `dotnet test <tree>/src/DungeonMaster.sln --no-build` printed `Passed:   238` (App.UnitTests),
`Passed:  1065` (Tests), `Passed:   152` (App.Tests), `Failed:     0` each, exit 0; and the App.UiTests build printed
the same three summary lines. The tests that read source (the `AsyncDiscipline`, `Theme` scanners) read production
files and were unaffected. The final A7 four-tab form was rebuilt alone (`dotnet build` of DungeonMaster.Tests,
`0 Warning(s)`) and re-tested (`Passed:  1065`).

## 7. Concurrency

The toolchain cannot build concurrently in one worktree: every project has one `obj/` and `bin/`, shared by every
task, and a solution build compiles all of them (`.sir/lessons.md` line 29; the 1802 C1 section 9.3). T2-T5 run no
`dotnet` command and no `git` command, and inject nothing into a worktree file: every must-fire control they run is on
a copy in their own scratch directory. They run after T1 and before T8.

## 8. Editing hazards

- Edit only with the Edit tool. Never Write an existing file (it emits LF and converts the whole file), never
  `sed -i` (it rewrites CRLF to LF) (`.sir/lessons.md` line 20).
- The Edit tool strips trailing whitespace from `new_string`: end every `new_string` on text, never on tabs. Key an
  edit that only indents a line (A3, A6, A7) on that line's first text.
- None of the 199 files holds a lone CR, a BOM or a space-led line at `9c173b9` (`fcheck.pl` over them:
  `grep -vc 'loneCR=0 BOM=no SPACELED=0'` printed 0), and none has a trailing-whitespace line (`shape.pl`: every
  `TRAIL=0`); FCHECK and SHAPE catch one if it appears.
- Change no token: no `using` edit (T1's), no comment rewording, no trailing comma, no reordering, no chain split.
- A kept line (K1, K2) is not edited, even when the line next to it is.

## 9. Frozen data

| File | Lines | Content |
|---|---|---|
| `files-tests-9c173b9.txt` | 199 | section 0.1 |
| `files-T2.txt` … `files-T5.txt` | 14, 17, 21, 10 | section 4 |
| `arrow-base-9c173b9.txt` | 249 | section 2.1 |
| `arms-base-9c173b9.txt` | 40 | section 2.2 |
| `arms-tip-expected.txt` | 40 | the same arms at their tip line numbers |
| `arrow-tip-expected.txt`, `partwrap-tip-expected.txt`, `wrapind-tip-expected.txt` | 0 | empty |
| `ctok-base-9c173b9.txt` | 199 | `ctok.pl hash` at `9c173b9` (reference) |
| `ctok-prime-9c173b9.txt` | 199 | `ctok.pl hash` with C2's change applied (section 3) |
| `fcheck-tip-expected.txt` | 199 | `fcheck.pl` at the tip; 166 lines differ from the base run (the union of the 142 T1 files and the 62 site files) |
| `shape-tip-expected.txt` | 199 | `shape.pl` at the tip; 166 lines differ from the base run |
| `sites-9c173b9.txt` | 269 | section 4 |
