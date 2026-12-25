param([switch]$TestBuild)

$ErrorActionPreference = 'Stop'
$framework = Join-Path $env:WINDIR 'Microsoft.NET'
$compiler = Join-Path $framework 'Framework64\v4.0.30319\csc.exe'
if (-not (Test-Path -LiteralPath $compiler -PathType Leaf)) {
    $compiler = Join-Path $framework 'Framework\v4.0.30319\csc.exe'
}
if (-not (Test-Path -LiteralPath $compiler -PathType Leaf)) {
    throw 'The .NET Framework 4.x C# compiler was not found.'
}

$dist = Join-Path $PSScriptRoot 'dist'
$staging = Join-Path $dist ('.build-' + [guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory -Path $staging -Force | Out-Null
Push-Location -LiteralPath $PSScriptRoot
try {
    $common = @('/nologo', '/target:winexe', '/optimize+', '/codepage:65001')
    $viewer = @(
        '/win32icon:assets\MDLens.ico'
        '/resource:view.html,view'
        '/resource:marked.js,marked'
        '/resource:assets\MDLens-32.png,png'
        '/resource:assets\MDLens.svg,svg'
        '/resource:THIRD-PARTY-NOTICES.md,license'
    )
    if ($TestBuild) {
        & $compiler @common @viewer '/define:TEST' "/out:$staging\MDLensTest.exe" 'MDLens.cs'
        if ($LASTEXITCODE -ne 0) { throw 'MDLensTest.exe failed to build.' }

        $testDirectory = Join-Path $dist 'test'
        New-Item -ItemType Directory -Path $testDirectory -Force | Out-Null
        Move-Item -LiteralPath (Join-Path $staging 'MDLensTest.exe') -Destination $testDirectory -Force
        return
    }

    & $compiler @common @viewer "/out:$staging\MDLens.exe" 'MDLens.cs'
    if ($LASTEXITCODE -ne 0) { throw 'MDLens.exe failed to build.' }

    & $compiler @common '/win32icon:assets\MDLens-Document.ico' "/out:$staging\MDLensSetup.exe" 'Association.cs'
    if ($LASTEXITCODE -ne 0) { throw 'MDLensSetup.exe failed to build.' }

    $distributionFiles = @('README.md', 'README.ja.md', 'LICENSE', 'THIRD-PARTY-NOTICES.md', 'assets\MDLens-Document.ico')
    Copy-Item -LiteralPath $distributionFiles -Destination $staging
    Get-ChildItem -LiteralPath $staging -File | Move-Item -Destination $dist -Force
}
finally {
    Pop-Location
    $buildFiles = Get-ChildItem -LiteralPath $staging -Force -File
    foreach ($file in $buildFiles) { Remove-Item -LiteralPath $file.FullName -Force }
    [IO.Directory]::Delete($staging)
}
