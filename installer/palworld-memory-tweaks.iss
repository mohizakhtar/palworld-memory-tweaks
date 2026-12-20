; Inno Setup script for palworld-memory-tweaks
#define MyAppName "palworld-memory-tweaks"
#define MyAppVersion "0.9.4"
#define MyAppPublisher "palworld-memory-tweaks contributors"
#define MyAppExeName "palworld-memory-tweaks.exe"

[Setup]
AppId={{B7E4F2A1-9C3D-4A5E-8F1B-2D6C7E8F9A0B}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
DefaultDirName={autopf}\{#MyAppName}
DefaultGroupName={#MyAppName}
OutputDir=out
OutputBaseFilename=palworld-memory-tweaks-{#MyAppVersion}-setup
Compression=lzma2
SolidCompression=yes
PrivilegesRequired=admin
ArchitecturesInstallIn64BitMode=x64

[Files]
Source: "out\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs
Source: "..\config\offsets.sample.json"; DestDir: "{app}\config"; DestName: "offsets.json"

[Icons]
Name: "{group}\{#MyAppName}"; Filename: "{app}\{#My