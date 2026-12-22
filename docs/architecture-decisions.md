# Architecture Decision Records

This document records the architectural decisions taken in this repository, their context, and
their rationale. Records are numbered, appended in order, and separated by `---`. A record is not
rewritten once accepted; a decision that changes is superseded by a later record.

---

## ADR-001: macCatalyst Stays as a Build-Verified, Not Run-Verified, Target

**Status:** Accepted

**Context:**
`src/DungeonMaster.App/DungeonMaster.App.csproj:4` declares two target frameworks:

```
<TargetFrameworks>net10.0-windows10.0.19041.0;net10.0-maccatalyst</TargetFrameworks>
```

The repository audit raised the second one three times — `UI-021` (macCatalyst input handling is
declared unimplemented in five places while remaining a shipped target), `UI-036` (the app declares
only a `Windows Machine` run profile), and `XCUT-004` (macCatalyst is a shipped target framework
with no solution platform, run profile or input), grouped as `MASTER-030`. `XCUT-004` states the
problem precisely: "I believe the ambiguity is the defect, more than either resolution of it would
be." A reader of the repository today cannot tell whether five unimplemented input paths are a bug
backlog or dead weight, because nothing says whether the target is real.

The development loop for this project is Windows-only. There is no macOS machine in it, and there
is therefore no way here to launch the app on macCatalyst, drive its input paths, or observe any of
its behaviour at runtime. That constraint — not a judgment about whether a Mac build is desirable —
is what this record has to be honest about.

**What is verified, and what is not.** These two claims are different, and this record keeps them
apart in every sentence that follows.

*Build-verified.* The macCatalyst target compiles. Observed on 2026-08-26 from
`dotnet build src/DungeonMaster.App/DungeonMaster.App.csproj -f net10.0-maccatalyst --no-incremental`:

```
DungeonMaster.App -> ...\src\DungeonMaster.App\bin\Debug\net10.0-maccatalyst\maccatalyst-x64\DungeonMaster.App.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)
```

The toolchain that produces it is present. From `dotnet workload list` on the same day:

```
Installed Workload Id      Manifest Version         Installation Source
maccatalyst                26.5.10301/10.0.100      VS 18.9.12112.369
```

Because `TreatWarningsAsErrors` is on, a clean build is a real signal: the macCatalyst half of every
conditionally compiled branch is syntactically valid, type-checks, and does not regress silently
when the Windows half is edited. `XCUT-004`'s statement that "nothing here can build the Mac one"
is not accurate as the tree stands, and correcting it is part of what this record contributes.

*Not run-verified.* No macCatalyst binary produced here has ever been launched, and none can be. No
statement about how this application behaves at runtime on macCatalyst appears anywhere in this
record, because no such behaviour has been observed. Every gap listed below is known from reading
the source, not from running it.

**The five input paths that are declared unimplemented.** Located with
`grep -rn "TODO(macOS)" src`, which returns five occurrences in `src/DungeonMaster.App` and one
further match — `src/DungeonMaster.Tests/App/AsyncDiscipline/SyncOverAsyncIsAbsentTests.cs:54` —
that is a string literal inside a test fixture and not a code path:

| # | Location | What is unimplemented |
|---|---|---|
| 1 | `src/DungeonMaster.App/Views/DungeonDetailPage/DungeonDetailPage.xaml.cs:329` | UIKit exposes no global `FocusManager` equivalent, so `IsTextInputActive()` falls through to `return false` unconditionally on macCatalyst and keyboard shortcuts are not suppressed while the user is typing. |
| 2 | `src/DungeonMaster.App/Views/DungeonDetailPage/DungeonDetailPage.xaml.cs:516` | MAUI's `PinchGestureRecognizer` exposes no pinch centroid, so pinch zoom scales around the canvas centre rather than the cursor. |
| 3 | `src/DungeonMaster.App/Views/DungeonDetailPage/DungeonDetailPage.xaml.cs:1056` | `NSCursor` has no shape mapping 1:1 to WinUI's `SizeAll`; the closest available cursors are substituted. |
| 4 | `src/DungeonMaster.App/Views/DungeonDetailPage/DungeonDetailPage.xaml.cs:1313` | There is no `GetAsyncKeyState` equivalent, so the right-click suppression guard that exists on Windows has no counterpart. |
| 5 | `src/DungeonMaster.App/Views/DungeonDetailPage/ObjectPaletteView.xaml.cs:46` | The macCatalyst `Picker` popup (`UIPickerView`) styling is untested and may be illegible against the parchment surface. |

**This gap is not cosmetic, and accepting it is not the same as calling it minor.** `UI-021` assesses
the first of the five as reachable, user-visible data loss on that platform, and the reasoning is
visible in the code rather than inferred. `OnKeyPressed` guards its shortcut switch with
`if (IsTextInputActive()) return;` at `DungeonDetailPage.xaml.cs:354`. On macCatalyst that guard is
always false, and the switch it fails to gate is not read-only: `d`, `m`, `h`, `p`, `s` and `e`
switch the active map tool, and `r` — with the Place tool active — rotates the selected or hovered
placed object through `RotateObjectAsync`, a persisted mutation. Typing a name containing any of
those letters into the notebook or the flag banner, neither of which reports focus to the page,
would therefore also drive the map. The fourth entry carries the second risk `UI-021` names: if the
native gesture recogniser raises `StartInteraction` before `SecondaryTapped`, a right-click may
execute draw or place logic before the secondary handler runs. Both risks are asserted as reachable
because nothing gates the macCatalyst build behind a feature flag — not because either has been
seen happening, which would require running the app.

**Decision:**
`net10.0-maccatalyst` stays in `TargetFrameworks`. The target is not deleted, and the five input
paths above are not implemented — not by the session that writes this record, and not by the two
sessions that follow it. The target's status is hereby explicit: **macCatalyst is maintained as a
build-verified target and is not claimed to be run-verified.** That is the whole of the commitment
being made. It is not a statement that the application works on macCatalyst, and no one should read
it as one.

Three further things are accepted exactly as they stand, and are recorded here so that each becomes
a decision rather than an open ambiguity:

- **`UI-036` — the single run profile — is accepted, and `src/DungeonMaster.App/Properties/launchSettings.json` is not changed.** It declares one profile, `Windows Machine`. `UI-036` itself concludes "No action needed as a file change"; macCatalyst launch profiles are supplied by the IDE on macOS and are not conventionally checked in.
- **`XCUT-004`'s missing solution platform is accepted, and `src/DungeonMaster.sln` gains no Mac platform entry.** Its `SolutionConfigurationPlatforms` block contains `Debug|Any CPU` and `Release|Any CPU` and nothing else. `XCUT-004` describes that list as "`Any CPU`, `x64` and `x86`"; that does not match the file as it stands, and this record describes the file. Adding a platform nobody here can build against would add the appearance of support without any of it.
- **There is no macCatalyst test host, and one cannot be built here.** Multi-targeting a test project to `net10.0-maccatalyst` was attempted and failed twice: first `NU1201 — Project DungeonMaster.App is not compatible with net10.0-maccatalyst26.0`, then, after pinning the platform version to 26.5, `Empty ResolveFrameworkReference.RuntimePackPath while trying to read runtime components manifest`. The `DungeonMaster.App.Tests` project introduced alongside this record is Windows-only for that reason.

**Consequences:**
- The conditionally compiled branches are maintained twice, compiled once per build, and exercised on one platform only. `grep -rn "MACCATALYST" src/DungeonMaster.App --include=*.cs` finds **ten** preprocessor directives across **three** files: three `#if MACCATALYST` in `Behaviors/HandCursorBehavior.cs` (`:29`, `:48`, `:62`), two `#elif MACCATALYST` in `MauiProgram.cs` (`:75`, `:102`), and five `#elif MACCATALYST` in `Views/DungeonDetailPage/DungeonDetailPage.xaml.cs` (`:328`, `:512`, `:533`, `:552`, `:1052`). Two further matches — `Controls/DmCard/DmCard.xaml.cs:91` and `Views/DungeonDetailPage/ObjectPaletteView.xaml.cs:47` — are mentions inside comments, not directives. The macCatalyst half of each branch is accepted as unverified at runtime for as long as this decision stands.
- The compiler is the only thing checking that half. It catches breakage in signatures and types when the Windows half is edited; it cannot catch behavioural drift, and nothing else here will.
- The five paths above stay open and unscheduled. They are a known and sized gap rather than a hidden one, which is the difference this record is meant to make.
- Anyone who builds and ships this application to macCatalyst ships the input behaviour described above. This record is the disclosure; it is not a clearance.
- `MASTER-030`'s three audit entries (`UI-021`, `UI-036`, `XCUT-004`) are resolved as *decided*, not as *fixed*. The code they describe is unchanged.
- Keeping the target settles an input that another backlog item was parked on. `.dir-sdlc/backlog.md` defers evaluating a replacement for `Plugin.Maui.KeyListener` — pinned at `1.0.0-preview4` in `Directory.Packages.props`, `MASTER-104` / `XCUT-011` — explicitly because "dropping macCatalyst would change the answer". That dependency now resolves in favour of keeping the target, so the evaluation is unblocked. **It has not been performed.** No package change is in scope here, and the item stays in the backlog.

**Revisit condition:**
This decision is revisited when **a macOS machine enters the development loop**. At that point the
five paths above become a sized worklist rather than an accepted gap, and the run-verification gap
closes — the target can be launched, driven and tested, and the "build-verified, not run-verified"
distinction this record rests on stops applying. It is also revisited if the macCatalyst build stops
succeeding and cannot be repaired without running it, since a target that no longer compiles has
lost the only verification it had left, and the choice then is genuinely between repairing it and
dropping it. Until one of those happens, no work is scheduled against the five paths.

**Alternatives Considered:**
- **Drop `net10.0-maccatalyst` from `TargetFrameworks`:** Rejected — this is the cheapest resolution and it closes the same audit records, since removing the target would delete the five input paths, the ten conditional branches and `UI-036` along with it. It was rejected because macCatalyst support is still wanted and the target builds cleanly today with the workload installed. Deleting a working build target to close a documentation gap discards real optionality to buy tidiness, and re-adding it later would mean rewriting every branch removed here from nothing.
- **Implement the target fully — the four input guards, a solution platform and a run profile:** Rejected — this is the resolution `XCUT-004` and `UI-021` prefer, and it is the correct one eventually. It was rejected now because it cannot be done honestly from here. A `UIResponder.IsFirstResponder` walk, a native `UIPinchGestureRecognizer` for the pinch centroid, and an explicit secondary-button check are all guards whose entire purpose is a runtime behaviour, and no runtime behaviour can be observed in this environment. Writing them unverified would convert five honestly declared gaps into five untested implementations that look finished — a strictly worse position than the one recorded here, and one the revisit condition above is designed to reach properly instead.
- **Keep the target but add a solution platform and a macCatalyst run profile:** Rejected — it would make the repository look as though the target can be built and launched from the solution, which is exactly the appearance-of-support `XCUT-004` objects to. A run profile nobody here can run is another comment pretending to be a commitment.
- **Leave the ambiguity in place and revisit it when a Mac appears:** Rejected — this is the status quo, and `XCUT-004` identifies it as the defect itself. A parked decision with no written trigger is the same ambiguity wearing a different hat, which is why the revisit condition above is stated rather than implied.

---

## ADR-002: The Mac Catalyst Target Names Its Platform Version

**Status:** Accepted

**Context:**
`src/DungeonMaster.App/packages.lock.json` is a tracked lock file (`RestorePackagesWithLockFile` is
set in `Directory.Build.props`). Its Mac Catalyst sections were keyed two different ways depending on
who restored: `dotnet restore` wrote `net10.0-maccatalyst27.3`, and a Visual Studio restore rewrote
those keys to `net10.0-maccatalyst26.0` (as reported in `.sir/backlog.md` and `.sir/lessons.md`; the
IDE rewrite was not reproduced here). After any Visual Studio restore the lock file was dirty.
The project declared the target as `net10.0-maccatalyst`, with no platform version, so the version in
the key was whatever the Mac Catalyst workload chose as its default at restore time.

This record separates what was measured on this machine from what was inferred. The Visual Studio
IDE itself could not be driven during the investigation, so nothing below is an observation of the
IDE; the IDE's behaviour is confirmed only by the human check named at the end.

*Measured toolchain, 2026-12-21* (commands and full output in the session's investigation log):

- `dotnet --version` printed `10.0.405`; `dotnet workload --version` printed `10.0.405.2`.
- `dotnet workload list` printed `maccatalyst  27.3.10074/10.0.100  SDK 10.0.400, VS 18.13.12514.329`.
- Two Mac Catalyst manifests sit side by side under `C:/Program Files/dotnet/sdk-manifests/10.0.100/microsoft.net.sdk.maccatalyst/`: `26.0.11017` and `27.3.10074` (plus `27.2.11039` in the `11.0.100` band). The installed workload set `10.0.400/workloadsets/10.0.405.2` maps `Microsoft.NET.Sdk.MacCatalyst` to `27.3.10074/10.0.100`. `C:/ProgramData/dotnet/workloads/X64/10.0.400/InstallState` is empty.
- Visual Studio's command-line MSBuild (`C:/Program Files/Microsoft Visual Studio/18/Community/MSBuild/Current/Bin/MSBuild.exe ... -getProperty:TargetPlatformVersion -getProperty:NETCoreSdkVersion -p:TargetFramework=net10.0-maccatalyst`) printed `27.3` and `10.0.405`, the same as the CLI. Adding `-p:BuildingInsideVisualStudio=true -p:DesignTimeBuild=true` still printed `27.3`. Command-line Visual Studio MSBuild does not reproduce the IDE's key.

*How the workload picks the version (read from the installed packs).* With no version in the target
framework, the Mac Catalyst SDK pack fills `TargetPlatformVersion` in
`targets/Xamarin.Shared.Sdk.TargetFrameworkInference.props` (lines 14-15): an `Exe` gets
`_XamarinTargetPlatformVersionExecutable`, anything else gets `_XamarinTargetPlatformVersionLibrary`.
In pack `Microsoft.MacCatalyst.Sdk.net10.0_27.3/27.3.10074` those are `27.3` and `26.0`
(`targets/Microsoft.MacCatalyst.Sdk.Versions.props` lines 9-10). In pack
`Microsoft.MacCatalyst.Sdk.net10.0_26.0/26.0.11017`, which the `26.0.11017` manifest loads, both are
`26.0`. So `26.0` — the Visual Studio key — is what the workload produces for this project by either
of two routes, and both were reproduced from the command line:

1. *The library default of the current workload.* `dotnet msbuild ... -p:TargetFramework=net10.0-maccatalyst -p:OutputType=Library` printed `TargetPlatformVersion 26.0` (`Exe`, the project's own value for that target, prints `27.3`). An IDE evaluation that saw this project as anything other than `Exe` at that point would key the lock file `26.0`.
2. *The older side-by-side manifest.* With the workload resolver pointed at a copy of the `26.0.11017` Apple manifests (`DOTNETSDK_WORKLOAD_MANIFEST_ROOTS` plus `DOTNETSDK_WORKLOAD_MANIFEST_IGNORE_DEFAULT_ROOTS`, a simulation, not the IDE), the same evaluation printed `26.0` for the `Exe`. A restore of the unchanged project under that simulation rewrote exactly three lines of the lock file, `net10.0-maccatalyst27.3` to `net10.0-maccatalyst26.0` — the same shape as the Visual Studio rewrite.

Which of the two routes the IDE takes was not established. Candidate causes ruled out: a different
SDK (VS MSBuild resolves `10.0.405`, as the CLI does), a different workload set selected by the
command-line VS MSBuild (it prints `27.3`), and the IDE global properties `BuildingInsideVisualStudio`
and `DesignTimeBuild` (still `27.3`).

**Decision:**
The Mac Catalyst target framework names its platform version:
`src/DungeonMaster.App/DungeonMaster.App.csproj:14` is now
`<TargetFrameworks>net10.0-windows10.0.19041.0;net10.0;net10.0-maccatalyst27.3</TargetFrameworks>`,
with an XML comment above it pointing here. A version in the target framework is read before the
workload's default is consulted, so neither route above can change it. Measured: with the explicit
version, the `OutputType=Library` evaluation prints `27.3`, the `26.0.11017` simulation prints `27.3`,
and a restore under that simulation leaves the lock file byte-identical to the committed one, where
the unversioned project had rewritten it. `27.3` is chosen because it is the key the CLI already
writes, so the committed lock file does not change: two consecutive
`dotnet restore src/DungeonMaster.sln` runs, and a third with `--force`, each left it at its committed
sha256, with `net10.0-maccatalyst27.3` as its only Mac Catalyst key, three times.

This is outcome **F**: a repository-owned setting was found and applied. It closes the difference on
every route reproduced here; that it closes it in the Visual Studio IDE is inferred, not observed.

**Consequences:**
- Mac Catalyst build output moves from `bin/Debug/net10.0-maccatalyst/` to `bin/Debug/net10.0-maccatalyst27.3/` (seen in the session's solution build). A search of `src` outside `bin` and `obj` for the pattern `net10\.0-maccatalyst[/\\]` finds nothing; the same pattern does find this file's ADR-001 build-output line, so it can match.
- A workload update no longer moves this key. Earlier, workload set `10.0.405.2` rewrote `26.5` to `27.3` on an unchanged tree (recorded in `.sir/lessons.md`, not re-measured here); with the version written out, a newer workload changes which SDK pack builds the target, not the lock-file key. (Inferred: no newer workload was installed to test it.)
- If the IDE takes route 2, it will build the Mac Catalyst target with the `26.0.11017` pack, which lists only `26.0` as a valid version and warns `27.3 is not a valid TargetPlatformVersion for MacCatalyst. This warning will become an error in future versions of the MacCatalyst workload.` Measured under the simulation, by running only that pack's validation target; the installed `27.3.10074` pack prints no warning. A restore is unaffected (measured under the same simulation); that a Mac Catalyst build in the IDE would show the warning is inferred.
- Environments without the Mac Catalyst workload: the setting lives only in the App project file. The `ef-model-check` workflow on its ubuntu runner restores `src/DungeonMaster.Infrastructure` alone (`.github/workflows/ef-model-check.yml:23`), whose references are Domain and Application, neither of which references the App, so the App project is never evaluated there. That is read from the files, not run: it is **unconfirmed**, and the session pull request's `ef-model-check` run is the check.
- Human check H-D6 is the confirming observation: a Visual Studio restore, then `dotnet restore src/DungeonMaster.sln`, each leave `git diff -- src/DungeonMaster.App/packages.lock.json` empty.

**Revisit condition:**
Revisit when H-D6 fails, since then the IDE has a route this record did not reproduce. Revisit also
when the installed Mac Catalyst workload stops listing `27.3` as a valid target platform version
(today `targets/Microsoft.MacCatalyst.Sdk.SupportedTargetPlatforms.props` in the `27.3.10074` pack lists
`26.0` and `27.3` without `DefineConstantsOnly`), or when the app needs a newer Apple SDK. The version
is then raised deliberately, in one line, and the lock file is regenerated in the same change.

**Alternatives Considered:**
- **Pin the workload set in `global.json` (`sdk.workloadVersion`):** Rejected — it could address route 2 only, since route 1 happens inside the current workload. It was not tried, and the belief that it would require every machine to have that exact workload set installed is untested.
- **Name `26.0` instead of `27.3`:** Rejected — `26.0` is the version both manifests accept without a warning, but it rewrites the committed lock file's keys, and the Mac Catalyst app would build against an older Apple SDK than the installed workload's default. Not tried.
- **Change nothing and record that Visual Studio restores dirty the lock file (outcome N):** Rejected — a setting the repository owns was found and measured closing both reproduced routes.

---

## ADR-003: Every Merge to main Publishes a Versioned Windows Release

**Status:** Accepted

**Context:**
`.github/workflows/release.yml` already published a self-contained, unpackaged Windows x64 build of
the app and attached `DungeonMaster-<version>-win-x64.zip` to a GitHub Release, but only when a `v*`
tag was pushed by hand, and the version came from that tag's name. Measured on 2026-12-22, before
this change: `git ls-remote --tags origin` printed nothing and
`gh run list --workflow release.yml --limit 5` printed nothing, so the repository had no tags and
the workflow had never run on GitHub. A merged pull request produced no downloadable build unless
someone tagged it, and nothing recorded which version came next.

The goal is that every pull request merged into `main` publishes a new, versioned, downloadable
Windows x64 build as a GitHub Release, with no manual tagging and no third-party action.

Two GitHub behaviours shape the design, both taken from GitHub's documentation and neither observed
here. A tag or release created with a workflow's own `GITHUB_TOKEN` does not start another workflow
run (GitHub docs on `GITHUB_TOKEN`: "events triggered by the `GITHUB_TOKEN` will not create a new
workflow run", with `workflow_dispatch` and `repository_dispatch` as the exceptions). And a
`concurrency` group by default (`queue: single`) keeps at most one pending run, cancelling an older
pending run when a newer one queues, while `queue: max` keeps up to 100 pending runs (GitHub docs,
workflow syntax, `concurrency`).

**Decision:**
Every push to `main` publishes a release, and its version is computed from the project file and the
repository's own tags.

*The version.* MAJOR and MINOR are the first two components of the single
`<ApplicationDisplayVersion>` element in `src/DungeonMaster.App/DungeonMaster.App.csproj` (`0.1.0`
when this record was written); any third component there is ignored. A release tag has the form
`vMAJOR.MINOR.PATCH`: its whole name matches `^v([0-9]{1,9})\.([0-9]{1,9})\.([0-9]{1,9})$`,
case-sensitively. Every other tag (`v0.1.0-rc1`, `V0.1.5`, `v0.1`, `v0.1.2.3`) is ignored. PATCH is
one more than the highest PATCH among the release tags whose MAJOR and MINOR equal the project
file's, each component compared as an integer (so `v0.1.10` is above `v0.1.9`), or 0 when there is
none. The first release is therefore `v0.1.0`. A minor or major bump is made by a pull request that
edits that `<ApplicationDisplayVersion>` value; the first release after it merges is patch 0 of the
new MAJOR.MINOR, unless a release tag of that MAJOR.MINOR already exists. The computation is
`.github/scripts/Get-ReleaseVersion.ps1`, which reads the tags with `git tag --list` and changes
nothing; the release job checks out with `fetch-depth: 0`, so every tag is present.

*Trigger and publication.* `release.yml` releases on `push` to `main` and on `workflow_dispatch`. A
push to `main` is every merged pull request, whatever the merge method, so releasing does not depend
on merging with a merge commit. There is no path filter: a pull request that changes only
documentation or records still releases. The version is computed, the zip is published, and the tag
and the GitHub Release are created in the same job as the build, because a tag or release created
with `GITHUB_TOKEN` starts no further workflow run, so a second workflow waiting for the tag would
never start. `gh release create` creates the tag `v<version>` on the run's commit (`--target` the
commit the run built), attaches the zip, and takes its notes from GitHub's generator
(`--generate-notes`), after one fixed line saying how to run the build. A `workflow_dispatch` run
from a branch other than `main` fails at its branch check before it builds, so every release is of a
`main` commit.

*Serialisation.* Releases share one workflow-level `concurrency` group, with
`cancel-in-progress: false` and `queue: max`; each pull request's dry runs use a group of their own,
so a dry run never waits behind a release. `cancel-in-progress: false` stops a new run cancelling a
run that is already computing and publishing a version. It is not enough on its own: with the
default `queue: single`, a newer pending run cancels an older pending one, so of three quick merges
the first would release, the second would be cancelled while it waited for the first, and the third
would release, losing the middle release. `queue: max` keeps every pending run, up to 100, and
GitHub's documentation orders the waiting runs by when each began waiting. Because the release runs
are serialised, each computes its version only after the release run before it has finished, so no
two releases are given the same version, and releases are made in the order their runs were queued.
Serialisation does not stop two runs computing the same version: a release run that fails before it
creates its tag leaves that version to be computed again, by the next release run or by a re-run of
the failed one, and every pull request dry run computes the version the next release will take.

*The pull request dry run.* A pull request to `main` runs a second job in the same file. It runs the
committed fixture test of the version computation (`.github/scripts/Test-ReleaseVersion.ps1`, which
runs the computation in fixture git repositories against known tag sets), then the same version
computation, publish and zip as a release, through the same script
(`.github/scripts/Build-Release.ps1`), and uploads the zip as a workflow artifact. It creates no tag
and no release, and it has no write permission: the workflow grants `contents: read`, and only the
release job is granted `contents: write`.

*Build identity.* `ApplicationDisplayVersion` is the release version, and `ApplicationVersion` stays
the workflow's run number, as it was before this change. Every run of `release.yml` advances the run
number, pull request dry runs included, so the numbers of successive releases rise but are not
consecutive. The publish keeps `-p:RestoreLockedMode=true`, so a release restores exactly what the
committed lock files name or fails.

**Consequences:**
- Every merge to `main` produces a tag, a GitHub Release and a zip, including a merge that changes only documentation. The release list grows by one per merge; that is the cost of having no manual step.
- A re-run of a release run, or a `workflow_dispatch` on `main`, of a commit that already has a release makes a second release of that same commit with the next patch number. This was accepted rather than guarded against: the run does not look for an existing release of its commit.
- A hand-pushed tag no longer starts a release. A hand-pushed tag in the release-tag form still counts, so the next release's PATCH is one above it.
- A minor or major bump is a one-line pull request to `src/DungeonMaster.App/DungeonMaster.App.csproj`, and the release that pull request's merge makes is the first of the new version.
- **Measured, locally.** These results were measured on a local machine while this change was made, not on GitHub. The version script, run as `pwsh -NoProfile -File .github/scripts/Get-ReleaseVersion.ps1 -ProjectPath <fixture>/App.csproj -RepositoryPath <fixture>` in 12 fixture git repositories with known tag sets, printed the expected version for each (0.1.0, 0.1.1, 0.1.3, 0.1.11, 0.1.4, 0.1.0, 0.1.5, 0.1.0, 0.1.2, 0.1.7, 0.2.0 and 1.4.1) and exited 0. In 6 error fixtures (a project file that does not exist, one that is not XML, one with no `<ApplicationDisplayVersion>` element, one with two, a malformed value, and a directory that is not a git repository) it exited 1 with a `Get-ReleaseVersion:` line. The build script, run as `pwsh -NoProfile -File .github/scripts/Build-Release.ps1 -BuildNumber 7 -OutputDirectory <export>/release -EnvironmentFile <file>` on a fresh CRLF export with no tags, exited 0: the zip `DungeonMaster-0.1.0-win-x64.zip` held 683 file entries with `DungeonMaster.App.exe` at the root, the executable's `FileVersion` was `0.1.0.0`, and the generated `Package.appxmanifest` held `Version="0.1.0.7"`. The same script exited 1 for a build number of 0, for an `ApplicationDisplayVersion` of `0.1-beta` (before any publish folder was created), and when the zip already existed. The fixture test, run as `pwsh -NoProfile -File .github/scripts/Test-ReleaseVersion.ps1 -WorkingDirectory <empty directory>`, printed 18 `PASS` lines and `TOTAL PASS=18 FAIL=0` and exited 0, also with an empty global git configuration (`GIT_CONFIG_GLOBAL` naming an empty file, and `GIT_CONFIG_NOSYSTEM=1`), and left its working directory empty. Seven defects, each injected into its own copy of the version script (PATCH compared as text, MAJOR.MINOR compared as a text prefix, the tag pattern without its end anchor, PATCH taken as the count of release tags whose MAJOR and MINOR match the project file's, PATCH not incremented, a missing version defaulting to `0.0`, git's exit code ignored), each made the fixture test exit 1 with the cases predicted for that defect failing. The workflow was run by a step driver that ran each job's `run:` steps in order, except the step that sets the global git configuration, the `dotnet workload restore` step and the release job's `gh release create` step, which it did not run; it ran each of the others as `pwsh -NoProfile -Command ". '<script>'"` with the export as its working directory, on fresh exports of the repository with no `obj/` or `bin/`, cloned with CRLF line endings as the jobs' `core.autocrlf true` checkout produces. The dry-run job passed the fixture test 18 of 18 and built `DungeonMaster-0.1.0-win-x64.zip` with 683 entries and the executable at the root. The release job, on an export tagged `v0.1.0`, computed `0.1.1` and built an executable whose `FileVersion` was `0.1.1.0`. The release job with the ref `refs/heads/feature` stopped at its branch check with exit 1 and built nothing. The dry run on an export with LF line endings failed its build step with exit 1 and 942 `error IDE0055` lines, which is why both jobs still set `core.autocrlf true` before their checkout. The dry run on an export whose `ApplicationDisplayVersion` was `0.1-beta` failed its build step with exit 1 and created no publish folder.
- **Not observed when this record was written.** No run of the new workflow has happened on GitHub. The first GitHub release run on a merge to `main`, the pull request dry run on GitHub (including GitHub's acceptance of `queue: max` and of the concurrency group expression), and the `queue: max` ordering of quick successive releases were not observed. The serialisation argument above rests on GitHub's documentation, not on a run. The local runs above did not run the step that sets the global git configuration, `dotnet workload restore`, the `uses:` steps (checkout, .NET setup and artifact upload) or `gh release create`, so no tag, release or workflow artifact was created. That the downloaded zip launches on a machine with no .NET SDK was not observed either.

**Revisit condition:**
Revisit when a release per merge proves too frequent to be useful, for example when merges that
change only documentation or records crowd the release list enough that batching or a path filter is
wanted. Revisit also if GitHub changes how `concurrency` queues pending runs, since the guarantee
that no merge loses its release rests on `queue: max`; if a release run on GitHub is seen to skip a merge
or to take a version already released; or if a tag or release created with `GITHUB_TOKEN` starts to
trigger workflow runs, which would make a separate tagging workflow possible.

**Alternatives Considered:**
- **Release Drafter:** Rejected — pull request labels pick the bump, which puts a third-party action in the release path and a labelling discipline on every pull request; a missing or wrong label picks the wrong version. The rule above needs neither.
- **Conventional commits through release-please or GitVersion:** Rejected — release-please batches several merges into one release, which contradicts one release per merge, and GitVersion decides version numbers from a configuration file and the commit history rather than from one value a pull request edits. Each adds a third-party tool to the release path.
- **Keep the tag-triggered workflow this replaces:** Rejected — a release needed someone to choose a number and push a `v*` tag by hand after a merge. The repository had no tags and the workflow had never run on GitHub (both measured in the Context above).
- **A separate workflow that creates the tag and hands off to a tag-triggered release workflow:** Rejected — impossible as described: a tag created with the workflow's `GITHUB_TOKEN` starts no workflow run, so the tag-triggered workflow would never start. Making it start would need a token other than `GITHUB_TOKEN`, stored as a secret, which this decision avoids.
