[CmdletBinding()]
param([switch]$SkipTests)
$ErrorActionPreference = 'Stop'
$repoRoot = [IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$releaseRoot = Join-Path $repoRoot 'Releases'
Push-Location $repoRoot
try {
    $evaluated = & dotnet msbuild src/Noteix.Desktop/Noteix.Desktop.csproj -nologo -getProperty:Product,Version,AssemblyName
    if ($LASTEXITCODE -ne 0) { throw 'Unable to read project metadata.' }
    $metadata = ($evaluated -join "`n" | ConvertFrom-Json).Properties
    $name = [string]$metadata.Product
    $version = [string]$metadata.Version
    $assemblyName = [string]$metadata.AssemblyName
    if ($name -notmatch '^[a-zA-Z0-9._-]+$' -or $version -notmatch '^[0-9]+\.[0-9]+\.[0-9]+-[a-zA-Z0-9.-]+$' -or $assemblyName -notmatch '^[a-zA-Z0-9._-]+$') { throw 'Invalid package metadata.' }
    $packageDirectory = [IO.Path]::GetFullPath((Join-Path $releaseRoot "$name-$version"))
    if (-not $packageDirectory.StartsWith($releaseRoot + '\', [StringComparison]::OrdinalIgnoreCase)) { throw 'Package escaped Releases.' }
    if (Test-Path -LiteralPath $packageDirectory) { throw 'Version folder already exists. Preserve it or use a new version before rebuilding.' }
    $validationRoot = Join-Path $repoRoot 'artifacts/validation'
    New-Item -ItemType Directory -Path $validationRoot -Force | Out-Null
    if (-not $SkipTests) {
        & dotnet test Noteix.slnx -c Release --logger trx --results-directory $validationRoot
        if ($LASTEXITCODE -ne 0) { throw 'Release tests failed.' }
    }
    $staging = Join-Path $releaseRoot ('.staging-' + [Guid]::NewGuid().ToString('N'))
    $app = Join-Path $staging 'App'
    & dotnet publish src/Noteix.Desktop/Noteix.Desktop.csproj -c Release -r win-x64 --self-contained false -p:PublishTrimmed=false -p:DebugType=None -p:DebugSymbols=false -p:ContinuousIntegrationBuild=true -o $app
    if ($LASTEXITCODE -ne 0) { throw 'Publish failed.' }
    $runtime = Get-Content -LiteralPath (Join-Path $app "$assemblyName.runtimeconfig.json") -Raw | ConvertFrom-Json
    if ($runtime.runtimeOptions.framework.name -ne 'Microsoft.NETCore.App' -or $runtime.runtimeOptions.framework.version -notlike '10.*') { throw 'Unexpected runtime requirement.' }
    if (Test-Path -LiteralPath (Join-Path $app 'coreclr.dll')) { throw 'The package must not contain the .NET runtime.' }
    $executable = Join-Path $app "$assemblyName.exe"
    if (-not (Test-Path -LiteralPath $executable -PathType Leaf)) { throw 'Missing executable.' }
    Copy-Item -LiteralPath (Join-Path $repoRoot 'docs/RC_RUN.md') -Destination (Join-Path $staging 'README.md')
    Copy-Item -LiteralPath (Join-Path $repoRoot 'docs/RC_CHECKLIST.md') -Destination (Join-Path $staging 'RC_CHECKLIST.md')
    Copy-Item -LiteralPath (Join-Path $repoRoot 'docs/CHANGELOG.md') -Destination (Join-Path $staging 'CHANGELOG.md')
    $deps = Get-Content -LiteralPath (Join-Path $app "$assemblyName.deps.json") -Raw | ConvertFrom-Json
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
    [ordered]@{ product = $name; version = $version; runtimeIdentifier = 'win-x64'; deployment = 'framework-dependent'; framework = $runtime.runtimeOptions.framework; sourceCommit = $commit; sourceTrackedChanges = $dirty; builtAtUtc = [DateTimeOffset]::UtcNow.ToString('o'); testsRunByThisInvocation = -not [bool]$SkipTests; pendingHardwareValidation = $true } | ConvertTo-Json -Depth 5 | Set-Content -LiteralPath (Join-Path $staging 'manifest.json') -Encoding utf8
    # Resolve the shortcut against the final location, never the staging directory.
    $finalApp = Join-Path $packageDirectory 'App'
    $finalExecutable = Join-Path $finalApp "$assemblyName.exe"
    $shell = New-Object -ComObject WScript.Shell
    $shortcutPath = Join-Path $staging "$name.lnk"
    $shortcut = $shell.CreateShortcut($shortcutPath)
    $shortcut.TargetPath = $finalExecutable
    $shortcut.WorkingDirectory = $finalApp
    $shortcut.IconLocation = $finalExecutable + ',0'
    $shortcut.Description = "$name $version"
    $shortcut.Save()
    $check = $shell.CreateShortcut($shortcutPath)
    if ($check.TargetPath -ne $finalExecutable -or $check.WorkingDirectory -ne $finalApp -or $check.IconLocation -ne ($finalExecutable + ',0')) { throw 'Invalid shortcut.' }
    $hashes = Get-ChildItem -LiteralPath $staging -File -Recurse | Sort-Object FullName | ForEach-Object { (Get-FileHash -LiteralPath $_.FullName -Algorithm SHA256).Hash.ToLowerInvariant() + '  ' + $_.FullName.Substring($staging.Length + 1).Replace('\', '/') }
    $hashes | Set-Content -LiteralPath (Join-Path $staging 'FILES.sha256') -Encoding utf8
    Move-Item -LiteralPath $staging -Destination $packageDirectory
    if (-not (Test-Path -LiteralPath $finalExecutable) -or -not (Test-Path -LiteralPath (Join-Path $packageDirectory "$name.lnk"))) { throw 'Incomplete package.' }
    Write-Output "Package folder: $packageDirectory"
    Write-Output "Executable: $finalExecutable"
    Write-Output "Shortcut: $(Join-Path $packageDirectory "$name.lnk")"
} finally { Pop-Location }
