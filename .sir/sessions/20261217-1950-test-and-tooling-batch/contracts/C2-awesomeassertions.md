# C2 — AwesomeAssertions migration (backlog row :39, discussion D4)

Session `20261217-1950-test-and-tooling-batch`. Base: `main` at `9c173b9` (`9c173b9d26dfac370f81a8f5af5b53c2c9e637fb`).
This contract fixes every byte T1 writes. It holds no production code. `aswap.pl` (section 7) is a session
instrument: extracted into the task's scratch directory, run there, never committed.

Names used throughout:

- `$C` = `C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261217-1950-test-and-tooling-batch/contracts` (the main checkout; never the worktree).
- `$WT` = `C:/dm-wt/20261217-1950-test-and-tooling-batch` (the worktree T1 edits).
- `<S>` = the absolute scratch directory the orchestrator hands the task at dispatch.

Every figure below was measured by the architect on a copy of the tree at `9c173b9` (the scratch build worktree
`C:/dm-wt/20261217-1950-arch`, detached at the same commit), not recalled.

## 1. Version: AwesomeAssertions 9.6.0

`dotnet package search AwesomeAssertions --exact-match --format json` (run 2026-12-17, no `--prerelease`) lists
7.0.0 … 9.5.0, 9.6.0, the last being 9.6.0. Its nuspec (`~/.nuget/packages/awesomeassertions/9.6.0/awesomeassertions.nuspec`)
declares `<license type="expression">Apache-2.0</license>` and an empty dependency group for `net8.0`, the asset
`net10.0` projects resolve; `lib/` holds `net47`, `net6.0`, `net8.0`, `netstandard2.0`, `netstandard2.1`. 9.6.0 is
already in the machine's NuGet cache, so the restore needs no download. Rationale: the newest stable release, the
licence dotnet-format §12 requires (composed test.md line 1044, backend.md line 1049), and no transitive packages
to pin under `CentralPackageTransitivePinningEnabled`.

## 2. Package edits (Edit tool, CRLF kept)

`Directory.Packages.props` keeps its entries in case-insensitive alphabetical order, so the AwesomeAssertions entry
goes where that order puts it, directly after `Appium.WebDriver`:

- remove line 20, `→→<PackageVersion Include="FluentAssertions" Version="8.9.0" />`;
- insert after line 17 (`→→<PackageVersion Include="Appium.WebDriver" Version="8.3.2" />`) the line
  `→→<PackageVersion Include="AwesomeAssertions" Version="9.6.0" />`.

(`→` is one tab.) The file keeps 38 lines. In each test project file the one `PackageReference` line changes in
place, `Include="FluentAssertions"` becoming `Include="AwesomeAssertions"` (alphabetical order is kept, since
`AwesomeAssertions` sorts where `FluentAssertions` stood in every one of the four item groups):
`src/DungeonMaster.Tests/DungeonMaster.Tests.csproj:9`, `src/DungeonMaster.App.Tests/DungeonMaster.App.Tests.csproj:26`,
`src/DungeonMaster.App.UnitTests/DungeonMaster.App.UnitTests.csproj:20`, `src/DungeonMaster.App.UiTests/DungeonMaster.App.UiTests.csproj:16`.
No file has a `<Using Include="FluentAssertions" />` item or a `global using` of either library
(`grep -rn --exclude-dir=obj --exclude-dir=bin FluentAssertions $WT/src` printed only `using` lines, csproj
`PackageReference` lines and lock-file lines).

## 3. The `using` change

At `9c173b9` 142 files carry a `using FluentAssertions` line (`grep -rlE --include=*.cs --exclude-dir=obj --exclude-dir=bin '^using FluentAssertions' $WT/src | wc -l`
prints 142; second count, the same predicate over the snapshot of the 199 test-project files: 142). All 142 are in
the four test projects: DungeonMaster.Tests 123, DungeonMaster.App.UnitTests 11, DungeonMaster.App.Tests 4,
DungeonMaster.App.UiTests 4. They are listed, sorted, in `files-T1.txt`. The lines are 142 `using FluentAssertions;`
and 1 `using FluentAssertions.Execution;` (`src/DungeonMaster.Tests/App/Theme/ThemeHygieneTests.cs` lines 4-5).

**The rule (`aswap.pl`, section 7).** Each such line becomes its `AwesomeAssertions` namespace, and the swapped
line or lines move to the position that keeps the file's `using` block sorted: directly before the first
`using <ns>;` line (no `static`, no alias) whose namespace is not `System`/`System.*` and sorts after
`AwesomeAssertions` case-insensitively, when that line comes before; otherwise they stay. At `9c173b9` 216 of
the 222 `.cs` files under `src` with two or more non-`System` plain `using` lines keep those lines sorted
(architect's census over `$WT/src`, `obj/` and `bin/` excluded), and `FluentAssertions` stood in sorted position in
each of the 142, mostly after `DungeonMaster.*` lines; an in-place swap would leave 113 files unsorted. Over the
142 files `aswap.pl` reports `SWAPPED=1 MOVED=1` 113 times, `SWAPPED=1 MOVED=0` 28 times and `SWAPPED=2 MOVED=0`
once (ThemeHygieneTests.cs, whose two lines follow only `System.*` lines). The line count of every file is unchanged.
Its fixtures (architect's run): a `System.Linq` / `DungeonMaster.Domain` / `FluentAssertions` /
`FluentAssertions.Execution` / `NSubstitute` block becomes `System.Linq` / `AwesomeAssertions` /
`AwesomeAssertions.Execution` / `DungeonMaster.Domain` / `NSubstitute`; a file whose only other usings are
`System.*` keeps the position; a `// using FluentAssertions;` comment and `using static` / alias lines are untouched.

## 4. Compile breaks and test outcomes: none

With sections 2 and 3 applied and nothing else, on the architect's copy:

- `dotnet build <tree>/src/DungeonMaster.sln --no-incremental` printed `Build succeeded.`, `    0 Warning(s)`,
  `    0 Error(s)`, exit 0;
- `dotnet build <tree>/src/DungeonMaster.App.UiTests/DungeonMaster.App.UiTests.csproj --no-incremental` printed the
  same three lines and `DungeonMaster.App.UiTests -> …\bin\Debug\net10.0\DungeonMaster.App.UiTests.dll`;
- `dotnet test <tree>/src/DungeonMaster.sln --no-build` printed `Passed!  - Failed:     0, Passed:   238, …` for
  DungeonMaster.App.UnitTests, `Passed:  1065` for DungeonMaster.Tests and `Passed:   152` for DungeonMaster.App.Tests,
  exit 0: the base counts, no test changed outcome.

So the compile-break list is empty: no file needs an API fix. Two names that look library-specific and need none:
`FluentActions` (8 uses, all in `src/DungeonMaster.App.UnitTests/Assets/ObjectAssets/ObjectKindInfoTests.cs`, lines
325-381) is a type AwesomeAssertions keeps in its root namespace; `AssertionScope` (ThemeHygieneTests.cs) is in
`AwesomeAssertions.Execution`. Any break T1 meets is therefore a deviation from sections 2-3 or a toolchain change,
and is reported, not fixed silently.

## 5. Lock files

`Directory.Build.props` sets `RestorePackagesWithLockFile` (`.sir/lessons.md` line 42), so the build's restore
rewrites the four test projects' `packages.lock.json` and only those: the other five tracked lock files were
byte-identical after the build (`cmp`). Each of the four changes exactly four lines, CRLF kept (`fcheck.pl` CR = LF =
CRLF before and after; 332, 658, 500 and 131 lines for Tests, App.Tests, App.UnitTests, App.UiTests):

```
-      "FluentAssertions": {
+      "AwesomeAssertions": {
-        "requested": "[8.9.0, )",
-        "resolved": "8.9.0",
-        "contentHash": "Y5RDjxaVlxWX2yy0X/ay1tJjSKMOtjepSb83mmfngFS63hm3LsoZNj6nhmImzm1ifRmpF9ouvmHjx9nNwnkpDg=="
+        "requested": "[9.6.0, )",
+        "resolved": "9.6.0",
+        "contentHash": "8kdtgI+tZIgP46ncnk650/dU4JSrn+n2Dkic8FvjIFn72P6Nv1Afyr5F8F3PsokHg1GBSBVo1/Z+eZOrU5esSA=="
```

(at line 5 of the Tests, App.Tests and App.UnitTests files, line 15 of the App.UiTests file). T1 does not edit a
lock file by hand; the restore writes it.

## 6. Expected bytes

`t1-sha256.txt` holds 151 lines `<sha256>  $WT/<path>`: `Directory.Packages.props`, the four csproj files, the four
lock files and the 142 files of `files-T1.txt`, each as sections 2, 3 and 5 leave it. `sha256sum -c $C/t1-sha256.txt`
prints `FAILED` for all 151 at `9c173b9` (architect's run against the base copy: 151) and `OK` for all 151 after
T1 (architect's run against the migrated copy: `sha256sum -c --quiet` printed nothing). The token streams the
142 files then have are the `ctok-prime-9c173b9.txt` lines of C1, which T2-T5 are judged against.

## 7. Procedure for T1

1. `tasklist //FI "IMAGENAME eq DungeonMaster.App.exe" > <S>/tasklist.log` prints `INFO: No tasks are running which
   match the specified criteria.` (`.sir/lessons.md` line 29).
2. `mkdir -p <S>/tools <S>/pre`; extract `aswap.pl` and `snap.pl`:
   `perl -ne 'print if /^# BEGIN aswap.pl/../^# END aswap.pl/' $C/C2-awesomeassertions.md > <S>/tools/aswap.pl` and
   `perl -ne 'print if /^# BEGIN snap.pl/../^# END snap.pl/' C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261217-1802-production-arrow-bodies/contracts/C1-measurement.md > <S>/tools/snap.pl`.
3. Red step: `echo "CMD: sha256sum -c $C/t1-sha256.txt" > <S>/sha-pre.log; sha256sum -c $C/t1-sha256.txt >> <S>/sha-pre.log 2>&1`;
   `grep -c 'FAILED$' <S>/sha-pre.log` prints 151.
4. `perl <S>/tools/snap.pl $WT $C/files-T1.txt <S>/pre > <S>/snap.log` (last line `COPIED=142`), then for each line
   `<f>` of `files-T1.txt`: `perl <S>/tools/aswap.pl <S>/pre/<f> $WT/<f>`, all output appended to `<S>/aswap.log`.
5. Section 2's five edits with the Edit tool.
6. Builds and tests, each log opening with its `CMD:` line and closing with `EXIT=` (lessons 86-87); the solution
   build is the first build and runs `--no-incremental` (lesson 74).
7. `echo "CMD: sha256sum -c $C/t1-sha256.txt" > <S>/sha-tip.log; sha256sum -c $C/t1-sha256.txt >> <S>/sha-tip.log 2>&1`.

Not edited: `docs/audit/05-tests.md` and `.sir/lessons.md` name FluentAssertions as history; dm-conventions is not
touched (D4).

## 8. Instrument

```perl
# BEGIN aswap.pl
# ASWAP -- the using-line change of the AwesomeAssertions migration (C2 section 3), applied to one file.
# Session instrument of 20261217-1950-test-and-tooling-batch; never committed.
# Usage: perl aswap.pl <in-file> <out-file>     prints  <in-file> SWAPPED=<n> MOVED=<0|1>
# 1. Every line 'using FluentAssertions;' becomes 'using AwesomeAssertions;' and every line
#    'using FluentAssertions.<X>;' becomes 'using AwesomeAssertions.<X>;' (line ending kept).
# 2. The swapped lines, kept together in their order, are taken out and put back directly before the
#    first line of the file of the form 'using <ns>;' (no 'static', no alias) whose <ns> is neither
#    'System' nor 'System.*' and sorts after 'AwesomeAssertions' (case-insensitive), provided that line
#    comes before the swapped lines' old position; otherwise they stay where they were.
use strict; use warnings;
my ($in, $out) = @ARGV;
open my $fh, '<:raw', $in or die "$in: $!";
my @l = <$fh>;
close $fh;
my @idx;
for my $i (0 .. $#l) {
	if ($l[$i] =~ s/^using FluentAssertions((?:\.[A-Za-z0-9_]+)*);/'using AwesomeAssertions' . $1 . ';'/e) { push @idx, $i }
}
my $mv = 0;
if (@idx) {
	my $first = $idx[0];
	my $tgt = -1;
	for my $i (0 .. $first - 1) {
		next unless $l[$i] =~ /^using ([A-Za-z0-9_.]+);\r?\n?\z/;
		my $ns = $1;
		next if $ns =~ /^System(\.|\z)/;
		if (lc($ns) gt lc('AwesomeAssertions')) { $tgt = $i; last }
	}
	if ($tgt >= 0) {
		my %take = map { $_ => 1 } @idx;
		my @block = map { $l[$_] } @idx;
		my @rest = map { $l[$_] } grep { !$take{$_} } 0 .. $#l;
		splice @rest, $tgt, 0, @block;
		@l = @rest;
		$mv = 1;
	}
}
open my $oh, '>:raw', $out or die "$out: $!";
print $oh @l;
close $oh;
printf "%s SWAPPED=%d MOVED=%d\n", $in, scalar @idx, $mv;
# END aswap.pl
```
