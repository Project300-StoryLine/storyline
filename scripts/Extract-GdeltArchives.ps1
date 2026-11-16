param(
    # Optionally extract only one dataset.
    # Supported values: all, gkg, events, mentions.
    [ValidateSet("all", "gkg", "events", "mentions")]
    [string]$Dataset = "all"
)

# Stop execution when a PowerShell command produces a terminating error.
$ErrorActionPreference = "Stop"

# Resolve the repository root relative to this script's directory.
$root = Split-Path -Parent $PSScriptRoot
$dataRoot = Join-Path $root "data"

# Define the archive and extraction directories.
$archiveRoot = Join-Path $dataRoot "archives"
$extractedRoot = Join-Path $dataRoot "extracted"

# Configure the archive folders and expected extracted filename patterns.
$datasets = @(
    @{
        Name = "gkg"
        Folder = "gkg"
        Pattern = "*.gkg.csv.zip"
        ExtractedPattern = "*.gkg.csv"
    },
    @{
        Name = "events"
        Folder = "events"
        Pattern = "*.export.CSV.zip"
        ExtractedPattern = "*.export.CSV"
    },
    @{
        Name = "mentions"
        Folder = "mentions"
        Pattern = "*.mentions.CSV.zip"
        ExtractedPattern = "*.mentions.CSV"
    }
)

# Create the extraction root if it does not already exist.
New-Item -ItemType Directory -Force -Path $extractedRoot |
    Out-Null

# Track extraction results across all datasets.
$totalExtracted = 0
$totalSkipped = 0
$totalFailed = 0

foreach ($datasetInfo in $datasets) {
    # Skip datasets that were not requested.
    if ($Dataset -ne "all" -and $Dataset -ne $datasetInfo.Name) {
        continue
    }

    # Resolve the source and destination directories.
    $archiveDirectory = Join-Path $archiveRoot $datasetInfo.Folder
    $destinationDirectory = Join-Path $extractedRoot $datasetInfo.Folder

    # Check that the archive directory exists.
    if (-not (Test-Path -LiteralPath $archiveDirectory -PathType Container)) {
        Write-Warning "Archive directory not found: $archiveDirectory"
        continue
    }

    # Create the destination directory if it does not already exist.
    New-Item `
        -ItemType Directory `
        -Force `
        -Path $destinationDirectory |
        Out-Null

    Write-Host ""
    Write-Host "Processing $($datasetInfo.Name)..."

    # Find ZIP archives belonging to the current dataset.
    $archives = @(
        Get-ChildItem `
            -LiteralPath $archiveDirectory `
            -Filter $datasetInfo.Pattern `
            -File |
            Sort-Object Name
    )

    Write-Host "Archives found: $($archives.Count)"

    foreach ($archive in $archives) {
        # Determine the expected extracted filename.
        $expectedFileName = $archive.Name -replace '\.zip$', ''
        $expectedFilePath = Join-Path $destinationDirectory $expectedFileName

        # Skip archives whose expected extracted file already exists.
        if (Test-Path -LiteralPath $expectedFilePath -PathType Leaf) {
            Write-Host "Already extracted: $expectedFileName"
            $totalSkipped++
            continue
        }

        # Create a temporary extraction directory for this archive.
        $tempDirectory = Join-Path `
            $env:TEMP `
            "Project300-GDELT-$([guid]::NewGuid().ToString('N'))"

        try {
            Write-Host "Extracting $($archive.Name)"

            New-Item `
                -ItemType Directory `
                -Force `
                -Path $tempDirectory |
                Out-Null

            # Extract the archive into the temporary directory.
            Expand-Archive `
                -LiteralPath $archive.FullName `
                -DestinationPath $tempDirectory `
                -Force

            # Locate the expected dataset file inside the archive.
            $extractedFiles = @(
                Get-ChildItem `
                    -LiteralPath $tempDirectory `
                    -Filter $datasetInfo.ExtractedPattern `
                    -File `
                    -Recurse
            )

            if ($extractedFiles.Count -ne 1) {
                throw "Expected one extracted dataset file, found $($extractedFiles.Count)."
            }

            # Move the extracted file into its final dataset directory.
            Move-Item `
                -LiteralPath $extractedFiles[0].FullName `
                -Destination $expectedFilePath

            Write-Host "Extracted: $expectedFileName"
            $totalExtracted++
        }
        catch {
            # Remove any incomplete destination file.
            Remove-Item `
                -LiteralPath $expectedFilePath `
                -Force `
                -ErrorAction SilentlyContinue

            # Report the failure and continue with other archives.
            Write-Warning "Failed to extract $($archive.Name): $($_.Exception.Message)"
            $totalFailed++
        }
        finally {
            # Remove the temporary extraction directory.
            if (Test-Path -LiteralPath $tempDirectory) {
                Remove-Item `
                    -LiteralPath $tempDirectory `
                    -Recurse `
                    -Force
            }
        }
    }
}

# Report completion and extraction results.
Write-Host ""
Write-Host "========================================"
Write-Host "GDELT Extraction Complete"
Write-Host "========================================"
Write-Host "Extracted: $totalExtracted"
Write-Host "Already had: $totalSkipped"
Write-Host "Failed: $totalFailed"
Write-Host "Extracted files: $extractedRoot"
Write-Host "Original ZIP archives have been retained."