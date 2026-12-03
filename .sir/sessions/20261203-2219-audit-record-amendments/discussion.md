# audit-record-amendments

Close five documentation-only backlog rows that correct `docs/TODO.md` and the audit record under `docs/audit/`, each re-measured at `3c61c63` (main, after PR #29) and still holding there, and remove those five rows from `.sir/backlog.md`.

## Context

- Base: `main` at `3c61c63`, fast-forwarded by `closeout.mjs preflight` (gh ready; no CLAUDE.md or auto-memory override lines).
- PR mode: `git.integration` `"pr"`, worktree root `C:/dm-wt/` (`.sir/config.json`).
- Follows the two previous audit-correction batches (20261203-1753-register-record-corrections, 20261203-1933-ui-audit-block-corrections).
- The five rows, by their line in `.sir/backlog.md` at `3c61c63`, with what was measured this session:
  1. `:36` (2026-08-24-async-disposal-and-threading-discipline) -- `docs/TODO.md` still says `AppDbContext` "is registered with `AddDbContext`". The row's "item 5" is now the heading `### 5. \`OnNotebookSaveRequested\` is a timer-driven \`async void\` write path` at `docs/TODO.md:159`; the sentence is at `:161` (`git grep -n -e AddDbContext -e IDbContextFactory -- docs/TODO.md` prints only `:161`). Production registers `services.AddDbContextFactory<AppDbContext>(...)` at `src/DungeonMaster.Infrastructure/InfrastructureServiceCollectionExtensions.cs:30` (`git grep -n -e AddDbContext -e AddDbContextFactory -- src` prints only that line). The sentence's downstream reasoning ("scoped, but effectively a singleton given MAUI's single root scope ... a second write could start on the same DbContext") rests on the stale registration and must be re-read against the factory registration.
  2. `:38` (2026-08-17-code-quality-audit) -- `XCUT-002` heading at `docs/audit/06-cross-cutting.md:191`, `XCUT-003` at `:235`; `git grep -n -e "^### XCUT-00[23]" -e AMENDED -- docs/audit/06-cross-cutting.md` prints no AMENDED line between them. Facts the block records: `src/DungeonMaster.App/DungeonMaster.App.csproj:9` `<TargetFrameworks>net10.0;net10.0-windows10.0.19041.0;net10.0-maccatalyst</TargetFrameworks>`; `src/DungeonMaster.App.UnitTests/DungeonMaster.App.UnitTests.csproj:32` references `..\DungeonMaster.App\DungeonMaster.App.csproj`; `MASTER-026` at `docs/audit/00-master-index.md:214` is **done**.
  3. `:39` (2026-08-17-code-quality-audit) -- `INFRA-020` heading at `docs/audit/02-infrastructure.md:1173`; its **What.** paragraph says `7a4bb2d` "replaced the six migrations then in the tree"; `git log -1 --format=%B 7a4bb2d` body line 3 reads "Replaces nine migrations with one InitialCreate matching the new model:". The clause records the discrepancy; it does not re-count which figure is right beyond what the entry's own diffstat evidence already supports (measure with `git show --stat 7a4bb2d` if the clause states a count).
  4. `:42` (2026-09-30-canvaspoint-finiteness-guard) -- `docs/audit/01-domain-application.md:1037-1038`: "all six production writes to `ZoomLevel` / `PanOffset` were enumerated", inside the `AMENDED 6b-xv` block opened at `:917`. Name the command or artifact behind the figure (search `.dir-sdlc/sessions/2026-09-30-canvaspoint-finiteness-guard/`), or, if none holds it, re-measure the writes at a named ref and record both the figure and its command, saying the original's source was not found.
  5. `:57` (20261110-1857-tests-audit-corrections) -- the seven Infrastructure `DependencyInjection.cs` citations outside `05-tests.md` and `06-cross-cutting.md`: `docs/audit/00-master-index.md:33`, `docs/audit/02-infrastructure.md:7`, `:41`, `:1011`, `:1107`, `:1149`, `docs/audit/03-app-shell-and-views.md:89`, all present at `3c61c63` by `git grep -n DependencyInjection -- docs/audit`. `src/DungeonMaster.Application/DependencyInjection.cs` is a different file that still exists unrenamed; only Infrastructure citations are in scope. Precedent: the dated AMENDED blocks at `docs/audit/06-cross-cutting.md:153` and `:396` (20261110-1857-tests-audit-corrections).
- Passed over at Gate 1, staying open: `.sir/backlog.md:37` (UIKIT-022 census), `:40` (stale `00-master-index.md:NNN` sweep), `:41` (new register entry for `IUnitOfWorkFactory.CreateAsync`), `:58` (BP bold-parity classification).

## Decisions

- Track: Standard (Gate 1, approved 2026-12-03).
- Branch: `docs/audit-record-amendments` (`branchType` `docs`).
- Scope is documentation only: no file under `src/` changes; no behaviour change; no human checks.
- Corrections to the audit record take the form of dated `**[AMENDED 20261203-2219-audit-record-amendments, 2026-12-03 -- ...` blocks, following the 20261110-1857-tests-audit-corrections blocks at `docs/audit/06-cross-cutting.md:153` and `:396`; earlier text in an entry is not rewritten except where a row asks for an in-place clause (`:39`'s INFRA-020 clause) or a correction (`:36`'s `docs/TODO.md` sentence, which is not part of the audit record).
- The five rows are removed from `.sir/backlog.md` at Gate 3 when their checks pass.
- Line-ending discipline per `.sir/lessons.md:20-21`: never `Write` an existing file; take CR, LF and lone-CR counts of each edited file before and after its edit.
- Censuses of audit citations use `git grep ... -- docs/audit` (`.sir/lessons.md:56`).
- Dispatch models: implementers and reviewers on opus; sir-git on haiku.
