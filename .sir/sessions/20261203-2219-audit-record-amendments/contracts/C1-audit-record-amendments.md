# C1 -- audit record amendments: every edit's exact text, the measured facts, and the check instruments

Consumer: `T1` (owns the six files of section 1, edits E1-E11). Every file was read in the session worktree
`C:/dm-wt/20261203-2219-audit-record-amendments` at `3c61c63` (session base, T1's startRef). Every line number
below is as numbered at `3c61c63` unless a ref is named. The five corrections answer five `.sir/backlog.md`
rows, named here by session and subject (lessons.md:33), never by backlog line number:

| corr. | backlog row (session: subject) | edits | file |
| --- | --- | --- | --- |
| R-A | 2026-08-24-async-disposal-and-threading-discipline: `docs/TODO.md` item 5 still says `AddDbContext` | E1 | `docs/TODO.md` |
| R-B | 2026-08-17-code-quality-audit: AMENDED block on `XCUT-002`, "I believe it cannot" superseded | E11 | `06-cross-cutting.md` |
| R-C | 2026-08-17-code-quality-audit: `INFRA-020` clause, the message says nine, the record cites six | E9 | `02-infrastructure.md` |
| R-D | 2026-09-30-canvaspoint-finiteness-guard: name the source of "all six production writes" | E3 | `01-domain-application.md` |
| R-E | 20261110-1857-tests-audit-corrections: record the `DependencyInjection.cs` rename at seven citations | E2, E4-E8, E10 | `00`, `02`, `03` |

## 0. Universals

- **U1. No line moves in `00`, `01` or `03`, and no line at or above `02-infrastructure.md:1095` moves.**
  Every edit there is line-neutral (an inline marker appended to, or inserted into, one existing line). Reason,
  measured at `3c61c63` with `grep -rnoE "<file>[.]md:[0-9]+(-[0-9]+)?"` over the worktree's `docs`, `src` and
  `.sir/backlog.md`: `00` is cited at `:267`-`:628` by `01`, `03`, `04` and `05` (56 citations from `docs`
  and `src`, by the same command over those two trees piped to `wc -l`); `01` at
  `:1293`, `:2156-2216`, `:2270`, `:2313`, `:2560-2567`; `03` at `:89`, `:171-266`, `:411`, `:1235`, `:1393`;
  `02` at `:7`, `:159` and `:1067-1068` (the last by `05-tests.md:477`, `06-cross-cutting.md:187` and `:417`,
  all true at `3c61c63`: `:1067` opens "The front matter is deliberately left as written" inside `INFRA-017`'s
  `AMENDED 6b-xx` block). Some of those citations are already stale and some are anchored at a named ref; this
  contract does not classify them, it moves none of them. `02` below `:1095` and `06` carry no inbound
  citation (same command), and `06`'s own in-file citations of three- or four-digit lines, found by
  ``grep -noE '`:[0-9]{3,4}(-[0-9]+)?`'`` on the file (lines `:157-169`, `:400`, `:842-844`), sit in blocks
  that each cite "as numbered at 07f0512", so blocks are inserted there. `ara_check.py` (section 7) proves U1 by anchors.
- **U2. Tools** (lessons.md:20-21). All six files are CRLF with 0 lone CR at `3c61c63` (section 1). Edit with
  `Edit` only, applying section 6's `old_string`/`new_string` pairs in the order E1 ... E11, each written with
  LF line breaks (Edit keeps the file's CRLF terminators; the predicted hashes assume CRLF throughout). Never
  `Write`, never `sed -i`, never a script that writes any of the six files. No `new_string` ends in whitespace
  and no line of any `new_string` carries trailing whitespace or a tab (asserted by the architect's `sim.py`).
  Lines inside a fence are separate lines of the file; the fence is not part of the string.
- **U3. Width.** Block lines (E6, E7, E8, E9, E11) are hard-wrapped at 108 characters or fewer, with no break
  inside a backtick span, and no line starts with a Markdown list, heading, quote or table marker (same
  assertions). Inline markers (E1-E5, E10) are not wrapped, because U1 forbids a new line; the longest
  resulting lines are recorded as `MAXLEN` in section 9 (each file already held long lines: `00` 18178,
  `01` 860, `03` 227, `docs/TODO.md` 1129 at `3c61c63`).
- **U4. `00-master-index.md`:** E2's added text holds neither `|` nor a backslash (lessons.md:33; asserted).
- **U5. No commit hash of this session's own commits** appears in any edit. The hashes that do appear
  (`3c61c63`, `69e3c14`, `7a4bb2d`, `e2c9267`) are facts about earlier commits; section 3.2 routes the git
  ones to the orchestrator.

## 1. Files

| key | file | sha256 at `3c61c63` | CR / LF / CRLF / lone CR / lines |
| --- | --- | --- | --- |
| TODO | `docs/TODO.md` | `0ba504694dc0a49d5e159eed73fde0d6b4ba794e2771c358b97c29f9c5b11a80` | 233 / 233 / 233 / 0 / 233 |
| 00 | `docs/audit/00-master-index.md` | `3f558733f69aa387f397579886f7edbfdbf7e35bd5fce77ca2e5200183ce523a` | 691 / 691 / 691 / 0 / 691 |
| 01 | `docs/audit/01-domain-application.md` | `f67d81a78a4b473f633a751367cef7ced445ddc863f024cfe86f2f2cb63fe715` | 3608 / 3608 / 3608 / 0 / 3608 |
| 02 | `docs/audit/02-infrastructure.md` | `8c3e15667f3fa3c965c4db4355f590ee0b3b4d116faecb5568c5957c78a24339` | 1257 / 1257 / 1257 / 0 / 1257 |
| 03 | `docs/audit/03-app-shell-and-views.md` | `a46587d85923d5d48630cf52efefaaa49327d3426180a9bc702506d51e0bf16e` | 2706 / 2706 / 2706 / 0 / 2706 |
| 06 | `docs/audit/06-cross-cutting.md` | `f5792770674c433093c3a1ae3e857391c087bb61b1018430a6735c1a946107e0` | 963 / 963 / 963 / 0 / 963 |

Predicted after T1:

| key | sha256 after T1 | CR / LF / CRLF / lone CR / lines | MAXLEN |
| --- | --- | --- | --- |
| TODO | `aeeb3a6de1623429b1abc51d3be093b8ec9f52c0b8cbd93acd9f5d8ae5336c4e` | 233 / 233 / 233 / 0 / 233 | 1879 |
| 00 | `a2a3d5dcabf47a4d83e59a400e213c9073fe9ea380c73abde0978ec10a33ee54` | 691 / 691 / 691 / 0 / 691 | 18178 |
| 01 | `8a14aaeabdb54a744da0c995fec75902064fe4c871caebb8d5f7f52ef3e3d4a9` | 3608 / 3608 / 3608 / 0 / 3608 | 878 |
| 02 | `633b43d9a35e7faf491d1823e59461490df85cbf288c21888db3421a780d9829` | 1300 / 1300 / 1300 / 0 / 1300 | 426 |
| 03 | `68a96d7575416a17ab05c2c0e61ca975b76bd8589780e6b2ddb812a53af2743a` | 2706 / 2706 / 2706 / 0 / 2706 | 357 |
| 06 | `effdb28541925b7674750490f779a431e165071233593834458fb24acc1f2073` | 977 / 977 / 977 / 0 / 977 | 132 |

Base figures: `ara_check.py` (section 7) and, independently, `tr -cd '\r' | wc -c`, `tr -cd '\n' | wc -c` and a
`perl -0777` CRLF count per file, the latter controlled on the fixture `a\r\nb\rc\n` (printed CR=2 LF=2 CRLF=1);
they agree. `03`'s base sha256 equals the post-T1 hash frozen by 20261203-1933-ui-audit-block-corrections,
an independent cross-check that the worktree holds the merged state. Predicted figures: the architect's
`sim.py` applied E1-E11 to scratch byte copies of the base (each `old_string` joined with CRLF and asserted to
occur exactly once at the moment it was applied), and `ara_check.py` on the results printed the values above.
**The predicted sha256 is the operational definition of "applied exactly as written".**

## 2. Forms

- **Inline marker** (E2, E3, E4, E5, E10): `**[AMENDED 20261203-2219-audit-record-amendments, 2026-12-03 -- `
  then the backlog row's session and subject, a colon, the amendment, and the closer `]**`, appended after one
  space (E3: inserted after `returning zero.`, before ` For`). Precedent: the inline marker E1 of
  20261203-1933-ui-audit-block-corrections at `03-app-shell-and-views.md:40`. Used wherever the citation sits
  in text no entry owns (`00:33`, `02:7`, `02:41`, `03:89`), or where a block would move a cited line (`01`).
- **AMENDED block** (E6, E7, E8, E11): its own paragraph after a blank line at the end of the entry, opener as
  above, headline ending `.**`, closer `**]**`, as `06-cross-cutting.md:153` and `:396`
  (20261110-1857-tests-audit-corrections) -- one block per entry that holds a citation.
- **In-place clause** (E9, `INFRA-020`, which the row asks for): `[clause added by <session>, <date>, for
  <row session>: ...]` inside the sentence it qualifies; no word of the original is removed.
- **In-place correction** (E1, `docs/TODO.md`, which is not part of the audit record): the stale sentences are
  replaced and followed by `[corrected by <session>, <date>, for <row session>: <what it said>; <why>]`.

## 3. Measured facts

### 3.1 In the worktree at `3c61c63` (T1 re-measures these; section 8)

`python -I ara_measure.py C:/dm-wt/20261203-2219-audit-record-amendments` (section 8) printed, architect, this
session (non-ASCII bytes print as `?` by design, so the output is code-page independent):

```text
CONTROLS PASS
F1 TODO item 5
  ADDDBCONTEXT_LT 0
  ADDDBCONTEXTFACTORY_LT 1 src/DungeonMaster.Infrastructure/InfrastructureServiceCollectionExtensions.cs:30
  UnitOfWorkFactory.cs:14 public async Task<IUnitOfWork> CreateAsync(CancellationToken cancellationToken)
  UnitOfWorkFactory.cs:16 var dbContext = await dbContextFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);
  UnitOfWorkFactory.cs:18 return new UnitOfWork(dbContext);
  UnitOfWork.cs:22 public ValueTask DisposeAsync() =>
  UnitOfWork.cs:23 dbContext.DisposeAsync();
  DungeonMutationExtensions.cs:30 public static async Task<Result> MutateAsync(
  DungeonMutationExtensions.cs:33 Func<Dungeon, Result> mutate,
  DungeonMutationExtensions.cs:36 await using var unitOfWork = await unitOfWorkFactory.CreateAsync(cancellationToken);
  UpdateDungeonCommandHandler.cs MUTATEASYNC [20] TASK_RESULT [17]
  UpdateFloorCommandHandler.cs MUTATEASYNC [20] TASK_RESULT [17]
  UpdateAreaCommandHandler.cs MUTATEASYNC [20] TASK_RESULT [17]
  HANDLER_AT [748]
  PAGE [757, 784, 804] case NotebookKind.
  PAGE [771] Header.SaveCommand.ExecuteAsync
  PAGE [792] FloorList.UpdateFloorCommand.ExecuteAsync
  PAGE [825] Canvas.UpdateAreaCommand.ExecuteAsync
  DungeonHeaderViewModel.cs [83] new UpdateDungeonCommand(
  FloorListViewModel.cs [213] new UpdateFloorCommand(
  MapCanvasViewModel.cs [150] new UpdateAreaCommand(
F2 XCUT-002
  DungeonMaster.App.csproj:9 <TargetFrameworks>net10.0;net10.0-windows10.0.19041.0;net10.0-maccatalyst</TargetFrameworks>
  DungeonMaster.App.UnitTests.csproj:13 <TargetFramework>net10.0</TargetFramework>
  DungeonMaster.App.UnitTests.csproj:32 <ProjectReference Include="..\DungeonMaster.App\DungeonMaster.App.csproj" />
  00-master-index.md:214 | 26 | MASTER-026 | S2 | XCUT | boundary | M | medium | Tests targets net10.0 and App targets platform frameworks, so no test can reference App | XCUT-002 | **done** (5a) |
F3 InfrastructureServiceCollectionExtensions.cs
  ISCE.cs:12 public static class InfrastructureServiceCollectionExtensions
  ISCE.cs:30 services.AddDbContextFactory<AppDbContext>(options =>
  ISCE.cs:31 options.UseSqlite(connectionString));
  ISCE.cs:33 services.AddSingleton<IUnitOfWorkFactory, UnitOfWorkFactory>();
  ISCE.cs:34 services.AddSingleton<IDungeonReadRepository, DungeonReadRepository>();
  ISCE.cs:51 public static async Task MigrateDatabaseAsync(
  ISCE.cs:55 var dbContextFactory = services.GetRequiredService<IDbContextFactory<AppDbContext>>();
  ISCE.cs:59 await dbContext.Database.MigrateAsync(cancellationToken).ConfigureAwait(false);
  ISCE.cs:60 }
  COUNT CreateScope 0
  COUNT MigrateAsync( 1
F4 M3 of 20261110-1857-tests-audit-corrections
  M3:86 prints `69e3c14 2026-10-16 refactor(infra): rename DependencyInjection.cs to match the type it declares`,
  M3:87 `R100 src/DungeonMaster.Infrastructure/DependencyInjection.cs src/DungeonMaster.Infrastructure/InfrastructureServiceCollectionExtensions.cs`.
  M3:90 prints the same blob `e2c9267002f6d7da21cb6f0f434c4836e06fe0f8` at `2603170`, `676a8f3` and `413be78`. In that
  M3:91 blob: `:30-31` `services.AddDbContext<AppDbContext>(options => options.UseSqlite(connectionString));`, `:33`
  M3:92 `services.AddScoped<IDungeonWriteRepository, DungeonWriteRepository>();`, `:34`
  M3:93 `services.AddScoped<IDungeonReadRepository, DungeonReadRepository>();`, `:45`
  M3:94 `public static void MigrateDatabase(this IServiceProvider services)` through `:51` `}`, `:47`
  M3:95 `using var scope = services.CreateScope();`, `:50` `db.Database.Migrate();`. Every citation was exact.
F5 the six writes
  T2.md:53 ### The assignment-site census ? 6 production writes, confirmed three ways
  T2.md:57 | 1 | `FloorMapDrawable.cs:439` | `ZoomLevel` declaration init `= 1.0f` |
  T2.md:58 | 2 | `FloorMapDrawable.cs:442` | `PanOffset` declaration init `= PointF.Zero` |
  T2.md:59 | 3 | `DungeonDetailPage.xaml.cs:500` | `= Math.Clamp(raw, 0.25f, 4.0f)` in `ApplyZoom` (`:496`) |
  T2.md:60 | 4 | `DungeonDetailPage.xaml.cs:507` | `= 1.0f` in `ResetViewport` (`:505`) |
  T2.md:61 | 5 | `DungeonDetailPage.xaml.cs:508` | `PanOffset = PointF.Zero` in `ResetViewport` |
  T2.md:62 | 6 | `DungeonDetailPage.xaml.cs:1632-1634` | pan-drag accumulator over `e.Touches[0].X/.Y` ? **the one unbounded writer** |
  T2.md:65 `=`-suffix form `grep -rnE "(ZoomLevel|PanOffset)[[:space:]]*=[^=]"` returns **4**, missing the two
  T2.md:68 - **The orchestrator reproduced the count independently**: 14 write-shaped production lines, classified to
  T2.md:69 **6 writes at the same lines**, 8 reads excluded (`:501`, `:509-512`, `:609`, `:1947-1948`).
  measurement.md:255 - **`ZoomLevel`: no.** All six production writes to `ZoomLevel`/`PanOffset` were enumerated
  measurement.md:256 (`FloorMapDrawable.cs:439`, `:442`; `DungeonDetailPage.xaml.cs:500`, `:507`, `:508`, `:1632-1634`),
  measurement.md:257 confirmed three independent ways including a grep *restricted* to `obj/`|`bin/` returning zero, which
  COMMANDS T2.md [65] measurement.md []
F6 DependencyInjection census over docs/audit
  00:33 IN
  00:305 REC
  00:345 APP
  00:361 PKG
  01:17 APP
  01:526 APP
  01:542 APP
  01:572 APP
  01:580 APP
  01:2835 APP
  01:2837 APP
  01:2839 APP
  01:2849 APP
  02:7 IN
  02:41 IN
  02:75 APP
  02:1001 SUBJ
  02:1011 IN
  02:1017 SUBJ
  02:1019 APP
  02:1049 REC
  02:1061 REC
  02:1077 APP
  02:1079 APP
  02:1088 REC
  02:1094 REC
  02:1107 IN
  02:1149 IN
  03:89 IN
  05:397 OUT
  05:454 OUT
  05:457 OUT
  05:465 OUT
  05:475 OUT
  06:117 OUT
  06:118 OUT
  06:130 OUT
  06:153 OUT
  06:158 OUT
  06:159 OUT
  06:160 OUT
  06:164 OUT
  06:185 OUT
  06:189 OUT
  06:372 OUT
  06:396 OUT
  06:401 OUT
  06:404 OUT
  06:416 OUT
  06:419 OUT
  HITS 50 MISSING 0 []
  TOTALS IN 7 APP 14 REC 5 SUBJ 2 PKG 1 OUT 21 UNCLASSIFIED 0
```

What each part licenses:

1. **R-A, E1 (F1).** Production registers `AddDbContextFactory<AppDbContext>` at
   `InfrastructureServiceCollectionExtensions.cs:30` and nothing under `src/` (`.cs`, `obj`/`bin` excluded)
   contains `AddDbContext<` (control: the same walk finds the one `AddDbContextFactory<` line, so the walk
   reads the file that matters). `OnNotebookSaveRequested` (`DungeonDetailPage.xaml.cs:748`) has three
   branches, `:757`, `:784`, `:804`; they call `Header.SaveCommand` (`:771`), `FloorList.UpdateFloorCommand`
   (`:792`) and `Canvas.UpdateAreaCommand` (`:825`), whose view models send `UpdateDungeonCommand`,
   `UpdateFloorCommand` and `UpdateAreaCommand`. Each of the three handlers is one
   `unitOfWorkFactory.MutateAsync(` call (`:20`) returning `Task<Result>` (`:17`), so each binds the
   `Func<Dungeon, Result>` overload at `DungeonMutationExtensions.cs:30-33`, whose `:36` takes a unit of work
   from `IUnitOfWorkFactory.CreateAsync` under `await using`; `UnitOfWorkFactory.cs:14-19` creates a new
   context per call (`:16`, `:18`) and `UnitOfWork.cs:22-23` disposes it. Hence E1's "the two writes do not
   share a `DbContext`". E1 does **not** claim the overlap is safe: that is stated as unmeasured.
2. **R-B, E11 (F2).** The three facts the row names, read at `3c61c63`, plus `:13` of the UnitTests project
   (its own `net10.0` target, which the reference needs to be the case the entry discussed).
3. **R-E, E6-E8 (F3, F4).** Counterparts at `3c61c63` (`ISCE.cs` = `InfrastructureServiceCollectionExtensions.cs`).
   `CreateScope` count 0 is controlled by `MigrateAsync(` count 1 in the same file. F4 shows that M3 says what
   E7 and E8 attribute to it (the rename, `R100`, the blob `e2c9267` and its lines `:30-34`, `:45-51`).
4. **R-D, E3 (F5).** The source of "all six" is section 5. `COMMANDS` is the predicate "a line containing
   `grep` and `ZoomLevel` or `PanOffset`": must-match `T2.md:65` is counted; near-miss `measurement.md:257`
   (contains `grep`, names neither identifier) is not, so E3's "the only command over these two identifiers
   that either writes out is the narrower grep at `T2.md:65`" is measured, not read.
5. **R-E (F6).** The classification of section 4. Second route: `grep -c DependencyInjection` over the seven
   `docs/audit/*.md` files printed 4, 9, 15, 1, 0, 5, 16, summing to 50, and `grep -h ... | wc -l` printed 50.

### 3.2 At other refs (git; the orchestrator owns these -- tasks have no git, lessons.md:49)

The architect runs no git; each fact below rests on the cited record and is **re-read by the orchestrator with
the command named before Gate 2 closes**, the output recorded in `coverage.md`. Any difference reopens the
edit that writes the fact.

| # | fact written into an edit | command (main checkout) | expected | source of the expectation |
| --- | --- | --- | --- | --- |
| G1 | `7a4bb2d`'s message says "Replaces nine migrations with one InitialCreate" (E9) | `git cat-file -p 7a4bb2d` | a body line `Replaces nine migrations with one InitialCreate matching the new model:` | orchestrator, re-read before Gate 2: body line 8 |
| G2 | the parent `7a4bb2d^` holds six migration identifiers and `7a4bb2d` leaves one, a new `20260805014736_InitialCreate` (E9; G2 alone carries E9's tree facts) | `git ls-tree -r --name-only 7a4bb2d^ -- src/DungeonMaster.Infrastructure/Migrations`, piped to `grep -oE '[0-9]{14}_[A-Za-z]+'` and `sort -u`; the same at `7a4bb2d` | parent: exactly `20260511004006_InitialCreate`, `20260511120000_RemoveFloorNumberUniqueIndex`, `20260513022818_AddDungeonNotesMaxLength`, `20260513201245_AddPlacedObjects`, `20260518000000_MigrateToCanvasPoint`, `20260518193652_AddPlacedObjectScale`; at `7a4bb2d`: exactly `20260805014736_InitialCreate`, absent from the parent's list; `AppDbContextModelSnapshot.cs` is listed by `ls-tree` in both and counted as no identifier (near-miss) | orchestrator, re-read before Gate 2 |
| G3 | E9 names no rename pairing; this row checks only that nothing in the commit contradicts "leaves one, a new `20260805014736_InitialCreate`" | `git show --name-status -M --format= 7a4bb2d -- src/DungeonMaster.Infrastructure/Migrations` | no line names any of the six old identifiers except as `D` or as the old side of an `R`; the new side of every `R` or `A` names `20260805014736_InitialCreate`. Measured by the orchestrator before Gate 2: ten `D` lines, `R082 20260518193652_AddPlacedObjectScale.Designer.cs -> 20260805014736_InitialCreate.Designer.cs`, `R070 20260511004006_InitialCreate.cs -> 20260805014736_InitialCreate.cs`, `M AppDbContextModelSnapshot.cs` -- git pairs the rename across two old migrations, which is why E9 states identifier counts only | orchestrator, re-read before Gate 2 |
| G4 | the rename is `69e3c14`, 2026-10-16, `R100` (E2, E4-E8, E10) | `git log --diff-filter=R -M --name-status --format='%h %ad %s' --date=short -- '*DependencyInjection.cs' '*InfrastructureServiceCollectionExtensions.cs'` | `69e3c14 2026-10-16 refactor(infra): rename DependencyInjection.cs ...` and `R100 src/DungeonMaster.Infrastructure/DependencyInjection.cs src/DungeonMaster.Infrastructure/InfrastructureServiceCollectionExtensions.cs` | M3 (F4) |
| G5 | E3's and E6-E8's cited records are tracked, so the citations resolve | `git ls-tree -r --name-only 3c61c63 -- .dir-sdlc/sessions/2026-09-30-canvaspoint-finiteness-guard .sir/sessions/20261110-1857-tests-audit-corrections/measurement.md` | includes `.../reviews/T2.md`, `.../measurement.md` (canvaspoint) and the M3 file | the files are present in the fresh worktree |
| G6 | the worktree's bytes are `3c61c63`'s (section 1's base hashes) | `git -C C:/dm-wt/20261203-2219-audit-record-amendments status --porcelain` | no output, before T1 is dispatched | -- |
| G7 | the census of section 4 is the tracked population (lessons.md:56) | `git grep -n DependencyInjection 3c61c63 -- docs/audit`, piped to `wc -l` | `50` | F6 |

## 4. Row R-E: the `DependencyInjection` census, classified (frozen)

Instrument (the row's): `grep -n DependencyInjection docs/audit/*.md` at `3c61c63`, 50 lines; frozen in
`ara_measure.py` F6 as a table of (file, line) -> class, which must reproduce with `MISSING 0` and
`UNCLASSIFIED 0`.

| class | meaning | hits | action |
| --- | --- | --- | --- |
| IN (7) | an Infrastructure `DependencyInjection.cs` citation outside `05`/`06`: the row's seven | `00:33`, `02:7`, `02:41`, `02:1011`, `02:1107`, `02:1149`, `03:89` | amended (below) |
| APP (14) | `src/DungeonMaster.Application/DependencyInjection.cs`, by path or by a bare name in an Application context | `00:345` (`MASTER-157` cell: `AddScoped<IDispatcher` at `:27` and the `ValidationBehavior` registrations, Application lines); `01:17`, `:526`, `:542`, `:572`, `:580`, `:2835`, `:2837`, `:2839`, `:2849` (Application audit, `CORE-009`/`CORE-010` and their blocks); `02:75`, `:1019`, `:1077`, `:1079` (path given) | none: a different, unrenamed file |
| REC (5) | text that already records the rename or its history | `00:305` (`MASTER-117` cell); `02:1049`, `:1061`, `:1088`, `:1094` (`INFRA-017`'s `AMENDED 6b-xx` block: the test literal, two census commands, the scope note) | none |
| SUBJ (2) | `INFRA-017`'s own subject, the misnamed file, under its old name | `02:1001` (title), `02:1017` (`**What.**`) | named in E6's block, left as written |
| PKG (1) | the NuGet package `Microsoft.Extensions.DependencyInjection` | `00:361` | none |
| OUT (21) | in `05-tests.md` or `06-cross-cutting.md`, excluded by the row; their Infrastructure citations carry the 20261110-1857 blocks | `05:397`, `:454`, `:457`, `:465`, `:475`; `06:117`, `:118`, `:130`, `:153`, `:158`, `:159`, `:160`, `:164`, `:185`, `:189`, `:372`, `:396`, `:401`, `:404`, `:416`, `:419` | none |

Placement of the seven: one AMENDED block per entry holding a citation, as the precedent did -- `INFRA-017`
(`:1011`, E6, after its `AMENDED 6b-xx` block, which records the rename itself but not against the citation),
`INFRA-018` (`:1107`, E7), `INFRA-019` (`:1149`, E8). The other four sit in text no entry owns -- the
summary paragraph of `00` (`:33`), `02`'s scope table (`:7`) and scope note (`:41`), and `03`'s method list
(`:89`) -- and each gets a self-contained inline marker on the line that ends its sentence or row (E2 on
`00:34`, E4 in `02:7`'s first cell, E5 on `02:42`, E10 on `03:90`), so no cited line moves (U1).

## 5. Row R-D: the source of "all six" -- FOUND

`docs/audit/01-domain-application.md:1036-1038` ("all six production writes to `ZoomLevel` / `PanOffset` were
enumerated") rests on `.dir-sdlc/sessions/2026-09-30-canvaspoint-finiteness-guard/reviews/T2.md:53-69`, the
heading "The assignment-site census -- 6 production writes, confirmed three ways", a six-row table of sites,
the narrower `=`-suffix grep that returned 4 (`:65`), and the orchestrator's independent reproduction, "14
write-shaped production lines, classified to 6 writes at the same lines, 8 reads excluded" (`:68-69`). The
same session's `measurement.md:255-257` lists the same six sites. The orchestrator's search missed it because
it was case-sensitive ("All six" at `measurement.md:255`) and looked for the word "six", where `T2.md:53`
writes the digit. Neither file writes out the identifier census's own command, and E3 says so. The block is
therefore the "names it" branch; no re-measurement of production writes is needed or made.

## 6. Edits (T1)

Apply in the order given. Each `old_string` occurs exactly once at the moment it is applied (asserted by
`sim.py`). E6's `old_string` is two lines because its second line alone occurs three times in `02`
(`:261`, `:771`, `:1095` end with it).

#### E1 -- R-A, `docs/TODO.md:161`, in place (line-neutral)

old_string:

```text
`Dispatcher` resolves handlers from the root `IServiceProvider`, and `AppDbContext` is registered with `AddDbContext` — scoped, but effectively a singleton given MAUI's single root scope. If a debounce commit is mid-`await` and the user then closes the notebook, or blurs an editor after typing more, a second write could start on the same `DbContext` — "A second operation started on this context; a second operation cannot be started while the first is not complete." Not reproduced statically; would need the app running with fast typing followed immediately by Close to confirm.
```

new_string:

```text
`AppDbContext` is registered with `AddDbContextFactory<AppDbContext>` (`InfrastructureServiceCollectionExtensions.cs:30`), and every write this handler starts opens a context of its own: its three branches send `UpdateDungeonCommand`, `UpdateFloorCommand` and `UpdateAreaCommand`, whose handlers each call `DungeonMutationExtensions.MutateAsync`, which takes a new `AppDbContext` from `IUnitOfWorkFactory.CreateAsync` (`UnitOfWorkFactory.cs:14-19`) and disposes it when the write returns (`await using`, `DungeonMutationExtensions.cs:36`). So if a debounce commit is mid-`await` and the user then closes the notebook, or blurs an editor after typing more, the second write runs on a context of its own, and the two writes do not share a `DbContext`. They can still overlap, each loading and saving the dungeon on its own context; what that overlap does to the saved values has not been measured. [corrected by 20261203-2219-audit-record-amendments, 2026-12-03, for 2026-08-24-async-disposal-and-threading-discipline: the replaced text said that `AppDbContext` "is registered with `AddDbContext` — scoped, but effectively a singleton given MAUI's single root scope", and concluded that "a second write could start on the same `DbContext`", to be confirmed by running the app; both are corrected above, because production registers `AddDbContextFactory<AppDbContext>` and no `AddDbContext<` call remains under `src/`. Its opening clause, that `Dispatcher` resolves handlers from the root `IServiceProvider`, is dropped because it no longer bears on which context a write uses; it was not re-measured here.]
```

#### E2 -- R-E, `00-master-index.md:34`, inline marker appended (line-neutral)

old_string:

```text
services resolve from the root provider and one `DbContext` lives for the process (`MASTER-023`).
```

new_string:

```text
services resolve from the root provider and one `DbContext` lives for the process (`MASTER-023`). **[AMENDED 20261203-2219-audit-record-amendments, 2026-12-03 -- 20261110-1857-tests-audit-corrections, the `DependencyInjection.cs` rename: the `DependencyInjection.cs` named here is the Infrastructure file, renamed by `69e3c14` (2026-10-16, `R100`) to `src/DungeonMaster.Infrastructure/InfrastructureServiceCollectionExtensions.cs`; `src/DungeonMaster.Application/DependencyInjection.cs` is a different file. The name above is left as written.]**
```

#### E3 -- R-D, `01-domain-application.md:1039`, inline marker inserted after `returning zero.` (line-neutral)

old_string:

```text
returning zero. For **`PanOffset` the question is OPEN**
```

new_string:

```text
returning zero. **[AMENDED 20261203-2219-audit-record-amendments, 2026-12-03 -- 2026-09-30-canvaspoint-finiteness-guard, the source of "all six production writes": the census in `.dir-sdlc/sessions/2026-09-30-canvaspoint-finiteness-guard/reviews/T2.md:53-69`, which lists the six sites, `FloorMapDrawable.cs:439` and `:442` and `DungeonDetailPage.xaml.cs:500`, `:507`, `:508` and `:1632-1634` as numbered then, and records an independent reproduction of the count, 14 write-shaped production lines classified as 6 writes and 8 reads. The same session's `measurement.md:255-257` lists the same six sites. Neither file writes out the command of the census that found six: the only command over these two identifiers that either writes out is the narrower grep at `T2.md:65`, which found 4.]** For **`PanOffset` the question is OPEN**
```

#### E4 -- R-E, `02-infrastructure.md:7`, inline marker in the scope table's first cell (line-neutral)

old_string:

```text
| `src/DungeonMaster.Infrastructure/DependencyInjection.cs` | 1 | 52 |
```

new_string:

```text
| `src/DungeonMaster.Infrastructure/DependencyInjection.cs` **[AMENDED 20261203-2219-audit-record-amendments, 2026-12-03 -- 20261110-1857-tests-audit-corrections, the `DependencyInjection.cs` rename: renamed by `69e3c14` (2026-10-16, `R100`) to `src/DungeonMaster.Infrastructure/InfrastructureServiceCollectionExtensions.cs`; the path is left as written.]** | 1 | 52 |
```

#### E5 -- R-E, `02-infrastructure.md:42`, inline marker appended (line-neutral)

old_string:

```text
registration correctness and the startup migration call are all in scope for it.
```

new_string:

```text
registration correctness and the startup migration call are all in scope for it. **[AMENDED 20261203-2219-audit-record-amendments, 2026-12-03 -- 20261110-1857-tests-audit-corrections, the `DependencyInjection.cs` rename: the file named here is the Infrastructure file, renamed by `69e3c14` (2026-10-16, `R100`) to `src/DungeonMaster.Infrastructure/InfrastructureServiceCollectionExtensions.cs`; the name is left as written.]**
```

#### E6 -- R-E, `INFRA-017` block, after its `AMENDED 6b-xx` block (`:1094-1095`)

old_string:

```text
`DependencyInjection.cs` and are outside this session's scope, reported rather than edited. Commit evidence
for this session is added by the orchestrator at Gate 3.]
```

new_string:

```text
`DependencyInjection.cs` and are outside this session's scope, reported rather than edited. Commit evidence
for this session is added by the orchestrator at Gate 3.]

**[AMENDED 20261203-2219-audit-record-amendments, 2026-12-03 -- 20261110-1857-tests-audit-corrections, the
`DependencyInjection.cs` rename: the citation in `locations:` names the file that the `AMENDED 6b-xx` block
above renamed.** The citation is `src/DungeonMaster.Infrastructure/DependencyInjection.cs:12`. That block
records the rename and the new path but not against this citation; this block does. The rename is `69e3c14`
(2026-10-16), `R100`, to `src/DungeonMaster.Infrastructure/InfrastructureServiceCollectionExtensions.cs`
(told: `.sir/sessions/20261110-1857-tests-audit-corrections/measurement.md`, section M3). At `3c61c63` the
declaration the citation names, `public static class InfrastructureServiceCollectionExtensions`, is at
`InfrastructureServiceCollectionExtensions.cs:12`, the same line, read by this session. The bare
`DependencyInjection.cs` in the title and in the `**What.**` paragraph names the same file under its old
name. The front matter, the title and the prose above are left as written.**]**
```

#### E7 -- R-E, `INFRA-018` block, after its `**Suggested direction.**` (`:1137`)

old_string:

```text
territory; the registration is Infrastructure's.
```

new_string:

```text
territory; the registration is Infrastructure's.

**[AMENDED 20261203-2219-audit-record-amendments, 2026-12-03 -- 20261110-1857-tests-audit-corrections, the
`DependencyInjection.cs` rename: the citation in `locations:` names a file since renamed.** The citation is
`src/DungeonMaster.Infrastructure/DependencyInjection.cs:30-34`. The file was renamed by `69e3c14`
(2026-10-16), `R100`, to `src/DungeonMaster.Infrastructure/InfrastructureServiceCollectionExtensions.cs`
(told: `.sir/sessions/20261110-1857-tests-audit-corrections/measurement.md`, section M3, which also reads
the old file's blob `e2c9267`: there `:30-31` is the `AddDbContext<AppDbContext>` registration and `:33` and
`:34` are the two `AddScoped` repository registrations). The counterpart at `3c61c63`, read by this session
in `InfrastructureServiceCollectionExtensions.cs` (the code now in the cited role, not the cited code): the
same span holds `AddDbContextFactory<AppDbContext>` at `:30-31`,
`AddSingleton<IUnitOfWorkFactory, UnitOfWorkFactory>` at `:33` and
`AddSingleton<IDungeonReadRepository, DungeonReadRepository>` at `:34`. `06-cross-cutting.md` records the
same correction for the same span on `XCUT-001`. The front matter and the prose above are left as written,
as the `AMENDED 6b-xx` block on `INFRA-017` leaves its own; this block makes no claim about whether the
finding of this entry still holds.**]**
```

#### E8 -- R-E, `INFRA-019` block, after its `**Suggested direction.**` (`:1171`)

old_string:

```text
that can surface a failure to the user rather than blocking app construction.
```

new_string:

```text
that can surface a failure to the user rather than blocking app construction.

**[AMENDED 20261203-2219-audit-record-amendments, 2026-12-03 -- 20261110-1857-tests-audit-corrections, the
`DependencyInjection.cs` rename: the citation in `locations:` names a file since renamed.** The citation is
`src/DungeonMaster.Infrastructure/DependencyInjection.cs:45-51`. The file was renamed by `69e3c14`
(2026-10-16), `R100`, to `src/DungeonMaster.Infrastructure/InfrastructureServiceCollectionExtensions.cs`
(told: `.sir/sessions/20261110-1857-tests-audit-corrections/measurement.md`, section M3, which also reads
the old file's blob `e2c9267`: there `:45` to `:51` is the synchronous `MigrateDatabase`, which opens a
scope at `:47` and calls `db.Database.Migrate()` at `:50`). The counterpart at `3c61c63`, read by this
session in `InfrastructureServiceCollectionExtensions.cs` (the code now in the cited role, not the cited
code): `MigrateDatabaseAsync` at `:51-60`, which resolves `IDbContextFactory<AppDbContext>` at `:55`, awaits
`MigrateAsync(cancellationToken)` at `:59` and opens no scope. `06-cross-cutting.md` records the same
correction for the same span on `XCUT-001`. The front matter and the prose above are left as written; this
block makes no claim about whether the finding of this entry still holds.**]**
```

#### E9 -- R-C, `INFRA-020` clause in place, `:1191` (1 line becomes 5)

old_string:

```text
replaced the six migrations then in the tree with a single baseline. Its diffstat shows five deleted
```

new_string:

```text
replaced the six migrations then in the tree with a single baseline [clause added by
20261203-2219-audit-record-amendments, 2026-12-03, for 2026-08-17-code-quality-audit: `7a4bb2d`'s own
message says it "Replaces nine migrations with one InitialCreate"; the tree supports six, because the parent
`7a4bb2d^` holds six migration identifiers and `7a4bb2d` leaves one, a new `20260805014736_InitialCreate`,
so this entry keeps six]. Its diffstat shows five deleted
```

#### E10 -- R-E, `03-app-shell-and-views.md:90`, inline marker appended (line-neutral)

old_string:

```text
  `AppDbContext`. The boundary record itself belongs to T6.
```

new_string:

```text
  `AppDbContext`. The boundary record itself belongs to T6. **[AMENDED 20261203-2219-audit-record-amendments, 2026-12-03 -- 20261110-1857-tests-audit-corrections, the `DependencyInjection.cs` rename: renamed by `69e3c14` (2026-10-16, `R100`) to `src/DungeonMaster.Infrastructure/InfrastructureServiceCollectionExtensions.cs`; the path is left as written.]**
```

#### E11 -- R-B, `XCUT-002` block, after its `**Suggested direction.**` (`:233`), before `XCUT-003`

old_string:

```text
`TEST-021`'s Roslyn suggestion is really an argument against.
```

new_string:

```text
`TEST-021`'s Roslyn suggestion is really an argument against.

**[AMENDED 20261203-2219-audit-record-amendments, 2026-12-03 -- 2026-08-17-code-quality-audit, the entry's
"I believe it cannot": the belief is superseded, not reproduced.** The `**Why it matters.**` paragraph
states the belief that a project targeting `net10.0` has no target framework in common with the App, so that
adding the `ProjectReference` "would fail to restore rather than work". The App's targets have since
changed, so there is no restore failure left to reproduce. At `3c61c63`, read by this session:
`src/DungeonMaster.App/DungeonMaster.App.csproj:9` is
`<TargetFrameworks>net10.0;net10.0-windows10.0.19041.0;net10.0-maccatalyst</TargetFrameworks>`, `net10.0`
first; `src/DungeonMaster.App.UnitTests/DungeonMaster.App.UnitTests.csproj:13` is
`<TargetFramework>net10.0</TargetFramework>`, and its `:32` is
`<ProjectReference Include="..\DungeonMaster.App\DungeonMaster.App.csproj" />`; and the register row
`MASTER-026`, at `00-master-index.md:214`, is **done** (5a). This block does not test the belief against the
two platform targets the entry quotes; it records that the premise no longer describes the repository. The
rest of the entry is left as written, as the record of the audited state.**]**
```

## 7. `ara_check.py` -- the check instrument (not a deliverable)

Recreate it byte for byte with the `Write` tool in your own scratch directory (a new LF file there, not an
audit file); it holds no backslash, tab or non-ASCII byte by design. Its `sha256sum` is
`479bee39b86b308d786cb59e0946b836123ec5bce04776798f17bd172b396046` (LF, trailing newline); if yours differs,
compare against this text before trusting it. Run: `python -I <scratch>/ara_check.py <root>`, `<root>` the
worktree as a `C:/...` path. It prints `CONTROLS PASS` (a line-ending fixture `a CRLF b CR c LF` must give
CR 2 LF 2 CRLF 1 lone CR 1; the fixture's sha256 must equal the stored value and a one-byte-disturbed copy's
must not; a count fixture; anchor fixtures: `^### XCUT-00[23] ` must match the two headings and not
`### XCUT-0023`, the opener pattern must match a line-start opener and not an inline one or another session's,
and `^. 26 . MASTER-026 ` must not match the `126` row) or `CONTROLS FAIL` and exits 2; then per file `SHA256`,
`CR LF CRLF LONE_CR LINES MAXLEN`, `COUNT n needle` per needle and `ANCHOR <line numbers> <pattern>` per
anchor. Control demonstrated: a copy whose `XCUT` fixture expects `[1, 4, 5]` printed `CONTROLS FAIL`, exit 2.

```python
import hashlib
import os
import re
import sys

SID = "20261203-2219-audit-record-amendments"
FIXTURE = bytes([97, 13, 10, 98, 13, 99, 10])
FIXTURE_SHA = "7a481f8dd64383e5c6d7c7dd12a88d3594eed36da128736ebf4ffecb48f06cac"

FILES = [
    ("TODO", "docs/TODO.md"),
    ("00", "docs/audit/00-master-index.md"),
    ("01", "docs/audit/01-domain-application.md"),
    ("02", "docs/audit/02-infrastructure.md"),
    ("03", "docs/audit/03-app-shell-and-views.md"),
    ("06", "docs/audit/06-cross-cutting.md"),
]

NEEDLES = {
    "TODO": [
        "`AppDbContext` is registered with `AddDbContextFactory<AppDbContext>`",
        "the two writes do not share a `DbContext`",
        "[corrected by " + SID + ", 2026-12-03, for 2026-08-24-async-disposal-and-threading-discipline",
        "Not reproduced statically",
        "OnNotebookSaveRequested` is a timer-driven `async void` write path",
    ],
    "00": [
        "AMENDED " + SID,
        "the `DependencyInjection.cs` named here is the Infrastructure file",
        "`69e3c14` (2026-10-16, `R100`)",
    ],
    "01": [
        "AMENDED " + SID,
        "reviews/T2.md:53-69",
        "all six production writes to `ZoomLevel` / `PanOffset`",
    ],
    "02": [
        "AMENDED " + SID,
        "`69e3c14` (2026-10-16, `R100`)",
        "(2026-10-16), `R100`, to",
        "DependencyInjection.cs:12`. That block",
        "DependencyInjection.cs:30-34`. The file was renamed",
        "DependencyInjection.cs:45-51`. The file was renamed",
        "[clause added by",
        "Replaces nine migrations with one InitialCreate",
        "replaced the six migrations then in the tree",
    ],
    "03": [
        "AMENDED " + SID,
        "`69e3c14` (2026-10-16, `R100`)",
    ],
    "06": [
        "AMENDED " + SID,
        "the belief is superseded, not reproduced",
        "I believe it cannot",
    ],
}

OPENER = "^[*][*].AMENDED "

ANCHORS = {
    "TODO": ["^### 5[.] `OnNotebookSaveRequested`", "^## `_suppressCardTap` latch"],
    "00": ["^## Progress", "^services resolve from the root provider", "^. 26 . MASTER-026 "],
    "01": ["^### CORE-016 ", "^returning zero[.] ", OPENER + "20261109-1641-part-done-rows"],
    "02": ["^[|] `src/DungeonMaster.Infrastructure/DependencyInjection.cs`", "^registration correctness and the startup",
           "The front matter is deliberately left as written", "^### INFRA-01[789] ", "^### INFRA-020 ",
           "^## Layer verdict", OPENER + SID],
    "03": ["^### UI-003 ", "^  `AppDbContext`[.] The boundary record", "^`GenerateDocumentationFile` across"],
    "06": ["^### XCUT-00[23] ", OPENER + SID],
}


def endings(data):
    cr = data.count(bytes([13]))
    lf = data.count(bytes([10]))
    crlf = data.count(bytes([13, 10]))
    return cr, lf, crlf, cr - crlf


def anchor_lines(lines, pattern):
    rx = re.compile(pattern)
    return [i + 1 for i, line in enumerate(lines) if rx.search(line)]


def controls():
    ok = endings(FIXTURE) == (2, 2, 1, 1)
    ok = ok and hashlib.sha256(FIXTURE).hexdigest() == FIXTURE_SHA
    disturbed = bytes([97, 13, 10, 98, 13, 100, 10])
    ok = ok and hashlib.sha256(disturbed).hexdigest() != FIXTURE_SHA
    ok = ok and "ab xab a b".count("ab") == 2 and "ab xab a b".count("ba") == 0
    fx = ["### XCUT-002 -- a", "x", "**[AMENDED " + SID + ", 2026-12-03 -- b", "### XCUT-003 -- c", "### XCUT-0023"]
    ok = ok and anchor_lines(fx, "^### XCUT-00[23] ") == [1, 4]
    ok = ok and anchor_lines(fx, OPENER + SID) == [3]
    ok = ok and anchor_lines(["x **[AMENDED " + SID, "**[AMENDED 6b-xx, 2026-10-16"], OPENER + SID) == []
    ok = ok and anchor_lines(["| 26 | MASTER-026 | S2", "| 126 | MASTER-126 | S2"], "^. 26 . MASTER-026 ") == [1]
    print("CONTROLS " + ("PASS" if ok else "FAIL"))
    if not ok:
        sys.exit(2)


def main(root):
    controls()
    for key, rel in FILES:
        data = open(os.path.join(root, rel), "rb").read()
        cr, lf, crlf, lone = endings(data)
        text = data.decode("utf-8")
        lines = text.split(chr(13) + chr(10))
        print("FILE %s %s" % (key, rel))
        print("  SHA256 " + hashlib.sha256(data).hexdigest())
        print("  CR %d LF %d CRLF %d LONE_CR %d LINES %d MAXLEN %d" % (cr, lf, crlf, lone, lf, max(len(x) for x in lines)))
        for needle in NEEDLES[key]:
            print("  COUNT %d %s" % (text.count(needle), needle))
        for pattern in ANCHORS[key]:
            print("  ANCHOR %s <%s>" % (",".join(str(n) for n in anchor_lines(lines, pattern)) or "(none)", pattern))


main(sys.argv[1])
```

## 8. `ara_measure.py` -- the re-measure script (not a deliverable)

Recreate it the same way; `sha256sum` `897ce915d5e282d34283bb6f68cb55430b76c3b67e832133eef75206015d141f`; no
backslash, tab or non-ASCII byte. Run: `python -I <scratch>/ara_measure.py C:/dm-wt/20261203-2219-audit-record-amendments`.
It reads only files in the worktree (no git). Controls: the census predicate must match
`DependencyInjection.cs:12` and not `dependency injection` or `Dependency Injection`; the command predicate
must match a `grep` line naming an identifier and not a `grep` line naming neither (the defect class of
section 3.1 item 4); the frozen table must have no duplicate key. Control demonstrated: a copy whose census
predicate is case-insensitive printed `CONTROLS FAIL`, exit 2. Expected output is section 3.1's block,
verbatim.

```python
import os
import sys

AUDIT = ["00-master-index.md", "01-domain-application.md", "02-infrastructure.md",
         "03-app-shell-and-views.md", "04-app-controls-and-theme.md", "05-tests.md", "06-cross-cutting.md"]

CLASSES = {
    "IN": {"00": [33], "02": [7, 41, 1011, 1107, 1149], "03": [89]},
    "APP": {"00": [345], "01": [17, 526, 542, 572, 580, 2835, 2837, 2839, 2849], "02": [75, 1019, 1077, 1079]},
    "REC": {"00": [305], "02": [1049, 1061, 1088, 1094]},
    "SUBJ": {"02": [1001, 1017]},
    "PKG": {"00": [361]},
    "OUT": {"05": [397, 454, 457, 465, 475],
            "06": [117, 118, 130, 153, 158, 159, 160, 164, 185, 189, 372, 396, 401, 404, 416, 419]},
}
CANVAS = ".dir-sdlc/sessions/2026-09-30-canvaspoint-finiteness-guard"


def read_lines(path):
    return open(path, "rb").read().decode("utf-8-sig").replace(chr(13) + chr(10), chr(10)).split(chr(10))


def table():
    out = {}
    for cls, per in CLASSES.items():
        for key, nums in per.items():
            for n in nums:
                out[(key, n)] = cls
    return out


def census(lines_by_key):
    hits = []
    for key in sorted(lines_by_key):
        for i, line in enumerate(lines_by_key[key]):
            if "DependencyInjection" in line:
                hits.append((key, i + 1))
    return hits


def command_lines(lines):
    return [i + 1 for i, line in enumerate(lines) if "grep" in line and ("ZoomLevel" in line or "PanOffset" in line)]


def controls():
    ok = census({"zz": ["x DependencyInjection.cs:12", "dependency injection", "Dependency Injection", "y"]}) == [("zz", 1)]
    ok = ok and command_lines(["a grep -rnE (ZoomLevel|PanOffset)", "a grep restricted to obj/", "ZoomLevel alone"]) == [1]
    t = table()
    ok = ok and len(t) == sum(len(v) for per in CLASSES.values() for v in per.values())
    print("CONTROLS " + ("PASS" if ok else "FAIL"))
    if not ok:
        sys.exit(2)


def show(path, rel, nums):
    lines = read_lines(path)
    for n in nums:
        text = lines[n - 1].strip().encode("ascii", "replace").decode("ascii")
        print("  %s:%d %s" % (rel, n, text))


def src_files(root):
    out = []
    for d, dirs, names in os.walk(os.path.join(root, "src")):
        dirs[:] = [x for x in dirs if x not in ("bin", "obj")]
        for n in names:
            if n.endswith(".cs"):
                out.append(os.path.join(d, n))
    return sorted(out)


def main(root):
    controls()
    j = os.path.join
    print("F1 TODO item 5")
    adc = 0
    fac = []
    for f in src_files(root):
        for i, line in enumerate(read_lines(f)):
            if "AddDbContext<" in line:
                adc += 1
            if "AddDbContextFactory<" in line:
                fac.append(os.path.relpath(f, root).replace(os.sep, "/") + ":" + str(i + 1))
    print("  ADDDBCONTEXT_LT %d" % adc)
    print("  ADDDBCONTEXTFACTORY_LT %d %s" % (len(fac), " ".join(fac)))
    infra = "src/DungeonMaster.Infrastructure"
    app = "src/DungeonMaster.Application"
    show(j(root, infra, "Persistence/UnitOfWorkFactory.cs"), "UnitOfWorkFactory.cs", [14, 16, 18])
    show(j(root, infra, "Persistence/UnitOfWork.cs"), "UnitOfWork.cs", [22, 23])
    show(j(root, app, "Common/Handlers/DungeonMutationExtensions.cs"), "DungeonMutationExtensions.cs", [30, 33, 36])
    for name in ("UpdateDungeon", "UpdateFloor", "UpdateArea"):
        p = j(root, app, "Features/Dungeons/Commands", name, name + "CommandHandler.cs")
        lines = read_lines(p)
        hit = [i + 1 for i, x in enumerate(lines) if "unitOfWorkFactory.MutateAsync(" in x]
        res = [i + 1 for i, x in enumerate(lines) if "public Task<Result> HandleAsync(" in x]
        print("  %sCommandHandler.cs MUTATEASYNC %s TASK_RESULT %s" % (name, hit, res))
    page = read_lines(j(root, "src/DungeonMaster.App/Views/DungeonDetailPage/DungeonDetailPage.xaml.cs"))
    start = [i + 1 for i, x in enumerate(page) if "private async void OnNotebookSaveRequested(" in x]
    print("  HANDLER_AT %s" % start)
    for needle in ("case NotebookKind.", "Header.SaveCommand.ExecuteAsync", "FloorList.UpdateFloorCommand.ExecuteAsync",
                   "Canvas.UpdateAreaCommand.ExecuteAsync"):
        print("  PAGE %s %s" % ([i + 1 for i, x in enumerate(page) if needle in x], needle))
    for vm, cmd in (("DungeonHeaderViewModel.cs", "new UpdateDungeonCommand("), ("FloorListViewModel.cs", "new UpdateFloorCommand("),
                    ("MapCanvasViewModel.cs", "new UpdateAreaCommand(")):
        lines = read_lines(j(root, "src/DungeonMaster.App/ViewModels", vm))
        print("  %s %s %s" % (vm, [i + 1 for i, x in enumerate(lines) if cmd in x], cmd))
    print("F2 XCUT-002")
    show(j(root, "src/DungeonMaster.App/DungeonMaster.App.csproj"), "DungeonMaster.App.csproj", [9])
    show(j(root, "src/DungeonMaster.App.UnitTests/DungeonMaster.App.UnitTests.csproj"), "DungeonMaster.App.UnitTests.csproj", [13, 32])
    reg = read_lines(j(root, "docs/audit/00-master-index.md"))[213]
    print("  00-master-index.md:214 %s" % reg.strip())
    print("F3 InfrastructureServiceCollectionExtensions.cs")
    ise = j(root, infra, "InfrastructureServiceCollectionExtensions.cs")
    show(ise, "ISCE.cs", [12, 30, 31, 33, 34, 51, 55, 59, 60])
    body = open(ise, "rb").read().decode("utf-8")
    print("  COUNT CreateScope %d" % body.count("CreateScope"))
    print("  COUNT MigrateAsync( %d" % body.count("MigrateAsync("))
    print("F4 M3 of 20261110-1857-tests-audit-corrections")
    show(j(root, ".sir/sessions/20261110-1857-tests-audit-corrections/measurement.md"), "M3", [86, 87, 90, 91, 92, 93, 94, 95])
    print("F5 the six writes")
    t2 = read_lines(j(root, CANVAS, "reviews/T2.md"))
    ms = read_lines(j(root, CANVAS, "measurement.md"))
    show(j(root, CANVAS, "reviews/T2.md"), "T2.md", [53, 57, 58, 59, 60, 61, 62, 65, 68, 69])
    show(j(root, CANVAS, "measurement.md"), "measurement.md", [255, 256, 257])
    print("  COMMANDS T2.md %s measurement.md %s" % (command_lines(t2), command_lines(ms)))
    print("F6 DependencyInjection census over docs/audit")
    lines_by_key = {}
    for name in AUDIT:
        lines_by_key[name[:2]] = read_lines(j(root, "docs/audit", name))
    hits = census(lines_by_key)
    t = table()
    totals = {}
    for key, n in hits:
        cls = t.get((key, n), "UNCLASSIFIED")
        totals[cls] = totals.get(cls, 0) + 1
        print("  %s:%d %s" % (key, n, cls))
    missing = sorted(k for k in t if k not in set(hits))
    print("  HITS %d MISSING %d %s" % (len(hits), len(missing), missing))
    print("  TOTALS " + " ".join("%s %d" % (c, totals.get(c, 0)) for c in ("IN", "APP", "REC", "SUBJ", "PKG", "OUT", "UNCLASSIFIED")))


main(sys.argv[1])
```

## 9. Predicted outputs of `ara_check.py`

### 9.1 Before the first edit (worktree at `3c61c63`)

```text
CONTROLS PASS
FILE TODO docs/TODO.md
  SHA256 0ba504694dc0a49d5e159eed73fde0d6b4ba794e2771c358b97c29f9c5b11a80
  CR 233 LF 233 CRLF 233 LONE_CR 0 LINES 233 MAXLEN 1129
  COUNT 0 `AppDbContext` is registered with `AddDbContextFactory<AppDbContext>`
  COUNT 0 the two writes do not share a `DbContext`
  COUNT 0 [corrected by 20261203-2219-audit-record-amendments, 2026-12-03, for 2026-08-24-async-disposal-and-threading-discipline
  COUNT 1 Not reproduced statically
  COUNT 1 OnNotebookSaveRequested` is a timer-driven `async void` write path
  ANCHOR 159 <^### 5[.] `OnNotebookSaveRequested`>
  ANCHOR 167 <^## `_suppressCardTap` latch>
FILE 00 docs/audit/00-master-index.md
  SHA256 3f558733f69aa387f397579886f7edbfdbf7e35bd5fce77ca2e5200183ce523a
  CR 691 LF 691 CRLF 691 LONE_CR 0 LINES 691 MAXLEN 18178
  COUNT 0 AMENDED 20261203-2219-audit-record-amendments
  COUNT 0 the `DependencyInjection.cs` named here is the Infrastructure file
  COUNT 0 `69e3c14` (2026-10-16, `R100`)
  ANCHOR 45 <^## Progress>
  ANCHOR 34 <^services resolve from the root provider>
  ANCHOR 214 <^. 26 . MASTER-026 >
FILE 01 docs/audit/01-domain-application.md
  SHA256 f67d81a78a4b473f633a751367cef7ced445ddc863f024cfe86f2f2cb63fe715
  CR 3608 LF 3608 CRLF 3608 LONE_CR 0 LINES 3608 MAXLEN 860
  COUNT 0 AMENDED 20261203-2219-audit-record-amendments
  COUNT 0 reviews/T2.md:53-69
  COUNT 1 all six production writes to `ZoomLevel` / `PanOffset`
  ANCHOR 876 <^### CORE-016 >
  ANCHOR 1039 <^returning zero[.] >
  ANCHOR 1076,2003 <^[*][*].AMENDED 20261109-1641-part-done-rows>
FILE 02 docs/audit/02-infrastructure.md
  SHA256 8c3e15667f3fa3c965c4db4355f590ee0b3b4d116faecb5568c5957c78a24339
  CR 1257 LF 1257 CRLF 1257 LONE_CR 0 LINES 1257 MAXLEN 117
  COUNT 0 AMENDED 20261203-2219-audit-record-amendments
  COUNT 0 `69e3c14` (2026-10-16, `R100`)
  COUNT 0 (2026-10-16), `R100`, to
  COUNT 0 DependencyInjection.cs:12`. That block
  COUNT 0 DependencyInjection.cs:30-34`. The file was renamed
  COUNT 0 DependencyInjection.cs:45-51`. The file was renamed
  COUNT 0 [clause added by
  COUNT 0 Replaces nine migrations with one InitialCreate
  COUNT 1 replaced the six migrations then in the tree
  ANCHOR 7 <^[|] `src/DungeonMaster.Infrastructure/DependencyInjection.cs`>
  ANCHOR 42 <^registration correctness and the startup>
  ANCHOR 423,1067 <The front matter is deliberately left as written>
  ANCHOR 1001,1097,1139 <^### INFRA-01[789] >
  ANCHOR 1173 <^### INFRA-020 >
  ANCHOR 1222 <^## Layer verdict>
  ANCHOR (none) <^[*][*].AMENDED 20261203-2219-audit-record-amendments>
FILE 03 docs/audit/03-app-shell-and-views.md
  SHA256 a46587d85923d5d48630cf52efefaaa49327d3426180a9bc702506d51e0bf16e
  CR 2706 LF 2706 CRLF 2706 LONE_CR 0 LINES 2706 MAXLEN 227
  COUNT 0 AMENDED 20261203-2219-audit-record-amendments
  COUNT 0 `69e3c14` (2026-10-16, `R100`)
  ANCHOR 171 <^### UI-003 >
  ANCHOR 90 <^  `AppDbContext`[.] The boundary record>
  ANCHOR 1235 <^`GenerateDocumentationFile` across>
FILE 06 docs/audit/06-cross-cutting.md
  SHA256 f5792770674c433093c3a1ae3e857391c087bb61b1018430a6735c1a946107e0
  CR 963 LF 963 CRLF 963 LONE_CR 0 LINES 963 MAXLEN 132
  COUNT 0 AMENDED 20261203-2219-audit-record-amendments
  COUNT 0 the belief is superseded, not reproduced
  COUNT 1 I believe it cannot
  ANCHOR 191,235 <^### XCUT-00[23] >
  ANCHOR (none) <^[*][*].AMENDED 20261203-2219-audit-record-amendments>
```

### 9.2 After the last edit (E11)

```text
CONTROLS PASS
FILE TODO docs/TODO.md
  SHA256 aeeb3a6de1623429b1abc51d3be093b8ec9f52c0b8cbd93acd9f5d8ae5336c4e
  CR 233 LF 233 CRLF 233 LONE_CR 0 LINES 233 MAXLEN 1879
  COUNT 1 `AppDbContext` is registered with `AddDbContextFactory<AppDbContext>`
  COUNT 1 the two writes do not share a `DbContext`
  COUNT 1 [corrected by 20261203-2219-audit-record-amendments, 2026-12-03, for 2026-08-24-async-disposal-and-threading-discipline
  COUNT 0 Not reproduced statically
  COUNT 1 OnNotebookSaveRequested` is a timer-driven `async void` write path
  ANCHOR 159 <^### 5[.] `OnNotebookSaveRequested`>
  ANCHOR 167 <^## `_suppressCardTap` latch>
FILE 00 docs/audit/00-master-index.md
  SHA256 a2a3d5dcabf47a4d83e59a400e213c9073fe9ea380c73abde0978ec10a33ee54
  CR 691 LF 691 CRLF 691 LONE_CR 0 LINES 691 MAXLEN 18178
  COUNT 1 AMENDED 20261203-2219-audit-record-amendments
  COUNT 1 the `DependencyInjection.cs` named here is the Infrastructure file
  COUNT 1 `69e3c14` (2026-10-16, `R100`)
  ANCHOR 45 <^## Progress>
  ANCHOR 34 <^services resolve from the root provider>
  ANCHOR 214 <^. 26 . MASTER-026 >
FILE 01 docs/audit/01-domain-application.md
  SHA256 8a14aaeabdb54a744da0c995fec75902064fe4c871caebb8d5f7f52ef3e3d4a9
  CR 3608 LF 3608 CRLF 3608 LONE_CR 0 LINES 3608 MAXLEN 878
  COUNT 1 AMENDED 20261203-2219-audit-record-amendments
  COUNT 1 reviews/T2.md:53-69
  COUNT 1 all six production writes to `ZoomLevel` / `PanOffset`
  ANCHOR 876 <^### CORE-016 >
  ANCHOR 1039 <^returning zero[.] >
  ANCHOR 1076,2003 <^[*][*].AMENDED 20261109-1641-part-done-rows>
FILE 02 docs/audit/02-infrastructure.md
  SHA256 633b43d9a35e7faf491d1823e59461490df85cbf288c21888db3421a780d9829
  CR 1300 LF 1300 CRLF 1300 LONE_CR 0 LINES 1300 MAXLEN 426
  COUNT 5 AMENDED 20261203-2219-audit-record-amendments
  COUNT 2 `69e3c14` (2026-10-16, `R100`)
  COUNT 3 (2026-10-16), `R100`, to
  COUNT 1 DependencyInjection.cs:12`. That block
  COUNT 1 DependencyInjection.cs:30-34`. The file was renamed
  COUNT 1 DependencyInjection.cs:45-51`. The file was renamed
  COUNT 1 [clause added by
  COUNT 1 Replaces nine migrations with one InitialCreate
  COUNT 1 replaced the six migrations then in the tree
  ANCHOR 7 <^[|] `src/DungeonMaster.Infrastructure/DependencyInjection.cs`>
  ANCHOR 42 <^registration correctness and the startup>
  ANCHOR 423,1067 <The front matter is deliberately left as written>
  ANCHOR 1001,1108,1165 <^### INFRA-01[789] >
  ANCHOR 1212 <^### INFRA-020 >
  ANCHOR 1265 <^## Layer verdict>
  ANCHOR 1097,1150,1199 <^[*][*].AMENDED 20261203-2219-audit-record-amendments>
FILE 03 docs/audit/03-app-shell-and-views.md
  SHA256 68a96d7575416a17ab05c2c0e61ca975b76bd8589780e6b2ddb812a53af2743a
  CR 2706 LF 2706 CRLF 2706 LONE_CR 0 LINES 2706 MAXLEN 357
  COUNT 1 AMENDED 20261203-2219-audit-record-amendments
  COUNT 1 `69e3c14` (2026-10-16, `R100`)
  ANCHOR 171 <^### UI-003 >
  ANCHOR 90 <^  `AppDbContext`[.] The boundary record>
  ANCHOR 1235 <^`GenerateDocumentationFile` across>
FILE 06 docs/audit/06-cross-cutting.md
  SHA256 effdb28541925b7674750490f779a431e165071233593834458fb24acc1f2073
  CR 977 LF 977 CRLF 977 LONE_CR 0 LINES 977 MAXLEN 132
  COUNT 1 AMENDED 20261203-2219-audit-record-amendments
  COUNT 1 the belief is superseded, not reproduced
  COUNT 2 I believe it cannot
  ANCHOR 191,249 <^### XCUT-00[23] >
  ANCHOR 235 <^[*][*].AMENDED 20261203-2219-audit-record-amendments>
```

Why the needle and anchor values move: `02`'s five `AMENDED` are E4, E5 (inline) and E6, E7, E8 (blocks at
`1097`, `1150`, `1199`); the needle ending `, to` is E6-E8; `06`'s second `I believe it cannot` is E11's
quotation; `02`'s `INFRA-018` moves by 11 (E6's block, 11 lines with its blank), `INFRA-019` by 26 (+15, E7),
`INFRA-020` by 39 (+13, E8) and `## Layer verdict` by 43 (+4, E9); `XCUT-003` moves by 14 (E11).
`423,1067` and every `00`, `01`, `03` anchor are unchanged (U1).

## 10. Operations and their consumers

C1 declares no code operation. Its parts are an edit specification and two instruments:

| op | part | consuming task | how consumed |
| --- | --- | --- | --- |
| O1 | Edits E1-E11 (section 6) | T1 | applied with `Edit`, in order |
| O2 | `ara_check.py` (section 7) | T1 and its reviewer | recreated in own scratch, run before the first edit and after the last |
| O3 | `ara_measure.py` (section 8) | T1 and its reviewer | recreated in own scratch, run before the first edit |
| O4 | git facts G1-G7 (section 3.2) | orchestrator | re-read with the commands named before Gate 2 closes; tasks have no git |
