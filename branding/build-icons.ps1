# Creates the PNG and ICO files of the KeeAnywhere logo from the SVG files in this folder.
# Renders with Microsoft Edge (headless), crops and writes the files with System.Drawing.
# Usage (Windows PowerShell): powershell -ExecutionPolicy Bypass -File branding\build-icons.ps1

$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing

$branding = $PSScriptRoot
$root = Split-Path $branding -Parent
$resources = Join-Path $root 'KeeAnywhere\Resources'
$images = Join-Path $root 'docs\assets\images'

$edge = @("${env:ProgramFiles(x86)}\Microsoft\Edge\Application\msedge.exe", "$env:ProgramFiles\Microsoft\Edge\Application\msedge.exe") |
    Where-Object { Test-Path $_ } | Select-Object -First 1
if (-not $edge) { throw 'Microsoft Edge not found' }

# 16x16 uses the simplified SVG, all other sizes the master SVG
$sizes = 16, 24, 32, 48, 64, 180, 256, 512
function Get-Svg([int]$size) { if ($size -eq 16) { 'KeeAnywhere_16x16.svg' } else { 'KeeAnywhere.svg' } }

# Render all sizes side by side on a transparent page
$gap = 8
$x = 0
$imgs = ''
$pos = @{}
foreach ($s in $sizes) {
    $pos[$s] = $x
    $imgs += '<img src="{0}" width="{1}" height="{1}" style="position:absolute;left:{2}px;top:0">' -f (Get-Svg $s), $s, $x
    $x += $s + $gap
}
$work = Join-Path ([IO.Path]::GetTempPath()) ('keeanywhere-icons-' + [Guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory $work | Out-Null

# Renders the given HTML body with Edge into a PNG file of the given size
function Invoke-Render([string]$name, [string]$body, [int]$width, [int]$height) {
    $html = Join-Path $work "$name.html"
    [IO.File]::WriteAllText($html, '<html><body style="margin:0;background:transparent;overflow:hidden">' + $body + '</body></html>')
    $png = Join-Path $work "$name.png"
    $p = Start-Process $edge -PassThru -WindowStyle Hidden -ArgumentList @(
        '--headless', '--disable-gpu', '--force-device-scale-factor=1', '--hide-scrollbars',
        '--default-background-color=00000000', "--user-data-dir=`"$work\profile`"",
        "--window-size=$width,$height", "--screenshot=`"$png`"", "`"file:///$($html -replace '\\', '/')`"")
    if (-not $p.WaitForExit(60000)) { $p.Kill() }
    for ($i = 0; $i -lt 50 -and -not (Test-Path $png); $i++) { Start-Sleep -Milliseconds 200 }
    if (-not (Test-Path $png)) { throw 'Edge did not create the screenshot' }
    return $png
}

try {
    Copy-Item (Join-Path $branding '*.svg') $work
    $sheet = Invoke-Render 'sheet' $imgs $x ($sizes | Measure-Object -Maximum).Maximum

    $bitmaps = @{}
    $full = New-Object System.Drawing.Bitmap $sheet
    try {
        foreach ($s in $sizes) {
            $bitmaps[$s] = $full.Clone((New-Object System.Drawing.Rectangle $pos[$s], 0, $s, $s), [System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
        }
    } finally { $full.Dispose() }

    function Save-Png([int]$size, [string]$path, [switch]$Opaque) {
        $bmp = $bitmaps[$size]
        if ($Opaque) {
            # iOS fills transparent areas of the touch icon with black
            $bmp = New-Object System.Drawing.Bitmap $size, $size
            $g = [System.Drawing.Graphics]::FromImage($bmp)
            $g.Clear([System.Drawing.Color]::White)
            $g.DrawImageUnscaled($bitmaps[$size], 0, 0)
            $g.Dispose()
        }
        $bmp.Save($path, [System.Drawing.Imaging.ImageFormat]::Png)
        if ($Opaque) { $bmp.Dispose() }
        Write-Host "  $path"
    }

    # ICO with uncompressed 32-bit entries (PNG entries aren't supported everywhere, e.g. by Mono)
    function Save-Ico([int[]]$icoSizes, [string]$path) {
        $ms = New-Object IO.MemoryStream
        $w = New-Object IO.BinaryWriter $ms
        $w.Write([UInt16]0); $w.Write([UInt16]1); $w.Write([UInt16]$icoSizes.Count)
        $offset = 6 + 16 * $icoSizes.Count
        $entries = @()
        foreach ($s in $icoSizes) {
            $maskStride = [int]([Math]::Ceiling($s / 32.0) * 4)
            $data = New-Object IO.MemoryStream
            $d = New-Object IO.BinaryWriter $data
            $d.Write([UInt32]40); $d.Write([Int32]$s); $d.Write([Int32]($s * 2)); $d.Write([UInt16]1); $d.Write([UInt16]32)
            $d.Write([UInt32]0); $d.Write([UInt32]($s * $s * 4 + $maskStride * $s)); $d.Write([Int32]0); $d.Write([Int32]0); $d.Write([UInt32]0); $d.Write([UInt32]0)
            $bmp = $bitmaps[$s]
            $mask = New-Object byte[] ($maskStride * $s)
            for ($y = $s - 1; $y -ge 0; $y--) {
                for ($xx = 0; $xx -lt $s; $xx++) {
                    $c = $bmp.GetPixel($xx, $y)
                    $d.Write([byte]$c.B); $d.Write([byte]$c.G); $d.Write([byte]$c.R); $d.Write([byte]$c.A)
                    if ($c.A -eq 0) { $row = $s - 1 - $y; $mask[$row * $maskStride + [int][Math]::Floor($xx / 8)] = $mask[$row * $maskStride + [int][Math]::Floor($xx / 8)] -bor (0x80 -shr ($xx % 8)) }
                }
            }
            $d.Write($mask)
            $entries += , $data.ToArray()
            $len = $entries[-1].Length
            $w.Write([byte]($s % 256)); $w.Write([byte]($s % 256)); $w.Write([byte]0); $w.Write([byte]0)
            $w.Write([UInt16]1); $w.Write([UInt16]32); $w.Write([UInt32]$len); $w.Write([UInt32]$offset)
            $offset += $len
        }
        foreach ($e in $entries) { $w.Write($e) }
        [IO.File]::WriteAllBytes($path, $ms.ToArray())
        Write-Host "  $path"
    }

    Write-Host 'Plugin:'
    Save-Png 16 (Join-Path $resources 'KeeAnywhere_16x16.png')
    Save-Png 48 (Join-Path $resources 'KeeAnywhere_48x48.png')
    Save-Ico @(16, 24, 32, 48) (Join-Path $resources 'Icon_KeeAnywhere_16x16.ico')
    Write-Host 'Website:'
    Save-Png 48 (Join-Path $images 'KeeAnywhere_48x48.png')
    Save-Png 64 (Join-Path $images 'KeeAnywhere_64x64.png')
    Save-Png 180 (Join-Path $images 'apple-touch-icon.png') -Opaque
    Save-Png 256 (Join-Path $images 'KeeAnywhere_256x256.png')
    Save-Png 512 (Join-Path $images 'KeeAnywhere_512x512.png')
    Save-Ico @(16, 24, 32, 48) (Join-Path $root 'docs\favicon.ico')
    Copy-Item (Join-Path $branding 'KeeAnywhere.svg') (Join-Path $images 'KeeAnywhere.svg')
    Write-Host "  $(Join-Path $images 'KeeAnywhere.svg')"
    $social = Join-Path $images 'social-preview.png'
    Copy-Item (Invoke-Render 'social' '<img src="social-preview.svg" width="1280" height="640">' 1280 640) $social
    Write-Host "  $social"
} finally {
    foreach ($b in $bitmaps.Values) { $b.Dispose() }
    Remove-Item -Recurse -Force $work -ErrorAction SilentlyContinue
}
