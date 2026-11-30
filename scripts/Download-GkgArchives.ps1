
param(
    # How far back the collection window begins.
    # Defaults to 48 hours ago.
    [int]$HoursBack = 24,

    # Exclude archives newer than this many hours.
    # Defaults to excluding the most recent 24 hours.
    [int]$ExcludeRecentHours = 0
)

$ErrorActionPreference = "Stop"

# Resolve the repository root relative to this script's directory.
$root = Split-Path -Parent $PSScriptRoot
$dataRoot = Join-Path $root "data"

# Define the GKG archive destination and master file list.
$archiveDirectory = Join-Path $dataRoot "archives\gkg"
$masterListPath = Join-Path $dataRoot "MASTERFILELIST.TXT"

if ($HoursBack -lt 1) {
    throw "HoursBack must be at least 1."
}

if ($ExcludeRecentHours -lt 0) {
    throw "ExcludeRecentHours cannot be negative."
}

if ($ExcludeRecentHours -ge $HoursBack) {
    throw "ExcludeRecentHours must be less than HoursBack."
}

# Create the GKG archive directory if it does not exist.
New-Item -ItemType Directory -Force -Path $archiveDirectory |
    Out-Null

# GDELT master file list containing available dataset archives.
$masterUrl = "http://data.gdeltproject.org/gdeltv2/masterfilelist.txt"

Write-Host "Downloading GDELT master file list..."

Invoke-WebRequest `
    -Uri $masterUrl `
    -OutFile $masterListPath

# Capture the current UTC time once to ensure consistent window boundaries.
$now = [DateTime]::UtcNow

# Calculate the UTC collection window.
$windowStart = $now.AddHours(-$HoursBack)
$windowEnd = $now.AddHours(-$ExcludeRecentHours)

$lines = Get-Content -LiteralPath $masterListPath

$totalDownloaded = 0
$totalSkipped = 0
$totalFailed = 0

Write-Host ""
Write-Host "Searching for GKG archives..."
Write-Host "Collection window (UTC):"
Write-Host "From: $($windowStart.ToString('yyyy-MM-dd HH:mm:ss'))"
Write-Host "To:   $($windowEnd.ToString('yyyy-MM-dd HH:mm:ss'))"

# Find GKG archives within the requested time window.
$archives = foreach ($line in $lines) {
    $parts = $line -split "\s+"

    if ($parts.Count -lt 3) {
        continue
    }

    $url = $parts[-1]

    try {
        $fileName = [System.IO.Path]::GetFileName(([uri]$url).AbsolutePath)
    }
    catch {
        continue
    }

    # Only include GKG CSV ZIP archives.
    if ($fileName -notmatch '\.gkg\.csv\.zip$') {
        continue
    }

    # Extract the 14-digit timestamp from the filename.
    $timestampMatch = [regex]::Match($fileName, '^(\d{14})')

    if (-not $timestampMatch.Success) {
        continue
    }

    # Parse the filename timestamp as UTC.
    $timestamp = [DateTime]::ParseExact(
        $timestampMatch.Groups[1].Value,
        "yyyyMMddHHmmss",
        [Globalization.CultureInfo]::InvariantCulture,
        [Globalization.DateTimeStyles]::AssumeUniversal
    ).ToUniversalTime()

    # Include only archives within the historical collection window.
    if ($timestamp -ge $windowStart -and $timestamp -lt $windowEnd) {
        [PSCustomObject]@{
            Timestamp = $timestamp
            Url = $url
            FileName = $fileName
        }
    }
}

# Process the newest matching archives first.
$archives = @($archives | Sort-Object Timestamp -Descending)

Write-Host "Matching GKG archives: $($archives.Count)"

foreach ($archive in $archives) {
    $destination = Join-Path $archiveDirectory $archive.FileName

    # Skip archives that already exist locally.
    if (Test-Path -LiteralPath $destination -PathType Leaf) {
        Write-Host "Already downloaded: $($archive.FileName)"
        $totalSkipped++
        continue
    }

    Write-Host "Downloading $($archive.FileName)"

    $partialPath = "$destination.partial"

    try {
        # Download to a temporary file first.
        Invoke-WebRequest `
            -Uri $archive.Url `
            -OutFile $partialPath

        # Rename only after the download succeeds.
        Move-Item `
            -LiteralPath $partialPath `
            -Destination $destination

        $totalDownloaded++
    }
    catch {
        # Remove incomplete downloads.
        Remove-Item `
            -LiteralPath $partialPath `
            -Force `
            -ErrorAction SilentlyContinue

        Write-Warning "Failed to download $($archive.Url): $($_.Exception.Message)"
        $totalFailed++
    }
}

Write-Host ""
Write-Host "========================================"
Write-Host "GKG Download Complete"
Write-Host "========================================"
Write-Host "Hours searched: $HoursBack"
Write-Host "Recent hours excluded: $ExcludeRecentHours"
Write-Host "Window duration: $($HoursBack - $ExcludeRecentHours) hours"
Write-Host "Downloaded: $totalDownloaded"
Write-Host "Already had: $totalSkipped"
Write-Host "Failed: $totalFailed"
Write-Host "Archives: $archiveDirectory"
