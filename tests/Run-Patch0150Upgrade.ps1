param(
    [Parameter(Mandatory)][ValidateSet('prepare','install')][string]$Case,
    [string]$InnoCompiler,[string]$Candidate,[string]$Run
)
$ErrorActionPreference='Stop'
$repo=Split-Path $PSScriptRoot
$work=(Resolve-Path -LiteralPath (Join-Path $PSScriptRoot '_work')).Path.TrimEnd('\')+'\'
function Assert([bool]$ok,[string]$problem){if(-not $ok){throw $problem}}
function Snapshot($root){
    Get-ChildItem -LiteralPath @((Join-Path $root 'Program/Data'),(Join-Path $root 'Separate Library'),(Join-Path $root 'Original.hexmap')) -Recurse -File |
        Sort-Object FullName | ForEach-Object {"$($_.FullName) $((Get-FileHash -LiteralPath $_.FullName).Hash)"}
}
function Setup($file,$arguments,$log){
    $worker=Start-Process -FilePath $file -ArgumentList ('/VERYSILENT /SUPPRESSMSGBOXES /SP- /NORESTART /LOG="{0}" {1}' -f $log,$arguments) -WindowStyle Hidden -PassThru
    Assert ($worker.WaitForExit(45000) -and $worker.ExitCode -eq 0) "Setup nie powiódł się. Log $log"
}
if($Case -eq 'prepare'){
    $compiler=(Resolve-Path -LiteralPath $InnoCompiler).Path
    $next=(Resolve-Path -LiteralPath $Candidate).Path
    Assert ($next.StartsWith($work,[StringComparison]::OrdinalIgnoreCase) -and
        (Get-Item -LiteralPath $next).VersionInfo.FileVersion -eq '0.15.0.0') 'Wymagany kandydat 0.15.0 w tests/_work.'
    $id=[Guid]::NewGuid().ToString('N')
    $area=Join-Path $work "patch-0150-setup-$id"
    [IO.Directory]::CreateDirectory($area)|Out-Null
    $archive=Join-Path $area '0.13.6.zip'
    $old=Join-Path $area 'Archive'
    $replacement=Join-Path $area 'Update'
    $program=Join-Path $area 'Program'
    git -C $repo archive --format=zip "--output=$archive" 4d2b845 Build.ps1 src assets packaging HexMapEditor.exe LICENSE
    Assert ($LASTEXITCODE -eq 0) 'Brak archiwalnych źródeł 0.13.6.'
    Expand-Archive -LiteralPath $archive -DestinationPath $old
    $helper=Join-Path $old 'SetupStorageTool.exe'
    & (Join-Path $env:WINDIR 'Microsoft.NET/Framework64/v4.0.30319/csc.exe') /nologo /target:winexe "/out:$helper" (Join-Path $old 'packaging/SetupStorageTool.cs')
    Assert ($LASTEXITCODE -eq 0) 'Nie zbudowano pomocnika Setup 0.13.6.'
    & $compiler '/DVersion=0.13.6' "/DPayload=$(Join-Path $old 'HexMapEditor.exe')" "/DStorageTool=$helper" "/DFixture=$id" "/DFixtureLegacyId=$($id.Substring(0,12))" "/DFixtureInstallDir=$program" "/O$old" (Join-Path $old 'packaging/HexMapEditor.iss')
    Assert ($LASTEXITCODE -eq 0) 'Nie zbudowano izolowanego Setup 0.13.6.'
    & (Join-Path $old 'Build.ps1') -Output (Join-Path $area 'Writer.exe') -TestSource (Join-Path $PSScriptRoot 'Patch0140LegacyFixture.cs') -EntryPoint HexMapEditor.Tests.Patch0140LegacyFixture
    & (Join-Path $repo 'packaging/Build-Packages.ps1') -AppExe $next -InnoCompiler $compiler -Output $replacement -Fixture $id -FixtureInstallDir $program
    $area
    return
}

$area=(Resolve-Path -LiteralPath $Run).Path
Assert ($area.StartsWith($work,[StringComparison]::OrdinalIgnoreCase) -and (Split-Path $area -Leaf) -match '^patch-0150-setup-[a-f0-9]{32}$') 'Wymagany odizolowany katalog tej próby.'
$program=Join-Path $area 'Program'
$library=Join-Path $area 'Separate Library'
Assert (-not (Test-Path -LiteralPath $program)) 'Próba wymaga świeżego folderu programu.'
$map=Join-Path $area 'Original.hexmap'
Setup (Join-Path $area 'Archive/HexMapEditor-0.13.6-Setup.exe') ('/FixtureLibraryMode=custom /FixtureLibraryPath="{0}" /MERGETASKS="!hexmap,!desktop"' -f $library) (Join-Path $area '0.13.6.log')
Assert ((Get-Item -LiteralPath (Join-Path $program 'HexMapEditor.exe')).VersionInfo.FileVersion -eq '0.13.6.0') 'Brak kompilacji 0.13.6.'
& (Join-Path $area 'Writer.exe') $map $library
Assert ($LASTEXITCODE -eq 0) 'Writer 0.13.6 nie zapisał próbki.'
ConvertTo-Json -InputObject @($map) -Compress | Set-Content -LiteralPath (Join-Path $program 'Data/recent-projects.json') -Encoding utf8NoBOM
$before=@(Snapshot $area)
$before | Set-Content -LiteralPath (Join-Path $area 'snapshot.txt') -Encoding utf8NoBOM
Setup (Join-Path $area 'Update/HexMapEditor-0.15.0-Setup.exe') '' (Join-Path $area '0.15.0.log')
Assert (-not(Compare-Object $before @(Snapshot $area))) 'Zmieniły się dane przed pierwszym startem edytora.'
Assert ((Get-Item -LiteralPath (Join-Path $program 'HexMapEditor.exe')).VersionInfo.FileVersion -eq '0.15.0.0') 'Brak kompilacji 0.15.0.'
Assert ((Get-Content -LiteralPath (Join-Path $program 'deployment.mode') -Raw).Trim() -eq 'HexMapEditor-installed-user-v2') 'Zmienił się zakres instalacji.'
Assert ((Get-Content -LiteralPath (Join-Path $program 'library-location.txt') -Raw).Trim() -eq $library) 'Zmieniła się ścieżka Library.'
'Setup 0.13.6 -> 0.15.0 PASS'
