# C1 -- The release workflow restores in locked mode (D4)

Session `20261222-0005-final-backlog-rows`, base `62adb4a`. Consumed by T3 (the change) and T4 (the
local proof on exports). Every figure below was measured by the architect in its scratch
directory `C:/Users/dmarq/AppData/Local/Temp/claude/s/242502233787/scratchpad/sir/20261222-0005-final-backlog-rows/architect`
(`<A>` below) on `git archive` exports of `62adb4a` made with
`git -C C:/Users/dmarq/Development/Repos/dungeon-master archive --format=tar -o <A>/62adb4a.tar 62adb4a`
and extracted with `tar --force-local -xf`. Under this repository's `core.autocrlf=true` the archive
writes CRLF text: the export's `src/DungeonMaster.App/packages.lock.json` hashed
`fe45e2d9a4c89d1fe7d05219002f86957e9849d62a30dbb73247a1f318214822`, the same as the worktree's
checked-out file (`sha256sum`). Toolchain: `dotnet --version` 10.0.405, workload set 10.0.405.2,
`maccatalyst 27.3.10074/10.0.100` (`dotnet workload list`).

## 1. The input that pulls `maccatalyst-arm64` into a win-x64 Release restore

**Found.** The Mac Catalyst SDK picks the target's runtime identifiers by configuration, and NuGet
restores one runtime set for the whole project.

1. `Xamarin.Shared.Sdk.props` in the installed pack
   `C:/Program Files/dotnet/packs/Microsoft.MacCatalyst.Sdk.net10.0_27.3/27.3.10074/targets/`
   sets, when the project sets neither `RuntimeIdentifier` nor `RuntimeIdentifiers` (`:162`),
   `RuntimeIdentifier` `maccatalyst-x64` in Debug on an x64 machine (`:190`), `maccatalyst-arm64`
   in Debug on an arm64 machine (`:189`), and `RuntimeIdentifiers`
   `maccatalyst-x64;maccatalyst-arm64` in Release (`:192`). Read with
   `grep -n RuntimeIdentifier` on that file.
2. Evaluated on the `62adb4a` export with
   `dotnet msbuild <export>/src/DungeonMaster.App/DungeonMaster.App.csproj -p:TargetFramework=<tfm> -p:Configuration=<cfg> -getProperty:RuntimeIdentifier -getProperty:RuntimeIdentifiers`:

   | Configuration | TFM | RuntimeIdentifier | RuntimeIdentifiers |
   |---|---|---|---|
   | Debug | net10.0-maccatalyst27.3 | maccatalyst-x64 | (empty) |
   | Debug | net10.0-windows10.0.19041.0 | win-x64 | (empty) |
   | Debug | net10.0 | (empty) | (empty) |
   | Release | net10.0-maccatalyst27.3 | (empty) | maccatalyst-x64;maccatalyst-arm64 |
   | Release | net10.0-windows10.0.19041.0 | win-x64 | (empty) |
   | Release | net10.0 | (empty) | (empty) |

3. NuGet takes the union over the target frameworks: the committed lock file already carries
   `maccatalyst-x64` and `win-x64` sections under all three target-framework keys
   (`grep -n '^    "'` on it lists `net10.0/maccatalyst-x64` at `:368` and `net10.0/win-x64` at
   `:375`, and the same pair under the other two keys), and the locked Release restore's error
   names the union (section 3, run R1).

So a `-c Release` restore of the App, whichever target framework is being published, adds
`maccatalyst-arm64` sections under every key. `RestoreLockedMode` then fails with NU1004.

## 2. The fix (option A, chosen) and the rejected option B

**Option A, chosen.** Edit E5 (`edits.md`) replaces the template's commented-out note at
`src/DungeonMaster.App/DungeonMaster.App.csproj:16-21` with a comment and
`<RuntimeIdentifiers Condition="$([MSBuild]::GetTargetPlatformIdentifier('$(TargetFramework)')) == 'maccatalyst'">maccatalyst-x64;maccatalyst-arm64</RuntimeIdentifiers>`,
the Release default made unconditional on configuration. Every configuration and machine then
restores `maccatalyst-arm64;maccatalyst-x64;win-x64`, and the committed lock file gains the
`maccatalyst-arm64` sections once (section 4). Evaluated after E5 on export `ea`: the Mac Catalyst
target reads `RuntimeIdentifier` (empty) and `RuntimeIdentifiers`
`maccatalyst-x64;maccatalyst-arm64` in both Debug and Release; the Windows and `net10.0` targets are
unchanged from the table above.

Cost of A, measured: a Debug build of the Mac Catalyst target now compiles both architectures. A
`dotnet build <export>/src/DungeonMaster.sln --no-incremental --no-restore`, run twice on each tree
in alternation, took 14.23 s and 15.33 s on the unfixed export and 16.87 s and 16.97 s with E5
(`Time Elapsed` lines of `<A>/e0-noinc.log` and `<A>/ea-noinc.log`, last run of each kept), each
`0 Warning(s)` and `0 Error(s)`; with E5 the log holds one `DungeonMaster.App -> ` line ending in
`maccatalyst-arm64\DungeonMaster.App.dll` and one in `maccatalyst-x64\DungeonMaster.App.dll`
(`grep -c 'maccatalyst-arm64.DungeonMaster.App.dll'` prints 1 with E5 and 0 without; the
`maccatalyst-x64` count is 1 on both). Release Mac Catalyst output is unchanged: it was already both
architectures. ADR-001 keeps Mac Catalyst as a build-verified target, and it still builds.

**Option B, rejected.** `<RuntimeIdentifier Condition="...maccatalyst...">maccatalyst-x64</RuntimeIdentifier>`
(singular). Measured on export `eb`: the locked Release publish (section 3 form) exits 0 and the
lock file stays at its committed bytes, so B needs no lock-file change at all. Its cost is a
product change: a Release Mac Catalyst build becomes x64 only, where the SDK default and the
template note make it universal, and an arm64 Mac then runs the app under translation. Steelman:
nobody builds or ships a Release Mac Catalyst artifact here (ADR-001: build-verified, never run), so
that cost lands on nothing today, and B keeps the lock file and every Debug build byte-for-byte as
they are. A is chosen because it changes no shipped output on any platform and costs about 2 s of
Debug build time, where B silently narrows the one Mac artifact a future session would ship.

## 3. Measured runs (logs in `<A>`)

| Run | Tree | Command | Exit | Lock file afterwards |
|---|---|---|---|---|
| R1 must-fail | `e0`, unfixed | `dotnet publish <e0>/src/DungeonMaster.App/DungeonMaster.App.csproj -f net10.0-windows10.0.19041.0 -c Release -p:WindowsPackageType=None -p:SelfContained=true -p:WindowsAppSDKSelfContained=true -p:ApplicationDisplayVersion=0.2.0 -p:ApplicationVersion=7 -p:RestoreLockedMode=true -o <e0>/release/publish` | 1 | unchanged, `fe45e2d9...` |
| R2 | `eu`, unfixed | R1 without `-p:RestoreLockedMode=true` | 0 | rewritten, 1404 lines, `d8cb0354...` |
| R3 | `e0`, unfixed | `dotnet restore <e0>/src/DungeonMaster.sln` (Debug) | 0 | unchanged |
| R4 | `r0`, unfixed | `dotnet build <r0>/src/DungeonMaster.App/DungeonMaster.App.csproj -f net10.0-windows10.0.19041.0 -c Release` | 0 | rewritten, `d8cb0354...` |
| R5 red | `e0`, unfixed | `dotnet restore <e0>/src/DungeonMaster.App/DungeonMaster.App.csproj -p:Configuration=Release -p:RestoreLockedMode=true` | 1 | unchanged; `obj/project.assets.json` rewritten (sha `298ede63...` to `b1815410...`) |
| R6 | `ea`, E5 | `dotnet restore <ea>/src/DungeonMaster.sln` (Debug) | 0 | rewritten, `d8cb0354...`, byte-identical to R2's |
| R7 | `ea`, E5 | `dotnet build <ea>/src/DungeonMaster.sln` (Debug) | 0, `0 Warning(s)`, `0 Error(s)` | unchanged |
| R8 | `ef`, E5 + R6 lock, no `bin`/`obj` | R1's command | 0 | unchanged (`cmp` against the copy taken before) |
| R9 | `r1`, E5 + R6 lock | R4's command | 0, `0 Warning(s)`, `0 Error(s)` | unchanged |
| R10 | `r1` | `dotnet restore <r1>/src/DungeonMaster.sln --force`, then again with `-p:RestoreLockedMode=true` | 0, 0 | unchanged |
| R11 green | `r1` | R5's command | 0 | unchanged; 0 lines matching `NU1004` |
| R12 | `eb`, option B | R1's command | 0 | unchanged, `fe45e2d9...` |

R1's log holds exactly one line matching `error NU1004` (`grep -c 'error NU1004'`), and it reads, up
to its first full stop after the identifiers: `error NU1004: The project's runtime identifiers have
changed from. Project's runtime identifiers: maccatalyst-arm64;maccatalyst-x64;win-x64, lock file's
runtime identifiers maccatalyst-x64;win-x64`. R5's log holds the same single line. R2, R4 and R6
produce the same 1404-line file, so the release restore, a Release build and the fixed Debug
restore all settle on one lock file.

Other lock files: after R6 and R7, the eight other tracked `packages.lock.json` files of `ea` are
byte-identical to the pristine export's (`cmp`). Their worktree hashes at `62adb4a`
(`sha256sum`), which T3 must leave unchanged:

| File | sha256 at `62adb4a` |
|---|---|
| `src/DungeonMaster.App.Core/packages.lock.json` | `7491e425068853215c23393ab62cb3ed09b803714f5404ee236de6aaa511a828` |
| `src/DungeonMaster.App.Tests/packages.lock.json` | `2ae9c36f143e8d8ea17be4c08fb7ec0868a183c74fe69f7f3831772e9fad2b90` |
| `src/DungeonMaster.App.UiTests/packages.lock.json` | `d1187c385a1006da31142b74a12a616a8d8fe4430c711e426cd0b1d04f722acd` |
| `src/DungeonMaster.App.UnitTests/packages.lock.json` | `cced14967af2608acf1c30e8dd2133cbeb631e8b990f17920cc59b4889154e32` |
| `src/DungeonMaster.Application/packages.lock.json` | `ecabf319bc6ba06d485f7cbffb5e86548f70c4608afc81fb2b882107f50883fa` |
| `src/DungeonMaster.Domain/packages.lock.json` | `2241481b7e74dcdcd600303146b730ecc12cbd8e49aa55755ef95ee499fe229a` |
| `src/DungeonMaster.Infrastructure/packages.lock.json` | `9067f1d2cbd3fc1376ac3f28a2db9af8a74662a290e414f5575dc6347ba3da56` |
| `src/DungeonMaster.Tests/packages.lock.json` | `ed38f1efbf33b49f957c5cc25dc952f83d51562f256b6e6c6ef1e5e50fba0ad1` |

## 4. The lock file the fix settles on

`src/DungeonMaster.App/packages.lock.json` is written by a restore, never by an edit tool. Its
working-tree bytes (CRLF, no final newline, as NuGet writes it) are:

- at `62adb4a`: sha256 `fe45e2d9a4c89d1fe7d05219002f86957e9849d62a30dbb73247a1f318214822`,
  `CRLF=1356 LONECR=0 BARELF=0 BOM=0 FINAL=NONE`;
- after T3: sha256 `d8cb03544c583aae8f383c6fc4ac7bd09348c2b6e28967394bc85999492c2db9`,
  `CRLF=1404 LONECR=0 BARELF=0 BOM=0 FINAL=NONE`.

The content difference is `lock.diff` beside this file (unified, CR removed from both sides): 48
added lines, 0 removed (`grep -c '^+[^+]'` and `grep -c '^-[^-]'` on it), three new sections:
`net10.0/maccatalyst-arm64` (7 lines), `net10.0-maccatalyst27.3/maccatalyst-arm64` (7 lines) and
`net10.0-windows10.0.19041/maccatalyst-arm64` (34 lines), each a copy of the `maccatalyst-x64`
section beside it with the same packages and hashes.

## 5. The workflow change

Edits E6 and E7 (`edits.md`): E6 removes the separator `#` line and the four-line comment at
`.github/workflows/release.yml:56-60` (the comment D4 names as `:57-60`, with the `#` line that
separated it from the versions comment), and E7 adds `-p:RestoreLockedMode=true` to the Publish
command after `-p:WindowsAppSDKSelfContained=true`. No new comment is added; E5's csproj comment
carries the reason. The file goes from `CRLF=97` to `CRLF=93`.

## 6. The local proof (T4)

The orchestrator makes two exports, as section 1's commands do, into T4's scratch directory
before dispatching T4: `<scratch>/x`, the session branch after T3's commit, and `<scratch>/b`,
`62adb4a`. Short directory names keep the WinUI build inside MAX_PATH; the architect's exports at
the same depth built and published.

The instrument is `runsteps.py` beside this file (sha256
`aeb93bedf77cf01882ff94c421265981d5b681de920a912ac48994f5bdd62bb0`): it runs named `run: |` blocks
of a workflow verbatim in `pwsh -NoProfile -NonInteractive -File`, in workflow order, carrying
`GITHUB_ENV` values between steps as the runner does. Its `selftest` prints
`SELFTEST PASS=5 FAIL=0`, one case being a must-fail (a step whose input a previous step should
have exported, run alone, exits 5).

Architect's runs on a tip-shaped export (`et`: the `62adb4a` export with the predicted after-bytes
of every file this session edits) and a fresh base export (`ebs`):

- `python -I runsteps.py run <et>/.github/workflows/release.yml <et> <A>/et-run.log GITHUB_REF_NAME=v0.2.0 GITHUB_RUN_NUMBER=7 -- "Validate the tag" Publish Zip`
  printed `STEP Validate the tag EXIT=0`, `STEP Publish EXIT=0`, `STEP Zip EXIT=0`,
  `RUN COMPLETE`; the log holds `-p:RestoreLockedMode=true` once and `NU1004` 0 times; the lock
  file still hashed `d8cb0354...`; `release/DungeonMaster-0.2.0-win-x64.zip` held 683 entries with
  `DungeonMaster.App.exe` at its root.
- Must-fail, the fixed workflow's steps on the unfixed tree:
  `python -I runsteps.py run <et>/.github/workflows/release.yml <ebs> <A>/ebs-run.log GITHUB_REF_NAME=v0.2.0 GITHUB_RUN_NUMBER=7 -- "Validate the tag" Publish Zip`
  printed `STEP Validate the tag EXIT=0`, `STEP Publish EXIT=1`, `RUN FAILED AT Publish`; the log
  holds 1 line matching `error NU1004` and 1 matching
  `lock file's runtime identifiers maccatalyst-x64;win-x64`; the lock file still hashed
  `fe45e2d9...`; no `release` directory was created.

Steps not run locally, none replaced by a stand-in: `git config --global core.autocrlf true` (it
would change the developer's global configuration), `actions/checkout` and `actions/setup-dotnet`
(actions, not `run:` steps), `dotnet workload restore` (writes under `C:/Program Files/dotnet`) and
`Create the GitHub Release` (it would publish a real release).

## 7. What this cannot prove, and where it goes

The runner's toolchain may differ. The lock file records the App's implicit
`Microsoft.NET.ILLink.Tasks` reference under the Mac Catalyst key as `"requested": "[10.0.16, )"`
(`:424`), which follows the installed SDK's runtime patch (`.sir/lessons.md`, 2026-08-26 lesson).
`actions/setup-dotnet` with `global.json` (`10.0.400`, `rollForward: latestPatch`) may install a
newer 10.0.4xx SDK than this machine's 10.0.405; if it does, the locked restore fails on GitHub with
an NU1004 naming the package, where the unlocked one used to rewrite the file silently. That is the
point of locked mode, but it is unproven here. The first tag run, backlog line 32 (D10), is the
check, and Gate 3 rewords that row to read the Publish step's restore as well.

## 8. Facts for D9's Gate 3 recipe

- Before T3: a Release build of the App for `-f net10.0-windows10.0.19041.0` (R4's command, run from
  the worktree with its own paths) rewrites `src/DungeonMaster.App/packages.lock.json` to the
  1404-line file, which would leave the worktree dirty.
- After T3: the same build leaves the file unchanged (R9), and T3 criterion 12 measures it in the
  worktree itself.
- The executable it writes, at the tip: `src/DungeonMaster.App/bin/Release/net10.0-windows10.0.19041.0/win-x64/DungeonMaster.App.exe`
  (`ls` after R4 and after R9).

## 9. Instruments

- `fbr_check.py` beside this file (sha256
  `e41ea1e5cb832314c4c339a595155f080e9445e5541cc4a8f8f4f1f62317d2ba`): `selftest` prints
  `SELFTEST PASS=14 FAIL=0`; `check <key> <file>` prints the lines its header documents. Keys used
  here: `csproj`, `release`, `lock`.
- `runsteps.py`, section 6.
- `eol.py` is not needed: `fbr_check.py` prints the same census on its `EOL` line.
