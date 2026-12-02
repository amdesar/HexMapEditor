param([Parameter(Mandatory)][ValidateSet('drag','cost','clip','fixture','panel','documents','result','result-copy','ink')][string]$Case,
      [string]$Map,[string]$SourceRoot,[ValidateSet('near','wide')][string]$View,[switch]$SkipBoth)
$ErrorActionPreference='Stop'
$repo=Split-Path $PSScriptRoot
if(!$SourceRoot){$SourceRoot=$repo}
$work=(Resolve-Path -LiteralPath (Join-Path $PSScriptRoot '_work')).Path.TrimEnd('\')+'\'
$run=Join-Path $work ('patch-0150-'+$Case+'-'+[Guid]::NewGuid().ToString('N'))
[IO.Directory]::CreateDirectory($run)|Out-Null
Copy-Item -LiteralPath (Join-Path $repo 'packaging/portable.mode') -Destination (Join-Path $run 'deployment.mode')
$suite=if($Case -in @('drag','cost','clip','fixture')){'Patch0150DragProfile'}
       elseif($Case -eq 'panel'){'Patch0150PanelTests'}
       elseif($Case -eq 'ink'){'Patch0150InkTests'}else{'Patch0150Documents'}
$exe=Join-Path $run ($suite+'.exe')
& (Join-Path $SourceRoot 'Build.ps1') -Output $exe -TestSource (Join-Path $PSScriptRoot ($suite+'.cs')) -EntryPoint ('HexMapEditor.Tests.'+$suite)
$argument=$Case
if($Case -eq 'panel'){
    $argument=(Resolve-Path -LiteralPath $Map).Path
    if(-not $argument.StartsWith($work,[StringComparison]::OrdinalIgnoreCase)){throw 'Mapa panelu musi być próbką z tests/_work.'}
}
$runArguments=@($argument)
if($Case -eq 'drag' -and $View){
    $runArguments+=$View
    if($SkipBoth){$runArguments+='control'}
}
& $exe @runArguments 2>&1 | Tee-Object (Join-Path $run 'results.log')
if($LASTEXITCODE -ne 0){throw "FAIL $Case $run"}
$run
