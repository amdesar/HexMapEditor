param([Parameter(Mandatory)][ValidateSet('baseline','candidate')][string]$Case,
      [Parameter(Mandatory)][string]$Fixture)
$ErrorActionPreference='Stop'
$root=Split-Path $PSScriptRoot
$work=(Resolve-Path (Join-Path $PSScriptRoot '_work')).Path
$run=[IO.Path]::GetFullPath((Join-Path $work $Fixture))
if (!$run.StartsWith($work.TrimEnd('\')+'\',[StringComparison]::OrdinalIgnoreCase)) {throw 'Expected a tests/_work fixture.'}
[IO.Directory]::CreateDirectory($run)|Out-Null
$source=$root
if($Case -eq 'baseline'){
    $source=Join-Path $run 'baseline'
    if(!(Test-Path -LiteralPath $source)){
        $archive=Join-Path $run 'baseline.zip'
        git -C $root archive --format=zip "--output=$archive" 1439078 Build.ps1 src assets/app/icon.ico third_party/PDFsharp
        if($LASTEXITCODE -ne 0){throw 'Could not archive 0.15.0.'}
        Add-Type -AssemblyName System.IO.Compression.FileSystem
        [IO.Compression.ZipFile]::ExtractToDirectory($archive,$source)
    }
}
$exe=Join-Path $run ('Startup-'+$Case+'.exe')
$map=Join-Path $run 'Powitanie.hexmap'
& (Join-Path $source 'Build.ps1') -Output $exe -TestSource (Join-Path $PSScriptRoot 'Patch0151StartupProfile.cs') -EntryPoint HexMapEditor.Tests.Patch0151StartupProfile
if(!(Test-Path -LiteralPath $map)){
    if($Case -ne 'baseline'){throw 'Measure the baseline first.'}
    & $exe seed $map
    if($LASTEXITCODE -ne 0){throw 'Could not prepare the 60x60 test map.'}
    Copy-Item -LiteralPath $map -Destination (Join-Path $run 'Druga.hexmap')
}
$log=Join-Path $run ($Case+'.csv')
'case,run,clickToReady,processToWelcome,notes,clickThroughReadAndQueue,shell,library,remainingConstruction,constructedToFirstPaint,firstPaint' | Set-Content -LiteralPath $log
foreach($kind in @('new','recent')){
    for($i=0;$i -lt 3;$i++){
        & $exe $kind $map | Tee-Object -FilePath $log -Append
        if($LASTEXITCODE -ne 0){throw "Profile failed: $kind $i."}
    }
}
$log
