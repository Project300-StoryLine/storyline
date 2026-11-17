
param(
    # Number of hours of recent GDELT GKG archives to look for.
    # Defaults to the previous 24 hours.
    [int]$HoursBack = 24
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

# Create the GKG archive directory if it does not exist.
New-Item -ItemType Directory -Force -Path $archiveDirectory |
    Out-Null

# GDELT master file list containing available dataset archives.
$masterUrl = "http://data.gdeltproject.org/gdeltv2/masterfilelist.txt"

Write-Host "Downloading GDELT master file list..."

Invoke-WebRequest `
    -Uri $masterUrl `
    -OutFile $masterListPath

# Calculate the UTC cutoff for the requested download window.
$cutoff = [DateTime]::UtcNow.AddHours(-$HoursBack)

$lines = Get-Content -LiteralPath $masterListPath

$totalDownloaded = 0
$totalSkipped = 0
$totalFailed = 0

Write-Host ""
Write-Host "Searching for GKG archives..."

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

    if ($timestamp -ge $cutoff) {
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
Write-Host "Downloaded: $totalDownloaded"
Write-Host "Already had: $totalSkipped"
Write-Host "Failed: $totalFailed"
Write-Host "Archives: $archiveDirectory"
