[CmdletBinding()]
param([switch]$SkipTests)
$ErrorActionPreference = 'Stop'
$repoRoot = [IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$artifactRoot = [IO.Path]::GetFullPath((Join-Path $repoRoot 'artifacts'))
[xml]$props = Get-Content -LiteralPath (Join-Path $repoRoot 'Directory.Build.props') -Raw
$version = [string]$props.Project.PropertyGroup.Version
if ($version -notmatch '^[0-9]+\.[0-9]+\.[0-9]+-[a-zA-Z0-9.-]+$') { throw 'Expected an explicit prerelease version.' }
$packageName = "Noteix-$version-win-x64"
$validationRoot = Join-Path $artifactRoot 'validation'
New-Item -ItemType Directory -Path $validationRoot -Force | Out-Null
function Assert-ArtifactPath([string]$Path) {
    $resolved = [IO.Path]::GetFullPath($Path)
    if (-not $resolved.StartsWith($artifactRoot + [IO.Path]::DirectorySeparatorChar, [StringComparison]::OrdinalIgnoreCase)) { throw 'Artifact path escaped the intended output directory.' }
    return $resolved
}
function Preserve-Existing([string]$Path) {
    $source = Assert-ArtifactPath $Path
    if (Test-Path -LiteralPath $source) {
        $backupRoot = Assert-ArtifactPath (Join-Path $artifactRoot 'previous-builds')
        New-Item -ItemType Directory -Path $backupRoot -Force | Out-Null
        $destination = Assert-ArtifactPath (Join-Path $backupRoot (([IO.Path]::GetFileName($source)) + '.' + [Guid]::NewGuid().ToString('N')))
        Move-Item -LiteralPath $source -Destination $destination
    }
}
Push-Location $repoRoot
try {
    if (-not $SkipTests) {
        & dotnet test Noteix.slnx -c Release --logger trx --results-directory $validationRoot
        if ($LASTEXITCODE -ne 0) { throw 'Release tests failed.' }
    }
    $staging = Assert-ArtifactPath (Join-Path $artifactRoot ('.staging-' + [Guid]::NewGuid().ToString('N')))
    & dotnet publish src/Noteix.Desktop/Noteix.Desktop.csproj -c Release -r win-x64 --self-contained false -p:PublishTrimmed=false -p:DebugType=None -p:DebugSymbols=false -p:ContinuousIntegrationBuild=true -o $staging
    if ($LASTEXITCODE -ne 0) { throw 'Publish failed.' }
    $runtime = Get-Content -LiteralPath (Join-Path $staging 'Noteix.Desktop.runtimeconfig.json') -Raw | ConvertFrom-Json
    if ($runtime.runtimeOptions.framework.name -ne 'Microsoft.NETCore.App' -or $runtime.runtimeOptions.framework.version -notlike '10.*') { throw 'Unexpected runtime requirement.' }
    if (Test-Path -LiteralPath (Join-Path $staging 'coreclr.dll')) { throw 'The package must not contain the .NET runtime.' }
    Copy-Item -LiteralPath (Join-Path $repoRoot 'docs/RC_RUN.md') -Destination (Join-Path $staging 'README.md')
    Copy-Item -LiteralPath (Join-Path $repoRoot 'docs/RC_CHECKLIST.md') -Destination (Join-Path $staging 'RC_CHECKLIST.md')
    Copy-Item -LiteralPath (Join-Path $repoRoot 'docs/CHANGELOG.md') -Destination (Join-Path $staging 'CHANGELOG.md')
    $deps = Get-Content -LiteralPath (Join-Path $staging 'Noteix.Desktop.deps.json') -Raw | ConvertFrom-Json
    $assets = Get-Content -LiteralPath (Join-Path $repoRoot 'src/Noteix.Desktop/obj/project.assets.json') -Raw | ConvertFrom-Json
    $cacheRoot = @($assets.packageFolders.PSObject.Properties)[0].Name
    $noticeLines = [Collections.Generic.List[string]]::new()
    $noticeLines.Add('Third-party package metadata from NuGet. License files shipped by packages are copied under licenses/.')
    foreach ($library in ($deps.libraries.PSObject.Properties | Where-Object { $_.Value.type -eq 'package' } | Sort-Object Name)) {
        $packageId, $packageVersion = $library.Name.Split('/')
        $cacheDirectory = Join-Path $cacheRoot ($packageId.ToLowerInvariant() + '/' + $packageVersion.ToLowerInvariant())
        $nuspec = Get-ChildItem -LiteralPath $cacheDirectory -Filter '*.nuspec' | Select-Object -First 1
        if ($null -eq $nuspec) { continue }
        [xml]$metadata = Get-Content -LiteralPath $nuspec.FullName -Raw
        $package = $metadata.package.metadata
        $noticeLines.Add('')
        $noticeLines.Add($library.Name)
        $noticeLines.Add('Authors: ' + [string]$package.authors)
        $noticeLines.Add('License: ' + [string]$package.license.InnerText)
        $noticeLines.Add('NuGet: https://www.nuget.org/packages/' + $packageId + '/' + $packageVersion)
        $licenseFiles = @(Get-ChildItem -LiteralPath $cacheDirectory -File -Recurse | Where-Object { $_.Name -match '^(LICENSE|LICENCE|COPYING|NOTICE|THIRD.PARTY)' -and $_.Extension -ne '.dll' })
        if ([string]$package.license.type -eq 'file') {
            $specifiedLicense = Join-Path $cacheDirectory ([string]$package.license.InnerText)
            $specifiedLicense = [IO.Path]::GetFullPath($specifiedLicense)
            if (-not $specifiedLicense.StartsWith([IO.Path]::GetFullPath($cacheDirectory).TrimEnd('\') + '\', [StringComparison]::OrdinalIgnoreCase)) { throw 'License path escaped the package directory.' }
            if (Test-Path -LiteralPath $specifiedLicense -PathType Leaf) { $licenseFiles += Get-Item -LiteralPath $specifiedLicense }
        }
        foreach ($licenseFile in ($licenseFiles | Sort-Object FullName -Unique)) {
            $relative = $licenseFile.FullName.Substring($cacheDirectory.TrimEnd('\', '/').Length).TrimStart('\', '/')
            $destination = Join-Path $staging ('licenses/' + $packageId + '/' + $relative)
            New-Item -ItemType Directory -Path ([IO.Path]::GetDirectoryName($destination)) -Force | Out-Null
            Copy-Item -LiteralPath $licenseFile.FullName -Destination $destination
        }
    }
    $noticeLines | Set-Content -LiteralPath (Join-Path $staging 'THIRD-PARTY-NOTICES.txt') -Encoding utf8
    $commit = (& git rev-parse HEAD).Trim()
    $dirty = @(& git status --porcelain --untracked-files=no).Count -gt 0
    [ordered]@{ product = 'Noteix'; version = $version; runtimeIdentifier = 'win-x64'; deployment = 'framework-dependent'; framework = $runtime.runtimeOptions.framework; sourceCommit = $commit; sourceTrackedChanges = $dirty; builtAtUtc = [DateTimeOffset]::UtcNow.ToString('o'); testsRunByThisInvocation = -not [bool]$SkipTests; pendingHardwareValidation = $true } | ConvertTo-Json -Depth 5 | Set-Content -LiteralPath (Join-Path $staging 'manifest.json') -Encoding utf8
    $hashes = Get-ChildItem -LiteralPath $staging -File -Recurse | Sort-Object FullName | ForEach-Object { (Get-FileHash -LiteralPath $_.FullName -Algorithm SHA256).Hash.ToLowerInvariant() + '  ' + $_.FullName.Substring($staging.Length + 1).Replace('\', '/') }
    $hashes | Set-Content -LiteralPath (Join-Path $staging 'FILES.sha256') -Encoding utf8
    $destination = Assert-ArtifactPath (Join-Path $artifactRoot $packageName)
    $zip = Assert-ArtifactPath (Join-Path $artifactRoot ($packageName + '.zip'))
    Preserve-Existing $destination
    Move-Item -LiteralPath $staging -Destination $destination
    Preserve-Existing $zip
    Compress-Archive -Path (Join-Path $destination '*') -DestinationPath $zip -CompressionLevel Optimal
    $hash = (Get-FileHash -LiteralPath $zip -Algorithm SHA256).Hash.ToLowerInvariant()
    ($hash + '  ' + [IO.Path]::GetFileName($zip)) | Set-Content -LiteralPath ($zip + '.sha256') -Encoding ascii
    Write-Output "Package: $zip"
    Write-Output "Executable: $(Join-Path $destination 'Noteix.Desktop.exe')"
    Write-Output "SHA256: $hash"
} finally { Pop-Location }
