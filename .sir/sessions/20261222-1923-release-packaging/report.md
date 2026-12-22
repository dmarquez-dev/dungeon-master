sir-sdlc 1.0.62 — Gate 3 report — 20261222-1923-release-packaging

**Decisions needed:** none blocking — Gate 3 asked a disposition on 8 findings in section 4, on 1 item it was the first to see, and on 3 advisories from the revision re-reviews, all answered before this re-render; escalation E1 resolved at Gate 1 with no deferred action.

## 2. Acceptance criteria

72 criteria across 4 tasks (`validate.mjs criteria`), 72 met.

- **T1** · backend · 19 criteria · 19 met (all 19 met again at the round-2 review, after Gate 3 revision round 1, a comment-only edit)
- **T2** · backend · 18 criteria · 18 met
- **T3** · backend · 18 criteria · 18 met (all 18 met again at the round-2 review, after Gate 3 revision round 1, a comment-only edit)
- **T4** · architecture · 17 criteria · 17 met

Criteria resting on a demonstration: 39 criteria in 35 rows. T2's and T4's rows are from their round-1 reviews. T1's and T3's round-2 reviews carried every run-based row over on a non-comment byte compare with must-fail controls (T1: `noncomment.py`, equal hash `3e9f97a44f4c41ac`, two controls differ; T3: `nc.py`, `EQUAL`, two controls `DIFFER`), and re-checked T1 c1, c2, c17, c18 and T3 c2-c9, c17 against the new files; those rows below are the round-2 evidence.

- **T1 c1** · met · reviewer-reproduced: the `cat-file --filters 0c7590c:` extract hashes `ded8c7a5…0b8c`; t1-pre.log's hashes, copies and no-tasks line stand
- **T1 c2** · met · reviewer-reproduced: `diff csproj.0c7590c <revised>` has hunks `102a103,110`, `138c146,150` and `153a166,193`, only base line 138 changed; items (a)-(c) byte-identical to round 1 by the equal non-comment hash; the (d) comments give why without a false premise
- **T1 c3** · met · reviewer-reproduced (round 1): `Get-Command … ParamBlock.Parameters` prints the three `[Parameter(Mandatory)] [string] $BuildNumber/$OutputDirectory/$EnvironmentFile` in order; Build-Release.ps1 unchanged since
- **T1 c6, c7, c8, c9, c10** · met · reviewer-reproduced (round 1): one census run: `LOCALEDIRS=1`, `LOCALE_SAMPLE=en-us`, `MUI=2`, `SATELLITE=0` (base 119/172/34); `PDB=0`, `ZIPPDB=0`; `GITKEEP=0`, `PACKPNG=29`; the three ML items `=False`; `FILES=466`, `ZIPENTRIES=466`, `ZIPEXEATROOT=True`, BYTES 264186570 (252 MiB), ZIPBYTES 101531231 (97 MiB)
- **T1 c12** · met · injected defect (round 1): the control ran on the ctl-publish copy with `Microsoft.ui.xaml.dll` deleted; the probe printed `WINDOW=False` and `EXITED=True EXITCODE=-532462766`, and tasklist then showed no app
- **T1 c14** · met · reviewer-reproduced (round 1): the new failure message names `RELEASE_VERSION, RELEASE_ZIP and RELEASE_PUBLISH` and `'$EnvironmentFile'`; the hunks touch none of base lines 93-108
- **T1 c17** · met · reviewer-reproduced: `d8cb0354…2db9` now, control with its last byte flipped `3cc9c852…363c`; the revision's lock-hash logs print `LOCKS_IDENTICAL` over all 9 lock files
- **T1 c18** · met · reviewer-reproduced: CRLF/LF/CR 195/195/195 for the csproj and 155/155/155 for Build-Release.ps1, no BOM; the fixture prints `CRLF=1 LF=2 CR=2`
- **T2 c1** · met · reviewer-reproduced: HIGH=0 and equal CRLF, LF and CR counts, 190 and 50; neither file starts with EF BB BF; the control prints HIGH=1 CRLF=1 LF=2 CR=2
- **T2 c4** · met · injected defect, reviewer-reproduced: an empty diff with exit 0 and `TOTAL LINES=19`; the `PrivilegesRequired=admin` copy prints exactly the 14c14 pair; the reviewer's own `diff --strip-trailing-cr` against C1 §6 exits 0
- **T2 c7** · met · reviewer-reproduced: I1 exits 1 with one line naming `0.1-beta`; the env file's sha256 is unchanged, and `out` is absent
- **T2 c11** · met · reviewer-reproduced: i5.ps1 holds exactly the six specified lines; stderr is one line and compare-i5.py prints EXACT, its control DIFFERENT; the reviewer's rv-i5.ps1 gave exit 1, one line and EXACT=True
- **T2 c12** · met · reviewer-reproduced: with both bad inputs the script exits 1 with one line naming `0.1-beta`; I1 at :86 runs before I2 at :99
- **T2 c18** · met · reviewer-reproduced: FileVersion reads `0.1.0`; I6 exits 1 with one `Build-Installer: ` line naming `ISCC exited 2` and the `.iss` path; the env file's sha256 stays at c85c97…619c, and `out6` is empty
- **T3 c1** · met · reviewer-reproduced (round 1): `release.base.yml` sha256 `4f6f3d70…0ae1`, 7903 bytes, byte-identical to `git cat-file --filters 0c7590c:.github/workflows/release.yml`
- **T3 c2** · met · reviewer-reproduced: `RUNSTEPS=11 USESSTEPS=6`, R1-R8 and D1-D9; greps run 11 / uses 6, and 9/5 on the base
- **T3 c3** · met · reviewer-reproduced: R7 and D7 each diff empty against C1's R7 block
- **T3 c4** · met · reviewer-reproduced: R8's run and env diff empty; `RELEASE_SETUP` before `RELEASE_ZIP`; "Install: run the Setup.exe" before "Portable: unzip the .zip"
- **T3 c5** · met · reviewer-reproduced: D8 and D9 diff empty against C1; `upload-artifact@v7` 2 here, 1 on the base
- **T3 c6** · met · reviewer-reproduced: toplevel, both job heads, R1-R6 and D1-D6 diff exit 0; `nc.py` `EQUAL` against 98c00d0 with two must-fail controls `DIFFER`
- **T3 c7** · met · reviewer-reproduced: the C1 §10 census prints 0 on the new file and 2 on the base
- **T3 c8** · met · reviewer-reproduced: `para-check.py` prints `LINES 38-44 MATCH` on the new file and `LINES 36-38 MISMATCH` on the base
- **T3 c9** · met · reviewer-reproduced for the grep: 0 on the new file and 2 on the base; the comments at 3-5, 17-23, 34-36, 104-108, 118-124, 157-158 and 196-197 each say what §7.3 requires
- **T3 c10** · met · reviewer-reproduced (round 1): `copy ls-files | wc -l` prints 2727; in ex, MauiProgram.cs has CR 227 and LF 227, in exlf CR 0 and LF 227; `ext tag --list` prints `v0.1.0`
- **T3 c12** · met · reviewer-reproduced for "exists" (round 1): `ISCC C:\Users\dmarq\AppData\Local\Programs\Inno Setup 6\ISCC.exe`, then `D7 RUN exit=0`; `RELEASE_SETUP=…\T3\ex\release\DungeonMaster-0.1.0-win-x64-Setup.exe` is written, and the file exists at 68092232 bytes
- **T3 c13** · met · reviewer-reproduced (round 1): the C1 §2 census over ex/release prints every required reading; BYTES 264186490 (252 MiB), ZIPBYTES 101531806 (97 MiB)
- **T3 c15** · met · injected defect (round 1): the ref `refs/heads/feature`: `::error::Ref 'refs/heads/feature' …`, then `R5 RUN exit=1` and `STOPPED after R5`; `Test-Path` then prints False
- **T3 c16** · met · injected defect (round 1): an LF checkout: `D5 RUN exit=0`, `D6 RUN exit=1`, the `Build-Release: dotnet publish … exited 1` line; `grep -c 'error IDE0055'` prints 942 on the stdout file
- **T3 c17** · met · reviewer-reproduced: `CRLF=210 LF=210 CR=210 FIRST3=6e616d BOM=False BYTES=10355`, no trailing-whitespace or tab lines; the fixture gives CRLF=1 LF=2 CR=2
- **T4 c2** · met · injected defect: one byte of line 100, char 6536; the reviewer re-ran `head -n 209 | sha256sum` and got `0b9b8f3c…0f01` over 21393 bytes; the mutated control gives `e56cf857…5d58`
- **T4 c3** · met · reviewer-reproduced: the reviewer's diff against the 0c7590c bytes is byte-identical to `t4-adr.diff`, three hunks: `212c212`, `286,289c286,293` and `311a316,433`
- **T4 c5** · met · red step in `t4-census-pre.log`, reviewer-reproduced: `para-check.py` gives `LINES 285-293 MATCH` on the worktree file and `LINES 285-289 MISMATCH` on 0c7590c
- **T4 c6** · met · reviewer-reproduced: the census gives 0 for the ADR and 0 for release.yml, against 2 and 2 at 0c7590c
- **T4 c15** · met · reviewer-reproduced: the reviewer built `r-figures.log`, 82 tokens, and found a source for every token
- **T4 c16** · met · reviewer-reproduced: CRLF/LF/CR 433/433/433, first bytes `232041`; the fixture gives 1/2/2

Every criterion's row: `.sir/sessions/20261222-1923-release-packaging/reviews/T1.md` to `T4.md`.

**Coverage**, as mapped at Gate 2, amended where an amendment changed a contract (none did), and checked at Gate 3: 17 of 20 definition-of-done rows met by their tasks' verdicts and 2 more by human checks, and 7 of 7 contract rows `called`, `called (pre-existing)` or `applied`, every prediction confirmed. Exceptions:

- **DoD6** · uncovered at Gate 2 (D4: routed to human check H1) · met: H1 passed.
- **DoD11** · uncovered at the draft; Gate 2 D1 installed Inno Setup per user and added T2 c16-c18 · met (T2 c16-c18, T3 c12, c14).
- **DoD19** · uncovered at Gate 2 (D4: routed to human check H2) · met: H2 passed.
- **DoD20** · the orchestrator's (Gate 3 backlog edit) · applied after approval: the code-signing row, and this session's dry run and merge release added to the H1-H7 row.

**Limits:** none — every verification command ran in the worktree. The ISCC entry, not runnable at session setup, was re-probed at the tip `98c00d0`: `Build-Installer.ps1` found `C:\Users\dmarq\AppData\Local\Programs\Inno Setup 6\ISCC.exe` and built the Setup.exe, exit 0.

**Human checks.** Gate 1 listed none. Two were added at Gate 2 (D4): H1 for DoD6, because only a person can see that the slimmed build still draws its object images and places objects, and H2 for DoD19, because Gate 2 D2 declined an automated install round trip. Both ran on a Setup.exe this gate built from the worktree at `98c00d0` (`Build-Release.ps1` exit 0, then `Build-Installer.ps1` exit 0; the worktree stayed clean). The Gate 3 revisions after it changed comments only, so the payload it installed is the payload `f7b5b40` builds. Nothing ran from the worktree.

- **H2 (install and uninstall)** · passed. The user ran `C:\Users\dmarq\AppData\Local\Temp\claude\s\014026930512\scratchpad\sir\20261222-1923-release-packaging\g3\release\DungeonMaster-0.1.0-win-x64-Setup.exe`: no UAC prompt, installed into `C:\Users\dmarq\AppData\Local\Programs\Dungeon Master`, listed in Start and Installed apps, and after the uninstall the database was kept. The orchestrator then read `ls`: the install folder no longer exists, and `C:\Users\dmarq\AppData\Local\DungeonMaster\dungeon-master.db` is present.
- **H1 (the slimmed build works)** · passed. The user opened an existing dungeon in the installed app (against the real database, no new migration): the floor map showed the object images, and placing an object worked as in v0.1.0.

Still open in `.sir/backlog.md`: the row from 20261222-0221-per-merge-release, "Check the per-merge release workflow `.github/workflows/release.yml` on GitHub (H1-H7 …)". Its H1 and H2 were observed at this gate with `gh`: the pull request run `51143883117` succeeded with `Windows x64 release dry run` green, `Windows x64 release` skipped, its log holding `TOTAL PASS=18 FAIL=0` and no `NU1004`, and the artifact `DungeonMaster-0.1.0-win-x64.zip`; the merge run `51145752494` succeeded, `v0.1.0` is tagged at the merge commit `0c7590c`, and `gh release view v0.1.0` shows `Dungeon Master 0.1.0 (build 2)`, the fixed sentence before the generated notes, and the zip. Its H3-H7 cannot be made at this gate: they need a release on GitHub after this session's merge, or Windows Sandbox. The backlog edit (DoD20) keeps H3-H7 and adds this session's pull request dry run and merge release:

- **Per-merge H3** · after this session's merge: download the zip with `gh release download v0.1.1 --pattern '*.zip'`, unzip it in Windows Sandbox (no .NET SDK) and run `DungeonMaster.App.exe`. Pass: the window opens.
- **Per-merge H4** · after this session's merge: `gh release view v0.1.1` exists, and its title's build number is higher than `v0.1.0`'s `build 2`.
- **Per-merge H5** · only if a release run fails with `NU1004` naming `Microsoft.NET.ILLink.Tasks`: settle `src/DungeonMaster.App/packages.lock.json` on the runner's SDK, or pin that SDK in `global.json`.
- **Per-merge H6** · two pull requests merged within one release run's duration: both push runs complete, neither cancelled, and their tags are in merge order.
- **Per-merge H7** · `gh workflow run release.yml --ref <a branch other than main>` fails at `Check the branch` with an `::error::` line naming the ref, and creates no tag.
- **This session's dry run** · on this session's pull request: the `Build the installer` log prints `ISCC <path>` (or a `Build-Installer: ISCC.exe not found` line), which settles where the runner's ISCC.exe is, and the run has two artifacts, `DungeonMaster-0.1.0-win-x64-Setup.exe` and `DungeonMaster-0.1.0-win-x64.zip`.
- **This session's merge release** · after the merge: `gh release view v0.1.1` shows both `DungeonMaster-0.1.1-win-x64-Setup.exe` and `DungeonMaster-0.1.1-win-x64.zip`, and its notes name the installer first and the zip as the portable option.

Not asked: T1's reviewer suggested launching the slimmed build on a Windows machine whose display language is not English. `spec.md` puts that out of scope with no row, and ADR-004 and now the csproj comment record it as unmeasured.

## 3. What ran

- **T1** · sir-backend-engineer, then sir-reviewer · backend · opus / opus · 2 reviews (the second after Gate 3 revision round 1) · 1 round · 0 redispatches · bb66005 (revision round 1, on 5461a5a)
- **T2** · sir-backend-engineer, then sir-reviewer · backend · opus / opus · 1 review · 0 rounds · 0 redispatches · 48c2a05
- **T3** · sir-backend-engineer, then sir-reviewer · backend · opus / opus · 2 reviews (the second after Gate 3 revision round 1) · 1 round · 0 redispatches · f7b5b40 (revision round 1, on 70dd68e)
- **T4** · sir-architect, then sir-reviewer · architecture · opus / opus · 1 review · 0 rounds · 0 redispatches · 98c00d0

Operations: `init-session` (sir-git, haiku), `decomposition` (sir-architect, opus), `commit-T1` to `commit-T4`, and `commit-T1` and `commit-T3` again for the Gate 3 revisions (sir-git, haiku).

**Change surface:** `0c7590c..f7b5b40` (`git merge-base main ci/release-packaging` to the branch tip), 6 commits, 6 files changed, 473 insertions, 29 deletions (`git diff --stat 0c7590c..f7b5b40`). The full diff is `git diff 0c7590c..f7b5b40`. GitHub performs the merge after this gate, through the pull request, so there is no local merged tree to compare.

## 4. Advisory findings

Contract gaps: 1

- `.sir/sessions/20261222-1923-release-packaging/contracts/C1-release-packaging.md:354`: C1 §7.3 says "The build-number paragraph is section 9's"; it is section 10's (`## 10. The build-number claim`, line 478). Criterion 8 cites section 10 correctly, so no work changed (T3 A3) · dropped.

Correctness risks: 7

- `src/DungeonMaster.App/DungeonMaster.App.csproj:163-165` (at `98c00d0`): the target's comment said bin/ keeps every file "and a debug run is unchanged", while `SatelliteResourceLanguages` and the `.gitkeep` Exclude also reach bin/; the same claim sits in `spec.md:46-47` and C1 §3 (`C1-release-packaging.md:115-116`), the session's own records (T1 A1, A2, A3; T4 A1) · fixed in `bb66005`.
- `src/DungeonMaster.App/DungeonMaster.App.csproj:169-170` (at `98c00d0`): "en-us\ is kept, as the string table WinUI falls back to on every display language" stated as fact what ADR-004 labels judgment, unmeasured (T4 A2) · fixed in `bb66005`.
- `.github/workflows/release.yml:121-122` (at `98c00d0`): the R7 comment said the runner's Inno Setup 6 is found "on PATH, or under Program Files (x86) or Program Files", which nothing measured (T3 A1, T4 A3) · fixed in `f7b5b40`.
- `.github/workflows/release.yml:106-108`: the R6 comment says ApplicationVersion "lands as the fourth part of the Windows package identity version (0.2.0 on run 7 gives 0.2.0.7)"; no measurement shows it, and the same claim is in `.github/scripts/Build-Release.ps1:93-94`; both predate this session (T3 A2) · carried to the backlog.
- `.github/scripts/Build-Installer.ps1:87`: the I1 message echoes `-Version`, so a value holding a newline gives a two-line stderr; the workflow never passes one (T2 A3) · dropped.
- `src/DungeonMaster.App/DungeonMaster.App.csproj:106-108` and `:147-149` (at `bb66005`): the new bin/ sentences hold for what a build produces, not for a bin/ an incremental build leaves stale (the main checkout's bin/Debug still holds 60 satellite assemblies and 5 `.gitkeep` until a clean); ADR-004 uses the same wording (T1 A4, from the round-2 review) · dropped.
- `.github/workflows/release.yml:121` (at `f7b5b40`): "It finds the Inno Setup 6 the runner image preinstalls" still assumes, unmeasured, that the install is on one of the four routes; C1 §7.3 requires the sentence and the comment now says the route is unknown (T3 A5, from the round-2 review) · dropped.

Session conduct: 3

- T3: frozen criterion 10's letter ("Git runs only in these scratch repositories") sat against criterion 11, whose required `Test-ReleaseVersion.ps1` run makes its own fixture repositories; the reviewer judged it met on C1 §9.2's purpose (T3 A4) · dropped: the 2026-12-22 lesson from 20261222-0005-final-backlog-rows records the same shape.
- T2: the implementer's pre-publish `tasklist /FI ...` errored because Git Bash rewrote `/FI` as a path; `MSYS_NO_PATHCONV=1 tasklist` worked (T2 A2) · carried to `.sir/lessons.md`.
- T3: the revision implementer's comment-only proof (`verify.py`) dropped every `#` line, including one inside a `run: |` block, so an injected line there was invisible to it; the reviewer's block-aware `nc.py` saw it, and nothing certified was wrong (T3 A6, from the round-2 review) · carried to `.sir/lessons.md`.

Test and CI concerns: 1, in `reviews/T2.md`.

Cosmetics: 1, in `reviews/T2.md`.

**First seen at this gate** (not a section-4 finding): `src/DungeonMaster.App/DungeonMaster.App.csproj:174-175` (at `98c00d0`) cited "contract C1 section 8 of SIR session 20261222-1923-release-packaging" in a shipped project file, added by this session's `5461a5a` (T1) · fixed in `bb66005`, which cites ADR-004 instead; a session-id census over `src` and `.github` at `f7b5b40` now finds only the older test-file citation in `src/DungeonMaster.Tests/Docs/AuditBoldParity/BoldParityScanner.cs:8`.

## 5. Metrics

- **userInteractions** · 3 (Gate 1 with E1, Gate 2, and this Gate 3, whose dispositions, re-asked advisories and closeout question are all part of it)
- **escalationsRaised** · 1 (E1 at Gate 1)
- **reviewRounds** · 2, the sum of section 3's rounds: T1's and T3's Gate 3 revision round 1
