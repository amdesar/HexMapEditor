param(
    [Parameter(Mandatory)][string]$ApplicationExe,
    [Parameter(Mandatory)][string]$FlatMap,
    [Parameter(Mandatory)][string]$PointyMap,
    [Parameter(Mandatory)][string]$Work,
    [switch]$WriteComplexReference
)
$ErrorActionPreference = 'Stop'
$root = (Resolve-Path -LiteralPath (Join-Path $PSScriptRoot '_work')).Path.TrimEnd('\') + '\'
$workDir = [IO.Path]::GetFullPath($Work)
$app = (Resolve-Path -LiteralPath $ApplicationExe).Path
if (!$workDir.StartsWith($root, [StringComparison]::OrdinalIgnoreCase) -or
    !$app.StartsWith($root, [StringComparison]::OrdinalIgnoreCase) -or
    (Test-Path -LiteralPath $workDir)) {
    throw 'Use an isolated EXE and a new work directory under tests/_work.'
}
[IO.Directory]::CreateDirectory($workDir) | Out-Null
$appCopy = Join-Path $workDir 'HexMapEditor.exe'
Copy-Item -LiteralPath $app -Destination $appCopy
Copy-Item -LiteralPath (Join-Path (Split-Path $PSScriptRoot) 'packaging/portable.mode') -Destination (Join-Path $workDir 'deployment.mode')
$runner = Join-Path $workDir 'StabilizationE4.exe'
$compiler = Join-Path $env:WINDIR 'Microsoft.NET/Framework64/v4.0.30319/csc.exe'
& $compiler /nologo /target:exe /optimize+ "/out:$runner" "/reference:$appCopy" /reference:System.Web.Extensions.dll (Join-Path $PSScriptRoot 'StabilizationE4.cs')
if ($LASTEXITCODE -ne 0) { throw 'Reference test driver compilation failed.' }
$flat = (Resolve-Path -LiteralPath $FlatMap).Path
$pointy = (Resolve-Path -LiteralPath $PointyMap).Path
$case = if ($WriteComplexReference) { 'seed' } else { 'verify' }
& $runner $case $flat $pointy 2>&1 | Tee-Object -FilePath (Join-Path $workDir 'results.log')
if ($LASTEXITCODE -ne 0) { throw "Reference test failed. Preserved work directory: $workDir" }
