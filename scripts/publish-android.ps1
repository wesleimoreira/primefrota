# ============================================================
# publish-android.ps1  —  Gera o APK Android do Prime Frota
# ============================================================
# PRÉ-REQUISITOS:
#   1. .NET 10 SDK instalado
#   2. Android SDK instalado (via Visual Studio ou Android Studio)
#      Carga "Mobile development with .NET" no Visual Studio
#
# USO:
#   cd d:\desenvolvimento\Frota\scripts
#   .\publish-android.ps1
#
# SAÍDA:
#   dist\PrimeFrota-Android-1.0.0.apk              ← APK na pasta dist
#   Web.Browser\wwwroot\downloads\PrimeFrota-Android-1.0.0.apk  ← cópia para o site
# ============================================================

Set-StrictMode -Version Latest
$ErrorActionPreference = "Stop"

$version    = "1.0.0"
$apkName    = "PrimeFrota-Android-$version.apk"
$root       = Split-Path $PSScriptRoot -Parent
$webProj    = Join-Path $root "Web\Web.csproj"
$distDir    = Join-Path $root "dist"
$dlDir      = Join-Path $root "Web.Browser\wwwroot\downloads"

# ── 1. Verificações ──────────────────────────────────────────
Write-Host "`n[1/3] Verificando pré-requisitos..." -ForegroundColor Cyan

if (-not (Test-Path $webProj)) {
    throw "Projeto não encontrado: $webProj"
}

# Localiza o Android SDK automaticamente (Visual Studio ou Android Studio)
$androidSdkPaths = @(
    $env:ANDROID_HOME,
    $env:ANDROID_SDK_ROOT,
    "$env:LOCALAPPDATA\Android\Sdk",
    "$env:ProgramFiles\Android\android-sdk",
    "$env:ProgramFiles(x86)\Android\android-sdk"
) | Where-Object { $_ -and (Test-Path $_) } | Select-Object -First 1

if (-not $androidSdkPaths) {
    throw "Android SDK não encontrado.`nInstale via Visual Studio (carga 'Mobile development with .NET') ou defina ANDROID_HOME."
}
Write-Host "  Android SDK: $androidSdkPaths" -ForegroundColor Green

# Verifica workload Android
$workloads = & dotnet workload list 2>&1
if ($workloads -notmatch "android") {
    Write-Host "  ⚠  Workload Android não encontrado. Instalando..." -ForegroundColor Yellow
    & dotnet workload install android --skip-sign-check
    if ($LASTEXITCODE -ne 0) { throw "Falha ao instalar workload Android." }
}
Write-Host "  Pré-requisitos OK." -ForegroundColor Green

# ── 2. Restore ───────────────────────────────────────────────
Write-Host "`n[2/3] Compilando APK Android (Release)..." -ForegroundColor Cyan

New-Item -ItemType Directory -Force -Path $distDir | Out-Null

# Restaura dependências compartilhadas
$depProjects = @(
    (Join-Path $root "Domain\Domain.csproj"),
    (Join-Path $root "Application\Application.csproj"),
    (Join-Path $root "Web.Shared\Web.Shared.csproj")
)
foreach ($dep in $depProjects) {
    Write-Host "  Restaurando $(Split-Path $dep -Leaf)..." -ForegroundColor Gray
    & dotnet restore $dep --nologo
    if ($LASTEXITCODE -ne 0) { throw "dotnet restore $(Split-Path $dep -Leaf) falhou" }
}

& dotnet restore $webProj `
    -p:TargetFrameworks=net10.0-android `
    --no-dependencies `
    --nologo
if ($LASTEXITCODE -ne 0) { throw "dotnet restore Web (Android) falhou" }

# ── 3. Publish Release ───────────────────────────────────────
# IMPORTANTE: Sempre Release — Debug usa URL do emulador (10.0.2.2) e não funciona
# em dispositivo real. AndroidKeyStore=false gera APK auto-assinado (debug keystore).
$publishArgs = @(
    "publish", $webProj,
    "-f", "net10.0-android",
    "-c", "Release",
    "--no-restore",
    "-p:AndroidSdkDirectory=$androidSdkPaths",
    "-p:AndroidKeyStore=false",
    "-p:AndroidPackageFormat=apk",
    "-p:AndroidEnableProfiledAot=false",
    "--nologo"
)

& dotnet @publishArgs
if ($LASTEXITCODE -ne 0) { throw "dotnet publish Android falhou (exit $LASTEXITCODE).`nVerifique os erros acima." }

# Localiza o APK gerado
$apkSource = Get-ChildItem (Join-Path $root "Web\bin\Release\net10.0-android") `
    -Filter "*.apk" -Recurse |
    Sort-Object LastWriteTime -Descending | Select-Object -First 1

if (-not $apkSource) {
    throw "APK não encontrado em Web\bin\Release\net10.0-android após o build."
}

Write-Host "  APK gerado: $($apkSource.FullName)" -ForegroundColor Green

# ── 4. Copia para dist e wwwroot ─────────────────────────────
Write-Host "`n[3/3] Copiando APK..." -ForegroundColor Cyan

New-Item -ItemType Directory -Force -Path $dlDir | Out-Null

$distDest = Join-Path $distDir $apkName
$siteDest = Join-Path $dlDir  $apkName

Copy-Item $apkSource.FullName -Destination $distDest -Force
Copy-Item $apkSource.FullName -Destination $siteDest -Force

$apkSize = [math]::Round((Get-Item $siteDest).Length / 1MB, 1)

# ── Resumo ───────────────────────────────────────────────────
Write-Host ""
Write-Host "✅ Concluído!" -ForegroundColor Green
Write-Host "   APK    : $distDest"
Write-Host "   Site   : $siteDest  ($apkSize MB)"
Write-Host "   Versão : $version"
Write-Host ""
Write-Host "   ⚠  Lembre de fazer deploy do Web.Browser após a cópia."
Write-Host "   ⚠  No Android: Configurações → Segurança → Instalar apps desconhecidos"
Write-Host ""
