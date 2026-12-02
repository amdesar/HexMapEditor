param([Parameter(Mandatory)][ValidateSet('mask','focus','reports')][string]$Case,
      [string]$Original)
$ErrorActionPreference='Stop'
$root=Split-Path $PSScriptRoot
$work=(Resolve-Path (Join-Path $PSScriptRoot '_work')).Path.TrimEnd('\')+'\'
$run=Join-Path $work ('patch-0151-'+$Case+'-'+[Guid]::NewGuid().ToString('N'))
[IO.Directory]::CreateDirectory($run)|Out-Null
$arguments=@($Case)
if($Case -eq 'reports'){
    $map=(Resolve-Path -LiteralPath $Original).Path
    if(!$map.StartsWith($work,[StringComparison]::OrdinalIgnoreCase)){throw 'Expected a tests/_work map.'}
    $arguments+=$map
}
$exe=Join-Path $run 'Patch0151Tests.exe'
& (Join-Path $root 'Build.ps1') -Output $exe -TestSource (Join-Path $PSScriptRoot 'Patch0151Tests.cs') -EntryPoint HexMapEditor.Tests.Patch0151Tests
& $exe @arguments | Tee-Object (Join-Path $run 'results.log')
if($LASTEXITCODE -ne 0){throw "FAIL $Case $run"}
$run
