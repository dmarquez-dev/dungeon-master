sir-sdlc 1.0.62 — Gate 3 report — Small

**Decisions needed:** none blocking — Gate 3 asks a disposition on 1 finding in section 4; escalation E1, raised at this gate, was answered (fix now) and left no deferred action.

## 2. Acceptance criteria

Verdicts from the revision round 1 review, over the working tree after the fix. C3 and C4 were amended by E1 (amendments A1 and A2 in `session.json`).

- **C1** · met: `precheck.log` records 22:41:37Z, the `Get-Process -Name DungeonMaster.App ... | Measure-Object` command and `Count : 0`, ahead of the 22:41:46Z publish start; round 1 re-ran no publish.
- **C2** · met: `publish.log` has StartUtc 22:41:46.36Z, the repository root as working directory, the command matching C2 token for token, the full output, `ExitCode: 0` and EndUtc 22:42:47.28Z; round 1 re-ran no publish.
- **C3** · met · amended · reviewer-reproduced: readings (a)-(c) as in round 0 (obj `Package.appxmanifest` `Version="0.2.0.7"`, written 22:41:55.30Z inside the publish; 0 `*.appxmanifest` or `AppxManifest.xml` among 466 published files; exe FileVersion 0.2.0.0, ProductVersion `0.2.0+0f25de7...`), plus (d): the reviewer's own PEReader/MetadataReader read of the published dll (LastWriteTimeUtc 22:42:34.19Z, inside the publish) found 4 AssemblyMetadata attributes, the one keyed `Microsoft.Maui.ApplicationModel.AppInfo.Version` holding `0.2.0.7`. Amendment A1 added reading (d).
- **C4** · met · amended: every sentence at release.yml:104-111 and Build-Release.ps1:93-97 checked against the readings: unpackaged from `-p:WindowsPackageType=None` (Build-Release.ps1:107), Identity 0.2.0.7 under obj from (a), "no package manifest" from (b), exe FileVersion 0.2.0.0 from (c), the dll's AppInfo.Version 0.2.0.7 from (d); nothing rests on the premise that the run number reaches nothing published, no claim about what AppInfo returns at run time, and the retained text is unchanged. Amendment A2 required the dll sentence, "package manifest", and no AppInfo run-time claim.
- **C5** · met: every -/+ content line of the round-1 diff starts `#` after whitespace, and release.yml:107-111 sit at step indent after the blank line 103 that ends the `run: |` block at :96; the orchestrator's checker printed `RESULT PASS FAILS=0` on that diff, the same diff with an appended non-comment line printed `RESULT FAIL FAILS=1`, and the detector reports lines 107, 111, 112 OUTSIDE and 97, 116 IN-RUN in the current file.
- **C6** · met · reviewer-reproduced: release.yml CR=213 LF=213 and Build-Release.ps1 CR=158 LF=158 by `tr -cd`, against 210/210 and 155/155 at base, net +3 comment lines each (5 added, 2 removed); 0 lone CR, 0 lone LF.
- **C7** · met · reviewer-reproduced: release.yml:107-111 are 98/96/96/79/67 characters at a 6-space indent, Build-Release.ps1:93-97 are 100/96/93/88/61 at column 0; the short lines 110 and 96 are short because the next token, the 47-character key, would not fit.
- **C8** · met · reviewer-reproduced: `pwsh -NoProfile` `Parser.ParseFile` reports `ParseErrors: 0` (522 tokens); control `ParseInput('if ($x) {')` reports 1 error.
- **C9** · met: `git status --porcelain` after the revision shows ` M` only on the two target files (plus the untracked session directory and three `__pycache__` directories present at session start); no `packages.lock.json` changed.
- **C10** · met: the logs record only Get-Process, the publish and read-only readings; round 1 wrote only the two target files and helper scripts in its scratch directory.
- **C11** · applied after approval: row 20261222-1923-release-packaging "Measure the run-number claim in `.github/workflows/release.yml` ..." is removed from `.sir/backlog.md` in this gate's backlog edit.

Superseded by revision round 1 (round 0 review, in the reviewer's words):

- **C3** (before amendment A1) · met · reviewer-reproduced: re-ran all three readings and got the logged values: (a) the obj `Package.appxmanifest`, absent before the publish, LastWriteTimeUtc 22:41:55.30Z, `Version="0.2.0.7"`; (b) 466 files under publish/, 0 named `*.appxmanifest` or `AppxManifest.xml`, 0 like `*manifest*`; (c) exe FileVersion 0.2.0.0, ProductVersion `0.2.0+0f25de7f70282058ee5be8e2669d487df6c42abf`.
- **C4** (before amendment A2) · met: every location claim in release.yml:107-109 and Build-Release.ps1:93-95 rests on readings (a), (b) or (c), the 0.2.0 / 7 example uses only measured values, and the kept content is present.
- **C5** · met: all 10 changed lines (2 removed and 3 added per file) start with `#`; checker `RESULT PASS FAILS=0`, both must-fail controls (an appended non-comment line, a `# injected` line inside the `run: |` block at :96-102) `RESULT FAIL FAILS=1`.
- **C6** · met · reviewer-reproduced: CR=211 LF=211 and CR=156 LF=156, net +1 per file.
- **C7** · met · reviewer-reproduced: release.yml:107-109 98/97/83, Build-Release.ps1:93-95 100/96/94.
- **C8** · met · reviewer-reproduced: 0 errors (518 tokens); control `Step 4 {` copy reported 1 error.

**Human checks still open in `.sir/backlog.md`** (none from this session; this session's checks were all static):

- **20261222-0221-per-merge-release, "Check the per-merge release workflow `.github/workflows/release.yml` on GitHub"** (H3-H7 and the installer checks). The merge release run for PR #65, `51187608722`, finished `success` (`gh run list --workflow release.yml --limit 1`), so the installer-release half of the row can now be read. Against the main checkout, after this pull request merges:
  1. Run `gh release view v0.1.1`: pass is a release listing both `DungeonMaster-0.1.1-win-x64-Setup.exe` and `DungeonMaster-0.1.1-win-x64.zip`, notes naming the installer first and the zip as the portable option, and a title whose build number is higher than `v0.1.0`'s `build 2` (H4); fail is either asset missing or a build number at or below 2.
  2. Run `gh release download v0.1.1 --pattern '*.zip'`, unzip it in Windows Sandbox (no .NET SDK) and launch `DungeonMaster.App.exe`: pass is the window opening (H3); fail is an error dialog or no window.
  3. H5, H6 and H7 as the row words them: NU1004 handling on an SDK bump, two merges inside one run's duration, and `gh workflow run release.yml --ref <a branch other than main>` failing at `Check the branch`.
- **20261222-1923-release-packaging, "Sign the installer and the app"**: not a check yet; it waits on a code-signing certificate.

## 3. What ran

- **T1** · sir-backend-engineer, then sir-reviewer · backend · opus / opus · 2 reviews · 1 round · uncommitted until approval
- Revision round 1: at the first render of this gate the user chose fix now for both advisories, A2 (contract gap, "no manifest") and A1 (correctness risk, the dll's AppInfo.Version metadata); the fix for A1 amended C3 and C4 through escalation E1 (amendments A1 on C3, A2 on C4), a fresh sir-backend-engineer (opus) rewrote both comment blocks from the existing publish output without re-publishing, and a fresh sir-reviewer (opus) re-reviewed and passed.
- Amendments: 2. A1 · C3 · added reading (d), the dll's `AppInfo.Version` AssemblyMetadata value with its timestamp · E1. A2 · C4 · added that the comments say the run number reaches the dll, name the package manifest, and claim nothing about AppInfo at run time · E1.
- Change surface, against `HEAD` (0f25de7) on branch `ci/release-version-comments`: `git diff --stat HEAD -- .github/workflows/release.yml .github/scripts/Build-Release.ps1` prints 2 files changed, 10 insertions, 4 deletions; `git status --short --` over the same two paths shows both ` M` and no untracked file. `git diff HEAD -- .github/workflows/release.yml .github/scripts/Build-Release.ps1` gives the full diff.
- Under PR mode no local merge is made: GitHub performs the merge after this gate, so there is no merged-tree comparison here.
- The publish (measurement only) wrote `src/DungeonMaster.App/obj/Release/` and `bin/Release/` output, both git-ignored, and its publish folder to the T1 scratch directory.

## 4. Advisory findings

Round 0's A2 (contract gap) and A1 (correctness risk) were fixed in revision round 1, and round 0's cosmetic finding (Build-Release.ps1:93 at exactly 100 characters) still stands as written. Round 1's review found:

- Correctness risks: 1
  - `.github/workflows/release.yml:110-111`, `.github/scripts/Build-Release.ps1:96-97`: filed as no defect: the comments do not say the dll is the only published file carrying the run number, and the measurement backs that reading: a scan of all 466 published files for `0.2.0.7` as ASCII and UTF-16LE found it in exactly 1 file, `DungeonMaster.App.dll`, matching reading (d).
- Cosmetics: 2
  - `.github/workflows/release.yml:109`: 96 characters, and the next word, "run", would fit within 100; the base comments wrap greedily, so this one line is not.
  - `.github/scripts/Build-Release.ps1:93`: the line is exactly 100 characters, the limit C7 allows.
