# ============================================================
# publish-windows.ps1  —  Gera o instalador Windows do Prime Frota
# ============================================================
# PRÉ-REQUISITOS:
#   1. .NET 10 SDK instalado
#   2. Inno Setup 6+ instalado  (https://jrsoftware.org/isinfo.php)
#      Por padrão em: C:\Program Files (x86)\Inno Setup 6\ISCC.exe
#
# USO:
#   cd d:\desenvolvimento\Frota\scripts
#   .\publish-windows.ps1
#
# SAÍDA:
#   dist\PrimeFreota-Windows-Setup-1.0.0.zip   ← instalador compactado
#   Web.Browser\wwwroot\downloads\PrimeFreota-Windows-Setup-1.0.0.zip  ← cópia para o site
# ============================================================

Set-StrictMode -Version Latest
$ErrorActionPreference = "Stop"

$root       = Split-Path $PSScriptRoot -Parent
$webProj    = Join-Path $root "Web\Web.csproj"
$issFile    = Join-Path $root "scripts\installer.iss"
$distDir    = Join-Path $root "dist"
$dlDir      = Join-Path $root "Web.Browser\wwwroot\downloads"
$iscc       = "C:\Program Files (x86)\Inno Setup 6\ISCC.exe"
$sourcePng  = Join-Path $root "Web\wwwroot\icon-primefrota.png"    # logo Prime Frota (fallback)
$sourceIco  = Join-Path $root "Web\Resources\AppIcon\appicon.ico"  # ICO pronto (prioridade)
# Se o ICO já existe, usa direto; caso contrário será gerado do PNG em dist\
$goodIco    = if (Test-Path $sourceIco) { $sourceIco } else { Join-Path $root "dist\appicon-primefrota.ico" }

# ── Função: injeta ícone no EXE via Win32 API ─────────────────
# Necessário porque Web.exe é o AppHost nativo do .NET —
# <ApplicationIcon> no .csproj só afeta o Web.dll gerenciado.
function Set-ExeIcon {
    param([string]$ExePath, [string]$IcoPath)

    Add-Type -TypeDefinition @"
using System;
using System.Runtime.InteropServices;
public static class WinResUpdate {
    [DllImport("kernel32.dll", SetLastError=true, CharSet=CharSet.Unicode)]
    public static extern IntPtr BeginUpdateResource(string pFileName, bool bDeleteExistingResources);
    [DllImport("kernel32.dll", SetLastError=true)]
    public static extern bool UpdateResource(IntPtr hUpdate, IntPtr lpType, IntPtr lpName, ushort wLanguage, byte[] lpData, uint cb);
    [DllImport("kernel32.dll", SetLastError=true)]
    public static extern bool EndUpdateResource(IntPtr hUpdate, bool fDiscard);
    public static readonly IntPtr RT_ICON       = new IntPtr(3);
    public static readonly IntPtr RT_GROUP_ICON = new IntPtr(14);
}
"@ -ErrorAction SilentlyContinue

    $ico = [System.IO.File]::ReadAllBytes($IcoPath)
    $br  = [System.IO.BinaryReader]::new([System.IO.MemoryStream]::new($ico, $false))
    $br.ReadUInt16() | Out-Null  # reserved
    $br.ReadUInt16() | Out-Null  # type
    $count = $br.ReadUInt16()

    $entries = for ($i = 0; $i -lt $count; $i++) {
        [PSCustomObject]@{
            W=  $br.ReadByte(); H=  $br.ReadByte()
            CC= $br.ReadByte(); Res=$br.ReadByte()
            Pl= $br.ReadUInt16(); Bc=$br.ReadUInt16()
            Sz= $br.ReadUInt32(); Off=$br.ReadUInt32()
        }
    }
    $br.Dispose()

    # Monta estrutura GRPICONDIR para RT_GROUP_ICON
    $gms = [System.IO.MemoryStream]::new()
    $gbw = [System.IO.BinaryWriter]::new($gms)
    $gbw.Write([uint16]0); $gbw.Write([uint16]1); $gbw.Write([uint16]$count)
    $id = 1
    foreach ($e in $entries) {
        $gbw.Write([byte]$e.W);  $gbw.Write([byte]$e.H)
        $gbw.Write([byte]$e.CC); $gbw.Write([byte]$e.Res)
        $gbw.Write([uint16]$e.Pl); $gbw.Write([uint16]$e.Bc)
        $gbw.Write([uint32]$e.Sz); $gbw.Write([uint16]$id++)
    }
    $gbw.Flush(); $groupData = $gms.ToArray(); $gbw.Dispose()

    # Abre o EXE para atualização de recursos Win32
    $hUpdate = [WinResUpdate]::BeginUpdateResource($ExePath, $false)
    if ($hUpdate -eq [IntPtr]::Zero) {
        throw "BeginUpdateResource falhou (err=$([Runtime.InteropServices.Marshal]::GetLastWin32Error())) em: $ExePath"
    }

    $ok = $true; $id = 1
    foreach ($e in $entries) {
        $data = [byte[]]::new($e.Sz)
        [Array]::Copy($ico, [int]$e.Off, $data, 0, [int]$e.Sz)
        if (-not [WinResUpdate]::UpdateResource($hUpdate, [WinResUpdate]::RT_ICON, [IntPtr]$id, 0x0409, $data, [uint32]$data.Length)) {
            $ok = $false; break
        }
        $id++
    }
    if ($ok) {
        $ok = [WinResUpdate]::UpdateResource($hUpdate, [WinResUpdate]::RT_GROUP_ICON, [IntPtr]1, 0x0409, $groupData, [uint32]$groupData.Length)
    }
    [WinResUpdate]::EndUpdateResource($hUpdate, (-not $ok)) | Out-Null
    if (-not $ok) { throw "UpdateResource falhou em: $ExePath" }
    Write-Host "  Ícone injetado: $(Split-Path $ExePath -Leaf)" -ForegroundColor Green
}

# ── 1. Verificações + geração do ICO ─────────────────────────
Write-Host "`n[1/4] Verificando pré-requisitos e gerando ICO..." -ForegroundColor Cyan

if (-not (Test-Path $webProj)) { throw "Projeto não encontrado: $webProj" }
if (-not (Test-Path $iscc))   { throw "Inno Setup não encontrado em: $iscc`n      Instale em https://jrsoftware.org/isinfo.php" }

New-Item -ItemType Directory -Force -Path $distDir | Out-Null

if (Test-Path $sourceIco) {
    Write-Host "  Usando ICO: Web\Resources\AppIcon\appicon.ico ($([math]::Round((Get-Item $goodIco).Length/1KB,0)) KB)." -ForegroundColor Green
} else {
    # Fallback: gera ICO multi-tamanho a partir do logo PNG
    if (-not (Test-Path $sourcePng)) { throw "Logo não encontrado: $sourcePng`n      Coloque o ICO em Web\Resources\AppIcon\appicon.ico ou o PNG em Web\wwwroot\icon-primefrota.png" }
    Add-Type -AssemblyName System.Drawing
    $src   = [System.Drawing.Image]::FromFile($sourcePng)
    $sizes = @(16, 32, 48, 64, 128, 256)
    $entries = @()
    foreach ($s in $sizes) {
        $bmp = New-Object System.Drawing.Bitmap($s, $s)
        $g   = [System.Drawing.Graphics]::FromImage($bmp)
        $g.InterpolationMode = [System.Drawing.Drawing2D.InterpolationMode]::HighQualityBicubic
        $g.SmoothingMode     = [System.Drawing.Drawing2D.SmoothingMode]::AntiAlias
        $g.DrawImage($src, 0, 0, $s, $s)
        $g.Dispose()

        $andRowBytes = [math]::Ceiling($s / 32) * 4
        $ms2 = New-Object System.IO.MemoryStream
        $bw2 = New-Object System.IO.BinaryWriter($ms2)
        $bw2.Write([uint32]40)
        $bw2.Write([int32]$s)
        $bw2.Write([int32]($s * 2))
        $bw2.Write([uint16]1)
        $bw2.Write([uint16]32)
        $bw2.Write([uint32]0)
        $bw2.Write([uint32]($s * $s * 4))
        $bw2.Write([int32]0); $bw2.Write([int32]0)
        $bw2.Write([uint32]0); $bw2.Write([uint32]0)
        for ($row = $s - 1; $row -ge 0; $row--) {
            for ($col = 0; $col -lt $s; $col++) {
                $px = $bmp.GetPixel($col, $row)
                $bw2.Write([byte]$px.B); $bw2.Write([byte]$px.G)
                $bw2.Write([byte]$px.R); $bw2.Write([byte]$px.A)
            }
        }
        $bw2.Write([byte[]](New-Object byte[] ($andRowBytes * $s)))
        $bmp.Dispose(); $bw2.Flush()
        $entries += ,$ms2.ToArray(); $bw2.Dispose()
    }
    $src.Dispose()

    $icoMs = New-Object System.IO.MemoryStream
    $icoBw = New-Object System.IO.BinaryWriter($icoMs)
    $icoBw.Write([uint16]0); $icoBw.Write([uint16]1); $icoBw.Write([uint16]$sizes.Count)
    $offset = [uint32](6 + $sizes.Count * 16)
    for ($i = 0; $i -lt $sizes.Count; $i++) {
        $w = if ($sizes[$i] -eq 256) { 0 } else { $sizes[$i] }
        $icoBw.Write([byte]$w); $icoBw.Write([byte]$w)
        $icoBw.Write([byte]0);  $icoBw.Write([byte]0)
        $icoBw.Write([uint16]1); $icoBw.Write([uint16]32)
        $icoBw.Write([uint32]$entries[$i].Length)
        $icoBw.Write([uint32]$offset)
        $offset += [uint32]$entries[$i].Length
    }
    foreach ($e in $entries) { $icoBw.Write($e) }
    $icoBw.Flush()
    [System.IO.File]::WriteAllBytes($goodIco, $icoMs.ToArray())
    Write-Host "  ICO gerado do PNG: $([math]::Round($icoMs.Length/1KB,0)) KB ($($sizes.Count) tamanhos)" -ForegroundColor Green
    $icoBw.Dispose()
}

# ── 2. dotnet publish ────────────────────────────────────────
Write-Host "`n[2/4] Publicando aplicação (self-contained, win-x64)..." -ForegroundColor Cyan

# Restore em duas etapas para evitar que -p:TargetFrameworks se propague para as dependências
# e corrumpa os project.assets.json de Domain/Application/Web.Shared (que targetam net10.0).
#
# Passo A: restaura as dependências com seus TFMs naturais (sem Android envolvido)
$depProjects = @(
    (Join-Path $root "Domain\Domain.csproj"),
    (Join-Path $root "Application\Application.csproj"),
    (Join-Path $root "Web.Shared\Web.Shared.csproj")
)
foreach ($dep in $depProjects) {
    & dotnet restore $dep --nologo
    if ($LASTEXITCODE -ne 0) { throw "dotnet restore $(Split-Path $dep -Leaf) falhou (exit $LASTEXITCODE)" }
}

# Passo B: restaura somente o Web.csproj para Windows, sem reprocessar as dependências
& dotnet restore $webProj `
    -p:TargetFrameworks=net10.0-windows10.0.19041.0 `
    -r win-x64 `
    --no-dependencies `
    --nologo
if ($LASTEXITCODE -ne 0) { throw "dotnet restore Web falhou (exit $LASTEXITCODE)" }

$publishArgs = @(
    "publish", $webProj,
    "-f", "net10.0-windows10.0.19041.0",
    "-c", "Release",
    "-r", "win-x64",
    "--self-contained", "true",
    "--no-restore",
    "-p:PublishSingleFile=false",
    "-p:PublishReadyToRun=false",
    "-p:WindowsPackageType=None",
    "-p:DebugType=None",
    "-p:DebugSymbols=false",
    "--nologo"
)

& dotnet @publishArgs
if ($LASTEXITCODE -ne 0) { throw "dotnet publish falhou (exit $LASTEXITCODE)" }

Write-Host "  Publish concluído." -ForegroundColor Green

# Injeta ícone diretamente no Web.exe (AppHost nativo — não é afetado por <ApplicationIcon>)
# e sobrescreve o appicon.ico do MAUI (1210 bytes, inválido) com o nosso ICO correto
$publishDir   = Join-Path $root "Web\bin\Release\net10.0-windows10.0.19041.0\win-x64\publish"
$publishedExe = Join-Path $publishDir "Web.exe"
$publishedIco = Join-Path $publishDir "appicon.ico"

Copy-Item $goodIco -Destination $publishedIco -Force
Write-Host "  appicon.ico corrigido ($([math]::Round((Get-Item $goodIco).Length/1KB,0)) KB)." -ForegroundColor Green

if (Test-Path $publishedExe) {
    Set-ExeIcon -ExePath $publishedExe -IcoPath $goodIco
} else {
    Write-Warning "Web.exe não encontrado em: $publishedExe"
}

# ── 3. Inno Setup ────────────────────────────────────────────
Write-Host "`n[3/4] Gerando instalador com Inno Setup..." -ForegroundColor Cyan

New-Item -ItemType Directory -Force -Path $distDir | Out-Null
& $iscc $issFile
if ($LASTEXITCODE -ne 0) { throw "Inno Setup falhou (exit $LASTEXITCODE)" }

# O ícone do instalador já é definido pelo SetupIconFile no .iss — não modificar o EXE do Inno Setup
# pois a injeção de recursos Win32 corrompe os checksums internos do pacote gerado.
$setupExe = Get-ChildItem $distDir -Filter "PrimeFreota-Windows-Setup-*.exe" |
            Sort-Object LastWriteTime -Descending | Select-Object -First 1

Write-Host "  Instalador gerado em: $distDir" -ForegroundColor Green

# ── 4. Compacta e copia para wwwroot do site ─────────────────
Write-Host "`n[4/4] Compactando e copiando para wwwroot do site..." -ForegroundColor Cyan

New-Item -ItemType Directory -Force -Path $dlDir | Out-Null

if (-not $setupExe) { throw "Arquivo de instalação não encontrado em $distDir" }

$zipName = [System.IO.Path]::GetFileNameWithoutExtension($setupExe.Name) + ".zip"
$zipPath = Join-Path $distDir $zipName
$zipDest = Join-Path $dlDir  $zipName

if (Test-Path $zipPath) { Remove-Item $zipPath -Force }
Compress-Archive -Path $setupExe.FullName -DestinationPath $zipPath -CompressionLevel Optimal

Copy-Item $zipPath -Destination $zipDest -Force
Write-Host "  Copiado: $zipName → $dlDir" -ForegroundColor Green

# ── Resumo ───────────────────────────────────────────────────
$zipSize = [math]::Round((Get-Item $zipDest).Length / 1MB, 1)
Write-Host "`n✅ Concluído!" -ForegroundColor Green
Write-Host "   Instalador : $($setupExe.FullName)"
Write-Host "   Zip        : $zipDest  ($zipSize MB)"
Write-Host ""
Write-Host "   ⚠  Lembre de fazer deploy do Web.Browser após a cópia."
Write-Host ""
