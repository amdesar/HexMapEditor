param([Parameter(Mandatory)][ValidateSet('tools','resize','drop','report','archive','scales','60','200-pointy-png','200-pointy-jpg','200-flat-png','200-flat-jpg')][string]$Case)
$ErrorActionPreference='Stop'
$run=Join-Path $PSScriptRoot ('_work/patch-0141-'+$Case+'-'+[Guid]::NewGuid().ToString('N'))
[IO.Directory]::CreateDirectory($run)|Out-Null
$suite=if($Case -in @('tools','resize','drop','report','archive')){'Patch0141Tests'}else{'Patch0141RasterTests'}
$exe=Join-Path $run ($suite+'.exe')
& (Join-Path (Split-Path $PSScriptRoot) 'Build.ps1') -Output $exe -TestSource (Join-Path $PSScriptRoot ($suite+'.cs')) -EntryPoint ('HexMapEditor.Tests.'+$suite)
& $exe $Case | Tee-Object (Join-Path $run 'results.log')
if($LASTEXITCODE -ne 0){throw "FAIL $Case $run"}
$run
