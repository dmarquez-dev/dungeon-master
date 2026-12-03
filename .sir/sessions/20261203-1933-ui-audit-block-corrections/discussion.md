# ui-audit-block-corrections

Clear the four rows of `.sir/backlog.md`'s "Corrections to the audit record" section whose correction lands in `docs/audit/03-app-shell-and-views.md`, by correcting that file and removing the four rows at Gate 3.

## Context

The user asked for the next batch of backlog items. The previous session, `20261203-1753-register-record-corrections`, cleared five rows of the same section, all in `00-master-index.md` and `04-app-controls-and-theme.md`. Preflight passed at `be80273` on `main`: `gh` ready, no `CLAUDE.md` or auto-memory override lines.

The four rows, as numbered in `.sir/backlog.md` at `be80273`:

- `:39` (2026-08-17-code-quality-audit): qualify the read-and-sound listing for `Platforms/Windows/App.xaml.cs` to note its two `dotnet-format.md` section 9 doc-comment deviations. The listing is at `docs/audit/03-app-shell-and-views.md:38` at `be80273` (Grep for `Platforms/Windows/App\.xaml\.cs`).
- `:44` (2026-10-12-ui-layer-batch): correct the post-change undocumented-public-site census in the `AMENDED 6b-xix` block on `UI-024` from 11 to 12 across 6 files (the missed site `AppDelegate.cs:6`), and fix the predicate to walk above an attribute run before testing for `///`. `### UI-024` is at `:1099`, its 6b-xix block opens at `:1133`, and `:1193` reads "11 undocumented public sites across 5" at `be80273` (the row says "6 files"; the block's own figure is 5, so the correction is 11 to 12 and 5 to 6 if the missed site is in a sixth file -- to be measured at spec).
- `:45` (2026-10-12-ui-layer-batch): fix the `AMENDED 6b-xix` block on `UI-032`, which calls its control the "identical" hex predicate when the 87 on `Tokens.xaml` comes from the bare form, by printing the predicate that actually produced the control. `### UI-032` is at `:2081`, its block at `:2119`, and "identical" occurs at `:2195`.
- `:46` (2026-10-12-ui-layer-batch): correct "with the other at `:12`" in the `AMENDED 6b-xix` block on `UI-026` to name both remaining fields at `:12` and `:13`. `### UI-026` is at `:1404`; the phrase is at `:1475`.

Line numbers above came from `git grep -n` on `docs/audit/03-app-shell-and-views.md` at `be80273` and the Grep tool on the same file in the main checkout, which is clean at that commit.

Rows of the same section not taken, by `.sir/backlog.md` line: `:36` (`docs/TODO.md` item 5), `:37` (UIKIT-022 census in `04`), `:38` (XCUT-002 in `06`), `:40` (INFRA-020 in `02`), `:41` (stale `00-master-index.md:NNN` sweep across `docs/audit/` and `.dir-sdlc/sessions/`), `:42` (new register entry in `00`), `:43` (`AMENDED 6b-xv` figure, in `01-domain-application.md` per `git grep` at `be80273`).

## Decisions

- Track: Standard, because the result is four independent, individually checkable corrections, two of which (`:44`, `:45`) need a measurement re-run at the base before their text can be written.
- Scope: `docs/audit/03-app-shell-and-views.md` only, plus removal of the four rows from `.sir/backlog.md` at Gate 3. No source file changes.
- Every row is re-measured at the spec phase's base before its correction is written; a row found false or already fixed is reported at Gate 2, not implemented as written.
- Corrections take the form the audit already uses for a closed session's record: a dated AMENDED note naming this session, or an in-place fix with `[corrected from <old> by 20261203-1933-ui-audit-block-corrections, 2026-12-03]`, per `sir-core`'s rule on figures in a closed record; the spec phase picks per row.
- Branch: `docs/ui-audit-block-corrections`, PR mode, merge commit.
