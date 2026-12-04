# xaml-tabs-and-lone-cr

Clear the two encoding rows left in `.sir/backlog.md`'s Build section: convert the 27 tracked `.xaml` files under `src` to tab indentation (row `.sir/backlog.md:47`, 20261112-0153-floor-name-tooltip), and repair the 8 lone CR bytes in `.dir-sdlc/backlog.md` (row `.sir/backlog.md:29`, 2026-09-16-core-domain-invariants). Both rows are removed at Gate 3.

## Context

- Base: `main` at `eacfa74` (preflight fast-forwarded; `head` eacfa7435433cc0e1187591dd329d6fd2e1a2423). Line numbers below are as read in the main checkout at that commit.
- PR mode · gh ready. No CLAUDE.md or auto-memory override lines (preflight `claudeMd: []`, `memory: []`).
- XAML population: `git ls-files 'src/*.xaml' | wc -l` prints 27. A first-byte census of every non-blank line (scratch `census.py`, control `"  a\n\tb\nc\n"` prints 1 space-led and 1 tab-led) prints 27 files space-led, 0 mixed, 3951 space-led lines, 0 tab-led lines.
- `.editorconfig:38-39` reads `[*.xaml]` / `indent_style = tab` (Grep tool, at `eacfa74`). No `indent_size` is set in that section; the `[*]` section at `:4-5` sets `indent_style = tab`, `indent_size = 4`.
- Indent widths (scratch `widths.py`, counting leading spaces on non-blank lines): every indented line is 4 or more spaces wide, and 1195 lines have a width that is not a multiple of 4, spread across 24 of the 27 files (most in `Resources/Theme/Tokens.xaml` 338, `Views/DungeonDetailPage/DungeonDetailPage.xaml` 270, `Controls/FloorSidebarItem/FloorSidebarItem.xaml` 146). These are attribute runs aligned under an element name, as `src/DungeonMaster.App/Views/DungeonListPage/DungeonListPage.xaml:14-16` does (`<Grid RowDefinitions=...` then two lines aligned under it), and XML comment continuation lines.
- No tracked `.xaml` under `src` contains `xml:space` (scratch `lonecr.py`). Not yet measured: multi-line attribute values or element text content whose leading whitespace could reach a rendered string. The spec phase measures this.
- `dm-conventions` has no XAML formatting rule (a Grep for `xaml` over `C:\Users\dmarq\Development\Repos\dm-conventions`, case-insensitive, matches nothing).
- `.dir-sdlc/backlog.md`: CR 533, LF 525, CRLF 525, so 8 lone CR (scratch `census.py`, which counts `b.count`; the fixture `a\r\nb\rc\n` prints CR 2, LF 2, CRLF 1, lone 1). All 8 sit in `\r\r\n` sequences, one per line on lines 257-264 (scratch `lonecr.py`, which counts lines by LF). `.sir/backlog.md` holds 0 lone CR (CR 48, LF 48, CRLF 48).
- Lessons that bind this work: lessons.md:20 (Write emits LF and Edit normalises embedded lone CR, so neither touches these files), :21 (prove every byte outside the edit identical to the pre-change copy, with a control that fires on one disturbed byte), :16 (the line-ending instruments), :29 and :42 (App build locks, and lock-file churn after a build), :63 (`.editorconfig` line-ending behaviour on this machine).

## Decisions

- Track: Standard (Gate 1, approved).
- Branch: `chore/xaml-tabs-and-lone-cr` (`branchType` `chore`).
- E1 (reason `ambiguous`, raised and answered at Gate 1): how the 1195 alignment-indented XAML lines convert. Options offered: (1) a tab for each whole 4-space level, the 1-3-space remainder kept as alignment spaces; (2) reflow each aligned attribute run into the one-attribute-per-line form (as `DungeonListPage.xaml:20-26` does); (3) round each alignment indent down to whole tabs. Answer: option 1, tabs for each whole 4-space level, with the 1-3-space remainder kept as alignment spaces. So a line of leading width `n` becomes `n // 4` tabs followed by `n % 4` spaces, and nothing after the leading whitespace changes. The spec phase must write E1 into `state.json`'s `escalations` with this answer.
- Lone-CR repair: delete each of the 8 lone CR bytes, so each `\r\r\n` becomes `\r\n`. No other byte of `.dir-sdlc/backlog.md` changes. Proof: a byte comparison with the base, plus a census that prints CR 525, CRLF 525, lone 0.
- Write method: byte-level by script for every file this session changes, never `Write` or `Edit` (lessons.md:20-21). Each XAML file keeps its CRLF terminators and its BOM. Only leading whitespace changes, proven by comparing every line against the base with leading whitespace stripped.
- Checks the row names: the first-byte count prints 0 space-led lines for every `.xaml` file under `src` outside `obj` and `bin`, and the solution builds with 0 warnings. Default added at Gate 1: the three test suites pass at their base counts.
- Human checks: none planned. Gate 2 adds a visual pass only if the spec census finds leading whitespace inside a rendered string.
- Dispatch defaults (Gate 1, not rejected): one implementation task; implementer and reviewer on opus; sir-git on haiku.
- Gate 3 removes both backlog rows, `.sir/backlog.md:47` and `:29` as numbered at `eacfa74`.
