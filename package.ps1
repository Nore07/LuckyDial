param([string]$GameDir)
$ErrorActionPreference = 'Stop'
& "$PSScriptRoot\build.ps1" @PSBoundParameters -Test

# Use an explicit allowlist. Never include the game's Managed folder or player settings.
Add-Type -AssemblyName System.IO.Compression
Add-Type -AssemblyName System.IO.Compression.FileSystem
$out = Join-Path $PSScriptRoot 'artifacts'
$zipPath = Join-Path $out 'LuckyDial-win-x64.zip'
$tempPath = Join-Path $out ([guid]::NewGuid().ToString() + '.zip')
$files = [ordered]@{
    'BepInEx/plugins/LuckyDial/LuckyDial.dll' = Join-Path $out 'LuckyDial.dll'
    'LuckyDial-README.txt' = Join-Path $PSScriptRoot 'packaging\LuckyDial-README.txt'
}
$zip = [IO.Compression.ZipFile]::Open($tempPath, [IO.Compression.ZipArchiveMode]::Create)
try {
    foreach ($pair in $files.GetEnumerator()) {
        [IO.Compression.ZipFileExtensions]::CreateEntryFromFile($zip, $pair.Value, $pair.Key) | Out-Null
    }
} finally { $zip.Dispose() }

$zip = [IO.Compression.ZipFile]::OpenRead($tempPath)
try {
    if ($zip.Entries.Count -ne $files.Count) { throw 'Unexpected file count' }
    foreach ($pair in $files.GetEnumerator()) {
        $stream = $zip.GetEntry($pair.Key).Open()
        try {
            if ((Get-FileHash -InputStream $stream).Hash -ne (Get-FileHash -LiteralPath $pair.Value).Hash) {
                throw "Archive verification failed for $($pair.Key)"
            }
        } finally { $stream.Dispose() }
    }
} finally { $zip.Dispose() }
Move-Item -LiteralPath $tempPath -Destination $zipPath -Force
Get-FileHash -LiteralPath $zipPath -Algorithm SHA256
