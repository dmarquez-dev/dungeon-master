# C2 -- The palette comment and the two register closures (D5, D6, D7)

Session `20261222-0005-final-backlog-rows`, base `62adb4a`. Consumed by T1 (E1) and T2 (E2, E3,
E4). The exact `old_string` and `new_string` of every edit are in `edits.md` beside this file; the
byte-level check is `fbr_check.py` beside it (sha256
`e41ea1e5cb832314c4c339a595155f080e9445e5541cc4a8f8f4f1f62317d2ba`, `selftest` prints
`SELFTEST PASS=14 FAIL=0`). Both were generated from the worktree's base files and the architect's
predicted after-files, and the generator checked that applying the edits to each base file in order
reproduces its after-file byte for byte. All hashes are of working-tree bytes (CRLF), not blobs.

## 1. Rules every edit here keeps

- **U1, tools.** Each edit is one `Edit` call with `edits.md`'s texts. No `Write`, no `sed -i`, no
  script writes these files (`.sir/lessons.md` 2026-09-02 line: `Write` emits LF; `sed -i` rewrites
  CRLF). None of the files holds a lone CR at `62adb4a` (`LONECR=0` on each `EOL` line below), and no
  `new_string` ends in whitespace.
- **U2, nothing existing changes.** `fbr_check.py check <key>` prints `REVERSE ... BASE=yes` only when
  replacing each `new_string` by its `old_string` gives back the base bytes exactly.
- **U3, register spans.** No text added to `docs/audit/00-master-index.md` holds `|` or a backslash
  (`.sir/lessons.md` 2026-11-10 line); `ROW 158 PIPES 11` and `ROW 176 PIPES 11` show that each row
  still has its 11 cell separators. Each register label names the backlog row by its session id
  and subject, never by a backlog line number (same lesson), because Gate 3 deletes those rows.
- **U4, status classification.** A status cell is classified on its leading token after stripping
  `*`, deliberately unchanged before part done before done (`.sir/lessons.md` 2026-10-16 line);
  `fbr_check.py` implements exactly that and its selftest holds the perturbed-cell controls.
- **U5, dates and labels.** Each new block is dated `2026-12-22`, the date in the session id. Each
  figure the text states carries its command and the ref it was read at.

## 2. E1 -- the palette comment (D5, T1)

`src/DungeonMaster.App/Views/DungeonDetailPage/DungeonDetailPage.xaml.cs:1417` reads
`// Main palette: 8px left margin + 216px wide = 224px right edge; 8px gap before secondary.` and
becomes
`// Main palette: 8px left margin + 220px wide (DmWidthPalette) = 228px right edge; 4px gap before secondary.`
Only the comment changes; `:1418-1422` (`palette.Margin = new Thickness(`, `232,`, `0,`, `0,`,
`8);`) do not, so no pixel moves.

The geometry, re-read at `62adb4a` in the worktree:

- `src/DungeonMaster.App/Resources/Theme/Tokens.xaml:726` is
  `<x:Double x:Key="DmWidthPalette">220</x:Double>`, the `WidthRequest` of both views the column
  stacks (`ControlsPaletteView.xaml:34`, `ObjectPaletteView.xaml:12`, by `git grep -n DmWidthPalette`).
- `src/DungeonMaster.App/Views/DungeonDetailPage/DungeonDetailPage.xaml:445` is `Margin="8,0,0,8"`
  on the `VerticalStackLayout` (`:442`) holding `ControlsPalette` and `ObjectPalette`, inside
  `MapOverlay` (`:327`).
- The secondary palette's left offset is the `232,` at `DungeonDetailPage.xaml.cs:1419`.

So the right edge is 8 + 220 = 228 and the gap is 232 - 228 = 4. Hashes (key `palette`): base
`21a0488bc404f722e31ffc6d2042a61f10871548e11499d9502f77ef6e957e3e`, after
`d8df22c6745b5fea8b2463042d27ad27f0acc903c8ed7fd8ce75e414d8cd9644`, `CRLF=2911` both.
`git grep -n '216px\|Main palette:\|224px' 62adb4a -- . ':!.sir'` prints only `:1417`, so no other
tracked file outside `.sir` restates the old figures.

## 3. E2 -- `MASTER-158` closes as DELIBERATELY UNCHANGED (D6, T2)

Anchor: the row at `docs/audit/00-master-index.md:346`
(`grep -n '^. 158 . MASTER-158 '` prints `346:` alone), whose status cell is empty. E2 fills that
cell in `MASTER-178`'s shape (`:366`): the status word, the session id and date, the reason in bold,
the re-measurement with its command, the revisit condition, and the pointer to the AMENDED block.
There is no previous wording to retain. The figures E2 states, measured at `62adb4a`:
`git grep -c BindableProperty 62adb4a -- src/DungeonMaster.App/Controls/DmConfirmPopup src/DungeonMaster.App/Controls/NotebookView`
prints nothing and exits 1; the same command over `src/DungeonMaster.App/Controls` lists 9 files
(`wc -l` on its output).

## 4. E3 -- the `MASTER-176` note (D7, T2)

Anchor: the end of the status cell at `docs/audit/00-master-index.md:364`
(`grep -n '^. 176 . MASTER-176 '` prints `364:` alone), whose last sentence ends
`without consuming the pointer press.`, a string that occurs once in the file. E3 appends one
`**[AMENDED 20261222-0005-final-backlog-rows, 2026-12-22 -- ...]**` note in the shape of the
20261110-1618 note in `MASTER-178`'s cell (an opening bold clause, the body, `No existing wording in
this cell is changed.**]**`). The cell still leads with `**done**`, so it still classifies DONE.
Evidence it cites, read in the worktree at `62adb4a`: `FloorSidebarItem.xaml:106-110` is the
sentence that ends `MAUI 9 removed layout focus deliberately.`, with
`IsTabStop/TabIndex/ITabStopElement are absent` at `:109`; `:257-279` are the two paragraphs from
`THIS IS A Label, AND A Button WAS TRIED HERE AND REVERTED.` to `worded accordingly.` (each line
found with `grep -n` on that text).

## 5. E4 -- the `UIKIT-027` AMENDED block (D6, T2)

Anchor: `docs/audit/04-app-controls-and-theme.md:1728`, the last line of the entry's Suggested
direction (`:1726-1728`); the entry runs from `### UIKIT-027` at `:1695` to the blank line before
`### UIKIT-028` at `:1730`. E4 adds a blank line and a 19-line block after `:1728`, so the block
opens at `:1730` and `### UIKIT-028` moves to `:1750` (`grep -n` on the predicted file). The block
follows the December blocks in this file (`:1500`, the 20261203-1753 block): an opening bold clause
ending in a classification, the body, a closing bold sentence and a plain `]`.

Every figure in it was measured at `62adb4a`, by git from the main checkout and, for T2, by a
non-git second count in the worktree, whose files these tasks do not touch:

| Claim | git form (orchestrator, at `62adb4a`) | worktree form (T2) | Value |
|---|---|---|---|
| neither control mentions `BindableProperty` | `git grep -c BindableProperty 62adb4a -- <the two directories>` | `grep -rl BindableProperty <the two directories>` | no output, exit 1 |
| the search can match | `git grep -c BindableProperty 62adb4a -- src/DungeonMaster.App/Controls`, lines | `grep -rl BindableProperty src/DungeonMaster.App/Controls`, lines | 9 |
| ten controls | `git ls-tree -d --name-only 62adb4a src/DungeonMaster.App/Controls/`, lines | `ls -d src/DungeonMaster.App/Controls/*/`, lines | 10 |
| eight declare | `git grep -c 'BindableProperty[.]Create' 62adb4a -- src/DungeonMaster.App/Controls`, lines | `grep -rl 'BindableProperty[.]Create' src/DungeonMaster.App/Controls`, lines | 8 |
| `DmConfirmPopup`'s constructor | -- | `grep -n 'public DmConfirmPopup(' ...` and `grep -n 'bool isDestructive = false)' ...` | `:30`, `:35` |
| `NotebookView`'s surface | -- | `grep -n` on `SaveRequested;`, `CurrentId =>`, `public NotebookView()`, `Open(NotebookTarget target)`, `public void Close()`, `SyncName(string name)` | `:120`, `:137`, `:143`, `:172`, `:218`, `:239` |

The 9 includes `AreaSidebarItem.xaml`, where `BindableProperty.TryConvert` appears in a comment;
`BindableProperty[.]Create` excludes it, which is why the "eight declare" count uses that pattern.
Re-measuring the other entries that cite these files (`.sir/lessons.md` 2026-09-17 line):
`git grep -c -e DmConfirmPopup -e NotebookView 62adb4a -- docs/audit` lists four files; closing
`UIKIT-027` changes no code, so none of their claims about either control moves, and `MASTER-158`'s
mention at `00-master-index.md:585` (in the list of S5 observations left unscheduled) is history and
stays.

Hashes (key `register`, E2 and E3): base
`10c4b8913ea3300ebb3c3e4fbccf89d264c3f1176ddb917ef80f51db0e91dc2c`, after
`bb32b12888fe0815cbae669d3d48b921054d79688f4407c6b136861226bd2150`, `CRLF=691` both. Key `uikit`
(E4): base `198929934498f8894dce022a196c00fe8cbd8c629f826da9f6f2434f947f08a0`, after
`5aa75a4251beb74300d1cc8a999fe5c6eb3d6747107fbfa3764eb4d2714c628f`, `CRLF=1979` to `CRLF=1999`.

## 6. The rendering guard

`src/DungeonMaster.Tests/Docs/AuditBoldParity/AuditBoldParityTests.cs` scans every AMENDED block
in `docs/audit` for an unpaired bold marker. Measured on an export holding the predicted
after-files (with an empty `.git` file added at its root, which `RepoPaths` needs):
`dotnet test <export>/src/DungeonMaster.Tests/DungeonMaster.Tests.csproj --no-build --filter FullyQualifiedName~AuditBoldParity`
printed `Passed!  - Failed:     0, Passed:    10`. Must-fail: with the one occurrence of
`Classification: CONFIRMED.** This session` in E4's block (after-file `:1732`) changed to
`Classification: CONFIRMED. This session` (two asterisks removed, nothing else), the same command
printed `Failed!  - Failed:     1, Passed:     9`, naming `04-app-controls-and-theme.md:1730`. E2
and E3 sit inside table cells, which do not start a line with `**[`, so the scanner does not read
them as blocks; their bold pairs are fixed by the after-hash.
