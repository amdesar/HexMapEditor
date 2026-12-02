$ErrorActionPreference='Stop'
$root=Split-Path $PSScriptRoot
$work=Join-Path $PSScriptRoot '_work'
$run=Join-Path $work ('stabilizacja-0160-e1-model-'+[Guid]::NewGuid().ToString('N'))
[IO.Directory]::CreateDirectory($run)|Out-Null
Copy-Item -LiteralPath (Join-Path $root 'packaging/portable.mode') -Destination (Join-Path $run 'deployment.mode')
$exe=Join-Path $run 'StabilizationE1.exe'
& (Join-Path $root 'Build.ps1') -Output $exe -TestSource (Join-Path $PSScriptRoot 'StabilizationE1.cs') -EntryPoint HexMapEditor.Tests.StabilizationE1
& $exe 2>&1 | Tee-Object -FilePath (Join-Path $run 'results.log')
if($LASTEXITCODE -ne 0){throw "E1 failed. Preserved fixture: $run"}
$run
