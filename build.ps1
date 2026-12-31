param(
    [string]$OutPath = (Join-Path $PSScriptRoot 'CleanDesk.exe')
)

$ErrorActionPreference = 'Stop'
$csc = 'C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe'
if (-not (Test-Path $csc)) {
    throw "Cannot find .NET 4.x C# compiler at $csc"
}

$src = Join-Path $PSScriptRoot 'CleanDesk.cs'
$outDir = Split-Path -Parent $OutPath
if ($outDir -and -not (Test-Path $outDir)) {
    New-Item -ItemType Directory -Path $outDir -Force | Out-Null
}

& $csc /nologo /target:winexe /platform:x64 /optimize+ /codepage:65001 /utf8output `
    "/out:$OutPath" `
    /r:System.dll `
    /r:System.Drawing.dll `
    /r:System.Windows.Forms.dll `
    $src

if ($LASTEXITCODE -ne 0) {
    throw "Build failed with exit code $LASTEXITCODE"
}

$fi = Get-Item $OutPath
Write-Host "Built: $($fi.FullName) ($($fi.Length) bytes)"
