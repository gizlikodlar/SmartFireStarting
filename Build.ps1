param(
    [string]$GameDir = 'C:\Program Files (x86)\Steam\steamapps\common\TheLongDark',
    [string]$RuntimeDir = "$env:ProgramFiles\dotnet\shared\Microsoft.NETCore.App\6.0.36",
    [string]$Compiler
)

$ErrorActionPreference = 'Stop'
$interop = Join-Path $GameDir 'MelonLoader\Il2CppAssemblies'
$loader = Join-Path $GameDir 'MelonLoader\net6'
$refs = @(
    'System.Private.CoreLib.dll', 'System.Runtime.dll', 'System.Collections.dll',
    'System.Runtime.InteropServices.dll', 'System.Text.Json.dll', 'netstandard.dll'
) | ForEach-Object { Join-Path $RuntimeDir $_ }
$refs += @('MelonLoader.dll', 'Il2CppInterop.Runtime.dll', '0Harmony.dll') |
    ForEach-Object { Join-Path $loader $_ }
$refs += @('Assembly-CSharp.dll', 'Il2Cppmscorlib.dll', 'UnityEngine.CoreModule.dll', 'UnityEngine.IMGUIModule.dll', 'UnityEngine.TextRenderingModule.dll', 'Unity.Addressables.dll', 'Unity.ResourceManager.dll', 'Il2CppTLD.Addressables.dll') |
    ForEach-Object { Join-Path $interop $_ }

$refs += Join-Path $GameDir 'Mods\ModSettings.dll'

$output = Join-Path $PSScriptRoot 'dist'

New-Item -ItemType Directory -Force -Path $output | Out-Null
$referenceOptions = $refs | ForEach-Object { "/reference:$_" }
$source = @(Get-ChildItem -LiteralPath (Join-Path $PSScriptRoot 'src') -Filter '*.cs' | ForEach-Object FullName)
& dotnet $Compiler /nologo /noconfig /nostdlib+ /target:library /warnaserror+ "/out:$output\SmartFireStarting.dll" @referenceOptions @source
if ($LASTEXITCODE -ne 0) { throw "Compilation failed with exit code $LASTEXITCODE." }
Get-Item -LiteralPath "$output\SmartFireStarting.dll"

