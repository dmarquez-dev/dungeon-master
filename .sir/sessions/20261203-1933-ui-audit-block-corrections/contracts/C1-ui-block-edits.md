<!-- frozen at Gate 2: 20261203-1933-ui-audit-block-corrections, 2026-12-03. D1 = A, selected by the user at Gate 2: E6's new_string is the D1-A text, and section 7's "after A" column is the prediction. The D1-B and D1-C texts are kept as the options the gate was shown and are not applied. -->

# C1 -- UI audit block corrections: every edit's exact text, the measured facts, and the check instruments

Consumer: `T1` (owns `docs/audit/03-app-shell-and-views.md`, edits E1-E6). The file was read in the session
worktree `C:/dm-wt/20261203-1933-ui-audit-block-corrections` at `be80273` (session base, T1's startRef). Its
bytes are identical in the worktree, the main checkout and the architect's scratch copy at `be80273`
(`sha256sum` on the three paths printed `ad9401217f206d4a18c4b03d5fb0c3f13185fb63f43c1cb2901be4b76a7529c7` for
each). Every line number below is as numbered at `be80273` unless a ref is named. The four corrections answer
four `.sir/backlog.md` rows, named here by session and subject (lessons.md:33):

| corr. | backlog row (session: subject) | edits |
| --- | --- | --- |
| E-A | 2026-08-17-code-quality-audit: qualify the read-and-sound listing for `Platforms/Windows/App.xaml.cs` | E1, E6 |
| E-B | 2026-10-12-ui-layer-batch: correct UI-024's post-change undocumented-public-site census, walk above attribute runs | E2, E5 |
| E-C | 2026-10-12-ui-layer-batch: fix UI-032's "identical" hex predicate | E4 |
| E-D | 2026-10-12-ui-layer-batch: UI-026 "with the other at `:12`" | E3 |

## 0. Universals

- **U1. No line at or above `:1276` moves.** E1 appends to line `:40` (no new line) and E2 rewraps `:1188-1199`
  into exactly 12 lines; the two new blocks (E5, E6) go after `:1276`, the line closing `UI-024`'s
  `AMENDED 6b-xix` block. Reason, measured at `be80273`: this file cites its own `:201` by number 11 times
  (python over the file with CRLF joined to a space: the pattern `` `UI-003` (in this file )?at `:201` `` printed
  11 and a bare count of the token `` `:201` `` printed 11, the second route agreeing); and
  `grep -rnoE "03-app-shell-and-views[.]md:[0-9]+(-[0-9]+)?"` over the worktree's `docs`, `src` and
  `.sir/backlog.md`, piped to `wc -l`, printed 15 citations, among them `01-domain-application.md` citing `:171-266` six times and
  `02-infrastructure.md` citing `:1235` six times, both true at `be80273` (`UI-003` spans `:171-267`; `:1235` is
  in the `GenerateDocumentationFile` paragraph). Lines after `:1276` move. The live citations into that range
  found by the same grep are `00-master-index.md:307` -> `:1393`, already stale (`UI-025`'s block at `:1325-1326`
  records that `:1393` "holds no path at all"), and the two backlog rows citing `:89` and `:411` are anchored
  "as numbered at" a named commit and sit above `:1276` anyway. Self-citations into lines after `:1276` found by
  `grep -noE` for four-digit backticked line numbers (`:2426` at `:1321`, `:1425` at `:1330`) are already stale
  at `be80273` (the cited text is at `:2531` and `:1498`).
- **U2. Tools** (lessons.md:20-21). The file is CRLF with 0 lone CR (section 1). Edit with `Edit` only, applying
  section 4's `old_string`/`new_string` pairs in the order E1, E2, E3, E4, E5, E6, each written with LF line
  breaks (Edit keeps the file's CRLF terminators; the predicted hashes assume CRLF throughout). Never `Write`,
  never `sed -i`, never a script that writes the file. No `new_string` ends in whitespace and no line of any
  `new_string` carries trailing whitespace (checked by `sim.py` in the architect's scratch: assertion over every
  new line). Lines inside a fence are separate lines of the file; the fence is not part of the string.
- **U3. Width.** New and rewrapped lines are hard-wrapped at 108 characters or fewer, with no line break inside
  a backtick span and none inside the `[corrected from <old>` part of an annotation, and no line starts with a
  Markdown list, heading, quote or table marker (the same assertions). **The one exception is E1**: line `:40`
  becomes 227 characters, because U1 forbids a new line there and the pointer needs the session's name. The file
  already holds 26 lines over 110 characters at `be80273`, the longest 167 at `:1472`, itself an inline
  amendment (python: `len` of each CRLF-split line).
- **U4. No commit hash of this session's own commits** appears in any edit. The hashes that do appear
  (`45495c1`, `41198bd`, `be80273`) are measured facts about earlier commits, re-read by the orchestrator
  (section 3.2).

## 1. File

| File | owner | sha256 at `be80273` | CR / LF / CRLF / lone CR / lines at `be80273` |
| --- | --- | --- | --- |
| `docs/audit/03-app-shell-and-views.md` | T1 | `ad9401217f206d4a18c4b03d5fb0c3f13185fb63f43c1cb2901be4b76a7529c7` | 2651 / 2651 / 2651 / 0 / 2651 |

Predicted after T1, per Gate 2 choice of D1 (section 8):

| D1 | sha256 after T1 | CR / LF / CRLF / lone CR / lines | MAXLEN |
| --- | --- | --- | --- |
| A (recommended) | `a46587d85923d5d48630cf52efefaaa49327d3426180a9bc702506d51e0bf16e` | 2706 / 2706 / 2706 / 0 / 2706 | 227 |
| B | `d7d3ed417f40283b6a32c927690a3311ad7c440ce8a57415112830914fcb99be` | 2703 / 2703 / 2703 / 0 / 2703 | 227 |
| C | `54e27937008bbc37d1b60802f5d5ba65e0c0b8d5e549cc415b2675126a0c4999` | 2697 / 2697 / 2697 / 0 / 2697 | 227 |

Base figures: `uab_check.py` (section 5) and, independently, `sha256sum`; they agree. Predicted figures: the
architect's `sim.py` applied E1-E6 to a scratch byte copy of the base (each `old_string` joined with CRLF and
asserted to occur exactly once at the moment it was applied), and `uab_check.py` on the results printed the
values above; reverting every edit on the result reproduced the base bytes exactly. **The predicted sha256 is
the operational definition of "applied exactly as written"**: it fails on any byte differing anywhere.

## 2. Forms

- **In place, with annotation** (E2, E3, E4): the corrected wording replaces the wrong wording on its own lines,
  followed by `[corrected from <old> by 20261203-1933-ui-audit-block-corrections, 2026-12-03]`, `<old>` being the
  replaced figure or phrase (`sir-core`'s rule on figures in a closed record). Explanation the annotation cannot
  carry is written into the corrected sentence itself (E3, E4) or into a dated block (E5 for E2).
- **AMENDED block** (E5, E6): its own paragraph after a blank line, opener
  `**[AMENDED 20261203-1933-ui-audit-block-corrections, 2026-12-03 -- ` then the backlog row's session and
  subject, a headline ending `.**`, and closer `**]**`. Precedents read: `:201` (`AMENDED 6b-xvi`), `:411`
  (`AMENDED 20261106-2050-detail-page-trio`, the session-id form), `:1133` (`AMENDED 6b-xix`, which closes with
  a bare `]` at `:1276`; the new blocks close `**]**` like `:411`'s family).
- **Inline pointer** (E1): appended to `:40` after one space, a whole inline AMENDED marker
  `**[AMENDED ... -- qualified, not withdrawn: see that session's block after `UI-024`.]**`.

## 3. Measured facts

### 3.1 In the worktree at `be80273` (T1 re-measures these; section 6)

`python -I uab_measure.py C:/dm-wt/20261203-1933-ui-audit-block-corrections` (section 6) printed, architect,
this session:

```text
CONTROLS PASS
CS_FILES 75
CENSUS nowalk 6 ACROSS 3
  Assets/ObjectAssets/ObjectPackRegistry.cs [6, 8, 11, 54]
  Controls/NotebookView/NotebookView.xaml.cs [85]
  Platforms/MacCatalyst/Program.cs [6]
CENSUS walk 7 ACROSS 4
  Assets/ObjectAssets/ObjectPackRegistry.cs [6, 8, 11, 54]
  Controls/NotebookView/NotebookView.xaml.cs [85]
  Platforms/MacCatalyst/AppDelegate.cs [6]
  Platforms/MacCatalyst/Program.cs [6]
SEC9 strict INDENT [14, 19, 20] BREAKS 31 [19, 31, 32, 36, 37, 38, 39, 40, 41, 43, 95, 96, 97, 98, 102, 103, 104, 105, 106, 107, 108, 112, 113, 114, 115, 116, 117, 118, 119, 120, 141]
SEC9 colon INDENT [14, 19, 20] BREAKS 29 [19, 32, 36, 37, 38, 39, 41, 43, 95, 96, 97, 98, 102, 103, 104, 105, 106, 107, 108, 112, 113, 114, 115, 116, 117, 118, 119, 120, 141]
SEC9 LINE27 protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();
HEX DungeonDetailPage.xaml ATTR 0 BARE 0 COLOR 0 NONCOLOR_IN_COMMENT 0
HEX ObjectPaletteView.xaml ATTR 0 BARE 0 COLOR 0 NONCOLOR_IN_COMMENT 0
HEX ControlsPaletteView.xaml ATTR 0 BARE 0 COLOR 0 NONCOLOR_IN_COMMENT 0
HEX SecondaryPaletteView.xaml ATTR 0 BARE 0 COLOR 0 NONCOLOR_IN_COMMENT 0
HEX Tokens.xaml ATTR 0 BARE 87 COLOR 67 NONCOLOR_IN_COMMENT 20
OPV 12 private IReadOnlyList<string> _categoryOrder = [];
OPV 13 private IReadOnlyDictionary<string, IReadOnlyList<ObjectKind>> _categories =
OPV 14 new Dictionary<string, IReadOnlyList<ObjectKind>>();
```

What each line licenses:

1. **E-A, section 9 (`dm-conventions/backend/dotnet-format.md:365-409`, read this session: `:367` "All public
   types, members, and parameters must have XML documentation comments", `:370` two-tab description indent,
   `:371` "complete sentences ending with a period", `:373` "Line breaks occur only at sentence boundaries").**
   `INDENT [14, 19, 20]`: one-space description indent at `App.xaml.cs:14`, `:19`, `:20`. `BREAKS 31`
   under the strict predicate (a description line, i.e. a `///` line that is not a lone tag, not ending in
   `.`, `!` or `?` and followed directly by another description line; the list gives the first line of each
   pair). Grouped by element: `:19-20` 1, `:31-33` 2, `:36-44` 7, `:95-121` 20, `:141-142` 1 = 31, five
   elements. **Validated:** must-match `:19` ("...first line of authored code" / "executed, ..."), counted;
   near-miss `:30` (ends `replaces.`, followed by `:31`), not counted; by eye, `:31` ("...parsed by WinUI:" /
   "MAUI's merged theme dictionaries ...") and `:40` ("...cannot resolve:" / "MAUI's `Application.Current`
   ...") are each one sentence run across two lines, so the colon predicate's 29 undercounts by exactly those
   two. Second route, by eye per element over `cat -A` output: 1 + 2 + 7 + 4 + 7 + 9 + 1 = 31 (the `:95-121`
   element's three `<para>` runs give 4, 7, 9). `LINE27`: `protected override MauiApp CreateMauiApp()` at
   `:27` with no `///` above it (`:26` is blank, `:25` is `}`).
2. **E-B.** `CENSUS walk` minus `CENSUS nowalk` is exactly `Platforms/MacCatalyst/AppDelegate.cs [6]` at
   `be80273` too: `:5` `[Register("AppDelegate")]`, `:6` `public class AppDelegate : MauiUIApplicationDelegate`,
   nothing above `:5` but `:4` blank and `:3` `namespace DungeonMaster.App;`. The walk's near-miss holds:
   `ViewModels/CreateDungeonViewModel.cs:21` is preceded by `[NotifyCanExecuteChangedFor(nameof(CreateCommand))]`
   at `:20`, `[ObservableProperty]` at `:19` and `/// </summary>` at `:18`, and is in neither list.
   `ObjectPackRegistry.cs [6, 8, 11, 54]` is counted by both predicates, so the 6b-xix block's continuation
   case (`:11`) and bare-brace case (`:8`) keep their verdicts under the walk. The be80273 figures 6/3 and 7/4
   are written into E5 as the base figures.
3. **E-C.** `HEX`: on the four view XAMLs both the attribute half `="#[0-9A-Fa-f]{3,8}"` and the bare form
   `#[0-9A-Fa-f]{3,8}` return 0; on `Resources/Theme/Tokens.xaml` the attribute half returns 0 and the bare form
   87, of which 67 match `<Color [^>]*>#[0-9A-Fa-f]{3,8}</Color>` and the other 20 each carry their hex inside an
   open `<!-- -->` comment (the comment tracker in `uab_measure.py`). Second route: `grep -cE` with the same
   three patterns over `cat` of each file printed the same 0/0, 0/87, 67 (architect, this session).
4. **E-D.** `OPV`: `ObjectPaletteView.xaml.cs:12` is `_categoryOrder`, `:13` is the OPENING line of the wrapped
   `_categories` declaration (ends `=`), `:14` its continuation. The backlog row calls `:13` "the wrapped
   continuation"; that is `:14`, and E3 describes `:13` as the opener.

### 3.2 At other refs (git; the orchestrator owns these -- tasks have no git, lessons.md:49)

Each is the orchestrator's measurement reported at dispatch; the architect could not run git (its rules) and
did not re-measure them. **The orchestrator re-reads each with the command named before Gate 2 closes** and
records the output in `coverage.md`; any difference reopens the edit that writes it.

| # | fact written into an edit | command (main checkout) | expected |
| --- | --- | --- | --- |
| G1 | `App.xaml.cs` unchanged `45495c1`..`be80273` (E6) | `git diff --stat 45495c1 be80273 -- src/DungeonMaster.App/Platforms/Windows/App.xaml.cs` | no output |
| G2 | the 6b-xix blocks were written at `41198bd` (E5) | `git log -S'with the other at' -- docs/audit/03-app-shell-and-views.md` | one commit, `41198bd` |
| G3 | at `41198bd`, nowalk 11 across 5 (the block's list), walk 12 across 6, difference `Platforms/MacCatalyst/AppDelegate.cs [6]` (E2, E5) | `python census.py <repo> 41198bd nowalk` and `... walk` (orchestrator's `measure/census.py` over `git ls-tree` at the ref; its predicates are section 6's `undocumented()` with `\s` for `[ TAB]`) | as stated |
| G4 | at `41198bd`, walk's list holds `ObjectPackRegistry.cs [6, 8, 11, 54]` and nothing in `CreateDungeonViewModel.cs`, whose `:21` follows an attribute run ending `:20` with `///` above it (E5) | G3's walk output, and `git show 41198bd:src/DungeonMaster.App/ViewModels/CreateDungeonViewModel.cs` read at `:17-21` | as stated |
| G5 | at `41198bd`, `AppDelegate.cs:5` is `[Register("AppDelegate")]`, `:6` the class (E5) | `git show 41198bd:src/DungeonMaster.App/Platforms/MacCatalyst/AppDelegate.cs` | as stated |
| G6 | at `41198bd`, attribute half 0 on the four views and on `Tokens.xaml`; bare 0 on the four and 87 on `Tokens.xaml`, 67 `<Color>` + 20 comment lines (E4) | `git show 41198bd:<f>` piped to `grep -cE` per pattern, per file | as stated |
| G7 | at `41198bd`, `ObjectPaletteView.xaml.cs:12` `_categoryOrder`, `:13` opener of `_categories`, `:14` continuation (E3) | `git show 41198bd:src/DungeonMaster.App/Views/DungeonDetailPage/ObjectPaletteView.xaml.cs` read at `:12-14` | as stated |

## 4. Edits (T1, `docs/audit/03-app-shell-and-views.md`)

Apply in the order given. Each `old_string` occurs exactly once at the moment it is applied (asserted by
`sim.py`); E1-E5's occur once at `be80273`, and E6's `old_string` is the last two lines of E5's block, so it
exists only after E5 (lessons.md:34: E5 quotes E2's replaced phrase, so E2 goes first).

#### E1 -- E-A pointer, appended to `:40` (line-neutral)

old_string:

```text
  measured evidence for which scrollbar keys actually paint, and the deliberate call site.
```

new_string:

```text
  measured evidence for which scrollbar keys actually paint, and the deliberate call site. **[AMENDED 20261203-1933-ui-audit-block-corrections, 2026-12-03 -- qualified, not withdrawn: see that session's block after `UI-024`.]**
```

#### E2 -- E-B figure in place, `:1188-1199` rewrapped into 12 lines (line-neutral)

Changes, word for word against the old span (difflib over the words, architect): `and controls described
above,` -> `corrected in the next block,`; `**11` -> `**12`; `across 5 files**` -> `across 6 files**` plus the
annotation; `` `Platforms/MacCatalyst/AppDelegate.cs` 1 (`:6`), `` inserted before `and
`Platforms/MacCatalyst/Program.cs``. Every other word is unchanged; only the line breaks move.

old_string:

```text
wording, verbatim: "These are the only public API surfaces in the layer that do not comply."
**FALSE.** At this session's base there were **33 undocumented public sites across 9 files** in
`src/DungeonMaster.App`, of which **12 were OUTSIDE the three cited views -- so the universal was false by
12 sites.** Those figures are ATTRIBUTED to `measurement.md` section 6; **this block did not reproduce them
and says so**, because its own validated predicate is not the same instrument. What this block measures
post-change, with the predicate and controls described above, is **11 undocumented public sites across 5
files**: `Assets/ObjectAssets/ObjectKindInfo.cs` 4 (`:5`, `:24`, `:76`, `:118`),
`Assets/ObjectAssets/ObjectPackRegistry.cs` **4** (`:6`, `:8`, `:11`, `:54`),
`Assets/ObjectAssets/ObjectAssetCatalogue.cs` 1 (`:14`), `Controls/NotebookView/NotebookView.xaml.cs` 1
(`:85`), and `Platforms/MacCatalyst/Program.cs` 1 (`:6`). **Either way the universal is false and the
direction is the same: public sites in this layer remain undocumented outside the three views, and no row
covers them.** They are carried to `.dir-sdlc/backlog.md`.
```

new_string:

```text
wording, verbatim: "These are the only public API surfaces in the layer that do not comply." **FALSE.** At
this session's base there were **33 undocumented public sites across 9 files** in `src/DungeonMaster.App`,
of which **12 were OUTSIDE the three cited views -- so the universal was false by 12 sites.** Those figures
are ATTRIBUTED to `measurement.md` section 6; **this block did not reproduce them and says so**, because its
own validated predicate is not the same instrument. What this block measures post-change, with the predicate
corrected in the next block, is **12 undocumented public sites across 6 files** [corrected from 11 across 5
by 20261203-1933-ui-audit-block-corrections, 2026-12-03]: `Assets/ObjectAssets/ObjectKindInfo.cs` 4 (`:5`,
`:24`, `:76`, `:118`), `Assets/ObjectAssets/ObjectPackRegistry.cs` **4** (`:6`, `:8`, `:11`, `:54`),
`Assets/ObjectAssets/ObjectAssetCatalogue.cs` 1 (`:14`), `Controls/NotebookView/NotebookView.xaml.cs` 1
(`:85`), `Platforms/MacCatalyst/AppDelegate.cs` 1 (`:6`), and `Platforms/MacCatalyst/Program.cs` 1 (`:6`).
**Either way the universal is false and the direction is the same: public sites in this layer remain
undocumented outside the three views, and no row covers them.** They are carried to `.dir-sdlc/backlog.md`.
```

#### E3 -- E-D in place, `:1475-1480` (6 lines become 8)

old_string:

```text
Post-change the same three fields are at **`:346-348`** with the other at **`:12`**, re-derived by the same
content search on the post-change tree. **ATTRIBUTION, stated because it bounds the claim:** the base
positions were read from the orchestrator's base snapshot of this file rather than from history, which a
task that cannot run git could not re-derive; the snapshot is corroborated as unchanged at this session's
base by its file length of **370** lines, the figure `UI-024`'s block independently carries for the base,
and by its `foreach` at `:33`, the anchor `UI-028`'s block independently carries for the base.
```

new_string:

```text
Post-change the same three fields are at **`:346-348`** with the other two at **`:12`** and **`:13`**, `:13`
being the opening line of the wrapped `_categories` declaration and `:14` its continuation
[corrected from "with the other at **`:12`**" by 20261203-1933-ui-audit-block-corrections, 2026-12-03],
re-derived by the same content search on the post-change tree. **ATTRIBUTION, stated because it bounds the
claim:** the base positions were read from the orchestrator's base snapshot of this file rather than from
history, which a task that cannot run git could not re-derive; the snapshot is corroborated as unchanged at
this session's base by its file length of **370** lines, the figure `UI-024`'s block independently carries
for the base, and by its `foreach` at `:33`, the anchor `UI-028`'s block independently carries for the base.
```

#### E4 -- E-C in place, `:2195-2197` (3 lines become 8)

old_string:

```text
of the same predicate returning 0 on each -- **and that zero is CONTROLLED, because the identical hex
predicate returns 87 on `Resources/Theme/Tokens.xaml`**, so it is a measured absence and not a blind
pattern. The two real exceptions are the carved-out zoom thicknesses, which the entry already excludes.
```

new_string:

```text
of the same predicate returning 0 on each -- **and that zero is CONTROLLED, because the bare hex predicate
`#[0-9A-Fa-f]{3,8}`, run with `grep -cE`, returns 87 on `Resources/Theme/Tokens.xaml`**
[corrected from "the identical hex predicate" by 20261203-1933-ui-audit-block-corrections, 2026-12-03], so
it is a measured absence and not a blind pattern. The bare form matches every line the printed hex half
matches, and it too returns 0 on each of the four files. The printed half, `="#[0-9A-Fa-f]{3,8}"`, returns 0
on `Tokens.xaml`, because that file carries its colours as element content rather than as attribute values:
of its 87 matching lines, 67 are `<Color>` elements and 20 sit inside XML comments. The two real exceptions
are the carved-out zoom thicknesses, which the entry already excludes.
```

#### E5 -- E-B block, after `:1276`

old_string:

```text
local to the file would reveal it.**]
```

new_string:

```text
local to the file would reveal it.**]

**[AMENDED 20261203-1933-ui-audit-block-corrections, 2026-12-03 -- 2026-10-12-ui-layer-batch, the
post-change census of undocumented public sites: the figure was 11 across 5 files and is 12 across 6,
because the predicate never looked above an attribute. Classification: ERROR.** Form follows the
`AMENDED 6b-xvi` block on `UI-003` at `:201`. The figure is corrected in place in the paragraph at
`:1187-1199`, whose phrase "with the predicate and controls described above" now reads "with the predicate
corrected in the next block", and whose list now includes `Platforms/MacCatalyst/AppDelegate.cs` 1 (`:6`).
**The cause is the attribute test described at `:1206-1211`.** A `public` line whose nearest preceding
non-blank line is a complete attribute was treated as documented, on the reasoning that its doc comment sits
above the attribute, but nothing checked that a `///` line was there, so a member carrying an attribute and
no doc comment was skipped. The block above corrected what counts as an attribute line; it did not correct
this. The site lost is `Platforms/MacCatalyst/AppDelegate.cs:6`,
`public class AppDelegate : MauiUIApplicationDelegate`, whose nearest preceding non-blank line is
`[Register("AppDelegate")]` at `:5`. **The corrected predicate walks above the attribute run:** from a
`public` line it steps up past blank lines and complete-attribute lines, the shape given at `:1210`, and
counts the `public` line as documented only if the first other line it reaches opens with `///`. Run over
the tracked `.cs` files under `src/DungeonMaster.App` at `41198bd`, the commit that wrote the block above,
it returns **12 sites across 6 files**, the eleven sites the block above listed and `AppDelegate.cs:6`,
where the predicate as `:1206-1211` describes it returns 11 across 5 at the same commit. **It is validated
on the defect class:** must-match `AppDelegate.cs:6`, attributed and undocumented, is counted; near-miss
`CreateDungeonViewModel.cs:21`, whose attribute run ends at `:20` with a `///` line above it, is not
counted. The four cases at `:1215-1221` give the same verdicts under the walk. At this session's base
`be80273` the two predicates, over the `.cs` files under `src/DungeonMaster.App` outside `bin` and `obj`,
return 6 sites across 3 files and 7 across 4, `AppDelegate.cs:6` again the difference, so that site is still
undocumented. **No other wording above is changed.**]**
```

#### E6 -- E-A block, after E5's block. `old_string` is the same for every D1 option; `new_string` is the option Gate 2 selects.

old_string:

```text
return 6 sites across 3 files and 7 across 4, `AppDelegate.cs:6` again the difference, so that site is still
undocumented. **No other wording above is changed.**]**
```

new_string, **D1-A** (recommended: both kinds as measured, plus the undocumented `protected override` at `:27`):

```text
return 6 sites across 3 files and 7 across 4, `AppDelegate.cs:6` again the difference, so that site is still
undocumented. **No other wording above is changed.**]**

**[AMENDED 20261203-1933-ui-audit-block-corrections, 2026-12-03 -- 2026-08-17-code-quality-audit, the
read-and-sound listing for `Platforms/Windows/App.xaml.cs` at `:38-40`: that file departs from section 9 of
`dotnet-format.md`, and the listing is qualified rather than withdrawn.** This block sits here and not
beside the listing so that no line above it moves, because this file cites its own `:201` by number and
`01-domain-application.md` and `02-infrastructure.md` cite `:171-266` and `:1235` of it. The file is
unchanged between the audit's base `45495c1` and `be80273`, so every line cited below was there when the
listing was written. Section 9 is `backend/dotnet-format.md:365-409` in `dm-conventions`, as numbered on
2026-12-03. Below, a rule's number is a line of `dotnet-format.md` and every other number is a line of
`App.xaml.cs`. **Indentation, rule `:370`** (descriptions indented two tabs from the `///` marker): the
description lines at `:14`, `:19` and `:20` are indented one space. **Sentence breaks, rule `:373`** (line
breaks only at sentence boundaries): each of the file's five multi-line doc-comment elements breaks a
sentence across `///` lines, at `:19-20`, `:31-33`, `:36-44`, `:95-121` and `:141-142`. The predicate, a
description line (a `///` line that is not a lone tag) that does not end in `.`, `!` or `?` and is followed
directly by another description line, finds **31** such lines in the file. Its must-match is `:19`, which
ends `authored code` and runs on into `:20`; its near-miss is `:30`, which ends `replaces.` and is followed
by `:31`, and is not counted. A colon does not end a sentence, so `:31` and `:40`, which end in `:` and run
on, are counted; a predicate that treats `:` as an ending finds 29. **An undocumented member, rule `:367`**
("All public types, members, and parameters must have XML documentation comments"):
`protected override MauiApp CreateMauiApp()` at `:27` carries no `///` comment. It is `protected`, not
`public`, but it is a member of the `public` class `App` that a deriving type outside the assembly can see.
The three choices the listing records, the merge-not-replace reasoning, the scrollbar evidence and the
deliberate call site, are not disputed. **Nothing above is deleted.**]**
```

new_string, **D1-B** (both kinds as measured, without the `:27` note):

```text
return 6 sites across 3 files and 7 across 4, `AppDelegate.cs:6` again the difference, so that site is still
undocumented. **No other wording above is changed.**]**

**[AMENDED 20261203-1933-ui-audit-block-corrections, 2026-12-03 -- 2026-08-17-code-quality-audit, the
read-and-sound listing for `Platforms/Windows/App.xaml.cs` at `:38-40`: that file departs from section 9 of
`dotnet-format.md`, and the listing is qualified rather than withdrawn.** This block sits here and not
beside the listing so that no line above it moves, because this file cites its own `:201` by number and
`01-domain-application.md` and `02-infrastructure.md` cite `:171-266` and `:1235` of it. The file is
unchanged between the audit's base `45495c1` and `be80273`, so every line cited below was there when the
listing was written. Section 9 is `backend/dotnet-format.md:365-409` in `dm-conventions`, as numbered on
2026-12-03. Below, a rule's number is a line of `dotnet-format.md` and every other number is a line of
`App.xaml.cs`. **Indentation, rule `:370`** (descriptions indented two tabs from the `///` marker): the
description lines at `:14`, `:19` and `:20` are indented one space. **Sentence breaks, rule `:373`** (line
breaks only at sentence boundaries): each of the file's five multi-line doc-comment elements breaks a
sentence across `///` lines, at `:19-20`, `:31-33`, `:36-44`, `:95-121` and `:141-142`. The predicate, a
description line (a `///` line that is not a lone tag) that does not end in `.`, `!` or `?` and is followed
directly by another description line, finds **31** such lines in the file. Its must-match is `:19`, which
ends `authored code` and runs on into `:20`; its near-miss is `:30`, which ends `replaces.` and is followed
by `:31`, and is not counted. A colon does not end a sentence, so `:31` and `:40`, which end in `:` and run
on, are counted; a predicate that treats `:` as an ending finds 29. The three choices the listing records,
the merge-not-replace reasoning, the scrollbar evidence and the deliberate call site, are not disputed.
**Nothing above is deleted.**]**
```

new_string, **D1-C** (only what the row names; understates, see section 8):

```text
return 6 sites across 3 files and 7 across 4, `AppDelegate.cs:6` again the difference, so that site is still
undocumented. **No other wording above is changed.**]**

**[AMENDED 20261203-1933-ui-audit-block-corrections, 2026-12-03 -- 2026-08-17-code-quality-audit, the
read-and-sound listing for `Platforms/Windows/App.xaml.cs` at `:38-40`: that file departs from section 9 of
`dotnet-format.md`, and the listing is qualified rather than withdrawn.** This block sits here and not
beside the listing so that no line above it moves, because this file cites its own `:201` by number and
`01-domain-application.md` and `02-infrastructure.md` cite `:171-266` and `:1235` of it. The file is
unchanged between the audit's base `45495c1` and `be80273`, so every line cited below was there when the
listing was written. Section 9 is `backend/dotnet-format.md:365-409` in `dm-conventions`, as numbered on
2026-12-03. Below, a rule's number is a line of `dotnet-format.md` and every other number is a line of
`App.xaml.cs`. **Indentation, rule `:370`** (descriptions indented two tabs from the `///` marker): the
description lines at `:14`, `:19` and `:20` are indented one space. **Sentence break, rule `:373`** (line
breaks only at sentence boundaries): the sentence at `:19-20` is broken across two `///` lines. The three
choices the listing records, the merge-not-replace reasoning, the scrollbar evidence and the deliberate call
site, are not disputed. **Nothing above is deleted.**]**
```

## 5. `uab_check.py` -- the check instrument (not a deliverable)

Recreate it byte for byte with the `Write` tool in your own scratch directory (it is a new LF file there, not
the CRLF audit file); it holds no backslash, tab or non-ASCII byte by design. Its `sha256sum` is
`9b7dcaf53c07f1bfa46a6815c7ab411af1439491e76d29389390293068f5ebb8` (LF, trailing newline); if yours differs, compare against this text before trusting it. Run:
`python -I <scratch>/uab_check.py <file> [needle ...]`, the file as a `C:/...` path. It prints `CONTROLS PASS`
(a line-ending fixture `a CRLF b CR c LF` must give CR 2 LF 2 CRLF 1 lone CR 1; the fixture's sha256 must equal
the stored value and a one-byte-disturbed copy's must not; a count fixture) or `CONTROLS FAIL` and exits 2,
then `SHA256`, `CR LF CRLF LONE_CR LINES`, `MAXLEN` (longest CRLF-split line), and `COUNT n needle` per needle.
Control demonstrated: with a wrong stored fixture sha the architect's copy printed `CONTROLS FAIL`, exit 2.

```python
import hashlib
import sys

FIXTURE = bytes([97, 13, 10, 98, 13, 99, 10])
FIXTURE_SHA = "7a481f8dd64383e5c6d7c7dd12a88d3594eed36da128736ebf4ffecb48f06cac"


def endings(data):
    cr = data.count(bytes([13]))
    lf = data.count(bytes([10]))
    crlf = data.count(bytes([13, 10]))
    return cr, lf, crlf, cr - crlf


def controls():
    ok = endings(FIXTURE) == (2, 2, 1, 1)
    ok = ok and hashlib.sha256(FIXTURE).hexdigest() == FIXTURE_SHA
    disturbed = bytes([97, 13, 10, 98, 13, 100, 10])
    ok = ok and hashlib.sha256(disturbed).hexdigest() != FIXTURE_SHA
    ok = ok and "ab xab a b".count("ab") == 2 and "ab xab a b".count("ba") == 0
    print("CONTROLS " + ("PASS" if ok else "FAIL"))
    if not ok:
        sys.exit(2)


def main(path):
    controls()
    data = open(path, "rb").read()
    cr, lf, crlf, lone = endings(data)
    print("SHA256 " + hashlib.sha256(data).hexdigest())
    print("CR %d LF %d CRLF %d LONE_CR %d LINES %d" % (cr, lf, crlf, lone, lf))
    text = data.decode("utf-8")
    lines = text.split(chr(13) + chr(10))
    print("MAXLEN %d" % max(len(line) for line in lines))
    for needle in sys.argv[2:]:
        print("COUNT %d %s" % (text.count(needle), needle))


main(sys.argv[1])
```

## 6. `uab_measure.py` -- the re-measure script (not a deliverable)

Recreate it the same way; `sha256sum` `b3c8db5f2405d21f3b723898ca11407f25de1e844f0edf214461d56638c14aa2`; no backslash, tab or non-ASCII byte (the two
backslashes its attribute regex needs are built with `chr(92)`). Run:
`python -I <scratch>/uab_measure.py C:/dm-wt/20261203-1933-ui-audit-block-corrections`. It reads only files in
the worktree (no git). It prints `CONTROLS PASS` or exits 2 after `CONTROLS FAIL`; the controls are fixtures
that must match the defect classes: an attributed undocumented `public` line counted by the walk and not by
the non-walking predicate; a two-attribute run with `///` above it counted by neither; a collection-expression
continuation `[1, 2];` that is not an attribute; a colon-ended run-on description line counted by the strict
predicate only; a `<Color>` element that the bare hex form matches and the attribute half does not, and an
attribute that the attribute half matches. Controls demonstrated: a copy with the walk loop disabled and a copy
whose strict ending admits `:` each printed `CONTROLS FAIL`, exit 2 (architect, this session). Expected output
is section 3.1's block, verbatim.

```python
import os
import re
import sys

TAB = chr(9)
WS = "[ " + TAB + "]"
PUB = re.compile("^" + WS + "*public" + WS)
ATTR = re.compile("^" + WS + "*" + chr(92) + "[.*" + chr(92) + "]" + WS + "*$")
DOC = re.compile("^" + WS + "*///")
DESC = re.compile("^" + WS + "*///(.*)$")
TAGONLY = re.compile("^" + WS + "*///" + WS + "*</?[a-z]+[^>]*>" + WS + "*$")
END_STRICT = re.compile("[.!?]" + WS + "*$")
END_COLON = re.compile("[.:!?]" + WS + "*$")
HEX_BARE = re.compile("#[0-9A-Fa-f]{3,8}")
HEX_ATTR = re.compile('="#[0-9A-Fa-f]{3,8}"')
HEX_COLOR = re.compile("<Color [^>]*>#[0-9A-Fa-f]{3,8}</Color>")


def split_lines(raw):
    return raw.decode("utf-8-sig").replace(chr(13) + chr(10), chr(10)).split(chr(10))


def undocumented(lines, walk):
    out = []
    for i, line in enumerate(lines):
        if not PUB.match(line):
            continue
        j = i - 1
        while j >= 0 and lines[j].strip() == "":
            j -= 1
        if walk:
            while j >= 0 and ATTR.match(lines[j]):
                j -= 1
                while j >= 0 and lines[j].strip() == "":
                    j -= 1
            documented = j >= 0 and bool(DOC.match(lines[j]))
        else:
            documented = j >= 0 and bool(DOC.match(lines[j]) or ATTR.match(lines[j]))
        if not documented:
            out.append(i + 1)
    return out


def sec9(lines, end):
    indent = []
    breaks = []
    prev = None
    for i, line in enumerate(lines, 1):
        m = DESC.match(line)
        if not m or TAGONLY.match(line):
            prev = None
            continue
        body = m.group(1)
        if not body.startswith(TAB + TAB):
            indent.append(i)
        if prev is not None and not end.search(prev):
            breaks.append(i - 1)
        prev = body.strip()
    return indent, breaks


def controls():
    must = ["", "[Register(" + chr(34) + "X" + chr(34) + ")]", "public class X"]
    near = ["/// <summary>", "///" + TAB + TAB + "Doc.", "/// </summary>", "[A]", "", "[B(nameof(C))]", "public int P { get; }"]
    cont = ["public static int[] Q =", TAB + "[1, 2];", "public static void M()"]
    ok = undocumented(must, True) == [3] and undocumented(must, False) == []
    ok = ok and undocumented(near, True) == [] and undocumented(near, False) == []
    ok = ok and undocumented(cont, True) == [1, 3]
    doc = ["/// <summary>", "///" + TAB + TAB + "One sentence", "///" + TAB + TAB + "runs on:", "///" + TAB + TAB + "and on.", "///" + TAB + TAB + "Two.", "/// </summary>", "/// One space."]
    ok = ok and sec9(doc, END_STRICT) == ([7], [2, 3])
    ok = ok and sec9(doc, END_COLON) == ([7], [2])
    ok = ok and len(HEX_BARE.findall("<Color x:Key=" + chr(34) + "K" + chr(34) + ">#C8A040</Color>")) == 1
    ok = ok and not HEX_ATTR.search("<Color x:Key=" + chr(34) + "K" + chr(34) + ">#C8A040</Color>")
    ok = ok and bool(HEX_ATTR.search("Color=" + chr(34) + "#C8A040" + chr(34)))
    print("CONTROLS " + ("PASS" if ok else "FAIL"))
    if not ok:
        sys.exit(2)


def main(root):
    controls()
    app = os.path.join(root, "src", "DungeonMaster.App")
    files = []
    for d, dirs, names in os.walk(app):
        dirs[:] = [x for x in dirs if x not in ("bin", "obj")]
        for n in names:
            if n.endswith(".cs"):
                files.append(os.path.join(d, n))
    print("CS_FILES %d" % len(files))
    for walk in (False, True):
        per = {}
        for f in sorted(files):
            u = undocumented(split_lines(open(f, "rb").read()), walk)
            if u:
                per[os.path.relpath(f, app).replace(os.sep, "/")] = u
        print("CENSUS %s %d ACROSS %d" % ("walk" if walk else "nowalk", sum(len(v) for v in per.values()), len(per)))
        for k in sorted(per):
            print("  %s %s" % (k, per[k]))
    win = split_lines(open(os.path.join(app, "Platforms", "Windows", "App.xaml.cs"), "rb").read())
    for name, end in (("strict", END_STRICT), ("colon", END_COLON)):
        indent, breaks = sec9(win, end)
        print("SEC9 %s INDENT %s BREAKS %d %s" % (name, indent, len(breaks), breaks))
    print("SEC9 LINE27 " + win[26].strip())
    view = os.path.join(app, "Views", "DungeonDetailPage")
    for f in (os.path.join(view, "DungeonDetailPage.xaml"), os.path.join(view, "ObjectPaletteView.xaml"),
              os.path.join(view, "ControlsPaletteView.xaml"), os.path.join(view, "SecondaryPaletteView.xaml"),
              os.path.join(app, "Resources", "Theme", "Tokens.xaml")):
        ls = split_lines(open(f, "rb").read())
        bare = [x for x in ls if HEX_BARE.search(x)]
        color = [x for x in bare if HEX_COLOR.search(x)]
        incomment = 0
        inside = False
        for x in ls:
            hit = False
            for m in re.finditer("<!--|-->|#[0-9A-Fa-f]{3,8}", x):
                g = m.group(0)
                if g == "<!--":
                    inside = True
                elif g == "-->":
                    inside = False
                elif inside:
                    hit = True
            if hit and not HEX_COLOR.search(x):
                incomment += 1
        attr = sum(1 for x in ls if HEX_ATTR.search(x))
        print("HEX %s ATTR %d BARE %d COLOR %d NONCOLOR_IN_COMMENT %d" % (os.path.basename(f), attr, len(bare), len(color), incomment))
    opv = split_lines(open(os.path.join(view, "ObjectPaletteView.xaml.cs"), "rb").read())
    for n in (12, 13, 14):
        print("OPV %d %s" % (n, opv[n - 1].strip()))


main(sys.argv[1])
```

## 7. Predicted outputs

| run | output |
| --- | --- |
| at `be80273`, needles N1-N9 (below) | `CONTROLS PASS`; `SHA256 ad9401217f206d4a18c4b03d5fb0c3f13185fb63f43c1cb2901be4b76a7529c7`; `CR 2651 LF 2651 CRLF 2651 LONE_CR 0 LINES 2651`; `MAXLEN 167`; counts as the "before" column |
| after T1, D1-A | `CONTROLS PASS`; `SHA256 a46587d85923d5d48630cf52efefaaa49327d3426180a9bc702506d51e0bf16e`; `CR 2706 LF 2706 CRLF 2706 LONE_CR 0 LINES 2706`; `MAXLEN 227`; counts as "after A" |
| after T1, D1-B | `SHA256 d7d3ed417f40283b6a32c927690a3311ad7c440ce8a57415112830914fcb99be`; `CR 2703 LF 2703 CRLF 2703 LONE_CR 0 LINES 2703`; `MAXLEN 227`; counts as "after B" |
| after T1, D1-C | `SHA256 54e27937008bbc37d1b60802f5d5ba65e0c0b8d5e549cc415b2675126a0c4999`; `CR 2697 LF 2697 CRLF 2697 LONE_CR 0 LINES 2697`; `MAXLEN 227`; counts as "after C" |

| needle | before | after A | after B | after C | why |
| --- | --- | --- | --- | --- | --- |
| N1 `AMENDED 20261203-1933-ui-audit-block-corrections` | 0 | 3 | 3 | 3 | openers of E1, E5, E6 |
| N2 `[corrected from ` | 0 | 3 | 3 | 3 | annotations of E2, E3, E4 |
| N3 `[corrected from 11 across 5` | 0 | 1 | 1 | 1 | E2 |
| N4 `**12 undocumented public sites across 6 files**` | 0 | 1 | 1 | 1 | E2 |
| N5 `` `Platforms/MacCatalyst/AppDelegate.cs` 1 (`:6`) `` | 0 | 2 | 2 | 2 | E2's list and E5's account of it |
| N6 `with the predicate and controls described above` | 1 | 1 | 1 | 1 | replaced by E2, quoted verbatim by E5 |
| N7 `with the other two at` | 0 | 1 | 1 | 1 | E3 |
| N8 `` [corrected from "with the other at **`:12`**" `` | 0 | 1 | 1 | 1 | E3 |
| N9 `because the identical hex` | 1 | 0 | 0 | 0 | E4 removes it |
| N10 `[corrected from "the identical hex predicate"` | 0 | 1 | 1 | 1 | E4 |
| N11 `finds **31** such lines` | 0 | 1 | 1 | 0 | E6, D1-A and D1-B |
| N12 `protected override MauiApp CreateMauiApp()` | 0 | 1 | 0 | 0 | E6, D1-A only |

Anchors, `grep -n '<pattern>' docs/audit/03-app-shell-and-views.md` piped to `cut -d: -f1` (line numbers):

| pattern | before | after A | after B | after C |
| --- | --- | --- | --- | --- |
| `^### UI-003 ` | 171 | 171 | 171 | 171 |
| `^[*][*][[]AMENDED 6b-xvi, 2026-10-07` | 201 | 201 | 201 | 201 |
| `^### UI-024 ` | 1099 | 1099 | 1099 | 1099 |
| `` ^`GenerateDocumentationFile` across `` | 1235 | 1235 | 1235 | 1235 |
| `^[*][*][[]AMENDED 20261203-1933-ui-audit-block-corrections` | (none) | 1278, 1303 | 1278, 1303 | 1278, 1303 |
| `^### UI-025 ` | 1278 | 1326 | 1323 | 1317 |
| `^### UI-026 ` | 1404 | 1452 | 1449 | 1443 |
| `^### UI-032 ` | 2081 | 2131 | 2128 | 2122 |
| `^## Attestation` | 2647 | 2702 | 2699 | 2693 |

## 8. Gate 2 decision D1 -- what the E-A qualification states

- **D1-A (recommended).** Both deviation kinds as measured (indent at `:14`, `:19`, `:20`; 31 sentence breaks
  across all five multi-line elements, with the predicate and its validation) plus the undocumented
  `protected override CreateMauiApp()` at `:27`. Evidence `repo`: section 3.1 item 1; `dotnet-format.md:367`.
  The `:27` note is worded as a fact plus its scope (`protected`, on a `public` class), not as a breach,
  because `:367` says "public".
- **D1-B.** As A without the `:27` note. Evidence `repo`, same. Choose it if a `protected override` is read as
  outside `:367`.
- **D1-C.** Only what the row literally names (`:14`, `:19-20`). Evidence `repo`; it understates the file by
  30 of the 31 breaks and records nothing false, but a reader would take the row's "two deviations" as the
  whole. Included so the gate can choose it without a redraft.

The orchestrator's brief gave the break figure as 29 with a predicate that treats `:` as a sentence end; the
contract freezes 31 (section 3.1 item 1). E6's block states both figures and why they differ.

Not offered, rejected on U1: placing E6's block directly after the listing at `:40`. It is the natural place,
and it would move every later line, falsifying the 11 self-citations of `:201` and the 12 citations of
`:171-266` and `:1235` from `01` and `02` (U1's census), all true at `be80273`.

## 9. Operations and their consumers

C1 declares no code operation. Its parts are an edit specification and two instruments, consumed by `T1` (and
its reviewer) and by the orchestrator:

| op | part | consuming task | how consumed |
| --- | --- | --- | --- |
| O1 | Edits E1-E6 (section 4, E6 per D1) | T1 | applied with `Edit` |
| O2 | `uab_check.py` (section 5) | T1 and its reviewer | recreated in own scratch, run before and after |
| O3 | `uab_measure.py` (section 6) | T1 and its reviewer | recreated in own scratch, run before the first edit |
| O4 | git facts G1-G7 (section 3.2) | orchestrator | re-read with the commands named; tasks have no git |
