sir-sdlc 1.0.62 — Gate 3 report — Small

**Decisions needed:** none — the one escalation, E1, was answered at Gate 1 (run H7 on a throwaway branch) with no deferred action.

## 2. Acceptance criteria

- **C1** · met · reviewer-reproduced: `.github/workflows/release.yml:121-128` names dry run 51186363351 and release run 51187608722, and says the runner found ISCC.exe on PATH ("the first route of that order") at `C:\ProgramData\Chocolatey\bin\ISCC.exe`. The old "not known" sentence is gone, and the rest of the old content is kept. The reviewer re-ran `gh run view <id> --log | grep "ISCC C:"` for both runs and ruled out every other branch of `Build-Installer.ps1`: no `-IsccPath` is passed, and each install-folder candidate ends in `Inno Setup 6\ISCC.exe`.
- **C2** · met · orchestrator: `git diff --minimal --numstat 386fbd9` lists only `.github/workflows/release.yml` (4 added, 3 removed). The block-aware checker `commentonly.py` printed `CHANGED=7 FAILS=0 PASS` on the change. It printed `FAIL` on both must-fail controls: an added non-comment line at 129, and a `# injected` line inside the `run: |` block at 132.
- **C3** · met · reviewer-reproduced: CR=214 LF=214 in the working tree, by `tr -cd '\r'` and `tr -cd '\n'` piped to `wc -c`; no CR stands alone. The base had 213, and the +1 equals the diff's net of 4 added and 3 removed.
- **C4** · met · reviewer-reproduced: the added lines :125-128 are 97, 98, 94 and 76 characters, each indented six spaces before `# `. The longest comment line is still 99, and every break falls where a fill to 99 puts it.
- **C5** · met · orchestrator: `gh workflow run release.yml --ref ci/h7-dispatch-probe` started run 51195866961 (workflow_dispatch, conclusion failure). It failed at `Check the branch` with `##[error]Ref 'refs/heads/ci/h7-dispatch-probe' is not refs/heads/main: only main is released.`, and the zip, installer and release steps were skipped. `git ls-remote --tags origin` listed `v0.1.0`, `v0.1.1` and `v0.1.2` before the dispatch and the same three after the run. The branch was pushed at `386fbd9` and then deleted, and `git ls-remote --heads origin ci/h7-dispatch-probe` prints nothing.
- **C6** · met · orchestrator: `git status --porcelain` shows only ` M .github/workflows/release.yml` among tracked files. The untracked entries are the three `contracts/__pycache__/` folders that were already there at session start, and this session's own directory.
- **C7** · applied after approval: backlog row 28 (`2026-12-22 20261222-0221-per-merge-release`) is rewritten keyed on its date-and-id opening, with CR and LF counted before and after.
  - It drops the installer dry run, the installer release, H4 and H7.
  - Dry run 51186363351 printed `ISCC C:\ProgramData\Chocolatey\bin\ISCC.exe` and uploaded two artifacts, `DungeonMaster-0.1.1-win-x64-Setup.exe` and `DungeonMaster-0.1.1-win-x64.zip`. They are named 0.1.1 because a dry run computes the next release's version, not the 0.1.0 the row predicted.
  - `v0.1.1` is `Dungeon Master 0.1.1 (build 4)`, with both assets, and its notes name the installer first and the zip as Portable.
  - `v0.1.2` is `build 6`.
  - The row keeps H5 and H6, and keeps H3 unless the human check below passes.

**Human checks**

H3, this gate's one check, the same one Gate 1 listed. It needs Windows Sandbox, which is not installed on this machine (`Get-Command WindowsSandbox*` and `Get-AppxPackage *Sandbox*` find nothing, and there is no `C:\Windows\System32\WindowsSandbox.exe`). Do it in any clean Windows x64 environment with no .NET SDK.

1. Only if you want Sandbox: open Settings, then System, then Optional features, then More Windows features, tick Windows Sandbox (needs admin), and reboot.
2. Start Windows Sandbox, open Edge inside it, and download `DungeonMaster-0.1.2-win-x64.zip` from `https://github.com/dmarquez-dev/dungeon-master/releases/tag/v0.1.2` (the repository is public).
3. Extract the zip and run `DungeonMaster.App.exe`. SmartScreen may warn, because the build is unsigned: choose More info, then Run anyway.
4. Pass: the Dungeon Master window opens. Fail: nothing opens, or an error names a missing runtime.

Not made at this gate, and staying open in the same row:

- **H6** (asked by 20261222-0221-per-merge-release): two pull requests merged within one release run's duration both release, in merge order. It needs two merges about 4.5 minutes apart.
- **H5** is a contingency rather than a check: it says what to do if a release build fails with NU1004.

## 3. What ran

- **T1** · sir-backend-engineer, then sir-reviewer · backend · opus / opus · 1 review · 0 rounds · uncommitted until approval
- **Orchestrator**: H7 (C5) and the C2 and C6 reads. sir-git on haiku was dispatched twice, once to push `ci/h7-dispatch-probe` at `386fbd9` and once to delete it.
- **Gate 1**: Small confirmed, and E1 answered with Run H7 on a throwaway branch.
- **Change surface**: `git diff --stat HEAD -- .github/workflows/release.yml` reports 1 file changed, 4 insertions(+), 3 deletions(-). `git status --short -- .github/workflows/release.yml` shows ` M`, with no new files. The full diff is `git diff HEAD -- .github/workflows/release.yml`. Under PR mode there is no local merge: GitHub performs it once the pull request is merged.
- **No build or tests ran**: the diff changes only YAML comment lines (C2). The pull request's own dry run exercises the workflow.

**Advisory findings:** none.
