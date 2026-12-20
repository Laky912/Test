param(
    [Parameter(Mandatory = $true)]
    [string]$GameDir
)

$ErrorActionPreference = "Stop"
$GameDir = (Resolve-Path $GameDir).Path

$required = @(
    "Silksong.exe",
    "BepInEx\core\BepInEx.dll",
    "Silksong_Data\Managed\UnityEngine.CoreModule.dll",
    "Silksong_Data\Managed\UnityEngine.IMGUIModule.dll",
    "Silksong_Data\Managed\UnityEngine.InputLegacyModule.dll"
)

foreach ($file in $required) {
    $fullPath = Join-Path $GameDir $file
    if (-not (Test-Path $fullPath)) {
        throw "No encuentro: $fullPath"
    }
}

dotnet build (Join-Path $PSScriptRoot "SilksongUltimate.csproj") -c Release "-p:GameDir=$GameDir"

if ($LASTEXITCODE -ne 0) {
    throw "La compilación falló. Revisa los errores anteriores."
}

Write-Host ""
Write-Host "Compilación terminada."
Write-Host "DLL: $PSScriptRoot\bin\Release\netstandard2.1\SilksongUltimate.dll"
