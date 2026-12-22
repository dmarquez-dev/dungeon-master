; Inno Setup definition of the per-user Windows x64 installer of Dungeon Master.
;
; .github/scripts/Build-Installer.ps1 compiles it, passing the release version and the publish
; folder as defines and the output folder with /O:
;   ISCC.exe "/DAppVersion=<version>" "/DPublishDir=<publish folder>" "/O<output folder>" DungeonMaster.iss
; and the installer it writes is DungeonMaster-<version>-win-x64-Setup.exe.
;
; With the lowest privileges required, Setup never asks for administrator rights and installs for
; the current user only, so {autopf} is %LocalAppData%\Programs and {autoprograms} is the user's
; Start menu Programs folder. The app keeps its database under %LocalAppData%\DungeonMaster, which
; this file never installs to or deletes from, so uninstalling leaves the database in place.
;
; AppId is frozen: another GUID would make the next release a different application to Windows,
; installed beside this one. The doubled opening brace is Inno Setup's escape for a literal brace.
; OutputDir is deliberately absent: Build-Installer.ps1 passes it with /O.

#ifndef AppVersion
#error AppVersion is not defined: pass /DAppVersion=<version> to ISCC.exe
#endif

#ifndef PublishDir
#error PublishDir is not defined: pass /DPublishDir=<publish folder> to ISCC.exe
#endif

[Setup]
AppId={{1A915DD8-55A4-4348-81A0-76E3413D6B74}
AppName=Dungeon Master
AppVersion={#AppVersion}
AppPublisher=dmarquez-dev
VersionInfoVersion={#AppVersion}
DefaultDirName={autopf}\Dungeon Master
PrivilegesRequired=lowest
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
MinVersion=10.0.17763
OutputBaseFilename=DungeonMaster-{#AppVersion}-win-x64-Setup
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
UninstallDisplayName=Dungeon Master
UninstallDisplayIcon={app}\DungeonMaster.App.exe

[Files]
Source: "{#PublishDir}\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{autoprograms}\Dungeon Master"; Filename: "{app}\DungeonMaster.App.exe"

[Run]
Filename: "{app}\DungeonMaster.App.exe"; Description: "Launch Dungeon Master"; Flags: nowait postinstall skipifsilent
