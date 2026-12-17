sir-sdlc 1.0.62 — Gate 3 report — 20261216-2320-call-argument-layout

**Decisions needed:** none blocking — Gate 3 asks a disposition on 9 findings in section 4.

## 2. Acceptance criteria

- **T1** · backend · 10 criteria · 10 met
- **T2** · test · 10 criteria · 10 met
- **T3** · test · 10 criteria · 10 met
- **T4** · test · 10 criteria · 10 met
- **T5** · test · 10 criteria · 10 met
- **T6** · test · 10 criteria · 10 met
- **T7** · test · 10 criteria · 10 met
- **T8** · test · 10 criteria · 10 met
- **T9** · test · 10 criteria · 10 met
- **T10** · test · 10 criteria · 10 met
- **T11** · test · 10 criteria · 10 met
- **T12** · test · 10 criteria · 10 met
- **T13** · test · 10 criteria · 10 met
- **T14** · test · 10 criteria · 10 met
- **T15** · test · 10 criteria · 10 met
- **T16** · test · 10 criteria · 10 met
- **T17** · test · 10 criteria · 10 met
- **T18** · test · 11 criteria · 11 met

181 criteria, 181 met (`validate.mjs criteria manifest.json`). Demonstrations, in the review files' own words (104 tagged criteria across 30 rows; where one reviewer run covers several criteria, they share its row):

- **T1 3, 7, 8** · red step, reviewer-reproduced: implementer's and reviewer's prove.pl over the a46cfdf copy: TWOARG2 PASS, TOKENS PASS, FCHECK FAIL, PARTWRAP FAIL, WRAPIND FAIL, `TOTAL PASS=2 FAIL=3`; partwrap and wrapind fire on the pre copy (`=> arrowind`, `TryGetValue args=2 wrapind`)
- **T1 4, 5** · reviewer-reproduced: reviewer's prove.pl over files-T1.txt at the worktree: five `CHECK … PASS`, `TOTAL PASS=5 FAIL=0`; ct1–ct4 reproduce in the reviewer's controls run
- **T2 2-5, 7, 8** · reviewer-reproduced: reviewer's controls run diffs empty against controls-expected.txt; prove.pl over `<S>/pre` `TOTAL PASS=1 FAIL=4`; tip five `CHECK … PASS`, `TOTAL PASS=5 FAIL=0`; ct1–ct4 `MUST-DIFFER token-hash=DIFFER OK`; tip partwrap.log and wrapind.log only `CMD:`/`EXIT=0`
- **T2 10** · reviewer-reproduced: `b1check.pl` inserts a blank after each B1 base line and compares with the tip: SAME for all 6 files; must-fail control (base vs base) printed DIFF for the 5 files with B1 sites
- **T3 2-4, 6-8** · reviewer-reproduced: reviewer's controls diff empty; prove.pl over `<S>/pre` `TOTAL PASS=2 FAIL=3`; tip `TOTAL PASS=5 FAIL=0`, twoarg2.log exactly ShippedPackKindsTests.cs:58 and :59 (K5); the 4 fcheck lines equal fcheck-tip-expected.txt
- **T3 9** · injected defect, reviewer-reproduced: reviewer's `align.pl`: 75 GROW base lines, each a CENSUS entry with matching `adds=`; 0 MERGED, 0 UNMAPPED; aligner control base vs base printed nothing, a mutant printed `BLANK REMOVE` and `CHANGED`
- **T4 3, 4** · reviewer-reproduced: reviewer's prove.pl over `git show a46cfdf:` copies printed the same six lines as prove-pre.log (`TOTAL PASS=3 FAIL=2`); tip `TOTAL PASS=5 FAIL=0`
- **T4 9** · injected defect, reviewer-reproduced: align.pl matched all 125 CENSUS sites, `BAD=0`; must-fire control on a scratch copy of FloorReorderCommandArgsTests.cs (two argument lines joined, one B1 blank deleted, one unlisted line re-indented) reported `adds=4 want=5 MISMATCH`, `UNLISTED change`, `B1 blank MISSING`
- **T5 2-5, 7, 8** · reviewer-reproduced: reviewer's controls diff empty; prove.pl over the base copy `TOTAL PASS=1 FAIL=4`; tip `TOTAL PASS=5 FAIL=0`, twoarg2.log 9 kept lines identical to the ones twoarg2-tip-expected.txt lists for these files; tip partwrap.log and wrapind.log only `CMD:`/`EXIT=0`
- **T6 3, 4, 7, 8** · red step, reviewer-reproduced (4, 7, 8): `<S>/prove-pre.log` `TOTAL PASS=1 FAIL=4` on `<S>/pre`; tip `TOTAL PASS=5 FAIL=0` in the implementer's and reviewer's runs; at pre partwrap fired on `AppFixtureTests.cs:101: Be args=2 partwrap` and wrapind on 4 lines
- **T6 2, 5** · reviewer-reproduced: controls diff empty in the reviewer's own run; `CHECK TOKENS PASS`, ct1–ct4 `token-hash=DIFFER OK`
- **T7 3, 4, 8** · red step (4, 8), reviewer-reproduced (3): reviewer's re-run over `<S>/pre` ended `TOTAL PASS=2 FAIL=3`; tip `TOTAL PASS=5 FAIL=0`, twoarg2.log 9 kept lines; wrapind 41 lines at base, its tip log 2 lines
- **T8 2-4** · reviewer-reproduced: controls diffs empty; reviewer's run over a46cfdf copies printed the same six lines as `S/prove-pre.log` (`TOTAL PASS=2 FAIL=3`); tip `TOTAL PASS=5 FAIL=0`, twoarg2.log 22 lines (14 K4, 8 K5)
- **T8 8** · injected defect, reviewer-reproduced: in a scratch copy of PlaceVertexOutcomeIsEnsuredTests.cs, tip lines 166-167 moved one tab deeper; `ctok.pl wrapind` printed `inj-PlaceVertex.cs:165: PlaceVertexCalls args=2 wrapind` on the copy and nothing on the tip
- **T9 3** · reviewer-reproduced: reviewer's prove.pl over `pre/` `TOTAL PASS=3 FAIL=2`, identical to the implementer's prove-pre.log
- **T9 9, 10** · injected defect, reviewer-reproduced: `sitecheck.pl` `TOTAL removed=84 added=313 net=229 blank_added=12 sites_changed=84 problems=0`; must-fail control (B1 blank after base 187 moved below 191 in a ctlwt copy) gave problems=2
- **T10 2-8** · red step (3), reviewer-reproduced: reviewer's tools identical to the implementer's; controls diff empty; run over the snapshot `TOTAL PASS=3 FAIL=2`; tip `TOTAL PASS=5 FAIL=0`, 18 kept `[InlineData(` lines; ct1–ct4 `DIFFER OK`; FCHECK LF 712 → 1046 (+334); fx-partwrap and fx-wrapind fire
- **T11 3** · red step: `<S>/prove-pre.log` `TOTAL PASS=2 FAIL=3` over `<S>/pre`; 108 ` args=` lines
- **T11 4-8** · reviewer-reproduced: reviewer's prove.pl `TOTAL PASS=5 FAIL=0`, 10 K4 lines; ct1–ct4 MUST-DIFFER and cp1–cp2 MUST-EQUAL all `OK`; FCHECK net 422; tip partwrap and wrapind logs only `CMD:`/`EXIT=0`
- **T12 2-4, 6** · red step (3, 4, 6), reviewer-reproduced (2, 4): controls diff empty; prove-pre.log `TOTAL PASS=3 FAIL=2`, 84 ` args=` lines; tip `TOTAL PASS=5 FAIL=0`; numstat net growth 226
- **T12 7, 8** · injected defect, reviewer-reproduced: on a snap.pl copy of the tip (positive control `TOTAL PASS=5 FAIL=0` first), re-joining the two arguments of `LoadAsync(` at AddFloorCommandHandlerTests.cs:23-24 made `CHECK PARTWRAP FAIL`, and dedenting `Arg.Any<Guid>(),` 4→3 tabs at DungeonNotFoundHandlerTestBase.cs:61 made `CHECK WRAPIND FAIL`
- **T13 2-8** · red step (3, 4), reviewer-reproduced: controls diff empty; prove.pl over `T13/pre` `TOTAL PASS=3 FAIL=2`, 62 ` args=` lines; tip `TOTAL PASS=5 FAIL=0`; fcheck LF 1923 → 2102 (+179)
- **T14 2-4, 6** · red step (3), reviewer-reproduced: controls diff empty; the reviewer's snap of the main checkout is `cmp` byte-identical to `<S>/pre` and printed the same six lines; tip `TOTAL PASS=5 FAIL=0`; FCHECK LF +295
- **T14 8-10** · injected defect, reviewer-reproduced: dedenting the R-ARROW site's first argument (AreaOutlineTests) turned WRAPIND red (`UpdateAreaOutline args=3 wrapind`); `sitecheck.pl` `changed=98 offsite=0 join=0` and `added=30 badblank=0 removed=0 b1miss=0`; one unsited line indented an extra tab fired `CHANGED EntityEqualityTests.cs:29 site=NO` (prove.pl passed that defect); one blank moved passed FCHECK and fired `BLANK+ … after base 16 B1=NO`
- **T15 2-5, 7, 8** · red step (3, 4), reviewer-reproduced: controls diff empty; prove-pre.log `TOTAL PASS=3 FAIL=2`; tip `TOTAL PASS=5 FAIL=0`, 8 K4 lines; ct1–ct4 `DIFFER OK`; fx-partwrap and fx-wrapind fire
- **T16 2-4, 7, 8** · red step (3), reviewer-reproduced: controls diffs empty; re-run over `<S>/pre` gave the same six lines (`TOTAL PASS=3 FAIL=2`); tip `TOTAL PASS=5 FAIL=0`; partwrap and wrapind logs only `CMD:`/`EXIT=0`
- **T16 9, 10** · injected defect, reviewer-reproduced: build.pl rebuilt each base file by applying L1 at every CENSUS entry plus each B1 blank, and `diff --strip-trailing-cr` against all 6 worktree files exited 0; one argument over-indented a tab made the diff fire (exit 1); the blank after DungeonReadRepositoryTests.cs line 29 moved down one line made it fire (exit 1), a move FCHECK did not see
- **T17 2-8** · red step (3), reviewer-reproduced: six tools extracted; controls diff empty; prove.pl over `<S>/pre` `TOTAL PASS=2 FAIL=3`; tip `TOTAL PASS=5 FAIL=0`, 9 kept lines; numstat net 146
- **T18 5, 6, 8-11** · reviewer-reproduced against the worktree at 0b43e9a: population diff empty (409 lines); controls diff empty; ctok-hash.log 409 hash lines equal to ctok-base-a46cfdf.txt; fcheck.log 409 lines equal to fcheck-tip-expected.txt; partwrap and wrapind logs only their CMD line and `EXIT=0`
- **T18 7** · injected defect, reviewer-reproduced: multiset compare `ms.pl` against twoarg2-tip-expected.txt `GOT=122 WANT=122 MISMATCH_KEYS=0`; must-fail control against twoarg2-base-a46cfdf.txt `WANT=1582 MISMATCH_KEYS=1180`

Untagged and met, 77 criteria: T18 1-4, read from T18's saved logs: no `DungeonMaster.App.exe` was running before the first build (`tasklist.log`); `sbuild.log` opens on the exact `--no-incremental` command line and holds `Build succeeded.`, `0 Warning(s)`, `0 Error(s)` and `EXIT=0`; `uibuild.log` holds the same for App.UiTests, and the Appium suite was not run; `stest.log` holds 238/238 App.UnitTests, 1065/1065 DungeonMaster.Tests and 152/152 App.Tests. The other 73, among them every editing task's criterion 1 (its files and nothing else changed), are met on the implementers' diffs and logs and the reviewers' own reads. Every row is in `reviews/T1.md` to `reviews/T18.md`.

**Coverage**, as mapped at Gate 2 and checked at Gate 3: 29 of the 31 definition-of-done rows met, and 2 applied after approval. The four rows uncovered at Gate 2 were made the orchestrator's by Gate 2 D2. DoD28 is met: its git evidence (`dod28.js`) was run after T18 and before T18's review and recorded in `reviews/T18.md` (17 commits, each one's files equal to its `files-T<n>.txt`, union 147, `DOD28 PASS`; a must-fail control printed `DOD28 FAIL`), and re-run at this gate in the worktree at `0b43e9a`: `git diff --name-only a46cfdf HEAD -- src` sorted against the sorted union of `files-T1.txt` to `files-T17.txt` printed nothing, and a control holding only T1's and T3's lists printed 138 differing paths. DoD31 is met: spec.md's Scope records K1-K5 with file, base line and reason, and T18 criterion 7 finds the 122 kept lines at the tip. DoD29 and DoD30 are applied after approval, by the backlog edit. For DoD29, the test-project row (2026-12-08, 20261207-1958-test-hygiene-follow-ups) is removed and the production-layout row (2026-12-16, 20261216-1848-production-call-arguments) is trimmed to its part (3); parts (1) and (2) are T1's work. For DoD30, `git grep -h -E '^\s*\[(InlineData|GeneratedRegex)\(.*,.*\)\]' 0b43e9a -- src` prints 94 one-line attribute lists in 13 files, equal to K4's 91 `[InlineData(` and 3 `[GeneratedRegex(` lines, and the 5 wrapped lists sit at `MutationOutcomeExtensionsTests.cs:26`, `:30` and `:34`, and at `MauiHostFixture.cs:153` and `:224` at `0b43e9a`. C1 declares no code operation: its 16 instrument, rule and data rows are `applied`, and every prediction is confirmed.

**Limits:** none — every verification command ran in the worktree.

**Human checks:** none for this session. The change is layout only, with every token unchanged (DoD19), and Gate 1 listed none (discussion D12). Three human checks are still open in `.sir/backlog.md` from earlier sessions. Each row carries its full steps, and each runs against the main checkout once this merges:

- **Floor-name column width in DIU** (asked by 2026-09-16-floor-sidebar-keyboard-route): (1) build `src/DungeonMaster.App/DungeonMaster.App.csproj` with `-f net10.0-windows10.0.19041.0 -c Debug` and launch the built `win-x64/DungeonMaster.App.exe`; (2) open a dungeon whose floor name ends in an ellipsis; (3) read the `FloorNameLabel` pixel width with Accessibility Insights or Inspect; (4) divide by the display scale. Pass: the DIU width, the scale, the name and its truncated text are recorded.
- **Release-build UI stalls profile** (asked by 2026-09-18-drawsessionresult-none-rejection): (1) build with `-c Release` and launch the Release exe; (2) with a profiler attached, close a polygon with the Draw tool; (3) rename a floor in its notebook and close it, timing the save and the close separately; (4) record each duration and its hottest frames. Pass: all three actions have a Release-build duration recorded with the tool that measured it.
- **Visual Studio solution build and F5** (asked by 20261103-2239-app-follow-ups): (1) open `src/DungeonMaster.sln` in Visual Studio and build the solution; (2) with `DungeonMaster.App` as the startup project and no target framework chosen by hand, press F5. Pass: no MSB3270 error, and F5 opens the app window.

## 3. What ran

- **T1** · sir-backend-engineer, then sir-reviewer · backend · opus / opus · 1 review · 0 rounds · 0 redispatches · e23766b
- **T2** · sir-test-engineer, then sir-reviewer · test · opus / opus · 1 review · 0 rounds · 1 redispatch · 6c1155e
- **T3** · sir-test-engineer, then sir-reviewer · test · opus / opus · 1 review · 0 rounds · 1 redispatch · 00e32fd
- **T4** · sir-test-engineer, then sir-reviewer · test · opus / opus · 1 review · 0 rounds · 1 redispatch · 960f3d9
- **T5** · sir-test-engineer, then sir-reviewer · test · opus / opus · 1 review · 0 rounds · 1 redispatch · 5d61cf6
- **T6** · sir-test-engineer, then sir-reviewer · test · opus / opus · 1 review · 0 rounds · 1 redispatch · ff1925b
- **T7** · sir-test-engineer, then sir-reviewer · test · opus / opus · 1 review · 0 rounds · 1 redispatch · b654ed8
- **T8** · sir-test-engineer, then sir-reviewer · test · opus / opus · 1 review · 0 rounds · 1 redispatch · 8f694cd
- **T9** · sir-test-engineer, then sir-reviewer · test · opus / opus · 1 review · 0 rounds · 1 redispatch · b674c44
- **T10** · sir-test-engineer, then sir-reviewer · test · opus / opus · 1 review · 0 rounds · 1 redispatch · eff3ebb
- **T11** · sir-test-engineer, then sir-reviewer · test · opus / opus · 1 review · 0 rounds · 1 redispatch · 1d1f432
- **T12** · sir-test-engineer, then sir-reviewer · test · opus / opus · 1 review · 0 rounds · 1 redispatch · fd51662
- **T13** · sir-test-engineer, then sir-reviewer · test · opus / opus · 1 review · 0 rounds · 1 redispatch · 54546fc
- **T14** · sir-test-engineer, then sir-reviewer · test · opus / opus · 1 review · 0 rounds · 1 redispatch · 15fdb71
- **T15** · sir-test-engineer, then sir-reviewer · test · opus / opus · 1 review · 0 rounds · 1 redispatch · a0de7cb
- **T16** · sir-test-engineer, then sir-reviewer · test · opus / opus · 1 review · 0 rounds · 1 redispatch · a038a87
- **T17** · sir-test-engineer, then sir-reviewer · test · opus / opus · 1 review · 0 rounds · 0 redispatches · 0b43e9a
- **T18** · sir-test-engineer, then sir-reviewer · test · opus / opus · 1 review · 0 rounds · 0 redispatches · no commit (verification only, owns nothing)

T1 to T17 ran in parallel. None of them built or ran git, and each edited with `Edit` and proved its files with `prove.pl` before and after. T2 to T16 each stopped on a rate limit and were continued by the same agent, which is their one redispatch. T18 ran alone after them and was the only task to build. sir-git made the 17 task commits on haiku, in review-pass order. Four commit messages were amended at readback, each with its tree unchanged, as `git cat-file -p` on each pair shows. T1 `a696e0d` → `e23766b` (tree `d45664c`): "each file matches HEAD" became "each file matches its parent version". T11 `bde984e` → `1d1f432` (tree `eec0ab0`): the body said partly wrapped and misindented calls were re-wrapped and re-indented, and now says three expression bodies at the parameter list's depth after a `=>` line moved one tab deeper. T15 `d77e370` → `a0de7cb` (tree `4585735`): the 73-column subject "… in dungeon, floor and value tests" became "… in domain entity and value tests". T17 `7fe35bf` → `0b43e9a` (tree `1f6bcc4`): "the expression bodies" became "the four expression bodies", and "a blank line after split variable declarations" became "a blank line after some split statements". At spec, sir-architect decomposed the work on opus.

**Change surface:** `a46cfdf..0b43e9a` on `style/call-argument-layout`: 17 commits, 147 files changed, 5844 insertions and 1679 deletions (`git diff --shortstat a46cfdfe1a07b5de037f356bcc1e8a08272401a9..style/call-argument-layout` in the main checkout). 5844 − 1679 = 4165, the line growth the spec predicted. `git diff a46cfdf..0b43e9a` shows the full diff. Under PR mode GitHub performs the merge after this gate, so there is no local merged tree to compare.

## 4. Advisory findings

**Contract gaps: 6**

- `src/DungeonMaster.App/Platforms/Windows/App.xaml.cs:135`: `|| existing is not ResourceDictionary target)` now sits at 3 tabs, the same depth as the `TryGetValue(` arguments at lines 133-134, so the `if` condition's continuation no longer stands apart from the argument lines; C1 §1.3 prescribes exactly this, so a possible follow-up for the conventions (T1, `reviews/T1.md`)
- `src/DungeonMaster.App.UiTests/DisplayScale.cs:104-108`: the L2-prescribed result leaves `StringComparison.Ordinal) || nativeWindowHandle.StartsWith(` mid-line, with the second call's arguments a tab deeper than the first's; correct per C1, a note on the contract (T5, `reviews/T5.md`)
- `src/DungeonMaster.App.UnitTests/Theme/MauiPropertyTypeTests.cs:392`: the `if (name.Contains(` arguments, at tab depth 3, sit at the same depth as the `{` block body below; the layout L1 prescribes (T6, `reviews/T6.md`)
- `src/DungeonMaster.Tests/App/Theme/GeometryScaleTests.cs:270-276`: L1 applied literally inside a continued expression puts a wrapped call's arguments at the same depth as, or shallower than, the continuation lines after it, so a reader finds the call's end only by its `)`; also `GeometryScaleTests.cs:278-281`, `ThemeSource.cs:632-637` and `TokenBindingFixture.cs:300-303`; a convention question for dm-conventions §3 (T7, `reviews/T7.md`)
- `src/DungeonMaster.Tests/App/ViewModels/NavigationLoadIsObservedTests.cs:224-226`: C1 lays out a wrapped call's arguments at the same depth as the `&&`/`||` continuation that follows them; also `PlaceVertexOutcomeIsEnsuredTests.cs:242-244`, and the fluent chain at `PlaceVertexOutcomeIsEnsuredTests.cs:166-168`; a readability note for the conventions (T8, `reviews/T8.md`)
- `contracts/C1-measurement.md:835`: prove.pl's TWOARG2 check compares lines as a set, and the tip output has 6 duplicated keys once line numbers are dropped, so a lost or extra duplicate of a kept line would not show in `CHECK TWOARG2 PASS` alone; criterion 7 is met here by the separate multiset compares, and a later session reusing prove.pl should compare counts per line (T18, `reviews/T18.md`)

**Session conduct: 3**

- T5's report: its criterion-10 evidence cites a raw `addedBlank` of 37 from its own `diffstat.sh`, outside the six instruments, and explains away the extra one; git's rendering shows 36 added and 0 removed, so the explanation is right (`reviews/T5.md`)
- T8's scratch: `S/prove-dev.log` has no `CMD:` line and holds the 18:24 all-PASS run because dev.sh overwrites it, so the mid-session dev-run output in the report's resume note is no longer on disk; no criterion relies on it (`reviews/T8.md`)
- T14's report: per-file census-site counts 30, 25 and 29 (CollectionWrapperCachingTests, AreaOutlineTests, EntityEqualityTests) where `sites-a46cfdf.txt` gives 27, 26 and 31; both total 84 and the diff covers every listed site; affects nothing that ships (`reviews/T14.md`)

## 5. Metrics

- **userInteractions:** 3 (Gate 1, Gate 2 and this Gate 3; the closeout question is inside Gate 3)
- **escalationsRaised:** 0
- **reviewRounds:** 0
