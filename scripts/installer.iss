; ============================================================
; Prime Frota - Inno Setup Script
; Requer: Inno Setup 6+ (https://jrsoftware.org/isinfo.php)
; Uso: executar após publish-windows.ps1
; ============================================================

#define AppName      "Prime Frota"
#define AppVersion   "1.0.0"
#define AppPublisher "Prime Frota"
#define AppExeName   "Web.exe"
#define AppId        "{{A7B3C2D1-E4F5-4A6B-8C7D-9E0F1A2B3C4D}"
#define PublishDir   "..\Web\bin\Release\net10.0-windows10.0.19041.0\win-x64\publish"

[Setup]
AppId={#AppId}
AppName={#AppName}
AppVersion={#AppVersion}
AppPublisher={#AppPublisher}
AppPublisherURL=https://primefrota.com.br
AppSupportURL=https://primefrota.com.br
AppUpdatesURL=https://primefrota.com.br
DefaultDirName={autopf}\{#AppName}
DefaultGroupName={#AppName}
AllowNoIcons=yes
; Ícone do instalador (logo Prime Frota, multi-tamanho)
SetupIconFile=..\Web\Resources\AppIcon\appicon.ico
; Licença exibida no instalador (opcional)
; LicenseFile=..\docs\TERMS.txt
OutputDir=..\dist
OutputBaseFilename=PrimeFreota-Windows-Setup-{#AppVersion}
Compression=lzma2/ultra64
SolidCompression=yes
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
MinVersion=10.0.17763
WizardStyle=modern
WizardResizable=no
; Solicita elevação para gravar em ProgramFiles
PrivilegesRequired=admin

[Languages]
Name: "brazilianportuguese"; MessagesFile: "compiler:Languages\BrazilianPortuguese.isl"

[Tasks]
Name: "desktopicon";  Description: "Criar ícone na Área de Trabalho"; GroupDescription: "Ícones adicionais:"
Name: "startupicon";  Description: "Iniciar com o Windows";            GroupDescription: "Ícones adicionais:"; Flags: unchecked

[Files]
; Copia toda a pasta publish (self-contained, sem dependência de runtime)
Source: "{#PublishDir}\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{group}\{#AppName}";               Filename: "{app}\{#AppExeName}"
Name: "{group}\Desinstalar {#AppName}";   Filename: "{uninstallexe}"
Name: "{autodesktop}\{#AppName}";         Filename: "{app}\{#AppExeName}"; Tasks: desktopicon
Name: "{userstartup}\{#AppName}";         Filename: "{app}\{#AppExeName}"; Tasks: startupicon

[Run]
Filename: "{app}\{#AppExeName}"; \
    Description: "Iniciar {#AppName}"; \
    Flags: nowait postinstall skipifsilent

[UninstallDelete]
; Remove arquivos criados pelo app em AppData após desinstalar
Type: filesandordirs; Name: "{localappdata}\{#AppPublisher}"
