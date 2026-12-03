sir-sdlc 1.0.62 — Gate 3 report — Small

**Decisions needed:** none blocking — E1 was answered in this gate's first render, and Gate 3 asks a disposition on 2 findings in section 4.

## 2. Acceptance criteria

These verdicts are from the re-review after revision round 2, the second Gate 3 fix you chose. That is the last revision round the two-round cap allows, so a finding left open now can be carried or dropped, not fixed in this session. C4 is `amended` under E1 (A1).

- **C1** · met: the getter at `Area.cs:105` snapshots `_outline` and `_outlineView` and rebuilds when `view is null || !ReferenceEquals(_outlineViewSource, outline)`. The test-file diff only adds two `using` lines and the new fact, so the existing `Outline_*` facts are unchanged, and the current `dotnet test` run shows no failures. Round 2 changed comment lines only: `diff T1-r2/Area.cs.before Area.cs` shows hunks `29,31c29,38` and `43,44c50,52`, every line starting `//`.
- **C2** · met · red step: the fact at `CollectionWrapperCachingTests.cs:204` loads, reads, commits a different outline out of band, calls `ReloadAsync`, then asserts `afterReload.Should().Equal(reloadedOutline)`. `git grep -n -E "GetField|BindingFlags|System\.Reflection" -- src/DungeonMaster.Tests/Domain/CollectionWrapperCachingTests.cs` printed nothing (exit 1). `T1/red.txt:10-13` shows `[FAIL]` against the `c72a4ec` `Area.cs` with "Expected afterReload to be equal to {...", and it passes in the current run.
- **C3** · met: `grep -n -i -E "only once|once per|unguarded" Area.cs` printed nothing (exit 1). The reviewer checked every sentence of the block (`Area.cs:12-52`) against the getter and found none false. The first-read caveat at `:20-23` still matches the compare-then-assign.
- **C4** · met · amended · reviewer-reproduced: `dotnet build src/DungeonMaster.sln` printed `0 Warning(s)` and `0 Error(s)`. `dotnet test src/DungeonMaster.sln --no-build` passed 238 + 1048 + 150 = 1436, against 238 + 1047 + 150 = 1435 in `T1/pre-test.txt`, exactly one more. `git status --porcelain --untracked-files=all -- . ":!.sir"` lists exactly the three permitted files. A Python byte count gives CR = LF = CRLF of 122 for `Area.cs`, 138 for `AreaConfiguration.cs` and 374 for the test file, each with 0 lone CR. A1 changed it from "only the two named files change" to admitting `AreaConfiguration.cs`, comment only.
- **C5** · applied after approval: the `.sir/backlog.md` row from 2026-10-09-core-layer-batch, "Guard or pin the invariant behind `Area`'s lazily cached `Outline` wrapper", is removed in this gate's backlog edit, and no other backlog line changes.

**Superseded by this render.** Two earlier renders went before this one.

- **First render**, from the review before revision round 1. All verdicts were `met`. C3 then read: "The non-atomic caveat (`:20-23`) is accurate for the compare-then-assign at `:97-101`. See advisory A1 for an imprecision in the added race sentence." C4 then read: "`git status --porcelain` lists only the two named files as modified", with CR, LF and CRLF of 107 107 107 for `Area.cs` and 374 374 374 for the test file. You answered **Fix it now** to both of its advisories:
  - the contract gap at `AreaConfiguration.cs:19-20` ("caches the wrapper on first read and hands back that same instance thereafter"), under E1, with A1 amending C4;
  - the correctness risk at `Area.cs:23-25`, the single-reader race sentence.
- **Second render**, from the re-review after revision round 1. All verdicts were `met`. C3 then read: "The first-read caveat at `Area.cs:20-23` is accurate for the compare-then-assign, and incomplete for one interleaving". C4 gave CR = LF = CRLF of 114 for `Area.cs` and 138 for `AreaConfiguration.cs`. You answered **Fix it now** to its one correctness risk, at `Area.cs:102-104`: the race account left out two readers that both start after a replacement, one of which returns the old wrapper it had already read. This re-review found that interleaving added and true.

## 3. What ran

- **T1** · sir-backend-engineer, then sir-reviewer · backend · opus / opus · 3 reviews · 2 rounds · uncommitted until approval

Round 0 changed the getter, rewrote the MASTER-114 comment and added the reload fact. Revision round 1 corrected the single-reader race sentence in `Area.cs` and the same-instance sentence in `AreaConfiguration.cs`. Revision round 2 added the stale-return interleaving to the `Area.cs` comment and qualified its closing sentence. Both revision rounds changed comment lines only.

Change surface, against `HEAD` (`c72a4ec`) on branch `fix/area-outline-reload-guard`: `git diff --stat HEAD -- src` prints 3 files changed, 139 insertions, 12 deletions (`Area.cs` 59, `AreaConfiguration.cs` 11, `CollectionWrapperCachingTests.cs` 81). The full diff is `git diff HEAD -- src`. Under PR mode no local merge is made: GitHub performs the merge after this gate closes.

Amendments: 1. A1, authorised by E1, changed C4 from "only the two named files change outside `.sir/`, and both stay CRLF" to also admitting `src/DungeonMaster.Infrastructure/Persistence/Configurations/AreaConfiguration.cs` (its comment only), with all three CRLF.

## 4. Advisory findings

Correctness risks: 1

- `src/DungeonMaster.Domain/Entities/Areas/Area.cs:36-38`: the comment says that never reading `Outline` on two threads at once "avoids every stale return". `:24` says a single read that overlaps EF's replacement "returns a wrapper over the old list at worst", and that case needs no second reader. The sentence is true only if that old-list return doesn't count as stale, which holds if the read is treated as ordered before the write (it snapshotted `_outline` before the replacement). The comment never says so, so a reader could take the two lines as contradicting each other. This is incomplete, not false.

Session conduct: 1

- Re-review after round 2: a trailing-whitespace grep the reviewer tried, `grep -nE $'[ \t]+\r?$'`, returned every line of each file, which is impossible for these files. The reviewer discarded it, and the whitespace and lone-CR figures in C4 come from a Python byte count instead.

Cosmetics: 1

- `src/DungeonMaster.Domain/Entities/Areas/Area.cs:36`: the comment says the interleavings are "reasoned from the code above", but the getter is below the comment (`:105`, from `grep -n "public IReadOnlyList<PathSegment> Outline"`).
