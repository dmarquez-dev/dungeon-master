# App summary docs and MapEditorState provenance

Goal: every `<summary>` in the tracked `src/DungeonMaster.App` C# files is in dotnet-format section 9 form, `ObjectPackRegistry.LoadPackAsync`'s declaration is wrapped per section 3, and `MapEditorState` records its old-field-to-new-property provenance in its own doc comments.

## Context

- Base `main` at `14c8570`. The session closes two `.sir/backlog.md` rows: 20261208-2034-app-param-docs (summary form plus the `LoadPackAsync` wrap) and 2026-08-27-give-the-editor-a-seam (MapEditorState provenance).
- `contracts/summary_shape.py census C:/dm-wt/20261209-1756-app-summary-docs/src/DungeonMaster.App` at `14c8570` prints `TOTAL FILES=79 SUMMARIES=460 SUMBLOCKS=315 NOTFORM=145 FILESNOTFORM=41 MIDSENT=23 XMLBAD=0`. Its 79 files are the same set `git ls-files -- 'src/DungeonMaster.App/*.cs'` lists, checked by `diff` with a must-differ control.
- All 145 non-form elements are already multi-line. They fail because a sentence wraps at a width, because the text uses one space where two tabs belong, or because a `<para>` sits inside the summary (4 elements). Every sentence already ends in a period, so the work is re-breaking lines, not rewriting text.
- The mapping's only home today is the frozen contract `.dir-sdlc/sessions/2026-08-27-give-the-editor-a-seam/contracts/app-core-editor.cs`, lines 325-387, which holds 18 `Was ...` notes. Shipping source never cites a session path (`.sir/lessons.md` line 26).

## Definition of done

1. Over `src/DungeonMaster.App`, the backlog row's count is 0: `summary_shape.py census` prints NOTFORM=0, and `summary_shape.py selftest` passes, including the row's two controls.
2. No non-`///` line changes in any touched file, apart from the wrapped `LoadPackAsync` declaration.
3. `dotnet build src/DungeonMaster.sln` prints 0 Warning(s) and 0 Error(s).
4. Every test suite passes with unchanged totals: 238, 1065 and 150.
5. MapEditorState's doc comments carry the 18 mapping sentences of C1 section 3, and no comment cites a `.sir/` or `.dir-sdlc/` path or the contract's name.
6. The two backlog rows above are removed from `.sir/backlog.md` at Gate 3.

## Scope

- T1 to T5 re-break the 145 elements to the targets in C2, across 42 App files. T1 also wraps `LoadPackAsync`, per C1 section 2.
- T6 adds the mapping sentences to `src/DungeonMaster.App.Core/Editor/MapEditorState.cs`, per C1 section 3.
- T7 verifies the tip: the census, the documentation build, the solution build and the tests.

### Not in scope

- App.Core's other comments, including MapEditorState's 13 non-form summaries. Backlog row 43 covers `src/DungeonMaster.App` only (Gate 1).
- Every other non-`///` line, including the two multi-argument calls in `LoadPackAsync`'s body. CODE/CODEX per file (T1 to T6) and T7's 79-file listing check this.
- Any behaviour change, and human checks.
- Deferred to `.sir/backlog.md` at Gate 3 (Gate 2 D2): the 23 App summary lines holding two sentences that the row's regex counts as in form (`summary_shape.py census` MIDSENT=23 at `14c8570`). Each task pins MIDSENT unchanged.
- Deferred to `.sir/backlog.md` at Gate 3 (Gate 2 D4): wrapping the two multi-argument calls in `LoadPackAsync`'s body, `ObjectPackRegistry.cs:32` and `:60` at `14c8570`. T1's CODEX criterion pins the body unchanged.

## Assumptions

| Question | Answer | Rung | Evidence |
|---|---|---|---|
| What is the section 9 form here? | R1 to R8 of C1 section 1 | discipline | `disciplines/backend.md` lines 413-457 |
| Is there a line-length limit? | No. A long sentence stays on one line. | discipline, repo | backend.md and `.editorconfig` set none (grep exit 1, control 2); the 20261208-2034 precedent |
| What is a sentence boundary? | A period, then whitespace, then `[A-Z0-9<("]` | judgment | Checked by hand. The one lowercase case is `e.g.` in DmDivider. |
| Where does a `<para>` inside a summary go? | Into a new `<remarks>` after `</summary>` | repo | The form at `Behaviors/DispatcherLongPressTimer.cs:11-26`. Gate 2 D1. |
| Where does the mapping go? | One sentence in each member's `<remarks>` | repo | The frozen contract puts one note on each member. Gate 2 D3. |
| How is `DungeonDetailPage` written? | `<c>`, not `<see cref>` | repo | App.Core references Domain and Application only (`DungeonMaster.App.Core.csproj` lines 8-9) |
| Is "former" accurate? | Yes | repo | All 18 names grep to 0 in `DungeonDetailPage.xaml.cs`. The control `_viewModel` prints 112. |
| Can the toolchain build concurrently? | No. T1 to T6 run no build. T7 alone builds, last. | repo | One worktree shares one set of `bin/` and `obj/` |
| Is any defect injected into the shared tree? | No. Every must-fail control runs on a scratch copy. | contract | C1 section 7 |

## Contracts

- `contracts/C1-summary-form.md`: section 1 rules R1 to R8, section 2 the wrap, section 3 the mapping, section 4 the instruments, section 5 per-task figures, section 6 the predicted 79-file census, section 7 schedule facts.
- `contracts/C2-targets.md`: the base and target lines of all 145 elements, by task.
- `contracts/summary_shape.py` (modes census, shape and selftest; 29 fixtures) and `contracts/doc_diag.py`.

## Open questions

None. Gate 2 settled D1 (move each `<para>` into a new `<remarks>`), D2 (defer MIDSENT), D3 (one sentence in each member's `<remarks>`), D4 (defer the call-site wraps) and D5 (C1 section 1's opening reworded: R1 alone binds T6's added lines). Each answer took the recommended option.
