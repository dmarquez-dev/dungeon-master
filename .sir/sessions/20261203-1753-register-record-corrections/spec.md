# Register record corrections

Goal: clear five `.sir/backlog.md` rows in "Corrections to the audit record" by correcting the audit register `docs/audit/00-master-index.md` and one figure in `docs/audit/04-app-controls-and-theme.md`, then remove those five rows from the backlog at Gate 3.

## Context

The register still carries five recorded defects, each re-measured at the session base `5b24c57`:

- The Session 6 Progress row (`:58`) lists five 6b-ii commits. It is missing `e55eb85` and the merge `7684c5e` (backlog row 2026-09-08-fixtures-and-de-duplication).
- The `## Source documents` table (`:173-183`, total 167) has no caption. The register holds 181 rows (2026-10-09-core-layer-batch).
- MASTER-047's cell cites `:623` for the MASTER-164 no-commit-hash sentence, which now sits at `:625`. Separately, 04's "all 58 `.cs` files" is a 6b-xviii base figure (2026-10-09-uikit-layer-batch).
- MASTER-051's cell carries 13 unescaped pipes, where every other row carries 11 (2026-10-16-infra-layer-batch).
- MASTER-171's narrative (`:398`) gives the bare `grep -rn "RotationDirection" src/` result as 6 lines in 3 files. That holds only in an unbuilt tree (20261110-1618-audit-record-corrections).

The Gate 1 extension adds MASTER-051's live `:623` pointer to the same sentence. The exact text of every edit, every figure and its command, and the check instrument are frozen in `contracts/C1-register-edits.md`.

## Definition of done

- [ ] D1. The Session 6 Progress row (`00-master-index.md:58`) lists `e55eb85` among 6b-ii's commits, lists the records commit `d40d1b1` as `artifacts` (Gate 2), and names the merge `7684c5e`.
- [ ] D2. The Source documents table carries a dated caption. The caption says the per-document totals are the intake census (167 source records reconciling to 158 entries, `:687`) and not current figures, and that the register holds 181 rows.
- [ ] D3. MASTER-047's cell, and MASTER-107's (`:295`, added at Gate 2), cite `:625` for the MASTER-164 sentence.
- [ ] D4. MASTER-051's live MASTER-164 citation reads `:625`, and its historical "An earlier draft of this cell cited `:623` as" is unchanged.
- [ ] D5. MASTER-051 carries 11 unescaped pipes, so all 181 register rows carry 11 (`rrc_check.py` prints `ROWS 181 PIPES 11:181`).
- [ ] D6. MASTER-171's narrative carries a dated AMENDED note with two results: the source-only instrument's 6 lines in 3 files, and the bare command's 46 lines, 40 of them binary, on a built tree.
- [ ] D7. 04's "all 58 `.cs` files" carries a dated AMENDED block. It names the population and the figures 58, 62 and 75 with their refs, and the original wording stays in place.
- [ ] D8. No line of `00-master-index.md` moves (691 lines before and after). Both files stay all-CRLF with 0 lone CR.
- [ ] D9. Outside `.sir/`, the session changes only the two audit files: `git diff --name-only 5b24c57 HEAD -- docs src` in the worktree prints exactly those two paths.
- [ ] D10. The five backlog rows are removed from `.sir/backlog.md` at Gate 3, and nothing else in that file changes except Gate 3's own carries.

## Scope

T1 applies edits E1 to E5 (with E3c, and E1's E1-ALT text, selected at Gate 2) to `docs/audit/00-master-index.md`. T2 applies edit E6 to `docs/audit/04-app-controls-and-theme.md`. Both apply the edits exactly as C1 gives them. The orchestrator re-reads the git-history facts (C1 section 3, items 1, 7 and 8) and removes the backlog rows at Gate 3.

### Not in scope

- The other rows of "Corrections to the audit record". That includes the sweep of stale `00-master-index.md:NNN` citations across `docs/audit` and `.dir-sdlc/sessions`, which this session's U1 makes easier by moving no register line.
- The stale path and line numbers inside MASTER-171's narrative (`RotateDirection.cs:3`, `:8`, `:14`, `:15`, `:139`, `:150`). They stay as 6b-iii's record. E5's note states the current ones beside them.
- Re-measuring 04's "**14** public members" figure. E6 says it was counted over the 58 files and is not re-measured.

## Assumptions

| Question | Answer | Rung | Evidence |
|---|---|---|---|
| Should the caption add lines to the register? | No. Blank line 172 becomes `## Source documents` and line 173 becomes the caption, so no register line moves (U1). | 1 | 56 line-number citations into the register: `grep -rnoE "00-master-index[.]md:[0-9]+" docs/audit \| wc -l` at `5b24c57`; the register also cites itself (`:239`, `:299`, `:625`, `:687`) |
| Does `## Source documents` still render as a heading with no blank line above it? | Yes. An ATX heading can interrupt a paragraph. | 4 | CommonMark Spec 0.31.2 section 4.2, cited from memory, not fetched |
| What form does the MASTER-171 note take? | An inline AMENDED block at the end of line 398, in the register's cell form, so no line moves. | 1 | Cell form at `00-master-index.md:269`; the own-paragraph narrative form at `:676` would add lines |
| Which match is the MASTER-164 sentence? | `:625`, the only full-sentence match inside the MASTER-164 narrative (`:609-627`). It sat at `:623` at the 6b-xiii merge `65542c6`. | 1 | `grep -n '^- [*][*].MASTER-16[3-5].'` prints `:604`, `:609`, `:628`; C1 section 3, item 1 |
| Are both of MASTER-051's `:623` tokens citations? | No. One is a live pointer (fixed by E3b). The other records what an earlier draft cited, and stays. | 1 | `00-master-index.md:239`; C1 section 3, item 2 |
| What population did "all 58 `.cs` files" count? | The tracked `.cs` files under `src/DungeonMaster.App`: 58 at `57b7eba`, 62 at `f18681b`, 75 at `5b24c57`. | 1 | `git ls-tree -r --name-only <ref> -- src/DungeonMaster.App \| grep -c '[.]cs$'`; `.dir-sdlc/sessions/2026-10-09-uikit-layer-batch/reviews/T9.md:68` names 58 as the `57b7eba` count |
| Edit 04's 58 in place, or add an AMENDED block? | An AMENDED block with the classification DRIFT. The 58 was true of the tree its session measured. | 1 | 04's own AMENDED blocks, `04-app-controls-and-theme.md:237`, `:1366` |
| Does `\|` inside a backtick span in a table cell render as a pipe? | Yes. The register already does this at MASTER-114. | 1 | `00-master-index.md:302` holds `grep -icE "warning\|error"` |
| Which agent applies the edits? | `sir-architect`, domain `architecture`, as the earlier audit-record session did. | 1 | `.sir/sessions/20261110-1618-audit-record-corrections/manifest.json` |
| Can T1 and T2 run at once? | Yes. Neither task builds, tests or injects, and they own disjoint files. The worktree stays built, because T1's re-measurement reads `bin` and `obj`. | 1 | `manifest.json` criteria; worktree built at session setup (`state.json` verification) |
| How is "applied exactly" checked? | By the sha256 of each whole file after the edits. The orchestrator applied the contract's own fenced text to the base bytes and got these hashes, with a control that reproduces the architect's independent value. | 1 | C1 sections 1 and 7 |

## Contracts

- [`contracts/C1-register-edits.md`](contracts/C1-register-edits.md): every edit's exact text, the measured facts, the AMENDED forms, the `rrc_check.py` instrument, and the predicted hashes.

## Open questions

None. Gate 2 settled both decisions. E3c is in, so T1 also corrects MASTER-107's `:623` at `:295`. E1-ALT is in, so E1 also lists the records commit `d40d1b1` as `artifacts`.
