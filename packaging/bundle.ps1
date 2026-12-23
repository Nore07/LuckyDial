# Build a full ZIP from the plugin ZIP without recompiling or touching the game.
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.IO.Compression.FileSystem
$out = Join-Path (Split-Path -Parent $PSScriptRoot) 'artifacts'
$pluginZip = Join-Path $out 'LuckyDial-win-x64.zip'
$fullZip = Join-Path $out 'LuckyDial-Full-win-x64.zip'
$plugin = 'BepInEx/plugins/LuckyDial/LuckyDial.dll'
if (!(Test-Path -LiteralPath $pluginZip -PathType Leaf)) { throw 'Run package.ps1 first.' }

# Pin the upstream distribution, notices and corresponding Doorstop source.
# No files are copied from an installed loader, config directory or game.
$raw = 'https://raw.githubusercontent.com'
$inputs = @(
    @('BepInEx.zip', '6C57A714A892EFB4E9E1FEF63D608A3391F30EC984031C465404E4EE381A0755',
      'https://github.com/BepInEx/BepInEx/releases/download/v5.4.23.6/BepInEx_win_x64_5.4.23.6.zip'),
    @('BepInEx.txt', 'E6E534EF6F4347B6449407EE046A3D09CB0174C6F688C996AD0BED94B74B3933',
      "$raw/BepInEx/BepInEx/v5.4.23.6/LICENSE"),
    @('BepInEx.Harmony.txt', 'FEB87A2E0C305DE3464CC44077DA5393C52D8CA6362D37427157D04EC6F4510D',
      "$raw/BepInEx/BepInEx.Harmony/d4cdcb4cdeac14a0b77012165f5f5a9f5032a9fa/LICENSE"),
    @('Harmony.txt', 'A5883D0C45EB7E176D3D1631220E7F96E958E37064773D40245AE6DB560BBD6D',
      "$raw/pardeike/Harmony/v2.0.0/LICENSE"),
    @('HarmonyX.txt', '7E54AB4766EF78637A05FB3454663A66DE6BB960DBD4C7088890ED76B0844F36',
      "$raw/BepInEx/HarmonyX/v2.9.0/LICENSE"),
    @('Mono.Cecil.txt', '13D58ECBED676511C0C4C4009BFF107025E50007FF5E7901DC562700EC62509E',
      "$raw/jbevain/cecil/0.10.4/LICENSE.txt"),
    @('MonoMod.txt', '0B64833222E3C6A426AD29362D26334619FE02EAF2B89EA9C37805521896C920',
      "$raw/MonoMod/MonoMod/v22.01.29.01/LICENSE"),
    @('UnityDoorstop.txt', '20C17D8B8C48A600800DFD14F95D5CB9FF47066A9641DDEAB48DC54AEC96E331',
      "$raw/NeighTools/UnityDoorstop/v4.6.0/LICENSE"),
    @('UnityDoorstop-4.6.0-source.zip', '95A3D62F5CB2FC792F1DFC61E6B09F78E685E0966401E6F9E6FA58540249E0EA',
      'https://codeload.github.com/NeighTools/UnityDoorstop/zip/refs/tags/v4.6.0')
)

$temp = Join-Path $out ([guid]::NewGuid().ToString())
$stage = Join-Path $temp 'stage'
$licenses = Join-Path $stage 'LuckyDial-Licenses'
$archive = Join-Path $temp 'full.zip'
New-Item -ItemType Directory -Path $licenses | Out-Null
try {
    foreach ($item in $inputs) {
        $name, $hash, $url = $item
        $file = Join-Path $temp $name
        Invoke-WebRequest -Uri $url -OutFile $file -UseBasicParsing -TimeoutSec 60
        if ((Get-FileHash -LiteralPath $file).Hash -ne $hash) { throw "Checksum mismatch for $name" }
        if ($name -eq 'BepInEx.zip') {
            [IO.Compression.ZipFile]::ExtractToDirectory($file, $stage)
            Move-Item -LiteralPath (Join-Path $stage 'changelog.txt') -Destination (Join-Path $licenses 'BepInEx-changelog.txt')
        } else {
            Move-Item -LiteralPath $file -Destination $licenses
        }
    }
    $dll = Join-Path $stage $plugin
    New-Item -ItemType Directory -Path (Split-Path -Parent $dll) | Out-Null
    $zip = [IO.Compression.ZipFile]::OpenRead($pluginZip)
    try {
        [IO.Compression.ZipFileExtensions]::ExtractToFile($zip.GetEntry($plugin), $dll)
    } finally { $zip.Dispose() }
    Copy-Item -LiteralPath (Join-Path $PSScriptRoot 'Full-README.txt') -Destination (Join-Path $stage 'LuckyDial-README.txt')

    [IO.Compression.ZipFile]::CreateFromDirectory($stage, $archive)
    $check = Join-Path $temp 'check'
    [IO.Compression.ZipFile]::ExtractToDirectory($archive, $check)
    foreach ($file in Get-ChildItem -LiteralPath $stage -Force -Recurse -File) {
        $path = $file.FullName.Substring($stage.Length + 1)
        if ((Get-FileHash -LiteralPath (Join-Path $check $path)).Hash -ne (Get-FileHash -LiteralPath $file.FullName).Hash) {
            throw "Archive verification failed for $path"
        }
    }
    Move-Item -LiteralPath $archive -Destination $fullZip -Force
    Get-FileHash -LiteralPath $fullZip
} finally {
    if ((Split-Path -Parent (Resolve-Path -LiteralPath $temp).Path) -eq $out) {
        Remove-Item -LiteralPath $temp -Recurse -Force
    }
}
