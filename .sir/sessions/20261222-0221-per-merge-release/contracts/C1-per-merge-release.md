<!-- frozen: 20261222-0221-per-merge-release, Gate 2 -->

# C1: Per-merge release — scripts, workflow shape, local proof

Declarations only. Section numbers are cited by the manifest's criteria. Paths are relative to the
repository root unless written absolute. "Exit 1" means the process exit code is exactly 1.

Tasks: T1 owns `.github/scripts/Get-ReleaseVersion.ps1` and `.github/scripts/Build-Release.ps1`;
T2 owns `.github/scripts/Test-ReleaseVersion.ps1`; T3 owns `docs/architecture-decisions.md`;
T4 owns `.github/workflows/release.yml`.

No file any task writes cites a path under `.sir/`.

## 1. The versioning rule (discussion D2; rule, consumed by T1, T3, T4)

- MAJOR and MINOR are the first two components of the single `<ApplicationDisplayVersion>` element
  in `src/DungeonMaster.App/DungeonMaster.App.csproj` (`0.1.0` at `ea1f3bc`, line 88). Any third
  component there is ignored.
- A release tag is a tag whose whole name matches, case-sensitively,
  `^v([0-9]{1,9})\.([0-9]{1,9})\.([0-9]{1,9})$`. Every other tag is ignored
  (`v0.1.0-rc1`, `foo`, `V0.1.5`, `v0.1`, `v0.1.2.3`). Components compare as integers.
- PATCH is one more than the highest PATCH among release tags whose MAJOR and MINOR equal the
  csproj's (integer comparison of each component), or 0 when there is none. The first release is
  therefore `v0.1.0`.
- A minor or major bump is a pull request that edits that csproj value.
- The tag name is `v<MAJOR>.<MINOR>.<PATCH>`. The release version string is
  `<MAJOR>.<MINOR>.<PATCH>`, with no `v`.

## 2. `.github/scripts/Get-ReleaseVersion.ps1` (implemented by T1; consumed by T2, and by T1's Build-Release.ps1)

```powershell
[CmdletBinding()]
param(
	[Parameter(Mandatory)] [string] $ProjectPath,
	[Parameter(Mandatory)] [string] $RepositoryPath
)
```

- Invocation contract: `pwsh -NoProfile -File <script> -ProjectPath <csproj> -RepositoryPath <dir>`.
- Reads tags with `git -C <RepositoryPath> tag --list` and nothing else from git. Writes no file,
  creates and deletes no tag, changes no git state.
- Success: exit 0; stdout is exactly one line, the release version per section 1 (on Windows the
  line ends CRLF; a reader strips the CR). Nothing on stderr.
- Failure: exit 1; nothing on stdout; stderr carries a line beginning `Get-ReleaseVersion: ` that
  names the operation and its input (backend discipline, Error handling: "Include the operation and
  its inputs in the failure"). Other stderr lines (git's own) may precede it.

| Error | Condition | The `Get-ReleaseVersion: ` line contains |
|---|---|---|
| G1 | `ProjectPath` names no file | the `ProjectPath` value |
| G2 | the file is not well-formed XML | the `ProjectPath` value |
| G3 | the number of `ApplicationDisplayVersion` elements (any namespace, any `Condition`) is not 1 | the `ProjectPath` value and the count |
| G4 | the element's trimmed text does not match `^([0-9]{1,9})\.([0-9]{1,9})(\.[0-9]{1,9})?$` | the value and the `ProjectPath` value |
| G5 | `git -C <RepositoryPath> tag --list` exits non-zero | the `RepositoryPath` value and git's exit code |

## 3. `.github/scripts/Build-Release.ps1` (implemented by T1; consumed by T4, both jobs)

```powershell
[CmdletBinding()]
param(
	[Parameter(Mandatory)] [string] $BuildNumber,
	[Parameter(Mandatory)] [string] $OutputDirectory,
	[Parameter(Mandatory)] [string] $EnvironmentFile
)
```

- The repository root is the directory two levels above the script's own directory
  (`.github/scripts/..`/..), never the current directory. `OutputDirectory` and `EnvironmentFile`,
  when relative, resolve against the current directory.
- Order of operations, each a precondition of the next:
  1. `BuildNumber` must match `^[1-9][0-9]{0,8}$`.
  2. Run the sibling `Get-ReleaseVersion.ps1` with `-ProjectPath <root>/src/DungeonMaster.App/DungeonMaster.App.csproj -RepositoryPath <root>`; its stdout line is the version `<v>`.
     Print `Release version <v>` to stdout.
  3. The zip path is `<OutputDirectory>/DungeonMaster-<v>-win-x64.zip`; it must not exist yet.
  4. Print the full `dotnet publish` command line as one stdout line, then run exactly:
     `dotnet publish <root>/src/DungeonMaster.App/DungeonMaster.App.csproj -f net10.0-windows10.0.19041.0 -c Release -p:WindowsPackageType=None -p:SelfContained=true -p:WindowsAppSDKSelfContained=true -p:RestoreLockedMode=true -p:ApplicationDisplayVersion=<v> -p:ApplicationVersion=<BuildNumber> -o <OutputDirectory>/publish`
     (the arguments of `release.yml:60-69` at `ea1f3bc`, discussion D7). dotnet's output passes through.
  5. Zip the contents of `<OutputDirectory>/publish` (files at the archive root, as `release.yml:74-78` at `ea1f3bc` does) to the zip path. Print `Release zip <full zip path>`.
  6. Append exactly two lines to `EnvironmentFile`, UTF-8 without BOM:
     `RELEASE_VERSION=<v>` then `RELEASE_ZIP=<full zip path>`.
- Success: exit 0. The environment file is written in step 6 only, so on any failure it is untouched.
- Failure: exit 1, with a stderr line beginning `Build-Release: ` naming the operation and its input:

| Error | Condition | Stops before | The `Build-Release: ` line contains |
|---|---|---|---|
| B1 | `BuildNumber` fails step 1 | step 2 | the `BuildNumber` value |
| B2 | `Get-ReleaseVersion.ps1` exits non-zero (its own stderr passes through) | step 3; no `<OutputDirectory>/publish` is created | its exit code |
| B3 | the zip path exists | step 4 | the zip path |
| B4 | `dotnet publish` exits non-zero | step 5 | its exit code |
| B5 | zipping fails | step 6 | the zip path |

## 4. `.github/scripts/Test-ReleaseVersion.ps1` (implemented by T2; consumed by T4, dry-run job)

```powershell
[CmdletBinding()]
param(
	[string] $ScriptPath = (Join-Path $PSScriptRoot 'Get-ReleaseVersion.ps1'),
	[Parameter(Mandatory)] [string] $WorkingDirectory
)
```

- Runs the script at `ScriptPath` as `pwsh -NoProfile -File <ScriptPath> ...` once per case below,
  each in its own fixture git repository created under a new subdirectory of `WorkingDirectory`,
  which it removes before exiting. It writes nothing outside that subdirectory.
- Every git command that needs an identity passes `-c user.name=<x> -c user.email=<y>`; the test
  must pass with an empty global git configuration (a GitHub runner has no identity).
- Fixture project (every case except E01, E02, E03, E06): one file `App.csproj`, holding one
  `<Project>` with one `<PropertyGroup>` holding one `<ApplicationDisplayVersion>` of the case's
  value, committed once; then the case's tags are created on that commit (lightweight unless
  marked annotated).
- Output: one line per case, in the table's order, `PASS <id> <description>` or
  `FAIL <id> <description>: expected <expected>, got <what happened>`; then the last line
  `TOTAL PASS=<p> FAIL=<f>`. Exit 0 if and only if `p` is 18 and `f` is 0; otherwise exit 1.
- A success case passes when the script exits 0 and its stdout, CR stripped, is exactly the one
  expected line. An error case passes when the script exits 1, prints no non-empty stdout line, and
  prints a stderr line beginning `Get-ReleaseVersion: `.

| Id | Csproj value | Tags | Expected | Description |
|---|---|---|---|---|
| V01 | `0.1.0` | none | `0.1.0` | no tags: first release is patch 0 |
| V02 | `0.1.0` | `v0.1.0` | `0.1.1` | one release tag: next patch |
| V03 | `0.1.0` | `v0.1.0` `v0.1.1` `v0.1.2` | `0.1.3` | consecutive tags: one above the highest |
| V04 | `0.1.0` | `v0.1.9` `v0.1.10` | `0.1.11` | patch compared numerically, not lexically |
| V05 | `0.1.0` | `v0.1.0` `v0.1.3` | `0.1.4` | highest patch, not the tag count |
| V06 | `0.1.0` | `v0.10.5` `v1.1.7` `v0.2.3` `v1.0.0` | `0.1.0` | tags of other MAJOR.MINOR only |
| V07 | `0.1.0` | `v0.1.4` `v0.10.5` `v0.2.9` | `0.1.5` | other MAJOR.MINOR beside a matching tag |
| V08 | `0.1.0` | `v0.1.99-rc1` `foo` `V0.1.50` `v0.1` `v0.1.2.3` `release-0.1.7` | `0.1.0` | non-release tags only |
| V09 | `0.1.0` | `v0.1.1` `v0.1.99-rc1` `v0.1.2.3` | `0.1.2` | non-release tags beside a release tag |
| V10 | `0.1.0` | `v0.1.6` (annotated) | `0.1.7` | annotated tag counts |
| V11 | `0.2` | `v0.1.5` | `0.2.0` | two-part csproj version; previous minor ignored |
| V12 | `1.4.7` | `v1.4.0` | `1.4.1` | csproj patch component ignored |
| E01 | (no `App.csproj` written; the path is passed anyway) | none | exit 1 | missing project file (G1) |
| E02 | `<Project><PropertyGroup></PropertyGroup></Project>` | none | exit 1 | no ApplicationDisplayVersion (G3) |
| E03 | one unconditioned element `0.1.0` and one with `Condition` `0.2.0` | none | exit 1 | two ApplicationDisplayVersion elements (G3) |
| E04 | `1.0-beta` | none | exit 1 | malformed ApplicationDisplayVersion (G4) |
| E05 | `0.1.0`, in a directory that is not a git repository; run with `GIT_CEILING_DIRECTORIES` set to that directory's parent | — | exit 1 | not a git repository (G5) |
| E06 | the text `<Project><PropertyGroup>` | none | exit 1 | project file not well-formed XML (G2) |

## 5. `.github/workflows/release.yml` (implemented by T4; rule)

### 5.1 Workflow level

- `name: Release` (unchanged: `ApplicationVersion` is the run number, which resets if the file is renamed).
- Header comment (lines before `on:`) states, in prose: the section 1 rule including the csproj path,
  the first release `v0.1.0` and the bump procedure (D2, D9); the triggers and that the release
  creates its tag and GitHub Release in the job that builds it because a tag or release created with
  the workflow's `GITHUB_TOKEN` starts no further workflow run (D3); that every push to `main`
  releases, with no path filter (D4); that releases are serialised in the order they were queued
  (D5); that a pull request to `main` gets a dry run that builds and uploads the zip and creates no
  tag and no release (D8); and that `ApplicationVersion` is the run number, which every run of this
  file advances, pull request dry runs included (D7).
- `on:` holds exactly three events: `push` with `branches: [main]`, `pull_request` with
  `branches: [main]`, and `workflow_dispatch`. No `tags`, `paths`, `paths-ignore` or `branches-ignore` key.
- `permissions:` at workflow level is exactly `contents: read`.
- `concurrency:` at workflow level only, exactly three keys:
  `group: ${{ github.event_name == 'pull_request' && format('release-dry-run-{0}', github.ref) || 'release' }}`,
  `cancel-in-progress: false`, `queue: max`. No job declares `concurrency`.
  (GitHub docs, workflow syntax, top-level `concurrency`: the default `queue: single` keeps at most
  one pending run and cancels an older pending one; `max` keeps up to 100 pending; `queue: max` with
  `cancel-in-progress: true` is a validation error. Ordering among waiting runs is by when each began
  waiting.)
- No expression `${{` appears inside any `run:` script; each context value a script reads is mapped
  in the step's `env:` (house rule, `release.yml:36-38` at `ea1f3bc`, kept verbatim as a comment).
- YAML subset, so that the local proof's extractor (section 6.2) reads the file without a YAML
  library: space indentation only, two spaces per level; no tab character anywhere; every job's
  steps sit at six spaces as `      - `; a step's keys at eight spaces; a `run:` value is either a
  one-line plain scalar or a `|` literal block indented ten spaces; an `env:` or `with:` value is a
  one-line scalar; no anchors, aliases, flow mappings or `>` folded blocks.

### 5.2 Job `windows-release` (name `Windows x64 release`)

`if: github.event_name == 'push' || github.event_name == 'workflow_dispatch'`; `runs-on: windows-latest`;
`permissions: contents: write`; run shell `pwsh`. Steps, in this order:

| # | Step | Declaration |
|---|---|---|
| R1 | `- run: git config --global core.autocrlf true` | unchanged, with its house-style comment |
| R2 | `- uses: actions/checkout@v7` | `with: fetch-depth: 0` (all history and tags; actions/checkout README) |
| R3 | `- uses: actions/setup-dotnet@v6` | `with: global-json-file: global.json` |
| R4 | `- run: dotnet workload restore src/DungeonMaster.App/DungeonMaster.App.csproj` | unchanged |
| R5 | `name: Check the branch` | `env: GITHUB_REF: ${{ github.ref }}`; exits 1 printing a line beginning `::error::` that names the ref unless `$env:GITHUB_REF` is exactly `refs/heads/main` |
| R6 | `name: Build the release zip` | `env: GITHUB_RUN_NUMBER: ${{ github.run_number }}`; runs `pwsh -NoProfile -File .github/scripts/Build-Release.ps1 -BuildNumber $env:GITHUB_RUN_NUMBER -OutputDirectory release -EnvironmentFile $env:GITHUB_ENV` and exits with its exit code when non-zero |
| R7 | `name: Create the tag and the GitHub Release` | `env:` `GH_TOKEN: ${{ secrets.GITHUB_TOKEN }}`, `GITHUB_SHA: ${{ github.sha }}`, `GITHUB_RUN_NUMBER: ${{ github.run_number }}`; runs `gh release create "v$env:RELEASE_VERSION" $env:RELEASE_ZIP` with `--target $env:GITHUB_SHA`, `--title "Dungeon Master $env:RELEASE_VERSION (build $env:GITHUB_RUN_NUMBER)"`, `--notes "Self-contained Windows x64 build. Unzip it anywhere and run DungeonMaster.App.exe."` and `--generate-notes` (D6; `--notes` is prepended to the generated notes, per `gh release create --help`), and no `--verify-tag`; exits with gh's exit code when non-zero |

### 5.3 Job `windows-dry-run` (name `Windows x64 release dry run`)

`if: github.event_name == 'pull_request'`; `runs-on: windows-latest`; no `permissions:` key (it
inherits `contents: read`); run shell `pwsh`. Steps, in this order:

| # | Step | Declaration |
|---|---|---|
| D1-D4 | as R1-R4 | byte-identical to R1-R4, comments aside |
| D5 | `name: Test the version computation` | `env: RUNNER_TEMP: ${{ runner.temp }}`; runs `pwsh -NoProfile -File .github/scripts/Test-ReleaseVersion.ps1 -WorkingDirectory $env:RUNNER_TEMP` and exits with its exit code when non-zero |
| D6 | `name: Build the release zip` | byte-identical to R6, including its `env:` |
| D7 | `- uses: actions/upload-artifact@v7` | `with:` `path: ${{ env.RELEASE_ZIP }}`, `archive: false`, `if-no-files-found: error` (upload-artifact README: with `archive: false` one file is uploaded unzipped and named by its file name) |

The dry-run job has no step that runs `gh`, and no step that creates a tag or a release.

## 6. Local proof (rule, applied by T1 and T4; scratch instruments, never committed)

No task runs git against the session's repository or worktree. Git runs only inside fixture
repositories the task creates in its own scratch directory.

### 6.1 Export recipe

1. `tar --exclude=./.git --exclude=obj --exclude=bin --exclude=.vs -cf <scratch>/copy.tar -C /c/dm-wt/20261222-0221-per-merge-release .`
2. Extract it into `<scratch>/copy`; there `git init -q -b main`, `git add -A`, and commit with `-c user.name=fixture -c user.email=fixture@example.invalid`.
   Control: `git -C <scratch>/copy ls-files | wc -l` prints the tracked count at `ea1f3bc` plus the
   new files present (architect's fixture at `ea1f3bc`'s tree: 2705; with T1's two and T2's one
   script: 2708).
3. CRLF export (what R1 and R2 produce on the runner): `git clone -q -c core.autocrlf=true <scratch>/copy <scratch>/<ex>`.
   Control: `tr -cd '\r' < <ex>/src/DungeonMaster.App/MauiProgram.cs | wc -c` equals the same file's LF count (227 at `ea1f3bc`).
4. LF export (must-fail variant): `git clone -q -c core.autocrlf=false -c core.eol=lf <scratch>/copy <scratch>/<exlf>`; the same control prints CR 0.
5. A tagged variant tags `<scratch>/copy` (`git -C <scratch>/copy tag v0.1.0`) and clones again; the clone carries the tag, as `fetch-depth: 0` does.

Measured by the architect at `ea1f3bc`: a fresh CRLF export published with the section 3 step 4
arguments (`-p:ApplicationDisplayVersion=0.1.0 -p:ApplicationVersion=1`) exited 0 in 48 s; the
publish folder held 683 files, the exe's `FileVersion` was `0.1.0.0` and the generated
`src/DungeonMaster.App/obj/Release/net10.0-windows10.0.19041.0/win-x64/resizetizer/m/Package.appxmanifest`
held `Version="0.1.0.1"`; the same publish from the LF export exited 1 with 942 `error IDE0055`
lines; zipping the 683 files took 8 s and produced 683 file entries with `DungeonMaster.App.exe` at the root.

### 6.2 Step driver (T4)

A scratch program that reads `<ex>/.github/workflows/release.yml` under the section 5.1 subset and,
for one named job, walks its steps in order:

- Prints one line per step, `STEP <n> <RUN|SKIP|USES> <label> exit=<code or ->`, where `<label>` is
  the step's `name:` or its one-line `run:` or `uses:` text.
- `USES` steps are not run (R2, R3, D7; their effect comes from the export and the local SDK).
- `SKIP`, never run, exactly: R1/D1 (it writes the user's global git configuration; the CRLF clone
  reproduces its effect), R4/D4 (it installs workloads machine-wide), and R7 (it would publish a
  real release on the public repository).
- Every other `run:` step: its script is written unchanged to a `.ps1` file and run as
  `pwsh -NoProfile -Command ". '<file>'"` (GitHub's documented `pwsh` template) with the export as
  working directory; its `env:` values become environment variables, each `${{ }}` replaced by:
  `github.ref` the variant's ref (default `refs/heads/main`), `github.run_number` `1`, `github.sha`
  the export's `HEAD`, `runner.temp` a scratch directory; `GITHUB_ENV` names a scratch file, and the
  `NAME=value` lines a step appends to it become environment variables of every later step.
- Stops after the first step that exits non-zero.
- Extractor control: on a copy of `release.yml` taken before the task's first edit (sha256
  `a0c1caef7bcdb8ae719d02349e917b8ea66e60d7988e5cefdc0e05c64c198cd8`, the CRLF worktree file at
  `ea1f3bc`), it finds 6 `run:` steps, whose first script lines are: the text after `run: ` on
  lines 26 and 34, and lines 43, 60, 77 and 87 with their ten-space indent removed; and on any version of the file its `run:` step count equals
  `tr -d '\r' < <file> | grep -cE '^ +(- )?run: '` (6 at `ea1f3bc`; the near-miss `      run:` of
  `defaults:` at line 21 is not counted by either).

## 7. ADR-003 (implemented by T3; rule)

Appended to `docs/architecture-decisions.md` after ADR-002, after a `---` separator line with a
blank line on each side, as the file's header (lines 3-5) requires. Heading exactly
`## ADR-003: Every Merge to main Publishes a Versioned Windows Release`. Sections, in this order,
with the labels ADR-001 and ADR-002 use: `**Status:** Accepted`, `**Context:**`, `**Decision:**`,
`**Consequences:**`, `**Revisit condition:**`, `**Alternatives Considered:**`. The Decision records
section 1 and the section 5 behaviour (D3-D8). Alternatives Considered names at least: Release
Drafter (PR labels pick the bump; third-party action and label discipline), conventional commits
through release-please or GitVersion (release-please batches several merges per release; GitVersion
decides numbers from a config file), the tag-triggered workflow this replaces (a release needed a
hand-pushed `v*` tag), and a separate tag-creating workflow handing off to a tag-triggered one
(impossible: a `GITHUB_TOKEN`-created tag starts no workflow run). The Consequences keep measured
and unobserved apart, as ADR-002 does: the local proof is measured; the first GitHub run, the
pull request dry run and the `queue: max` serialisation were not observed when the record was written.
The Consequences also state that a re-run, or a `workflow_dispatch` on `main`, of a commit that
already has a release makes a second release of that same commit with the next patch number
(Gate 2 Q3: accepted, no skip).
