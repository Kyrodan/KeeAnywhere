<#
.SYNOPSIS
    Builds KeeAnywhere on Windows and tests it with KeePass under Mono in WSL (Linux).

.DESCRIPTION
    Counterpart of test-plgx.ps1 for Linux: the plugin is built on Windows, then a test copy of
    the KeePass in lib\ (the version KeeAnywhere is built against) is started with Mono in WSL.
    The test copy lives in ~/keeanywhere-test in the Linux file system of the WSL distribution
    (portable mode, so a KeePass configuration in WSL isn't touched). KeePass files are
    synchronized from lib\ on every run; KeePass.config.xml, KeeAnywhere accounts and test
    databases (e.g. in ~/keeanywhere-test/Databases) are kept between runs.

    Requirements in the WSL distribution: Mono, e.g. "sudo apt install mono-complete".
    KeePass windows are shown via WSLg.

    -Dll tests the DLL version (content of the ZIP file, "case A" in #18) instead of the PLGX.
    The PLGX is compiled by KeePass with Mono's compiler, like on Linux distributions ("case B").

.PARAMETER Distro
    WSL distribution to use (default: the default distribution).

.PARAMETER Dll
    Deploy the DLL version into Plugins/KeeAnywhere instead of the PLGX.

.PARAMETER Configuration
    Build configuration. PLGX is only built for Release.

.PARAMETER Cleanup
    Wipe KeePass' PluginCache in WSL (~/.local/share/KeePass/PluginCache) and previously deployed
    KeeAnywhere files first. A stale cache entry can mask a real compile failure.

.PARAMETER Reset
    Delete ~/keeanywhere-test completely before the run (fresh KeePass configuration, no accounts,
    no test databases).
#>
[CmdletBinding()]
param(
    [string]$Distro,
    [switch]$Dll,
    [ValidateSet("Release", "Debug")]
    [string]$Configuration = "Release",
    [switch]$Cleanup,
    [switch]$Reset
)

$ErrorActionPreference = "Stop"
$repoRoot = $PSScriptRoot
Set-Location $repoRoot

if ($Dll -eq $false -and $Configuration -ne "Release") { throw "The PLGX is only built for Release - use -Dll for Debug." }

$wslArgs = @()
if ($Distro) { $wslArgs += @("-d", $Distro) }

# Windows path -> path in WSL (default automount root /mnt)
function ConvertTo-WslPath([string]$path) {
    $full = (Resolve-Path $path).Path
    return "/mnt/" + $full.Substring(0, 1).ToLower() + ($full.Substring(2) -replace '\\', '/')
}

# 1. Check WSL and Mono.
if (-not (Get-Command wsl.exe -ErrorAction SilentlyContinue)) { throw "wsl.exe not found - WSL isn't installed." }
& wsl.exe @wslArgs -- sh -c "command -v mono >/dev/null"
if ($LASTEXITCODE -ne 0) { throw "Mono not found in WSL. Install it there, e.g.: sudo apt install mono-complete" }

# 2. Build (Release triggers PlgxTool's AfterBuild target).
$vswhere = Join-Path ${env:ProgramFiles(x86)} "Microsoft Visual Studio\Installer\vswhere.exe"
if (-not (Test-Path $vswhere)) { throw "vswhere.exe not found. Install Visual Studio 2017+ or VS Build Tools." }
$msbuild = & $vswhere -latest -requires Microsoft.Component.MSBuild -find "MSBuild\**\Bin\MSBuild.exe" | Select-Object -First 1
if (-not $msbuild) { throw "MSBuild not found via vswhere." }

# The C# Dev Kit of VS Code injects its MSBuild targets into its terminals; they need .NET 10 and
# break this MSBuild. Empty global properties override the environment variables for this build only.
$noDevKit = @("-p:CustomAfterMicrosoftCommonTargets=", "-p:CustomAfterMicrosoftCommonCrossTargetingTargets=")

$sln = Join-Path $repoRoot "KeeAnywhere.sln"
Write-Host "Restoring packages..." -ForegroundColor Cyan
& $msbuild $sln "-t:restore" "-p:RestorePackagesConfig=true" @noDevKit "/nologo" "/v:q" | Out-Null
if ($LASTEXITCODE -ne 0) { throw "Package restore failed." }

Write-Host "Building $Configuration..." -ForegroundColor Cyan
& $msbuild (Join-Path $repoRoot "KeeAnywhere\KeeAnywhere.csproj") "/p:Configuration=$Configuration" "/t:Clean,Build" @noDevKit "/nologo" "/v:q" | Out-Null
if ($LASTEXITCODE -ne 0) { throw "Build failed." }

$binDir = Join-Path $repoRoot "KeeAnywhere\bin\$Configuration"
$plgx = Join-Path $binDir "KeeAnywhere.plgx"
if (-not $Dll -and -not (Test-Path $plgx)) { throw "$plgx wasn't produced. PlgxTool only runs for Release." }
Write-Host "Built: $binDir" -ForegroundColor Green

# 3. Deploy, run KeePass with -debug and report - in WSL. The bash part is written to temp\ with LF
#    line endings; arguments are passed separately, so paths with spaces work.
$tempDir = Join-Path $repoRoot "temp"
if (-not (Test-Path $tempDir)) { New-Item -ItemType Directory -Path $tempDir | Out-Null }
$script = Join-Path $tempDir "test-plgx-wsl.sh"

$bash = @'
set -e
LIB="$1"; BIN="$2"; MODE="$3"; CLEANUP="$4"; RESET="$5"
DIR="$HOME/keeanywhere-test"
CACHE="$HOME/.local/share/KeePass/PluginCache"

# KeePass allows only one instance - never touch a running one (it may have unsaved changes)
if pgrep -f "KeePass.exe" >/dev/null; then
  echo "KeePass is running in WSL (PID $(pgrep -f KeePass.exe | tr '\n' ' ')). Please close it and run again." >&2
  exit 3
fi

[ "$RESET" = "1" ] && { echo "Reset: deleting $DIR"; rm -rf "$DIR"; }
mkdir -p "$DIR/Plugins" "$DIR/Databases"

# Synchronize KeePass files from lib (only if missing or changed)
for f in KeePass.exe KeePass.XmlSerializers.dll KeePass.exe.config; do
  [ -f "$LIB/$f" ] || { echo "$LIB/$f not found." >&2; exit 4; }
  cmp -s "$LIB/$f" "$DIR/$f" || { cp "$LIB/$f" "$DIR/$f"; echo "Copied $f from lib/"; }
done

# Portable mode: otherwise KeePass would use ~/.config/KeePass/KeePass.config.xml.
# The update check is preconfigured: KeePass' question at the first start may appear behind the
# main window under WSLg and block it.
if [ ! -f "$DIR/KeePass.config.xml" ]; then
  echo "Creating $DIR/KeePass.config.xml (portable mode)."
  printf '%s\n' '<?xml version="1.0" encoding="utf-8"?>' \
    '<Configuration xmlns:xsd="http://www.w3.org/2001/XMLSchema" xmlns:xsi="http://www.w3.org/2001/XMLSchema-instance">' \
    '	<Meta>' '		<PreferUserConfiguration>false</PreferUserConfiguration>' '	</Meta>' \
    '	<Application>' '		<Start>' '			<CheckForUpdate>false</CheckForUpdate>' \
    '			<CheckForUpdateConfigured>true</CheckForUpdateConfigured>' '		</Start>' '	</Application>' \
    '</Configuration>' > "$DIR/KeePass.config.xml"
fi

if [ "$CLEANUP" = "1" ]; then
  echo "Cleanup: wiping PluginCache and prior KeeAnywhere deployment."
  rm -rf "$CACHE"
fi
# Only one variant at a time - otherwise KeeAnywhere is loaded twice
rm -rf "$DIR/Plugins/KeeAnywhere" "$DIR/Plugins/"KeeAnywhere*.plgx

if [ "$MODE" = "dll" ]; then
  mkdir -p "$DIR/Plugins/KeeAnywhere"
  # same content as the ZIP file (see build.cmd)
  (cd "$BIN" && find . -maxdepth 1 -type f ! -name '*.plgx' ! -name '*.pdb' ! -name '*.xml' ! -name '*.config' ! -name 'KeePass.*' -exec cp {} "$DIR/Plugins/KeeAnywhere/" \;)
  echo "Deployed DLL version to $DIR/Plugins/KeeAnywhere"
else
  cp "$BIN/KeeAnywhere.plgx" "$DIR/Plugins/"
  echo "Deployed PLGX to $DIR/Plugins"
fi

MARK=$(mktemp)
sleep 1
echo
echo "Launching KeePass -debug under Mono ($(mono --version | head -1))."
echo "Test the plugin, then close KeePass (and dismiss any error dialogs) to continue."
(cd "$DIR" && mono KeePass.exe -debug >"$DIR/mono.log" 2>&1) || true

echo
# KeePass saves the compiler output to a temporary file if the PLGX can't be compiled
LOG=$(find /tmp -maxdepth 1 -name 'tmp*.tmp' -newer "$MARK" -exec grep -l "error CS[0-9]" {} + 2>/dev/null | head -1)
COMPILED=$(find "$CACHE" -name 'KeeAnywhere.dll' -newer "$MARK" 2>/dev/null | head -1)
rm -f "$MARK"

if [ -n "$LOG" ]; then
  echo "=== PLGX FAILED to compile ==="
  grep -o "error CS[0-9]*.*" "$LOG" | sort | uniq -c | head -20
  echo
  echo "Full log: $LOG"
  exit 1
fi
if [ "$MODE" = "dll" ]; then
  echo "=== DLL version tested ==="
  echo "Mono output: $DIR/mono.log"
  exit 0
fi
if [ -n "$COMPILED" ]; then
  echo "=== PLGX compiled OK ==="
  echo "Compiled assembly: $COMPILED"
  echo "Mono output: $DIR/mono.log"
  exit 0
fi
echo "=== inconclusive ==="
echo "No compiler error and no freshly compiled KeeAnywhere.dll in $CACHE."
echo "Tip: run again with -Cleanup - KeePass reuses a cached compile of an unchanged PLGX."
exit 2
'@
[System.IO.File]::WriteAllText($script, ($bash -replace "`r`n", "`n"), (New-Object System.Text.UTF8Encoding($false)))

$mode = if ($Dll) { "dll" } else { "plgx" }
& wsl.exe @wslArgs -- bash (ConvertTo-WslPath $script) (ConvertTo-WslPath (Join-Path $repoRoot "lib")) (ConvertTo-WslPath $binDir) $mode ([int][bool]$Cleanup) ([int][bool]$Reset)
exit $LASTEXITCODE
