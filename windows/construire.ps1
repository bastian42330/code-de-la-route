# Fabrique CodeDeLaRoute.exe avec le compilateur C# fourni avec Windows.
$ErrorActionPreference = 'Stop'
$racine = Split-Path $PSScriptRoot
$gz = Join-Path ([IO.Path]::GetTempPath()) 'code-route-app.gz'
$entree = [IO.File]::OpenRead("$racine\code-de-la-route.html")
$sortie = New-Object IO.Compression.GZipStream([IO.File]::Create($gz), [IO.Compression.CompressionLevel]::Optimal)
$entree.CopyTo($sortie); $sortie.Dispose(); $entree.Dispose()
& "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /codepage:65001 /target:winexe /optimize `
    "/out:$racine\CodeDeLaRoute.exe" "/win32icon:$PSScriptRoot\icone.ico" "/resource:$gz,app.gz" `
    /r:System.Windows.Forms.dll "$PSScriptRoot\Lanceur.cs"
if ($LASTEXITCODE) { throw 'La compilation a échoué.' }
Remove-Item $gz
