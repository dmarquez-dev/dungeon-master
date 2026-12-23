sir-sdlc 1.0.62 — Gate 3 report — Small

**Decisions needed:** none. E1, the one escalation, was answered at Gate 1 (pin exactly in global.json, 10.0.405 with rollForward disable) and left no deferred action. The review raised no blocking finding.

## 2. Acceptance criteria

- **C1** · met · reviewer-reproduced: `global.json` holds only `sdk.version` `10.0.405` and `sdk.rollForward` `disable`, with the tab layout of `git show 1c1ffa0:global.json`. The json.load command prints `{'sdk': {'version': '10.0.405', 'rollForward': 'disable'}}`. CR=6 and LF=6, with 0 lone CR and no BOM.
- **C2** · met · injected defect, reviewer-reproduced: `sdk-check.log` shows `dotnet --version` printing `10.0.405` in the repository root. With sdk.version 10.0.406 it exited 155 with `Requested SDK version: 10.0.406`, and sha256 `15b4fc04…` was the same before and after the revert. The reviewer re-ran `dotnet --version` and got 10.0.405. It also repeated the control in scratch copies: 10.0.406 exits 155, and 10.0.405 resolves to 10.0.405 even with 11.0.101 installed.
- **C3** · met · reviewer-reproduced: `restore.log` shows `dotnet restore src/DungeonMaster.sln --locked-mode` exiting 0. `git status --porcelain -- '*packages.lock.json'` prints nothing; the orchestrator ran it, and the reviewer ran it again.
- **C4** · met: in `build.log`, the tasklist line "No tasks are running…" comes before the build command. Then `Build succeeded.`, `0 Warning(s)`, `0 Error(s)`, exit 0. Nothing launched `DungeonMaster.App.exe`.
- **C5** · met · reviewer-reproduced: in `Directory.Build.props` only comment lines 11-12 change (numstat 2/2). "pins the SDK band" became "pins the SDK exactly", and "that band's analyzers" became "that SDK's analyzers". The comment keeps MASTER-009 / XCUT-003 and the AnalysisLevel point, and the indentation is still two tabs plus five spaces. Line widths are 95, 97 and 70 with tabs counted as 4. CR=LF=23, with 0 lone CR.
- **C6** · met · reviewer-reproduced: in `docs/architecture-decisions.md`, one hunk at :293-299 (numstat 7/1) carries every required clause. Widths are 98, 96, 93, 99, 100, 97 and 10, a greedy wrap at 100. CR=LF=439, which is 433 plus 6, with 0 lone CR. The reviewer checked each claim against its source:
  - In setup-dotnet v6 `getVersionFromGlobalJson`, `disable` matches no case, so the version is passed through exactly.
  - Every workflow job that runs dotnet uses `setup-dotnet@v6` with `global-json-file`: `ef-model-check.yml:17-19` and `release.yml:83-85` and `:169-171`. None sets `working-directory`.
  - The SDK's own bundled versions set ILLink 10.0.16, which matches `src/DungeonMaster.App/packages.lock.json:429-432`.
  - `git grep` finds no other text this change makes false outside `docs/audit/`, `.sir/` and `.dir-sdlc/`.
- **C7** · met · orchestrator: `git status --porcelain` shows only ` M Directory.Build.props`, ` M docs/architecture-decisions.md` and ` M global.json` as tracked changes. The untracked entries are the three `contracts/__pycache__/` folders that were there at session start, plus this session's directory.
- **C8** · applied after approval: backlog row 28 (`2026-12-22 20261222-0221-per-merge-release`) is rewritten, keyed on its date-and-id opening, with its neighbours read back and CR and LF counted before and after.
  - H5, the NU1004 recovery note, is dropped; the exact pin prevents that failure.
  - H8 is added. It is the reviewer's human observation below, which no check at this gate can reach.
  - H3 and H6 are kept.

**Human checks**

Gate 1 listed none, and this gate adds one, H8. It is added because the claim that setup-dotnet installs exactly 10.0.405 rests on reading the action's source, and no GitHub run has shown it yet. H8 cannot be made at this gate: the first run with the pin is this pull request's dry run, which starts only after approval pushes the branch. H8 therefore goes into row 28, and `wait` wakes the session if that dry run goes red.

- **H8** (asked by this session): run it after the pull request opens, and again after it merges.
  1. Run `gh run list --workflow release.yml --branch build/exact-sdk-pin` for the dry run, or `--branch main` for the merge's release run, and take the run id.
  2. Run `gh run view <id> --log`, and in the `actions/setup-dotnet@v6` step read the `install-dotnet.ps1` command line and the `dotnet-install:` line after it.
  3. Pass: the install names version `10.0.405` and no `-Channel 10.0.4xx` (release run 51200078461 showed `-Channel 10.0.4xx` before the pin), and the build step passes with no `NU1004`. Fail: `-Channel 10.0.4xx`, any other SDK version, or NU1004.

Not made at this gate. These stay open in the same row:

- **H3** (asked by 20261222-0221-per-merge-release): on any Windows x64 PC without the .NET SDK, download the latest release's `DungeonMaster-<version>-win-x64.zip` from the repository's Releases page, unzip it and run `DungeonMaster.App.exe`. SmartScreen may warn, because the build is unsigned: choose More info, then Run anyway. Pass: the Dungeon Master window opens.
- **H6** (asked by 20261222-0221-per-merge-release): merge two pull requests within one release run's duration, about 4.5 minutes. Both must release, with neither run cancelled and their tags in merge order (`gh run list --workflow release.yml --branch main`, `git ls-remote --tags origin`).

## 3. What ran

- **T1** · sir-backend-engineer, then sir-reviewer · backend · opus / opus · 1 review · 0 rounds · uncommitted until approval
- **Orchestrator**: the git reads for C3 and C7.
- **Gate 1**: Small was confirmed, and E1 was answered with "pin exactly in global.json".
- **Change surface**: `git diff --stat HEAD -- global.json Directory.Build.props docs/architecture-decisions.md` reports 3 files changed, 11 insertions(+), 5 deletions(-). `git status --short` over the same three paths shows ` M` for each, with no new files. The full diff is `git diff HEAD -- global.json Directory.Build.props docs/architecture-decisions.md`. Under PR mode there is no local merge: GitHub performs it once the pull request is merged.

## 4. Advisory findings

- test and CI concerns: 1
  - `docs/architecture-decisions.md:293-295`: no GitHub run has shown that setup-dotnet installs the exact version. The claim rests on the setup-dotnet v6 source. The "Not observed" bullet at `:307` still lists the .NET setup step as not run, so the ADR does not overclaim. H8 carries the observation.
- cosmetics: 1
  - `docs/architecture-decisions.md:295-296`: "The lock files, whose `Microsoft.NET.ILLink.Tasks` entry…", but only `src/DungeonMaster.App/packages.lock.json` holds that entry (`git grep -n "Microsoft.NET.ILLink.Tasks" -- '*packages.lock.json'` finds one file). The wording follows C6.
