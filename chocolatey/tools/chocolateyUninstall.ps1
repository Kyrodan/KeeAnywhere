# powershell v2 compatibility
$psVer = $PSVersionTable.PSVersion.Major
if ($psver -ge 3) {
  function Get-ChildItemDir {Get-ChildItem -Directory @args}
} else {
  function Get-ChildItemDir {Get-ChildItem @args}
}

# Errors like "access denied" must fail the uninstallation instead of being reported as success
$ErrorActionPreference = 'Stop'

$packageName = 'keepass-plugin-keeanywhere'
$packageSearch = 'KeePass Password Safe'

Write-Verbose "Checking KeePass is not running..."
if (Get-Process -Name "KeePass" `
                -ErrorAction SilentlyContinue) {
  Write-Warning "$($packageSearch) is running. Please save any opened databases and close $($packageSearch) before attempting to uninstall KeePass plugins."
  throw
}

Write-Verbose "Searching registry for installed KeePass..."
$regPath = Get-ItemProperty -Path @('HKLM:\Software\Wow6432Node\Microsoft\Windows\CurrentVersion\Uninstall\*',
                                    'HKLM:\Software\Microsoft\Windows\CurrentVersion\Uninstall\*',
                                    'HKCU:\Software\Microsoft\Windows\CurrentVersion\Uninstall\*') `
                            -ErrorAction:SilentlyContinue `
           | Where-Object {$_.DisplayName -like "$packageSearch*"} `
           | ForEach-Object {$_.InstallLocation}
$installPath = $regPath
if (! $installPath) {
  Write-Verbose "Searching tools location for portable install..."
  $binRoot = Get-ToolsLocation
  $portPath = Join-Path $binRoot "keepass"
  $installPath = Get-ChildItemDir $portPath* -ErrorAction SilentlyContinue
}
if (! $installPath) {
  Write-Verbose "Searching $env:Path for unregistered install..."
  $installFullName = (Get-Command keepass -ErrorAction SilentlyContinue).Path
  if ($installFullName) {
    $installPath = [io.path]::GetDirectoryName($installFullName)
  }
}
if (! $installPath) {
  Write-Warning "$($packageSearch) not found."
  throw
}
Write-Verbose "`t...found."

Write-Verbose "Searching for plugin directory..."
$pluginPath = (Get-ChildItemDir $installPath\Plugin*).FullName
if ($pluginPath.Count -eq 0) {
  throw "Plugins directory not found."
}

try {
  $installDir = Join-Path $pluginPath "KeeAnywhere"
  if (Test-Path $installDir) { Remove-Item -Path $installDir -Recurse -Force }
  # PLGX file of versions up to 2.3.0
  $plgxFile = Join-Path $pluginPath "$($packageName).plgx"
  if (Test-Path $plgxFile) { Remove-Item -Path $plgxFile -Force }
}
catch {
  # e.g. Chocolatey started without administrator rights (UniGetUI) and KeePass installed in Program Files
  throw "Uninstalling KeeAnywhere from '$installPath' failed: $($_.Exception.Message) If KeePass is installed in Program Files, uninstall this package with administrator rights."
}