# Audit record amendments

Goal: close five documentation-only `.sir/backlog.md` rows by correcting `docs/TODO.md` and five files under `docs/audit/`, then remove those five rows from the backlog at Gate 3.

## Context

Each row was re-measured at `3c61c63` (main, after PR #29) and still holds there. The rows are named here by session and subject, never by backlog line number.

- **R-A** (2026-08-24-async-disposal-and-threading-discipline): `docs/TODO.md:161` still says `AppDbContext` "is registered with `AddDbContext`". Production registers `AddDbContextFactory<AppDbContext>` (`InfrastructureServiceCollectionExtensions.cs:30`). Each of the notebook handler's three write paths takes a new context from `IUnitOfWorkFactory.CreateAsync` and disposes it, so the sentence's "same `DbContext`" conclusion is false.
- **R-B** (2026-08-17-code-quality-audit): `XCUT-002` has no AMENDED block saying its "I believe it cannot" is superseded. `App.csproj:9` lists `net10.0` first, `App.UnitTests.csproj:32` references the App, and `MASTER-026` is done.
- **R-C** (2026-08-17-code-quality-audit): `INFRA-020` says `7a4bb2d` "replaced the six migrations". The commit's own message says nine. The tree supports six: the parent holds six migration identifiers and `7a4bb2d` leaves one.
- **R-D** (2026-09-30-canvaspoint-finiteness-guard): the source of "all six production writes" at `01-domain-application.md:1037` was found at `.dir-sdlc/sessions/2026-09-30-canvaspoint-finiteness-guard/reviews/T2.md:53-69`. Neither record writes out the census command.
- **R-E** (20261110-1857-tests-audit-corrections): seven Infrastructure `DependencyInjection.cs` citations outside `05` and `06` predate the rename `69e3c14`. They are `00:33`, `02:7`, `:41`, `:1011`, `:1107`, `:1149` and `03:89`. All 50 hits of `DependencyInjection` in `docs/audit` are classified in C1 section 4.

The exact text of every edit, the measured facts and the two instruments are frozen in `contracts/C1-audit-record-amendments.md`.

## Definition of done

- [ ] DoD1. `docs/TODO.md` item 5 states the `AddDbContextFactory` registration and the per-write context, and carries a `[corrected by ...]` note (C1 E1).
- [ ] DoD2. `XCUT-002` carries a dated AMENDED block between its heading and `XCUT-003`'s. The row's own check, `grep -n -e '^### XCUT-00[23]' -e AMENDED` on the file, prints this session's opener between the two headings (C1 E11).
- [ ] DoD3. `INFRA-020` carries an in-place clause recording the commit message's "nine" against the six the tree supports, with no word of the original removed (C1 E9).
- [ ] DoD4. The AMENDED 6b-xv figure in `01-domain-application.md` names its source record and says the census command is not written out (C1 E3).
- [ ] DoD5. Each of the seven Infrastructure citations records the rename to `InfrastructureServiceCollectionExtensions.cs` (C1 E2, E4-E8, E10).
- [ ] DoD6. All six files stay all-CRLF with 0 lone CR. Each file's sha256 equals C1 section 1's prediction. No line of `00`, `01` or `03` moves, and no line of `02` at or above `:1095` moves (C1 U1).
- [ ] DoD7. Outside `.sir/`, the session changes only the six owned files, and no file under `src/` changes.
- [ ] DoD8. The five rows are removed from `.sir/backlog.md` at Gate 3. Nothing else in that file changes except Gate 3's own carries.

## Scope

T1 applies edits E1 to E11 from C1 section 6 with `Edit`, in order, and checks the base and after states with C1's `ara_measure.py` and `ara_check.py`. The orchestrator re-read the git facts G1 to G7 (C1 section 3.2) before Gate 2. At Gate 3 it checks the changed-path list and removes the backlog rows.

### Not in scope

- The four rows passed over at Gate 1: the UIKIT-022 census, the stale `00-master-index.md:NNN` sweep, the `IUnitOfWorkFactory.CreateAsync` register entry, and the BP bold-parity classification.
- `INFRA-020`'s own diffstat sentences (`02-infrastructure.md:1191-1194`). At file level they are loose: `AddPlacedObjectScale.Designer.cs` shows as `R082`, and the old `InitialCreate.Designer.cs` as `D`. They hold at identifier level and are left as written.
- `docs/persistence-contract.md:124`, which repeats the six-versus-nine story.
- Rewording any existing audit text other than INFRA-020's clause site, and fixing any stale inbound line citation.

## Assumptions

| Question | Answer | Rung | Evidence |
|---|---|---|---|
| Do inline markers stand in for blocks where a block would move a cited line? | Yes; Gate 2 D1 chose inline markers. Inline markers go at `00:34`, `01:1039`, `02:7`, `02:42` and `03:90`. Blocks go on `INFRA-017`, `INFRA-018`, `INFRA-019` and `XCUT-002`. | 1 | C1 U1 census: `grep -rnoE "<file>[.]md:[0-9]+(-[0-9]+)?"` over `docs`, `src` and `.sir/backlog.md`. `02:1067-1068` is cited by `05-tests.md:477` and `06-cross-cutting.md:187`, `:417`. Precedent: the inline E1 of 20261203-1933 at `03-app-shell-and-views.md:40` |
| Which figure does `INFRA-020`'s clause support? | Six. The parent holds six migration identifiers and `7a4bb2d` leaves one, `20260805014736_InitialCreate`. The clause makes no rename-pairing claim. | 1 | G2 (`git ls-tree -r --name-only 7a4bb2d^ ...`, 6 identifiers; at `7a4bb2d`, 1). G3 shows git pairs the rename across two old migrations (`R082`, `R070`) |
| Is the "all six" source found, so that nothing is re-measured? | Yes: `reviews/T2.md:53-69`, with `measurement.md:255-257` listing the same six sites. | 1 | C1 section 5; `ara_measure.py` F5, with must-match `T2.md:65` and near-miss `measurement.md:257`. G5: both files are tracked at `3c61c63` |
| Do the two notebook writes share a `DbContext`? | No. Each handler's `MutateAsync` takes a new context from `CreateAsync` under `await using`. Whether the overlap is safe is stated as unmeasured. | 1 | C1 3.1 F1: `UnitOfWorkFactory.cs:14-19`, `DungeonMutationExtensions.cs:36`, `UnitOfWork.cs:22-23`, three handlers `:20` |
| Is the `Dispatcher` clause in TODO item 5 corrected? | No. It is dropped as not bearing on which context a write uses, and is not re-measured. | 1 | `Dispatcher.cs:15`, `:131`; `Application/DependencyInjection.cs:27` |
| Which `DependencyInjection` hits are in scope? | 7 IN of 50. The others are APP 14, REC 5, SUBJ 2, PKG 1, and OUT 21 (in `05`/`06`). | 1 | G7 `git grep -n DependencyInjection 3c61c63 -- docs/audit \| wc -l` prints 50; F6 prints `UNCLASSIFIED 0` |
| Which agent applies the edits? | `sir-architect`, domain `architecture`, on opus, as the last three audit-record sessions did. | 1 | `.sir/sessions/20261203-1933-ui-audit-block-corrections/manifest.json` |
| How is "applied exactly" checked? | By each file's sha256 after the edits. The orchestrator independently applied C1's fenced texts to the base bytes and reproduced section 9.2. One flipped byte changes the output (must-fail control). | 1 | orchestrator `mysim.py` + `ara_check.py`, POST MATCH |
| Does build order or concurrency matter? | No. The session is docs only, has one task and no injected defects. | 1 | manifest: one task, owns six `.md` files |

## Contracts

- [`contracts/C1-audit-record-amendments.md`](contracts/C1-audit-record-amendments.md): the universals U1-U5, the base and after hashes, the measured facts, the census classification, the edits E1-E11, and the `ara_check.py` and `ara_measure.py` instruments with their predicted outputs.

## Open questions

None. Gate 2 settled D1 as inline markers at the five sites where a block would move a cited line, and D2 as the orchestrator filling DoD7 and DoD8 from the named git evidence at Gate 3. The draft was already written to both answers, so no criterion, contract or coverage row changed.
