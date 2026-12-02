<#
.SYNOPSIS
  Install an admin CLI (and optionally its Agent SKILL) on Windows from GitHub Releases.
.EXAMPLE
  .\install.ps1 -Product qoder -Version v0.1.0 -SkillDir "$HOME\.claude\skills"
#>
param(
  [Parameter(Mandatory = $true)][ValidateSet('qoder', 'trae', 'workbuddy')][string]$Product,
  [ValidatePattern('^(latest|v\d+\.\d+\.\d+(-[0-9A-Za-z.]+)?)$')][string]$Version = 'latest',
  [string]$Dir = $(if ($env:INSTALL_DIR) { $env:INSTALL_DIR } else { Join-Path $env:LOCALAPPDATA 'Programs\ai-coding\bin' }),
  [string]$SkillDir = ''
)
$ErrorActionPreference = 'Stop'
$ProgressPreference = 'SilentlyContinue'

$repo = if ($env:AI_CODING_REPO) { $env:AI_CODING_REPO } else { 'feynmanloo/ai-coding' }
$base = if ($Version -eq 'latest') { "https://github.com/$repo/releases/latest/download" } else { "https://github.com/$repo/releases/download/$Version" }

$arch = switch ([System.Runtime.InteropServices.RuntimeInformation]::OSArchitecture) {
  'X64' { 'x64' } 'Arm64' { 'arm64' } default { throw "Unsupported architecture: $_" }
}
$name = "$Product-admin-cli"
$asset = "$name-win-$arch.zip"
if (Test-Path -LiteralPath (Join-Path $Dir "$name.exe")) { throw "CLI already installed; choose a new -Dir" }
if ($SkillDir -and (Test-Path -LiteralPath (Join-Path $SkillDir $name))) { throw "SKILL already installed; choose a new -SkillDir" }
$tmp = Join-Path ([System.IO.Path]::GetTempPath()) ([System.Guid]::NewGuid())
New-Item -ItemType Directory -Path $tmp | Out-Null

try {
  Invoke-WebRequest "$base/SHA256SUMS" -OutFile "$tmp\SHA256SUMS" -UseBasicParsing
  $sums = @{}
  foreach ($line in Get-Content "$tmp\SHA256SUMS") {
    $parts = $line -split '\s+\*?', 2
    if ($parts.Count -eq 2) { $sums[$parts[1]] = $parts[0].ToLowerInvariant() }
  }
  function Get-Verified([string]$file) {
    Invoke-WebRequest "$base/$file" -OutFile "$tmp\$file" -UseBasicParsing
    if (-not $sums.ContainsKey($file)) { throw "$file not listed in SHA256SUMS" }
    $actual = (Get-FileHash "$tmp\$file" -Algorithm SHA256).Hash.ToLowerInvariant()
    if ($actual -ne $sums[$file]) { throw "Checksum mismatch for $file" }
  }

  Write-Host "Downloading $asset ($Version) from $repo ..."
  Get-Verified $asset
  Expand-Archive "$tmp\$asset" -DestinationPath "$tmp\x" -Force
  New-Item -ItemType Directory -Path $Dir -Force | Out-Null
  [System.IO.File]::Copy("$tmp\x\$name.exe", (Join-Path $Dir "$name.exe"), $false)
  $exe = Join-Path $Dir "$name.exe"
  Write-Host "Installed $exe ($(& $exe --version))"

  if ($SkillDir) {
    $skillAsset = "$name-skill.tar.gz"
    Get-Verified $skillAsset
    New-Item -ItemType Directory -Path $SkillDir -Force | Out-Null
    $target = Join-Path $SkillDir $name
    tar -xzf "$tmp\$skillAsset" -C $SkillDir
    if ($LASTEXITCODE -ne 0) { throw "Failed to extract $skillAsset" }
    Write-Host "Installed SKILL to $target"
  }

  $userPath = [Environment]::GetEnvironmentVariable('Path', 'User')
  if (-not (($userPath -split ';') -contains $Dir)) {
    [Environment]::SetEnvironmentVariable('Path', (([string]$userPath).TrimEnd(';') + ";$Dir").TrimStart(';'), 'User')
    $env:Path += ";$Dir"
    Write-Host "Added $Dir to the user PATH (open a new terminal to pick it up)."
  }
}
finally {
  foreach ($file in @('SHA256SUMS', $asset, "$name-skill.tar.gz", "x/$name.exe", 'x/README.md')) {
    [System.IO.File]::Delete((Join-Path $tmp $file))
  }
  $expanded = Join-Path $tmp 'x'
  if ([System.IO.Directory]::Exists($expanded)) { [System.IO.Directory]::Delete($expanded) }
  [System.IO.Directory]::Delete($tmp)
}
