param(
    # Number of hours of recent GDELT archives to look for.
    # Defaults to the previous 24 hours.
    [int]$HoursBack = 24
)

# Stop execution when a PowerShell command produces a terminating error.
$ErrorActionPreference = "Stop"

# Resolve the repository root relative to this script's directory.
$root = Split-Path -Parent $PSScriptRoot
$dataRoot = Join-Path $root "data"

# Define locations for downloaded ZIP archives and the GDELT master file list.
$archiveRoot = Join-Path $dataRoot "archives"
$masterListPath = Join-Path $dataRoot "MASTERFILELIST.TXT"
$masterListPartialPath = "$masterListPath.partial"

# Configure the filename patterns and destination folders for each dataset.
$datasets = @(
    @{
        Name = "events"
        Folder = "events"
        Pattern = '\.export\.CSV\.zip$'
    },
    @{
        Name = "mentions"
        Folder = "mentions"
        Pattern = '\.mentions\.CSV\.zip$'
    },
    @{
        Name = "gkg"
        Folder = "gkg"
        Pattern = '\.gkg\.csv\.zip$'
    }
)

# Validate the requested download window.
if ($HoursBack -lt 1) {
    throw "HoursBack must be at least 1."
}

# Create the archive directory if it does not already exist.
New-Item -ItemType Directory -Force -Path $archiveRoot |
    Out-Null

# GDELT's master file list contains URLs for available dataset archives.
$masterUrl = "https://data.gdeltproject.org/gdeltv2/masterfilelist.txt"

Write-Host "Downloading latest GDELT master file list..."

# Use curl because Invoke-WebRequest previously encountered
# an unexpected end-of-stream error during the large download.
if (-not (Get-Command curl.exe -ErrorAction SilentlyContinue)) {
    throw "curl.exe could not be found. Ensure curl is available on your system."
}

try {
    # Download to a temporary file so an incomplete download
    # does not replace the existing master file.
    & curl.exe --location --fail --retry 5 --retry-all-errors `
        --connect-timeout 30 `
        --output $masterListPartialPath `
        $masterUrl

    if ($LASTEXITCODE -ne 0) {
        throw "curl.exe exited with code $LASTEXITCODE."
    }

    # Verify that the downloaded master file exists and contains data.
    if (-not (Test-Path -LiteralPath $masterListPartialPath -PathType Leaf)) {
        throw "The master file download did not produce an output file."
    }

    $downloadedFile = Get-Item -LiteralPath $masterListPartialPath

    if ($downloadedFile.Length -lt 1MB) {
        throw "The downloaded master file is unexpectedly small ($($downloadedFile.Length) bytes)."
    }

    # Replace the existing master file only after a successful download.
    Move-Item -LiteralPath $masterListPartialPath `
        -Destination $masterListPath `
        -Force

    Write-Host "Master file list downloaded successfully."
}
catch {
    # Remove any incomplete download.
    Remove-Item -LiteralPath $masterListPartialPath `
        -Force `
        -ErrorAction SilentlyContinue

    throw "Failed to download the GDELT master file list: $($_.Exception.Message)"
}

# Verify the downloaded master file.
$masterFile = Get-Item -LiteralPath $masterListPath

Write-Host "Master file size: $([math]::Round($masterFile.Length / 1MB, 2)) MB"

# Calculate the UTC cutoff used to select recent archives.
$cutoff = [DateTime]::UtcNow.AddHours(-$HoursBack)

Write-Host "Looking for archives newer than $($cutoff.ToString('yyyy-MM-dd HH:mm:ss')) UTC"

# Track download results across all datasets.
$totalDownloaded = 0
$totalSkipped = 0
$totalFailed = 0

foreach ($dataset in $datasets) {
    # Create a separate archive directory for the current dataset.
    $datasetArchiveFolder = Join-Path $archiveRoot $dataset.Folder

    New-Item -ItemType Directory -Force -Path $datasetArchiveFolder |
        Out-Null

    Write-Host ""
    Write-Host "Processing $($dataset.Name)..."

    # Find archives matching the dataset's filename pattern and time window.
    # Read the master file line by line to avoid loading the entire file into memory.
    $matchingArchives = @()
    $latestTimestamp = [DateTime]::MinValue

    foreach ($line in [System.IO.File]::ReadLines($masterListPath)) {
        # Master file list entries contain metadata followed by a URL.
        $parts = $line -split "\s+"

        # Ignore entries that do not contain the expected minimum fields.
        if ($parts.Count -lt 3) {
            continue
        }

        # Extract the archive URL and its filename.
        $url = $parts[-1]
        $fileName = [System.IO.Path]::GetFileName($url)

        # Keep only archives belonging to the current dataset.
        if ($fileName -notmatch $dataset.Pattern) {
            continue
        }

        # Extract the 14-digit timestamp at the beginning of the filename.
        if ($fileName -notmatch '^(\d{14})') {
            continue
        }

        # Parse the filename timestamp using the expected GDELT format
        # and convert it to UTC for comparison with the cutoff.
        $timestamp = [DateTime]::ParseExact(
            $Matches[1],
            "yyyyMMddHHmmss",
            [Globalization.CultureInfo]::InvariantCulture,
            [Globalization.DateTimeStyles]::AssumeUniversal
        ).ToUniversalTime()

        # Keep track of the newest timestamp found for this dataset.
        if ($timestamp -gt $latestTimestamp) {
            $latestTimestamp = $timestamp
        }

        # Include archives whose timestamps fall within the requested window.
        if ($timestamp -ge $cutoff) {
            $matchingArchives += [PSCustomObject]@{
                Timestamp = $timestamp
                Url = $url
                FileName = $fileName
            }
        }
    }

    # Refuse to continue if the master file does not contain recent entries.
    if ($latestTimestamp -lt $cutoff) {
        throw "No recent $($dataset.Name) archives were found. Latest entry in master file: $latestTimestamp UTC. Check the master file download."
    }

    # Process the newest matching archives first.
    $matchingArchives = @($matchingArchives | Sort-Object Timestamp -Descending)

    Write-Host "Latest archive in master file: $($latestTimestamp.ToString('yyyy-MM-dd HH:mm:ss')) UTC"
    Write-Host "Matching archives: $($matchingArchives.Count)"

    foreach ($item in $matchingArchives) {
        # Construct the destination path for the current archive.
        $destination = Join-Path $datasetArchiveFolder $item.FileName

        # Skip downloads for archives that already exist locally.
        if (Test-Path -LiteralPath $destination -PathType Leaf) {
            Write-Host "Already downloaded: $($item.FileName)"
            $totalSkipped++
            continue
        }

        Write-Host "Downloading $($item.FileName)"

        try {
            # Download to a temporary filename so an incomplete download
            # is not mistaken for a completed archive.
            $partialPath = "$destination.partial"

            Invoke-WebRequest `
                -Uri $item.Url `
                -OutFile $partialPath

            # Rename the temporary file after the download succeeds.
            Move-Item `
                -LiteralPath $partialPath `
                -Destination $destination

            $totalDownloaded++
        }
        catch {
            # Remove any partial download left behind by a failed request.
            Remove-Item "$destination.partial" `
                -Force `
                -ErrorAction SilentlyContinue

            # Report the failure and continue processing other archives.
            Write-Warning "Failed to download $($item.Url): $($_.Exception.Message)"
            $totalFailed++
        }
    }
}

# Report completion and the location of the downloaded archives.
Write-Host ""
Write-Host "========================================"
Write-Host "GDELT Download Complete"
Write-Host "========================================"
Write-Host "Hours searched: $HoursBack"
Write-Host "Downloaded:     $totalDownloaded"
Write-Host "Already had:    $totalSkipped"
Write-Host "Failed:         $totalFailed"
Write-Host "Archives:       $archiveRoot"
