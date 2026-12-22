# Release packaging

Each per-merge release ships a slimmed payload as a per-user Inno Setup installer plus a slimmed portable zip.

## Context

ADR-003 (`docs/architecture-decisions.md`, from line 210) publishes every push to `main` as
`DungeonMaster-<version>-win-x64.zip`, built by `.github/scripts/Build-Release.ps1` and attached by
`.github/workflows/release.yml`. The first release, v0.1.0, is bloated. Measured on 2026-12-22 with the
orchestrator's `measure.ps1`, the downloaded v0.1.0 and a fresh worktree publish at `0c7590c` both hold
683 files (about 295 MiB) and 119 locale folders (172 `.mui` files and 34 .NET satellite assemblies),
5 `.pdb`, 5 `.gitkeep`, and the Windows ML binaries `onnxruntime.dll`, `DirectML.dll` and `NpuDetect`.
The zip is 120658944 bytes. The signed Gate 1 decisions are in `discussion.md` (D1-D9). D2 picks an
Inno Setup `Setup.exe` plus the slimmed zip. D3 sets the slimming and its ML condition. D4 makes the
install per user, unsigned, and leaves the database in place. D5 folds in the build-number claim row.
D7 keeps ADR-003's versioning and records ADR-004.

## Definition of done

1. The release publish is English-only: `LOCALEDIRS=1` (`en-us`), `MUI=2`, `SATELLITE=0`.
2. Neither shipped artifact holds a `.pdb`: `PDB=0`, `ZIPPDB=0`.
3. No `.gitkeep` ships, and all 29 pack images still do: `GITKEEP=0`, `PACKPNG=29`.
4. `onnxruntime.dll`, `DirectML.dll` and `NpuDetect` are absent from the publish folder.
5. The slimmed build launches. Its window opens titled `Dungeon Master`, and it loads none of the three ML files (scratch database via `--database-path`).
6. The slimmed build works beyond launch. Gate 3 human check H1: open an existing dungeon. Its floor map shows the object images, and placing an object works as in v0.1.0.
7. Totals: 466 files, about 252 MiB; zip 466 entries, about 97 MiB, `DungeonMaster.App.exe` at its root.
8. `Build-Release.ps1` appends `RELEASE_PUBLISH=<publish folder>` as a third environment line (C1 section 4).
9. `.github/installer/DungeonMaster.iss` holds exactly C1 section 6's 19 section lines, the two define guards, and no section beyond `[Setup]`, `[Files]`, `[Icons]` and `[Run]`.
10. `.github/scripts/Build-Installer.ps1` has C1 section 5's interface, and failures I1-I5 behave as specified.
11. The installer compiles locally to `DungeonMaster-<version>-win-x64-Setup.exe` from a real publish. ISCC 6.7.1 was installed per user at Gate 2 (D1). The Setup.exe carries the release version, and the define guards fail a compile missing `AppVersion`.
12. The release job attaches the Setup.exe and the zip, with notes naming the installer first and the zip as the portable option (C1 section 7.1).
13. The pull request dry run uploads both files (C1 section 7.2).
14. The workflow's `run:` steps pass on clean CRLF exports (P1 dry run, P2 tagged release). They fail where they must (P3 non-main ref, P4 LF export).
15. The build-number claim reads, in both `release.yml` and ADR-003, that numbers rise from run to run except on a re-run. Section 10's census prints 0 in both files.
16. ADR-004 records the packaging decision (C1 section 11).
17. ADR-001 and ADR-002 are byte-identical. ADR-003 changes only in its status line and its build-identity paragraph.
18. No `packages.lock.json` changes. `dotnet build src/DungeonMaster.sln` prints `0 Warning(s)` and `0 Error(s)`, and the tests pass 1085 / 281 / 157.
19. On this machine, as Gate 3 human check H2 (Gate 2 D1, D2, D4), with a Setup.exe the orchestrator builds from the worktree at Gate 3:
    - the Setup.exe installs with no UAC prompt into `%LocalAppData%\Programs\Dungeon Master`;
    - it adds `Dungeon Master` to Start and to Settings > Apps;
    - uninstalling removes it and leaves the dungeons under `%LocalAppData%\DungeonMaster` in place.
20. Gate 3 appends a code-signing backlog row (D4). It also records this session's pull request dry run and merge release against the open H1-H7 row (D6).

## Scope

The App csproj gets the three slimming changes of C1 section 3. They act at publish time only, so
`bin/` and debug runs keep every file. `Build-Release.ps1` gets its third environment line. A new
installer definition and a new `Build-Installer.ps1` are added. `release.yml` gets the installer
step, both assets, the new notes and the build-number rewording. `docs/architecture-decisions.md`
gets ADR-004, plus ADR-003's status line and its build-identity paragraph.

### Not in scope

- IL trimming, ReadyToRun, single-file publish and MSIX (D8). No backlog row. T1 criteria 2 and 14 hold the csproj diff and the publish argument list to C1, so none of these can be added.
- Code signing. Gate 3 carries a backlog row (D4).
- `onnxruntime_providers_shared.dll` (53 KB) and `Microsoft.Windows.AI.MachineLearning.dll` with its winmd and projection. They are outside D3's list, and the projection is listed in `deps.json`. No row.
- Observing the workflow on GitHub. It stays on the existing H1-H7 backlog row (D6), and Gate 3 records against it.
- WinUI text on a non-English Windows. Recorded as unmeasured in ADR-004, which names restoring the `.mui` files as a revisit condition. No row.

## Assumptions

| Question | Answer | Rung | Evidence |
|---|---|---|---|
| Does the GitHub runner have Inno Setup? | Yes, 6.7.1. `Build-Installer.ps1` finds it through the discovery order in C1 section 5.2. | external | runner-images `Windows2025-VS2026-Readme.md` (image 20261213.340.1), `Windows2025-Readme.md` and `Windows2022-Readme.md` each list `InnoSetup 6.7.1`; no path is given |
| Does `SatelliteResourceLanguages=en` remove the locale folders? | Only 33 of 119. The other 86 hold the Windows App SDK's 172 `.mui` files, which a publish target removes outside `en-us`. | repo | orchestrator `probe/sat` publish `LOCALEDIRS=86 MUI=172`; `Microsoft.WindowsAppSDK.SelfContained.targets:114,147`; architect M1 |
| Is keeping `en-us` enough for WinUI on a non-English Windows? | Assumed (fallback string table); unmeasured. | judgment | C1 section 3; only an en-US machine was measured |
| Does the app need the ML binaries? | No. It launched with and without them and loaded none of them, against a must-fail control. | repo | C1 section 8, architect logs `m3-present.log`, `m3-removed.log`, `m3-control2.log` |
| Can removing the native ML files trip the .NET host? | No. They are not in `deps.json`; only the managed projection is listed, and it stays. | repo | architect's grep of the publish's `DungeonMaster.App.deps.json` |
| Does losing the empty `doors/` folder matter? | No. Packs are opened by `pack.json` path, never enumerated. | repo | `src/DungeonMaster.App/Assets/ObjectAssets/ObjectPackRegistry.cs:33-54` (architect; read back at `0c7590c`) |
| Does slimming change a restore input? | No. The 9 lock files kept their sha256 over five publishes. | repo | architect `pre-state.log`, `post-state.log` |
| Per-user install directory and Start menu | `PrivilegesRequired=lowest` makes `{autopf}` `%LocalAppData%\Programs` and `{autoprograms}` the user's Programs folder; no admin prompt. | external | jrsoftware.org `ishelp/topic_consts.htm`, `topic_setup_privilegesrequired.htm` |
| Does ISCC 6.7.1 accept `/D<name>=<value>` and `/O<dir>`? | Yes, measured on a model `.iss` from C1 section 6: exit 0 and FileVersion `0.1.0`. Without `AppVersion` the compile exits 2; `0.1.70000` also exits 2. | repo | C1 section 5, orchestrator `probe/iss/` logs (2026-12-22) |
| Where is ISCC on this machine? | `%LOCALAPPDATA%\Programs\Inno Setup 6\ISCC.exe`, discovery route 4, not on PATH. Installed at Gate 2 (D1) by `winget install --id JRSoftware.InnoSetup --exact --version 6.7.1 --scope user`. | repo | orchestrator `probe/winget.log` ("Successfully installed") |
| Where is the uninstall key written? | Under HKCU for a non-admin install. | judgment | C1 section 6; observable only through human check H2, since Gate 2 D2 declined the automated round trip |
| Can T3 build its exports under its own scratch path? | Yes. A tar export published at `<scratch>/T3/ex` exited 0 with 0 `error` lines; its deepest `obj` path is 179 characters. | repo | orchestrator `probe/maxpath.log` (2026-12-22) |
| May T3 run git in its own scratch fixture repositories? | Yes. The no-git rule protects the shared worktree's index, which a scratch fixture does not touch. 20261222-0221's T4 ran this same recipe and passed. | repo | `20261222-0221-per-merge-release/spec.md:56`, `reviews/T4.md:54` |
| Can two tasks build at once? | No: publishes and builds share `obj/`. T1 is the only builder in the worktree, and T3 builds only in its own export. | repo | architect report; manifest `dependsOn` |
| Does any test read `.github/`? | No. | repo | architect grep of `src/**/*.cs` for `.ps1`, `.iss`, `.github`, `.yml` |
| What is the publisher shown in Apps? | `dmarquez-dev`, the GitHub owner the App id is built from. | repo | `src/DungeonMaster.App/DungeonMaster.App.csproj:73-76` |
| What is the installer's minimum Windows? | `10.0.17763`, the App's `SupportedOSPlatformVersion`. | repo | `src/DungeonMaster.App/DungeonMaster.App.csproj:101` |

## Contracts

- [`contracts/C1-release-packaging.md`](contracts/C1-release-packaging.md): asset names (1), the payload census (2), the slimmed publish (3), `Build-Release.ps1` (4), `Build-Installer.ps1` (5), the installer definition (6), `release.yml` (7), the launch probe (8), the local workflow proof (9), the build-number wording (10), ADR-004 (11).

## Open questions

None. Gate 2 settled the open questions:
- D1: Inno Setup was installed per user; T2 follows T1 and gained criteria 16-18.
- D2: no automated install round trip.
- D3: consistency fixes F1-F5 were applied before the freeze.
- D4: DoD6 goes to Gate 3 human check H1, and DoD19 to H2.
