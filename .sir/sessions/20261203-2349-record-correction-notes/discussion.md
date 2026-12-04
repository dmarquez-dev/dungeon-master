# Record correction notes

Close four documentation-only backlog rows that correct or extend the project's records: one dated block on UIKIT-022, one new numbered register entry for `IUnitOfWorkFactory.CreateAsync`'s untested cancellation contract, and dated inline correction notes in two closed DIR sessions' frozen artifacts. No file under `src/` changes.

## Context

Batch chosen from `.sir/backlog.md` at base `d09bec2` (main, preflight fast-forwarded and clean). Recent sessions (20261203-1753, -1933, -2219) cleared record-correction rows; this batch continues that line. Each row was re-measured at `d09bec2` in the discuss phase:

- **R-A** (`.sir/backlog.md:36`, 2026-08-26-settle-the-app-boundaries, UIKIT-022 census block). `git ls-files` lists 24 `.cs` files under `src/DungeonMaster.App/{Controls,Converters,Behaviors,Graphics,Theme}`; `git grep -c "^ " --` over them prints no file (0 space-led lines), and the row's positive control `src/DungeonMaster.Infrastructure/Migrations/20260818232300_UtcDateTimeTimestampsAndScaleWithoutStoreDefault.cs` prints 110. The row's claim holds. The base-side census (the audit base `45495c1`'s 19 files, read one by one with `git show 45495c1:<path>`) is not yet measured: the spec phase measures it.
- **R-B** (`.sir/backlog.md:38`, 2026-09-11-measure-then-close-the-test-gaps). No test asserts that `IUnitOfWorkFactory.CreateAsync` throws `OperationCanceledException` on a cancelled token: Grep `CreateAsync.*Cancel|Cancel.*CreateAsync` over `src` finds only the interface (`IUnitOfWorkFactory.cs:20`), the implementation (`UnitOfWorkFactory.cs:14`) and `CommandHandlerTestBase.cs:69`, a token-pass-through test; Grep `IUnitOfWorkFactory` over `docs/audit/00-master-index.md` finds one line (`:301`, CORE-029's remedy), which is not an entry for this contract. The row holds: a new numbered register entry is filed. Whether the interface actually documents the contract is read by the spec phase before the entry is worded.
- **R-C** (`.sir/backlog.md:42`). `.dir-sdlc/sessions/2026-08-26-settle-the-app-boundaries/contracts/app-core-presentation.cs` still says at `:37-38` that `DungeonDetailPage is the page boundary UIKIT-005 names as the place to map`; Grep `GetDungeonDetail` over `src/DungeonMaster.App/Views/DungeonDetailPage/DungeonDetailPage.xaml.cs` counts 0. The row holds. The `:218-221` citation is re-read by the spec phase.
- **R-D** (`.sir/backlog.md:43`). In `.dir-sdlc/sessions/2026-08-17-pin-the-build/`, `grep -n "git diff -w" manifest.json` prints `:94` (T3's whitespace-only criterion); `grep -n` over `contracts/editorconfig.md` prints `:320` (`none is missed`) in section 7 (`## 7.` at `:298`) and `:356` (`necessary but no longer sufficient`) in section 8 (`## 8.` at `:344`). All three citations hold. `:305` (section 7's BOM permission) is re-read by the spec phase.

Rows passed over: `.sir/backlog.md:37` (sweep for stale `00-master-index.md:NNN` citations) is left for its own session, since Grep `00-master-index\.md:[0-9]` over `docs/audit/**` and `.dir-sdlc/sessions/**` counts 178 occurrences across 68 files, each needing its own judgement. Three other rows change no code and are also left: `:32` (repair the eight lone CR in `.dir-sdlc/backlog.md`, a byte-level change of its own), `:47` (permanently deferred) and `:53` (classify six AMENDED-block bold-parity flags, which first needs the BP instrument built and controlled outside `.sir/sessions/`). The remaining rows (`:10`-`:20`, `:27`-`:31`, `:51`, `:52`, `:54`) change source, build configuration, tooling or test code, or need a hand check in the running app.

## Decisions

- Track: Standard (four independent rows, each a checkable claim, across at least five files), branch `docs/record-correction-notes`.
- R-C and R-D use the inline-note form the 20261118-0052-c3-census-citation session settled for a closed session's frozen artifact; the spec phase reads that form before freezing the note text.
- R-A is a dated AMENDED block on UIKIT-022 in `docs/audit/04-app-controls-and-theme.md`, naming each file's base and current count, the command and the control, per the row.
- R-B files a new numbered MASTER entry and its layer-file entry, following the register's existing allocation pattern, which the spec phase reads.
- The four rows are removed from `.sir/backlog.md` at Gate 3; `.sir/backlog.md:37` stays.
- No file under `src/` changes. `.dir-sdlc/backlog.md` (carries lone CR) is not edited.
- PR mode, `gh` ready; no CLAUDE.md or auto-memory override line from preflight.
