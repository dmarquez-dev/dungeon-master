# Per-merge release of Dungeon Master

Every pull request merged into `main` publishes a new, versioned, downloadable self-contained Windows x64 build as a GitHub Release, with no manual tagging.

## Context

- `.github/workflows/release.yml` (93 lines at `ea1f3bc`) publishes a self-contained, unpackaged Windows x64 build and attaches `DungeonMaster-X.Y.Z-win-x64.zip` to a GitHub Release, but only on a hand-pushed `v*` tag (`release.yml:8-11`). It has never run on GitHub, and the repository has no tags (`git ls-remote --tags origin` printed nothing at Gate 1).
- `src/DungeonMaster.App/DungeonMaster.App.csproj:88` sets `ApplicationDisplayVersion` `0.1.0`.
- The one open backlog row asks for that workflow's first GitHub run by pushing a tag; this session supersedes it (discussion D11).
- All of the discussion's decisions D1-D12 (`discussion.md`) are inputs here and are not re-opened.

## Definition of done

- [ ] DoD1 `release.yml` triggers on `push` to `main` and on `workflow_dispatch` (release), and on `pull_request` to `main` (dry run). It has no `tags`, `paths`, `paths-ignore` or `branches-ignore` key (D3, D4, D8).
- [ ] DoD2 The version follows contract C1 section 1. MAJOR.MINOR come from the csproj, and PATCH is one more than the highest matching `vMAJOR.MINOR.PATCH` tag (compared as an integer), or 0. The first release is `v0.1.0` (D2).
- [ ] DoD3 The release zip is the self-contained win-x64 publish, built with `-p:RestoreLockedMode=true`. `ApplicationVersion` is the run number, and `ApplicationDisplayVersion` is the computed version (D7).
- [ ] DoD4 The tag and the GitHub Release are created in the job that builds the zip, with `gh release create --generate-notes` and `--target` the run's commit (D3, D6).
- [ ] DoD5 Release runs are serialised and none is cancelled. The workflow-level `concurrency` has `cancel-in-progress: false` and `queue: max` (D5).
- [ ] DoD6 A pull request to `main` gets a dry run that:
  - runs the same version computation and its committed fixture test;
  - publishes and zips exactly as the release does;
  - uploads the zip as a workflow artifact;
  - creates no tag and no release, and has no write permission (D8).
- [ ] DoD7 The release job never runs on `pull_request`.
- [ ] DoD8 The workflow's header comment states the versioning rule, the triggers and the reasons behind them (D9).
- [ ] DoD9 `docs/architecture-decisions.md` gains ADR-003 with the contents C1 section 7 lists. ADR-001 and ADR-002 stay byte-identical (D9).
- [ ] DoD10 Local proof (D10):
  - The workflow's run steps execute in order on CRLF exports of the tree with no `obj/` or `bin/`, including must-fail runs: a non-main ref, an LF export, and a malformed csproj version.
  - The version script runs against the fixture tag sets of C1 section 4, with seven injected defects that each turn the fixture test red.
- [ ] DoD11 At Gate 3 the superseded release backlog row is closed. A row for the post-merge human checks H1-H7 still open replaces it (D11).
- [ ] DoD12 Only the five owned paths change, and no `packages.lock.json` is rewritten.
- [ ] DoD13 Nothing is tagged or released before the merge. Gate 2 Q5 folded this into human check H1, because nothing is pushed before the closeout.

## Scope

New `.github/scripts/Get-ReleaseVersion.ps1`, `.github/scripts/Build-Release.ps1` and `.github/scripts/Test-ReleaseVersion.ps1`. A rewritten `.github/workflows/release.yml`. ADR-003 appended to `docs/architecture-decisions.md`.

### Not in scope

- Third-party actions or a version tool such as Release Drafter, release-please or GitVersion (D2). Carried by T4 c6-c7, which name every `uses:` step.
- Changing CLAUDE.md's merge-commit rule (D12). Nothing to route.
- Builds for other platforms, code signing, an installer or an MSIX package. Not planned; no backlog route.
- Running any step on GitHub before Gate 3. The PR dry run and the first release are human checks H1-H7, which Gate 3 carries as the backlog row of DoD11.

## Assumptions

| Question | Answer | Rung | Evidence |
|---|---|---|---|
| How are quick successive merges serialised without losing one? | Workflow-level `concurrency` with `cancel-in-progress: false` and `queue: max`. The default `queue: single` cancels an older pending run when a newer one queues, so the middle of three quick merges would get no release. | external | GitHub docs, workflow syntax, `concurrency`: "any existing `pending` job or workflow in the same concurrency group will be canceled"; the optional `queue` property, `max` allows up to 100 pending, `queue: max` with `cancel-in-progress: true` is a validation error |
| Can a tag created by the workflow start the tag-triggered workflow? | No, so the tag, the release and the build share one job. | external | GitHub docs, `GITHUB_TOKEN`: "events triggered by the `GITHUB_TOKEN` will not create a new workflow run" (exceptions: `workflow_dispatch`, `repository_dispatch`) |
| Does the dry run live in `release.yml` or a separate file? | In `release.yml`, as a second job gated on `pull_request`, so the session's own PR makes GitHub validate the file that will release, `queue: max` included. | judgment | C1 section 5 |
| Where does the build logic live so the two jobs cannot drift? | In `Build-Release.ps1`, called by byte-identical steps R6 and D6. | judgment | C1 section 3; T4 c8 |
| How does the job see existing tags? | `actions/checkout` with `fetch-depth: 0`. | external | actions/checkout v7 README: fetches "all history for all branches and tags" |
| How is the dry-run zip uploaded? | `actions/upload-artifact@v7` with `archive: false`, so the zip is not zipped again. | external | upload-artifact v7 README |
| How does `gh` create the tag and the notes? | `--target <sha>` creates the tag. `--notes` is prepended to the `--generate-notes` output. | external | `gh release create --help`, gh 2.105.0 |
| How does a task make the export without git access to the session repository? | Tar copy of the worktree (no `.git`, `obj`, `bin`, `.vs`), committed into a scratch fixture repository, then cloned with `core.autocrlf=true`, which is what R1 and R2 produce on the runner. | repo | lessons 47, 91, 92 in `.sir/lessons.md`; 2705 files at `ea1f3bc` by `git ls-tree -r --name-only ea1f3bc \| wc -l` |
| Which steps does the local proof never run? | R1/D1 (it writes global git config), R4/D4 (it installs workloads machine-wide) and R7 (it would publish a real release). The `uses:` steps are replaced by the export and the local SDK. | judgment | C1 section 6.2 |
| Does the local step driver reproduce GitHub's exit status? | Only for scripts that check their own exit codes. Locally, `pwsh -command ". '<file>'"` exits 0 when the script's last native command fails (measured with a failing `git -C <missing dir> tag --list`, exit=0). Every `pwsh -File` and `gh` call in a block script checks `$LASTEXITCODE` (T4 c10, reworded at Gate 2 Q4), and R5 exits explicitly, so the proofs do not depend on it. Whether GitHub appends an exit check for `pwsh` was read only in summary form. | repo | measurement in this phase's scratch; GitHub docs shell table (`pwsh -command ". '{0}'"`, verbatim) |
| Do pull request dry runs advance `github.run_number`? | Yes. `ApplicationVersion` stays rising but has gaps. | repo | D7; C1 section 5.1 |
| What does a re-run or a `workflow_dispatch` of an already-released commit do? | It makes a new patch release on the same commit. Accepted at Gate 2 (Q3), and ADR-003's Consequences say so. | judgment | consequence of D2 and D3 |
| Can a release come from a non-main `workflow_dispatch`? | No. Step R5 `Check the branch` fails the run. Kept at Gate 2 (Q1). | judgment | C1 section 5.2 |
| Can two tasks build at once? | No task builds in the worktree. T1 and T4 publish from their own scratch exports and are ordered by `dependsOn`. | repo | manifest `dependsOn` |
| Format of the new `.ps1` files | Tab-indented ASCII. | repo | `.editorconfig` `[*] indent_style = tab` |
| Does the probe's build rewrite a tracked file? | No. `git status --short` in the worktree printed nothing after the build, the tests and the release publish. | repo | `state.json` verification record |

## Contracts

- [`contracts/C1-per-merge-release.md`](contracts/C1-per-merge-release.md) covers:
  - the versioning rule;
  - `Get-ReleaseVersion.ps1`, `Build-Release.ps1` and `Test-ReleaseVersion.ps1`;
  - the workflow's shape;
  - the local-proof recipe;
  - ADR-003's contents.

## Open questions

- H1-H7 can be answered only on GitHub, after Gate 3. The user resolves them when the PR is open and after it merges. Gate 3 carries them as one backlog row (DoD11):
  - **H1:** The PR dry run is accepted, with no validation error on `queue: max` or the group expression. It passes, with D5 ending `TOTAL PASS=18 FAIL=0`, no NU1004, and an artifact named `DungeonMaster-0.1.0-win-x64.zip`. `windows-release` is skipped. No tag and no release exist afterwards.
  - **H2:** The merge's push run creates `v0.1.0` at the merge commit, and a release with the notes and the zip.
  - **H3:** The zip unpacks and `DungeonMaster.App.exe` launches on Windows with no .NET SDK (Windows Sandbox is such a machine).
  - **H4:** The next merge releases `v0.1.1` with a higher build number.
  - **H5:** If the runner's SDK is newer than 10.0.405, the locked publish fails with NU1004 naming `Microsoft.NET.ILLink.Tasks`. The fix is to settle the lock file on that SDK, or to pin the SDK.
  - **H6:** Two merges within one release run's duration release in merge order, and neither is cancelled. This needs two PRs merged minutes apart.
  - **H7:** `gh workflow run release.yml --ref <branch other than main>` fails at `Check the branch`.
