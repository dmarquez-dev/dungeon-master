# C2 — dm-conventions `backend/dotnet-format.md`: three amendments, and the measurements they rest on

Session `20261218-2243-startup-and-conventions-batch`. Frozen at Gate 2. Task T5 owns the edit; nobody else
writes the file. This contract fixes **what the amendments must say and what code they must describe**; the
prose is T5's.

## 0. Trees and paths

- **The file.** `backend/dotnet-format.md` in the dm-conventions worktree `C:/dm-wt/20261218-2243-conventions`
  (branch `docs/format-layout-exemptions`, HEAD `6d61bd5`). T5's `owns` glob `backend/dotnet-format.md` resolves
  against **that** worktree, not the dungeon-master worktree. No other dm-conventions file changes (no other
  file restates §3 or §7: `CONVENTIONS-INDEX.md:12` describes the file in general terms, and the links in
  `backend-conventions.md` and `architecture-decisions.md` target §10-§12 only).
- **The code it describes.** The dungeon-master worktree `C:/dm-wt/20261218-2243-startup-and-conventions-batch`
  (base `60472ab`). Every file named in the lists below is owned by no task in this session except four files of
  `arms-files.txt`, which T7 edits (C4) and which T5 reads only after T7's commit, so a census over those lists
  reads the same bytes whenever T5 runs it. The two `MauiHostFixture.cs` sites are the other exception: T3
  owns that file, so §2 quotes them frozen at `60472ab` instead of naming a live line.
- **Instruments.** `C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261218-2243-startup-and-conventions-batch/contracts/`
  holds `arms.pl`, `eol.py`, `arms-files.txt`, `arms-expected.txt`, `sites-row37.txt` and `attr-files.txt`.
  `ctok.pl` is extracted from the tracked contract of an earlier session:
  `perl -ne 'print if /^# BEGIN ctok.pl/../^# END ctok.pl/' C:/Users/dmarq/Development/Repos/dungeon-master/.sir/sessions/20261217-1802-production-arrow-bodies/contracts/C1-measurement.md`
  (the extract was compared with `cmp` against the copy this contract's figures were measured with: identical).

## 1. The file at `6d61bd5`, and what must survive the edit

Measured with `python eol.py C:/dm-wt/20261218-2243-conventions/backend/dotnet-format.md`:
`CRLF=1148 LONECR=0 BARELF=0 BOM=0 FINAL=CRLF`; 31857 bytes; 1092 TAB bytes.

- After the edit: `LONECR=0 BARELF=0 BOM=0 FINAL=CRLF`. `CRLF` grows by exactly the number of lines added.
- Headings: `grep -n -E '^## [0-9]+\.'` prints 12 lines, `## 1. Naming` at :26 through `## 12. Testing in C#` at
  :994; §3 `## 3. Parameter Formatting` is :62-155 (`### Method Call Arguments` at :129); §7
  `## 7. Lambda Expressions` is :290-320. The table of contents (:9-25) lists `##` headings only, and
  `grep -c -E '^[0-9]+\. \['` prints 12. The edit adds no `##` heading, so both counts stay 12.
- §3's text states no indentation depth for a wrapped call's arguments in words: the depth rule "one tab deeper
  than the line that holds the `(`" is rule L1 of
  `.sir/sessions/20261216-2320-call-argument-layout/contracts/C1-measurement.md:70`, which backlog row :37
  attributes to §3. §3's examples show it (`.MakeGenericType(` at one tab, its arguments at two).

## 2. Row :36 — attribute argument lists (§3)

**Requirement.** §3 states, as a **permission**, that an attribute's argument list may stay on one line whatever
its argument count, and that an attribute argument list wrapped one argument per line also conforms.

**The code it describes**, at `60472ab`:

- One-line attribute lists with two or more arguments: `git grep -h -E '^\s*\[(InlineData|GeneratedRegex)\(.*,.*\)\]' 60472ab -- src | wc -l`
  prints **94** (91 `InlineData`, 3 `GeneratedRegex`), in the **13** files of `attr-files.txt` (same pattern with
  `-l`). The same figure without git, over the worktree: `sed 's#^#C:/dm-wt/20261218-2243-startup-and-conventions-batch/#' attr-files.txt | xargs grep -h -E '^\s*\[(InlineData|GeneratedRegex)\(.*,.*\)\]' | wc -l`
  prints **94**. Predicate checked a second way: a top-level argument split of those 94 lines gives
  {2 args: 80, 3: 6, 4: 8}, every one ≥ 2. Must-match case: `ObjectScaleTests.cs:10`
  `[InlineData(4.0f, 4.0f)]  // clamped at max`. Near-miss that must not match: the one-argument form
  `'^\s*\[InlineData\([^,]*\)\]'` prints 122 over `src` at `60472ab` (39 of them inside the 13 files).
- Wrapped attribute lists: `git grep -n -E '^\s*\[[A-Za-z][A-Za-z0-9.]*\($' 60472ab -- 'src/*.cs'` prints exactly
  **5**. Backlog row :36 gives `:153` and `:224` for the fixture; at `60472ab` they are `:154` and `:225`.
  Frozen (`cat -A`, `^I` is one TAB, line terminators omitted):

```
src/DungeonMaster.Tests/Application/Common/Handlers/MutationOutcomeExtensionsTests.cs:26-29 (and :30, :34 alike)
^I[InlineData(
^I^IMutationOutcome.Success,
^I^Itrue,
^I^Inull)]
src/DungeonMaster.App.Tests/Hosting/MauiHostFixture.cs:154-157 (and :225-228 alike)
^I[SuppressMessage(
^I^I"Design",
^I^I"CA1031:Do not catch general exception types",
^I^IJustification = "The exception is captured and rethrown on the calling thread with its stack intact.")]
```

## 3. Row :37 — a call wrapped inside a continued expression (§3)

**Requirement.** §3 names the case of a call whose argument list wraps while the call sits inside an expression
that itself continues — an `if` condition continued by `||` or `&&`, a tuple element, a fluent chain — and states
that the call's arguments still sit **one tab deeper than the line that holds the call's `(`**, even where that
puts them at the depth of the continuation lines or of the block body that follow; the call ends at its `)`. It
shows one of the sites below as a code example whose tab depths are those of the site.

**The sites**, at `60472ab` (rows' `:132-135` and `:223-228` have drifted by +1; every other range is as the row
gives it). `perl ctok.pl wrapind --root C:/dm-wt/20261218-2243-startup-and-conventions-batch sites-row37.txt`
prints **nothing** (0 lines): every wrapped argument in the 8 files sits one tab deeper than its `(` line. Must-fail
controls, run on copies: an extra TAB before `theme,` at `App.xaml.cs:134` prints
`<file>:133: TryGetValue args=2 wrapind`; `MutationOutcomeExtensionsTests.cs:31` de-indented prints
`<file>:30: InlineData args=3 wrapind`.

```
src/DungeonMaster.App/Platforms/Windows/App.xaml.cs:133-136
^I^Iif (!resources.ThemeDictionaries.TryGetValue(
^I^I^Itheme,
^I^I^Iout var existing)
^I^I^I|| existing is not ResourceDictionary target)
src/DungeonMaster.App.UnitTests/Theme/MauiPropertyTypeTests.cs:392-396
^I^Iif (name.Contains(
^I^I^I'.',
^I^I^IStringComparison.Ordinal))
^I^I{
^I^I^Ivar owner = name.Split('.')[0];
src/DungeonMaster.Tests/App/Theme/ThemeSource.cs:632-638
^I^Ireturn (key.StartsWith(
^I^I^I"Dm",
^I^I^IStringComparison.Ordinal)
^I^I^I^I|| key.StartsWith(
^I^I^I^I^I"DM",
^I^I^I^I^IStringComparison.Ordinal))
^I^I^I&& IsKeyBody(key);
src/DungeonMaster.Tests/App/Theme/GeometryScaleTests.cs:270-276
^I^I(Relative(
^I^I^I"Resources",
^I^I^I"Theme",
^I^I^I"Implicit.xaml"),
^I^I^I"14,10",
src/DungeonMaster.Tests/App/Views/PlaceVertexOutcomeIsEnsuredTests.cs:165-168
^I^I^IPlaceVertexCalls(
^I^I^I^IfileName,
^I^I^I^Itext)
^I^I^I^I.Where(call =>
```

The others, same layout: `src/DungeonMaster.App.UiTests/DisplayScale.cs:103-108`,
`GeometryScaleTests.cs:278-282`, `src/DungeonMaster.Tests/App/Theme/TokenBindingFixture.cs:300-303`,
`src/DungeonMaster.Tests/App/ViewModels/NavigationLoadIsObservedTests.cs:224-229`,
`src/DungeonMaster.Tests/App/Views/PlaceVertexOutcomeIsEnsuredTests.cs:241-246`.

## 4. Row :38 — switch-expression arms (§7)

**Requirement (Gate 2 D1, applied arm by arm; C4 section 0).** §7 states that a switch-expression arm is a row of
a lookup table, not a lambda or a member body, and that an arm whose value fits on one line **keeps** it on the
`=>` line (a rule); and that an arm whose value spans several lines **may** start it on the next line, one tab
deeper, or begin it on the `=>` line (a permission: both conform). Backlog row :38 recommended the rule form for
every arm; of the 31 arms wrapped at `60472ab`, 13 have a one-line value and 18 a multi-line one, and T7 joins
the 13 (C4) before T5 runs the census.

**After T7**, the census over `arms-files.txt` prints the 150 lines of `arms-expected-post.txt`, ending
`TOTAL FILES=13 ARMS=149 INLINE=131 LEAD=0 WRAPPED=18`; the 18 wrapped arms are the multi-line ones.

**The code it describes**, at `60472ab` (before T7): `perl arms.pl census --root C:/dm-wt/20261218-2243-startup-and-conventions-batch arms-files.txt`
prints the 150 lines of `arms-expected.txt`, ending `TOTAL FILES=13 ARMS=149 INLINE=118 LEAD=0 WRAPPED=31`.
Over all 418 tracked `.cs` files at `60472ab` the total line is `TOTAL FILES=418 ARMS=149 INLINE=118 LEAD=0 WRAPPED=31`
— the 13 listed files hold every arm. Cross-checks: the 118 inline lines are, as a sorted multiset, identical to
`ctok.pl arms` over the same export; the per-file inline counts equal backlog row :38's (61, 5, 5, 4, 3, 26, 6, 5,
3); at `3c7bbb3` the inline set equals the frozen `arms-base-3c7bbb3.txt` + `arms-tests-3c7bbb3.txt` of
20261217-1802. `perl arms.pl selftest <dir>` prints `SELFTEST PASS=3 FAIL=0`; a copy with the `switch` check
removed prints `PASS=1 FAIL=2`.

Wrapped arms (value on the next line): `FloorScopedRefreshTests.cs` 15, `ResultMessage.cs` 6,
`MutationOutcomeExtensions.cs` 5, `DrawSessionResultGuard.cs` 5. Frozen excerpt:

```
src/DungeonMaster.Application/Common/Results/ResultMessage.cs:54-58
^I^Ireturn category switch
^I^I{
^I^I^IResults.ErrorCategory.Validation =>
^I^I^I^IFormatValidation(
^I^I^I^I^Ierror,
src/DungeonMaster.App/Assets/ObjectAssets/ObjectKindInfo.cs:87-88 (an inline arm)
^I^I^IObjectKind.Candle or ObjectKind.Torch or ObjectKind.Lantern => (0.35f, 0.35f),
^I^I^IObjectKind.Vase => (0.35f, 0.50f),
```

Limitation of `arms.pl`: an arm inside an interpolation hole is a literal to the tokenizer and is not seen.

## 5. Commit

The edit is committed in dm-conventions by `sir-git` on `docs/format-layout-exemptions`, message style
`docs(conventions) <Sentence>`; the PR opens at Gate 3. T5 runs no git and pushes nothing.
