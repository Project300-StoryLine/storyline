# Stop the script whenever a PowerShell command produces a terminating error.
# This prevents the script from continuing with incomplete or invalid data.
$ErrorActionPreference = "Stop"

# ---------------------------------------------------------------------------
# FILE PATHS
# ---------------------------------------------------------------------------

# Resolve the repository root relative to this script's directory.
$root = Split-Path -Parent $PSScriptRoot
$dataRoot = Join-Path $root "data"
$referenceDirectory = Join-Path $dataRoot "reference"

# Define the input file containing GDELT's theme codes and occurrence counts.
$inputPath = Join-Path $referenceDirectory "LOOKUP-GKGTHEMES.TXT"

# Define where the generated JSON theme dictionary will be saved.
$outputPath = Join-Path $referenceDirectory "gkg-theme-dictionary.json"

# Stop execution if the original GDELT lookup file cannot be found.
if (-not (Test-Path -LiteralPath $inputPath -PathType Leaf)) {
    throw "Lookup file not found: $inputPath"
}

# ---------------------------------------------------------------------------
# FUNCTION: ConvertTo-ReadableWords
# ---------------------------------------------------------------------------

# Converts a raw GDELT theme code or its suffix into more readable text.
#
# For example:
# WORLD_INSECTS becomes World Insects
# PORTUGUESE becomes Portuguese
#
# GDELT codes sometimes contain abbreviations or joined words that ordinary
# title casing does not format correctly. The replacement dictionaries below
# handle known exceptions.
function ConvertTo-ReadableWords([string]$text) {

    # Replace one or more consecutive underscores with a single space.
    $text = $text -replace "_+", " "

    # Remove whitespace from the beginning and end of the text.
    $text = $text.Trim()

    # Convert the text to lowercase before applying title case.
    # InvariantCulture ensures that the lowercase conversion does not depend
    # on the computer's regional language settings.
    $text = $text.ToLowerInvariant()

    # Convert the text into title case, capitalising the beginning of words.
    $text = (Get-Culture).TextInfo.ToTitleCase($text)

    # Restore common abbreviations, names and known joined words.
    # These replacements correct cases where ordinary title casing would
    # produce an undesirable result.
    $replacements = [ordered]@{
        "Ict"              = "ICT"
        "Us "              = "U.S. "
        "Us-"              = "U.S.-"
        "Epu "             = "EPU "
        "Ungp "            = "UNGP "
        "Crisislex"        = "CrisisLex"
        "Msm"              = "MSM"
        "Wellbeing"        = "Well-being"
        "Dieselprice"      = "Diesel Price"
        "Gasolineprice"    = "Gasoline Price"
        "Heatingoil"       = "Heating Oil"
        "Fuelprices"       = "Fuel Prices"
        "Worldlanguages"   = "World Languages"
        "Pointsofinterest" = "Points of Interest"
        "Worldarachnids"   = "World Arachnids"
        "Worldinsects"     = "World Insects"
        "Worldbirds"       = "World Birds"
        "Worldfish"        = "World Fish"
        "Worldreptiles"    = "World Reptiles"
        "Worldcrustaceans" = "World Crustaceans"
        "Chronicdisease"   = "Chronic Disease"
        "Foodstaples"      = "Food Staples"
        "Aidgroups"        = "Aid Groups"
        "Specialissues"    = "Special Issues"
        "And"              = "and"
        "Of"               = "of"
        "For"              = "for"
        "The"              = "the"
    }

    # Process each replacement in the ordered dictionary.
    # Replace() searches for the specified text and substitutes its corrected
    # version wherever it occurs.
    foreach ($key in $replacements.Keys) {
        $text = $text.Replace($key, $replacements[$key])
    }

    # Preserve conventional capitalisation for abbreviations after title casing.
    # These regular expressions match complete words rather than parts of words.
    $text = $text -replace '\bMsm\b', 'MSM'
    $text = $text -replace '\bIct\b', 'ICT'
    $text = $text -replace '\bUs\b', 'U.S.'
    $text = $text -replace '\bUn\b', 'UN'
    $text = $text -replace '\bEpu\b', 'EPU'
    $text = $text -replace '\bUngp\b', 'UNGP'

    # Define additional corrections for words that GDELT sometimes joins
    # together without spaces.
    $joinedWordReplacements = [ordered]@{
        "Updatessympathy"  = "Updates Sympathy"
        "Dieselprice"      = "Diesel Price"
        "Gasolineprice"    = "Gasoline Price"
        "Heatingoil"       = "Heating Oil"
        "Fuelprices"       = "Fuel Prices"
        "Worldlanguages"   = "World Languages"
        "Worldcrustaceans" = "World Crustaceans"
        "Worldarachnids"   = "World Arachnids"
        "Worldinsects"     = "World Insects"
        "Worldbirds"       = "World Birds"
        "Worldfish"        = "World Fish"
        "Worldreptiles"    = "World Reptiles"
        "Foodstaples"      = "Food Staples"
        "Aidgroups"        = "Aid Groups"
        "Specialissues"    = "Special Issues"
        "Chronicdisease"   = "Chronic Disease"
    }

    # Apply the joined-word corrections.
    foreach ($key in $joinedWordReplacements.Keys) {
        $text = $text.Replace($key, $joinedWordReplacements[$key])
    }

    # Collapse adjacent repeated words.
    # For example, "Migration Fear Fear" becomes "Migration Fear".
    #
    # \b identifies word boundaries.
    # (\w+) captures a word.
    # (\s+\1\b)+ matches one or more repetitions of that captured word,
    # including the whitespace separating the repetitions.
    $text = $text -replace '\b(\w+)(\s+\1\b)+', '$1'

    # Return the cleaned and formatted text to whichever part of the script
    # called this function.
    return $text
}

# ---------------------------------------------------------------------------
# FUNCTION: Get-ThemeLabel
# ---------------------------------------------------------------------------

# Determines the appropriate readable label for a GDELT theme code.
#
# Some codes have specific labels, while others belong to larger theme
# families. Regular expressions allow the script to identify these families
# without requiring an individual mapping for every possible code.
function Get-ThemeLabel([string]$code) {

    # Define exact mappings for known family-level codes.
    # These codes represent categories themselves rather than a specific
    # theme within a category.
    $exactLabels = @{
        "TAX_FNCACT"             = "Functional Role"
        "TAX_ETHNICITY"          = "Ethnicity"
        "TAX_WORLDLANGUAGES"     = "World Languages"
        "TAX_WORLDMAMMALS"       = "World Mammals"
        "TAX_WORLDINSECTS"       = "World Insects"
        "TAX_WORLDBIRDS"         = "World Birds"
        "TAX_WORLDFISH"          = "World Fish"
        "TAX_WORLDREPTILES"      = "World Reptiles"
        "TAX_WORLDCRUSTACEANS"   = "World Crustaceans"
        "TAX_WORLDARACHNIDS"     = "World Arachnids"
        "TAX_DISEASE"            = "Disease"
        "TAX_RELIGION"           = "Religion"
        "TAX_ECON"               = "Economic Topic"
        "TAX_FOODSTAPLES"        = "Food Staples"
        "TAX_POLITICAL_PARTY"    = "Political Party"
        "SOC_POINTSOFINTEREST"   = "Points of Interest"
        "CRISISLEX_CRISISLEXREC" = "CrisisLex: Crisis-Related Term"
        "EPU_POLICY"             = "Economic Policy"
        "EPU_ECONOMY"            = "Economy"
        "EPU_UNCERTAINTY"        = "Economic Policy Uncertainty"
        "EPU_POLICY_POLICY"      = "Economic Policy"
        "USPEC_POLICY1"          = "U.S.-Specific: Policy 1"
        "USPEC_UNCERTAINTY1"     = "U.S.-Specific: Uncertainty 1"
        "USPEC_POLITICS_GENERAL1" = "U.S.-Specific: General Politics 1"
        "MEDIA_MSM"              = "Mainstream Media"
        "ECON_DIESELPRICE"       = "Economy: Diesel Price"
        "ECON_GASOLINEPRICE"     = "Economy: Gasoline Price"
        "ECON_HEATINGOIL"        = "Economy: Heating Oil"
        "FUELPRICES"             = "Fuel Prices"
        "EPU_ECONOMY_HISTORIC"   = "Historical Economic Conditions"
    }

    # Check whether the supplied code has an exact mapping.
    # If it does, return that label immediately without applying the
    # more general matching rules below.
    if ($exactLabels.ContainsKey($code)) {
        return $exactLabels[$code]
    }

    # World Bank theme codes contain a numeric identifier followed by a
    # readable name.
    #
    # Example:
    # WB_696_PUBLIC_SECTOR_MANAGEMENT
    #
    # The regular expression captures everything after the numeric identifier.
    if ($code -match '^WB_\d+_(.+)$') {
        return ConvertTo-ReadableWords $Matches[1]
    }

    # Define regular expression rules for identifying theme families.
    #
    # Each rule contains:
    # Pattern: The regular expression used to recognise a theme code.
    # Label:   The category name used in the generated description.
    #
    # More specific patterns must appear before general patterns because
    # the script uses the first matching rule.
    $rules = @(
        @{ Pattern = '^TAX_FNCACT_(.+)$';            Label = 'Functional Role' }
        @{ Pattern = '^TAX_WORLDLANGUAGES_(.+)$';    Label = 'Language' }
        @{ Pattern = '^TAX_ETHNICITY_(.+)$';         Label = 'Ethnicity' }
        @{ Pattern = '^TAX_WORLDMAMMALS_(.+)$';      Label = 'Mammal' }
        @{ Pattern = '^TAX_WORLDFISH_(.+)$';         Label = 'Fish' }
        @{ Pattern = '^TAX_WORLDINSECTS_(.+)$';      Label = 'Insect' }
        @{ Pattern = '^TAX_WORLDBIRDS_(.+)$';        Label = 'Bird' }
        @{ Pattern = '^TAX_WORLDREPTILES_(.+)$';     Label = 'Reptile' }
        @{ Pattern = '^TAX_WORLDCRUSTACEANS_(.+)$';  Label = 'Crustacean' }
        @{ Pattern = '^TAX_WORLDARACHNIDS_(.+)$';    Label = 'Arachnid' }
        @{ Pattern = '^TAX_DISEASE_(.+)$';           Label = 'Disease' }
        @{ Pattern = '^TAX_CHRONICDISEASE_(.+)$';    Label = 'Chronic Disease' }
        @{ Pattern = '^TAX_RELIGION_(.+)$';          Label = 'Religion' }
        @{ Pattern = '^TAX_TERROR_GROUP_(.+)$';      Label = 'Terror Group' }
        @{ Pattern = '^TAX_AIDGROUPS_(.+)$';         Label = 'Aid Group' }
        @{ Pattern = '^TAX_SPECIAL_ISSUES_(.+)$';    Label = 'Special Issue' }
        @{ Pattern = '^TAX_POLITICAL_PARTY_(.+)$';   Label = 'Political Party' }
        @{ Pattern = '^TAX_MILITARY_TITLE_(.+)$';    Label = 'Military Title' }
        @{ Pattern = '^TAX_WEAPONS_(.+)$';           Label = 'Weapon' }
        @{ Pattern = '^TAX_FOODSTAPLES_(.+)$';       Label = 'Food Staple' }
        @{ Pattern = '^TAX_ECON_(.+)$';              Label = 'Economic Topic' }
        @{ Pattern = '^TAX_(.+)$';                   Label = 'Taxonomy' }
        @{ Pattern = '^CRISISLEX_C(\d+)_(.+)$';      Label = 'CrisisLex Category' }
        @{ Pattern = '^CRISISLEX_T(\d+)_(.+)$';      Label = 'CrisisLex Term' }
        @{ Pattern = '^CRISISLEX_O(\d+)_(.+)$';      Label = 'CrisisLex Other' }
        @{ Pattern = '^CRISISLEX_(.+)$';             Label = 'CrisisLex' }
        @{ Pattern = '^EPU_POLICY_(.+)$';            Label = 'Economic Policy' }
        @{ Pattern = '^EPU_CATS_(.+)$';              Label = 'Economic Policy Uncertainty Category' }
        @{ Pattern = '^EPU_ECONOMY_(.+)$';           Label = 'Economic Topic' }
        @{ Pattern = '^EPU_(.+)$';                   Label = 'Economic Policy Uncertainty' }
        @{ Pattern = '^UNGP_(.+)$';                  Label = 'UN Guiding Principles' }
        @{ Pattern = '^USPEC_POLITICS_(.+)$';        Label = 'U.S.-Specific Politics' }
        @{ Pattern = '^USPEC_(.+)$';                 Label = 'U.S.-Specific' }
        @{ Pattern = '^SOC_POINTSOFINTEREST_(.+)$';  Label = 'Point of Interest' }
        @{ Pattern = '^SOC_(.+)$';                   Label = 'Social' }
        @{ Pattern = '^ECON_(.+)$';                  Label = 'Economy' }
        @{ Pattern = '^NATURAL_DISASTER_(.+)$';      Label = 'Natural Disaster' }
        @{ Pattern = '^NATURAL_DISASTER$';          Label = 'Natural Disaster' }
        @{ Pattern = '^MEDIA_(.+)$';                 Label = 'Media' }
        @{ Pattern = '^ENV_(.+)$';                   Label = 'Environment' }
    )

    # Check the theme code against each rule in order.
    foreach ($rule in $rules) {
        if ($code -match $rule.Pattern) {

            # PowerShell automatically populates the $Matches variable
            # when the -match operator successfully matches a regular expression.
            #
            # The captured groups contain the portions of the code identified
            # by parentheses in the regular expression.
            #
            # Extract the final captured group, which represents the theme
            # description following its category prefix.
            $suffix = $Matches[$Matches.Count - 1]

            # CrisisLex codes contain a numeric category identifier that
            # should not appear in the readable description.
            #
            # For example:
            # CRISISLEX_C07_SAFETY
            #
            # The replacement expression captures only the text after C07.
            if ($code -match '^CRISISLEX_[CTO]\d+_(.+)$') {
                $suffix = $Matches[1]
            }

            # Convert the extracted theme description into readable words.
            $readable = ConvertTo-ReadableWords $suffix

            # Combine the category label and readable description.
            # Example: Functional Role: President
            return "$($rule.Label): $readable"
        }
    }

    # If no exact mapping or regular expression rule matches the code,
    # use the general text-formatting function as a fallback.
    #
    # This produces a readable rendering, but does not guarantee that
    # the resulting description is an officially verified definition.
    return ConvertTo-ReadableWords $code
}

# ---------------------------------------------------------------------------
# EXPLICIT LABEL CODES
# ---------------------------------------------------------------------------

# Maintain a list of codes that have an explicitly defined label in
# Get-ThemeLabel().
#
# This list is used later to identify how each generated label was produced.
# It is kept separately because the function's internal variables are not
# directly available in the main script scope.
$explicitLabelCodes = @(
    "TAX_FNCACT",
    "TAX_ETHNICITY",
    "TAX_WORLDLANGUAGES",
    "TAX_WORLDMAMMALS",
    "TAX_WORLDINSECTS",
    "TAX_WORLDBIRDS",
    "TAX_WORLDFISH",
    "TAX_WORLDREPTILES",
    "TAX_WORLDCRUSTACEANS",
    "TAX_WORLDARACHNIDS",
    "TAX_DISEASE",
    "TAX_RELIGION",
    "TAX_ECON",
    "TAX_FOODSTAPLES",
    "TAX_POLITICAL_PARTY",
    "SOC_POINTSOFINTEREST",
    "CRISISLEX_CRISISLEXREC",
    "EPU_POLICY",
    "EPU_ECONOMY",
    "EPU_UNCERTAINTY",
    "EPU_POLICY_POLICY",
    "USPEC_POLICY1",
    "USPEC_UNCERTAINTY1",
    "USPEC_POLITICS_GENERAL1",
    "MEDIA_MSM",
    "ECON_DIESELPRICE",
    "ECON_GASOLINEPRICE",
    "ECON_HEATINGOIL",
    "FUELPRICES",
    "EPU_ECONOMY_HISTORIC"
)

# ---------------------------------------------------------------------------
# INITIALISE COLLECTIONS
# ---------------------------------------------------------------------------

# Create a strongly typed generic List to hold the generated theme objects.
# Each object will eventually become one entry in the JSON dictionary.
$entries = [System.Collections.Generic.List[object]]::new()

# Create a HashSet to track theme codes that have already been processed.
#
# A HashSet only allows unique values.
# OrdinalIgnoreCase means that codes are considered duplicates even if
# their letter casing differs.
$seen = [System.Collections.Generic.HashSet[string]]::new(
    [System.StringComparer]::OrdinalIgnoreCase
)

# ---------------------------------------------------------------------------
# READ AND PROCESS THE GDELT LOOKUP FILE
# ---------------------------------------------------------------------------

# Read the lookup file one line at a time.
# ReadLines() avoids loading the entire file into memory at once.
foreach ($line in [System.IO.File]::ReadLines($inputPath)) {

    # Ignore blank lines.
    if ([string]::IsNullOrWhiteSpace($line)) {
        continue
    }

    # Each lookup entry is expected to contain a theme code and an
    # occurrence count separated by a tab character.
    #
    # -split divides the line into two parts.
    # The value 2 ensures that splitting stops after the first tab,
    # leaving the remainder of the line together.
    $parts = $line -split "`t", 2

    # Ignore lines that do not contain both expected fields.
    if ($parts.Count -ne 2) {
        continue
    }

    # Extract the theme code from the first field and remove surrounding
    # whitespace.
    $code = $parts[0].Trim()

    # Initialise the occurrence count as a 64-bit integer.
    $count = 0L

    # Check that the theme code is not empty and that the occurrence count
    # can be converted into a valid integer.
    #
    # TryParse() attempts the conversion without throwing an exception.
    # It returns false if the supplied text is not a valid integer.
    if (
        -not $code -or
        -not [long]::TryParse($parts[1].Trim(), [ref]$count)
    ) {
        continue
    }

    # Attempt to add the code to the HashSet.
    #
    # HashSet.Add() returns true when a new value is added.
    # It returns false when the value already exists.
    #
    # This prevents duplicate theme codes from appearing in the output.
    if (-not $seen.Add($code)) {
        continue
    }

    # Generate a human-readable label for the current theme code.
    $label = Get-ThemeLabel $code

    # Identify how the label was generated.
    #
    # embedded-name: The readable name was already included in the code.
    # explicit-label: The code has a manually defined exact mapping.
    # rule-generated: The label was created using a regular expression rule.
    $labelSource = if ($code -match '^WB_\d+_.+$') {
        "embedded-name"
    }
    elseif ($code -in $explicitLabelCodes) {
        "explicit-label"
    }
    else {
        "rule-generated"
    }

    # Create an object containing the original code and its generated
    # descriptive information.
    #
    # Each object will become an individual entry in the JSON dictionary.
    $entries.Add([PSCustomObject]@{
        code               = $code
        label              = $label
        occurrenceCount    = $count
        labelSource        = $labelSource
        verificationStatus = "unverified"
    })
}

# ---------------------------------------------------------------------------
# PREPARE THE OUTPUT DIRECTORY
# ---------------------------------------------------------------------------

# Check whether the output directory exists.
# If it does not, create it so the JSON file can be written successfully.
if (-not (Test-Path -LiteralPath $referenceDirectory -PathType Container)) {
    New-Item `
        -ItemType Directory `
        -Path $referenceDirectory `
        -Force |
        Out-Null
}

# ---------------------------------------------------------------------------
# GENERATE THE JSON DICTIONARY
# ---------------------------------------------------------------------------

# Convert the collection of PowerShell objects into JSON.
#
# -InputObject supplies the entries to convert.
# @($entries) ensures the collection is treated as an array,
# including when it contains only one entry.
# -Depth 4 allows the conversion to include nested object properties
# up to the specified depth.
$json = ConvertTo-Json -InputObject @($entries) -Depth 4

# Write the generated JSON to the output file.
#
# UTF8Encoding(false) specifies UTF-8 encoding without a byte order mark (BOM).
# This is useful when the JSON file will be consumed by other applications,
# including the frontend.
[System.IO.File]::WriteAllText(
    $outputPath,
    $json,
    [System.Text.UTF8Encoding]::new($false)
)

# ---------------------------------------------------------------------------
# DISPLAY GENERATION RESULTS
# ---------------------------------------------------------------------------

# Display a summary of the generated dictionary.
Write-Host "`n--- Theme Dictionary Generated ---"
Write-Host "Entries: $($entries.Count)"
Write-Host "Output:  $outputPath"

# Display a selection of example theme labels.
# These examples help us quickly inspect whether the formatting rules
# are producing the expected results.
Write-Host "`n--- Sample Labels ---"

# Define theme codes that we want to inspect in the output.
$sampleCodes = @(
    "TAX_FNCACT",
    "TAX_FNCACT_PRESIDENT",
    "TAX_ETHNICITY",
    "TAX_WORLDLANGUAGES_PORTUGUESE",
    "SOC_POINTSOFINTEREST",
    "SOC_POINTSOFINTEREST_SCHOOL",
    "CRISISLEX_C07_SAFETY",
    "CRISISLEX_T03_DEAD",
    "EPU_POLICY",
    "EPU_POLICY_GOVERNMENT",
    "EPU_POLICY_POLICY",
    "EPU_CATS_MIGRATION_FEAR_FEAR",
    "USPEC_POLITICS_GENERAL1",
    "WB_696_PUBLIC_SECTOR_MANAGEMENT",
    "TAX_ECON_PRICE",
    "ECON_DIESELPRICE",
    "ECON_GASOLINEPRICE",
    "ECON_HEATINGOIL",
    "FUELPRICES",
    "MEDIA_MSM",
    "TAX_FOODSTAPLES",
    "TAX_FOODSTAPLES_RICE",
    "EDUCATION"
)

# Filter the generated entries to include only the selected sample codes.
# Format-Table displays the selected properties in a readable console table.
$entries |
    Where-Object { $_.code -in $sampleCodes } |
    Format-Table code, label, labelSource, verificationStatus -AutoSize