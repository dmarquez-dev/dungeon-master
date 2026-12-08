# C3 -- the dated note on app-core-presentation.cs

Consumer: `T3`. Backlog row answered (by session and subject, lessons.md:33): 20261203-2349-record-correction-notes,
a dated same-line note recording that the "TWO keep naming them" sentence no longer describes the App layer.

## 1. File and placement

`.dir-sdlc/sessions/2026-08-26-settle-the-app-boundaries/contracts/app-core-presentation.cs`, at `e637d34`: 14213
bytes, sha256 `318dd0f2748c7f1a8c85e58e2bbe5349eb97cea492aa9ab4cfeeb9ca12478549` (the same bytes the
20261203-2349-record-correction-notes session predicted for its result), CR 232 / LF 232 / CRLF 232 / lone CR 0,
232 lines, no BOM, ends with CRLF, `grep -c 'note by'` prints 1.

The paragraph is `:35-39`; the sentence the note is about is `:36-38` ("TWO keep naming them ... the place to
map."). Line 39 already ends with the 20261203-2349-record-correction-notes note, whose last character is `]`.
**The new note goes on line 39**, appended after that `]`, separated by one space: the row asks for a same-line
note at the end of the paragraph, the previous note set that precedent on this line, and appending keeps the file
at 232 lines, so `:60` (cited by `.dir-sdlc/sessions/2026-09-14-pluralise-entity-namespaces/log.md:15`) and every
other line stay where they are.

## 2. The note, exact text

The following ASCII text (666 characters, one line, beginning with a space, no tab, backslash or `|`) is
inserted immediately before the CRLF that ends line 39:

```text
 [note by 20261208-1755-audit-record-sweep, 2026-12-08: the sentence at :36-38 beginning "TWO keep naming them" no longer describes the App layer. At e637d34, git grep -n -F "DungeonDetailPresentationMapper." e637d34 -- src/DungeonMaster.App prints three lines, all in FloorListViewModel.cs: a comment at :55 and the only two production calls, at :61 and :112; and git grep -n -w -e DungeonDetailDto e637d34 -- src/DungeonMaster.App prints five lines, in DungeonDetailViewModel.cs (:90, :251, :281), DungeonHeaderViewModel.cs (:50) and FloorListViewModel.cs (:42), so three view models name DungeonDetailDto, one of them maps it, and DungeonDetailPage does neither.]
```

The ref is `e637d34`, the session base, and not `87788bc` as the backlog row wrote: the facts were re-measured at
the base this session's tasks start from, and `src` is not changed by this session, so they hold at its tip too.
Measured by the architect at `e637d34` with the two commands the note quotes (output: `FloorListViewModel.cs:55`,
`:61`, `:112`; and `DungeonDetailViewModel.cs:90`, `:251`, `:281`, `DungeonHeaderViewModel.cs:50`,
`FloorListViewModel.cs:42`).

## 3. Result

sha256 after the write: `063b6f0e51248ca0629af3153d109a69b2314b25e07f4b8f6733a1cf47ef6c4c`; 14879 bytes; CR 232 /
LF 232 / CRLF 232 / lone CR 0; 232 lines; `grep -o 'note by' <file> | wc -l` prints 2 (`grep -c 'note by'` still prints 1, since both notes are on line 39; amended A1, E2). The predicted sha256 is the operational
definition of "written exactly": a byte-level patch by a script in the task's scratch (lessons.md:20, :21, :68),
never `Edit`, `Write` or `sed -i` on this file. Every byte before the insertion point and every byte from the
CRLF ending line 39 onward is identical to the base.
