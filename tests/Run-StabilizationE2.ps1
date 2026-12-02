param([Parameter(Mandatory)][ValidateSet('edits','ink')][string]$Case)
$ErrorActionPreference='Stop'
$root=Split-Path $PSScriptRoot
$run=Join-Path $PSScriptRoot ('_work/stabilizacja-0160-e2-'+$Case+'-'+[Guid]::NewGuid().ToString('N'))
[IO.Directory]::CreateDirectory($run)|Out-Null
Copy-Item -LiteralPath (Join-Path $root 'packaging/portable.mode') -Destination (Join-Path $run 'deployment.mode')
$exe=Join-Path $run 'StabilizationE2.exe'
& (Join-Path $root 'Build.ps1') -Output $exe -TestSource (Join-Path $PSScriptRoot 'StabilizationE2.cs') -EntryPoint HexMapEditor.Tests.StabilizationE2
& $exe $Case 2>&1 | Tee-Object -FilePath (Join-Path $run 'results.log')
if($LASTEXITCODE -ne 0){throw "E2 $Case failed. Preserved fixture: $run"}
$run
