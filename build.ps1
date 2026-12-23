param(
    [string]$GameDir = $(if ($env:GWYF_GAME_DIR) { $env:GWYF_GAME_DIR } else { Split-Path -Parent $PSScriptRoot }),
    [switch]$Test,
    [switch]$Install
)
$ErrorActionPreference = 'Stop'
$root = (Resolve-Path -LiteralPath $GameDir).Path
$managed = Join-Path $root 'Gamble With Your Friends_Data\Managed'
$core = Join-Path $root 'BepInEx\core'
$compiler = "$env:windir\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
foreach ($file in @($compiler,"$managed\Assembly-CSharp.dll","$core\BepInEx.dll","$core\0Harmony.dll")) {
    if (!(Test-Path -LiteralPath $file -PathType Leaf)) { throw "Missing $file. Check -GameDir, .NET Framework and BepInEx 5 x64." }
}
$out = Join-Path $PSScriptRoot 'artifacts'
New-Item -ItemType Directory -Path $out -Force | Out-Null
$plugin = Join-Path $out 'LuckyDial.dll'
$refs = foreach ($name in @('mscorlib','System','System.Core','netstandard','System.Runtime','UnityEngine','UnityEngine.CoreModule','UnityEngine.UI','UnityEngine.UIModule','UnityEngine.IMGUIModule','UnityEngine.TextRenderingModule','Unity.InputSystem','Mirror','Assembly-CSharp')) {
    "/reference:$managed\$name.dll"
}
$refs += @("/reference:$core\0Harmony.dll","/reference:$core\BepInEx.dll")
& $compiler /nologo /noconfig /nostdlib+ /target:library /optimize+ /codepage:65001 $refs "/out:$plugin" "$PSScriptRoot\src\Odds.cs" "$PSScriptRoot\src\PanelText.cs" "$PSScriptRoot\src\Plugin.cs"
if ($LASTEXITCODE -ne 0) { throw 'Plugin build failed' }
Write-Host "Built $plugin"
if ($Test -or $Install) {
    $runner = Join-Path $out 'Tests.exe'
    & $compiler /nologo /optimize+ /codepage:65001 /main:IntegrationTests "/r:$core\0Harmony.dll" "/r:$core\MonoMod.Utils.dll" "/r:$core\Mono.Cecil.dll" "/out:$runner" "$PSScriptRoot\tests\IntegrationTests.cs" "$PSScriptRoot\tests\LogicTests.cs" "$PSScriptRoot\src\Odds.cs" "$PSScriptRoot\src\PanelText.cs"
    if ($LASTEXITCODE -ne 0) { throw 'Test build failed' }
    & $runner $core $managed $out
    if ($LASTEXITCODE -ne 0) { throw 'Tests failed' }
}
if ($Install) {
    if (Get-Process -Name 'Gamble With Your Friends' -ErrorAction SilentlyContinue) {
        throw 'Close Gamble With Your Friends before installing.'
    }
    $destination = Join-Path $root 'BepInEx\plugins\LuckyDial'
    New-Item -ItemType Directory -Path $destination -Force | Out-Null
    $target = Join-Path $destination 'LuckyDial.dll'
    if (Test-Path -LiteralPath $target -PathType Leaf) {
        Copy-Item -LiteralPath $target -Destination "$out\LuckyDial.previous.bak" -Force
    }
    Copy-Item -LiteralPath $plugin -Destination $target -Force
    if ((Get-FileHash -LiteralPath $target).Hash -ne (Get-FileHash -LiteralPath $plugin).Hash) {
        throw 'Installed plugin checksum mismatch.'
    }
    Write-Host "Installed $target"
}
