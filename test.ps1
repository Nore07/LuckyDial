param(
    [Parameter(ParameterSetName='Full')][string]$GameDir,
    [Parameter(ParameterSetName='Logic', Mandatory=$true)][switch]$LogicOnly
)
$ErrorActionPreference = 'Stop'
if ($LogicOnly) {
    $compiler = "$env:windir\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
    $out = Join-Path $PSScriptRoot 'artifacts'
    New-Item -ItemType Directory -Path $out -Force | Out-Null
    $runner = Join-Path $out 'LogicTests.exe'
    & $compiler /nologo /optimize+ /codepage:65001 "/out:$runner" "$PSScriptRoot\tests\LogicTests.cs" "$PSScriptRoot\src\Odds.cs" "$PSScriptRoot\src\PanelText.cs"
    if ($LASTEXITCODE -ne 0) { throw 'Logic test build failed' }
    & $runner
    if ($LASTEXITCODE -ne 0) { throw 'Logic tests failed' }
} else {
    & "$PSScriptRoot\build.ps1" @PSBoundParameters -Test
}
