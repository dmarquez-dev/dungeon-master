# UI audit block corrections

Goal: clear four `.sir/backlog.md` rows in "Corrections to the audit record" by correcting `docs/audit/03-app-shell-and-views.md`, then remove those four rows from the backlog at Gate 3.

## Context

Each row was re-measured at the ref its claim was written against. The UI-024, UI-026 and UI-032 blocks were written at `41198bd`, the 6b-xix commit that `git log -S` names for all three phrases. The listing was written at the audit base `45495c1`, and `App.xaml.cs` is unchanged from then to `be80273`.

- 2026-08-17-code-quality-audit: the read-and-sound listing for `Platforms/Windows/App.xaml.cs` (`:38-40`) needs qualifying. The row says "two" section 9 deviations. Measured at `be80273`, there are three kinds:
  - description indentation is one space at `:14`, `:19` and `:20`;
  - 31 lines break a sentence across `///` lines, in all five multi-line doc elements;
  - `protected override CreateMauiApp()` at `:27` is undocumented.
- 2026-10-12-ui-layer-batch: UI-024's census says 11 across 5 files. It is 12 across 6 at `41198bd`, because the predicate never looked above an attribute. The missed site is `AppDelegate.cs:6`.
- 2026-10-12-ui-layer-batch: UI-032 calls its control "the identical hex predicate". The 87 on `Tokens.xaml` comes from the bare form `#[0-9A-Fa-f]{3,8}`. The printed attribute half returns 0 there.
- 2026-10-12-ui-layer-batch: UI-026 says "the other at `:12`". There are two remaining field lines, `:12` (`_categoryOrder`) and `:13`. Line `:13` opens the wrapped `_categories` declaration; the row calls it "the continuation", which is `:14`.

The exact text of every edit, the measured facts, and the two check instruments are frozen in `contracts/C1-ui-block-edits.md`.

## Definition of done

- [ ] DoD1. The `App.xaml.cs` listing carries an inline pointer. A dated AMENDED block after UI-024 states the file's section 9 deviations: the indentation, the 31 sentence breaks, and the undocumented `:27` (D1 = A at Gate 2).
- [ ] DoD2. UI-024's 6b-xix census reads **12 undocumented public sites across 6 files**, with `AppDelegate.cs:6` listed and a `[corrected from 11 across 5 ...]` annotation. A dated block explains the walking predicate, with a must-match on `AppDelegate.cs:6` and a near-miss on `CreateDungeonViewModel.cs:21`.
- [ ] DoD3. UI-032's 6b-xix block prints the bare hex predicate as its control, with a `[corrected from "the identical hex predicate" ...]` annotation.
- [ ] DoD4. UI-026's 6b-xix block names both remaining field lines, `:12` and `:13`, and describes `:13` as the opener of the wrapped `_categories` declaration.
- [ ] DoD5. The file stays all-CRLF with 0 lone CR, and no line at or above `:1276` moves. Outside `.sir/`, the session changes only `docs/audit/03-app-shell-and-views.md`.
- [ ] DoD6. The four backlog rows are removed from `.sir/backlog.md` at Gate 3, and nothing else in that file changes except Gate 3's own carries.

## Scope

T1 applies edits E1 to E6 from C1 section 4 to `docs/audit/03-app-shell-and-views.md`, with E6 in the option Gate 2 selects for D1. The orchestrator re-reads the git facts G1 to G7 (C1 section 3.2), checks the changed-path list, and removes the backlog rows at Gate 3.

### Not in scope

- The other seven rows of "Corrections to the audit record" (`docs/TODO.md` item 5, UIKIT-022, XCUT-002, INFRA-020, the stale `00-master-index.md:NNN` sweep, the `IUnitOfWorkFactory` register entry, and the `AMENDED 6b-xv` figure).
- Population (2) in `.dir-sdlc/backlog.md`, which carries the same 11. That is the archived backlog, left as written.
- Fixing the deviations or documenting the sites. That is source work, and this session changes no source file.
- `00-master-index.md:307`'s stale `:1393` citation into UI-025, which is already false at `be80273`. UI-025's own block records it.

## Assumptions

| Question | Answer | Rung | Evidence |
|---|---|---|---|
| Which ref does each correction measure at? | `41198bd` for the three 6b-xix blocks, the commit that wrote them. `be80273` for `App.xaml.cs`, unchanged since `45495c1`. | 1 | `git log --format=%h -S'<phrase>' -- docs/audit/03-app-shell-and-views.md` prints `41198bd` for all three phrases; `git diff --stat 45495c1 be80273 -- <App.xaml.cs>` prints nothing, and `git cat-file -e 45495c1:<path>` succeeds |
| Where do the new blocks go? | After UI-024's 6b-xix block (`:1276`). A one-line pointer is appended inline at `:40`, and E2 rewraps into the same 12 lines, so no line at or above `:1276` moves. | 1 | 15 true citations into the file from `01` (`:171-266`, six) and `02` (`:1235`, six), plus `00`'s and the backlog's: `git grep -noE '03-app-shell-and-views[.]md:[0-9]+(-[0-9]+)?' be80273 -- docs src .sir/backlog.md`. The file also cites its own `:201` 11 times. The four-digit citations after `:1276` name code files, or are already stale (C1 U1) |
| Is a 227-character line at `:40` acceptable? | Yes. The pointer needs the session's name and cannot add a line. The file already holds 26 lines over 110 characters, the longest 167. | 1 | C1 U3; `uab_check.py` prints `MAXLEN 167` at `be80273` |
| What counts as a sentence break? | A `///` description line not ending in `.`, `!` or `?`, followed by another description line. A colon is not a sentence end (section 9 `:371`), so the count is 31 and not 29. | 1 | `dotnet-format.md:371`, `:373`; my strict re-run of `measure/sec9.py` printed 31 pairs; the architect's count by eye over `cat -A` printed 31 |
| Is the census at `41198bd` the block's own instrument? | Yes. Without the walk it reproduces the block's 11-across-5 list exactly, and with the walk it gives 12 across 6. | 1 | `measure/census.py <repo> 41198bd nowalk` and `walk`, over `git ls-tree` `.cs` files under `src/DungeonMaster.App` |
| What form do the corrections take? | In-place figure fixes with `[corrected from <old> by 20261203-1933-ui-audit-block-corrections, 2026-12-03]` (E2, E3, E4). Dated AMENDED blocks where explanation is needed (E5, E6). | 1 | `sir-core`'s rule on a figure in a closed record; the block forms at `:201` and `:411` |
| Which agent applies the edits? | `sir-architect`, domain `architecture`, as the last two audit-record sessions did. | 1 | `.sir/sessions/20261203-1753-register-record-corrections/manifest.json` |
| How is "applied exactly" checked? | By the sha256 of the whole file after the edits. The orchestrator applied the contract's own fenced texts to the base bytes and reproduced all three option hashes. | 1 | C1 sections 1 and 7 |

## Contracts

- [`contracts/C1-ui-block-edits.md`](contracts/C1-ui-block-edits.md): every edit's exact text, the measured facts, the `uab_check.py` and `uab_measure.py` instruments, and the predicted hashes.

## Open questions

None. Gate 2 settled D1 as A: E6's block records both deviation kinds, the indentation at `:14`, `:19` and `:20` and the 31 sentence breaks, plus the undocumented `protected override CreateMauiApp()` at `:27`. The draft criteria were already written to A, so no criterion changed.
