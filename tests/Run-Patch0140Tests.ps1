param([Parameter(Mandatory)][ValidateSet('library','exports','compat','eraser','pointy-png','pointy-jpg','flat-png','flat-jpg')][string]$Case)
$ErrorActionPreference='Stop'
$root=Split-Path $PSScriptRoot
$run=Join-Path $PSScriptRoot ('_work/patch-0140-'+$Case+'-'+[Guid]::NewGuid().ToString('N'))
[IO.Directory]::CreateDirectory($run)|Out-Null
$exe=Join-Path $run 'Patch0140Tests.exe'
if ($Case -eq 'compat') {
    Add-Type -AssemblyName System.IO.Compression.FileSystem
    foreach ($pair in @(@('0.13.4','06e12c1'),@('0.13.5','14fb266'),@('0.13.6','4d2b845'),@('0.14.1','44b46cd'),@('0.15.0','1439078'))) {
        $fixture=Join-Path $run ('legacy-'+$pair[0])
        $archive=$fixture+'.zip'
        $paths=@('Build.ps1','src','assets/app/icon.ico')
        if($pair[0] -in @('0.14.1','0.15.0')){$paths+='third_party/PDFsharp'}
        git -C $root archive --format=zip "--output=$archive" $pair[1] @paths
        if ($LASTEXITCODE -ne 0) { throw "Nie można odczytać historycznego kompilatora $($pair[1])." }
        [IO.Compression.ZipFile]::ExtractToDirectory($archive,$fixture)
        $writer=Join-Path $fixture 'LegacyWriter.exe'
        & (Join-Path $fixture 'Build.ps1') -Output $writer -TestSource (Join-Path $PSScriptRoot 'Patch0140LegacyFixture.cs') -EntryPoint HexMapEditor.Tests.Patch0140LegacyFixture
        & $writer (Join-Path $fixture 'original.hexmap')
        if ($LASTEXITCODE -ne 0) { throw "Nie można przygotować mapy źródłowej $($pair[0])." }
    }
}
& (Join-Path $root 'Build.ps1') -Output $exe -TestSource (Join-Path $PSScriptRoot 'Patch0140Tests.cs') -EntryPoint HexMapEditor.Tests.Patch0140Tests
& $exe $Case | Tee-Object (Join-Path $run 'results.log')
if($LASTEXITCODE -ne 0){throw "FAIL $Case $run"}
$run
