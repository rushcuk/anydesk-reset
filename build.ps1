param([string]$OutputPath = (Join-Path $PSScriptRoot 'AnyDeskReset.exe'))

$ErrorActionPreference = 'Stop'
$framework = Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319'
$compiler = Join-Path $framework 'csc.exe'
if (-not (Test-Path -LiteralPath $compiler)) {
    throw '.NET Framework 4 C# derleyicisi bulunamadı.'
}
$source = Join-Path $PSScriptRoot 'Program.cs'
$visualBasic = Join-Path $framework 'Microsoft.VisualBasic.dll'
& $compiler /nologo /target:winexe /platform:anycpu /optimize+ /codepage:65001 "/out:$OutputPath" "/reference:$visualBasic" $source
if ($LASTEXITCODE -ne 0) {
    throw "Derleme başarısız oldu (çıkış kodu $LASTEXITCODE)."
}
