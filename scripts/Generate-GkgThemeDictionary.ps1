$ErrorActionPreference = "Stop"

# ---------------------------------------------------------------------------
# FILE PATHS
# ---------------------------------------------------------------------------

$root = Split-Path -Parent $PSScriptRoot
$dataRoot = Join-Path $root "data"
$referenceDirectory = Join-Path $dataRoot "reference"
$inputPath = Join-Path $referenceDirectory "LOOKUP-GKGTHEMES.TXT"
$outputPath = Join-Path $referenceDirectory "gkg-theme-dictionary.json"

if (-not (Test-Path -LiteralPath $inputPath -PathType Leaf)) {
    throw "Lookup file not found: $inputPath"
}

# ---------------------------------------------------------------------------
# FUNCTION: ConvertTo-ReadableWords
# ---------------------------------------------------------------------------

function ConvertTo-ReadableWords([string]$text) {

    $text = $text -replace '_+', ' '
    $text = $text.Trim()
    $text = $text.ToLowerInvariant()
    $text = (Get-Culture).TextInfo.ToTitleCase($text)

    # -----------------------------------------------------------------------
    # JOINED-WORD AND READABILITY CORRECTIONS
    # -----------------------------------------------------------------------

    $wordCorrections = [ordered]@{

        # General GDELT terminology
        "Worldcurrencies"             = "World Currencies"
        "Worldlanguages"              = "World Languages"
        "Worldarachnids"              = "World Arachnids"
        "Worldinsects"                = "World Insects"
        "Worldbirds"                  = "World Birds"
        "Worldfish"                   = "World Fish"
        "Worldreptiles"               = "World Reptiles"
        "Worldcrustaceans"            = "World Crustaceans"
        "Worldmammals"                = "World Mammals"
        "Pointsofinterest"            = "Points of Interest"

        # Economy and financial terminology
        "Centralbank"                 = "Central Bank"
        "Developmentorgs"              = "Development Organisations"
        "Oilprice"                    = "Oil Price"
        "Moneylaundering"              = "Money Laundering"
        "Electricalgeneration"          = "Electrical Generation"
        "Freetrade"                    = "Free Trade"
        "Middleclass"                  = "Middle Class"
        "Emergingecon"                = "Emerging Economy"
        "Foreigninvest"                = "Foreign Investment"
        "Workingclass"                = "Working Class"
        "Goldprice"                    = "Gold Price"
        "Electricalgrid"              = "Electrical Grid"
        "Electricalprice"             = "Electrical Price"
        "Earningsreport"              = "Earnings Report"
        "Natgasprice"                 = "Natural Gas Price"
        "Electricaldemand"             = "Electrical Demand"
        "Foreignbanks"                = "Foreign Banks"
        "Identitytheft"               = "Identity Theft"
        "Pricecontrol"                = "Price Control"
        "Pricegouge"                  = "Price Gouging"
        "Pricemanipulation"           = "Price Manipulation"
        "Counterfeitmoney"            = "Counterfeit Money"
        "Electricalloadshedding"      = "Electrical Load Shedding"
        "Heatingoilprice"             = "Heating Oil Price"
        "Freetradeagreements"         = "Free Trade Agreements"
        "Worldbank"                   = "World Bank"
        "Stockmarket"                 = "Stock Market"
        "Dieselprice"                = "Diesel Price"
        "Gasolineprice"              = "Gasoline Price"
        "Heatingoil"                  = "Heating Oil"
        "Fuelprices"                 = "Fuel Prices"
        "Foodstaples"                = "Food Staples"
        "Aidgroups"                  = "Aid Groups"
        "Developmentaid"              = "Development Aid"
        "Suspiciousactivityreport"     = "Suspicious Activity Report"

        # Economic and political abbreviations
        "Usaid"                       = "USAID"
        "Ipo"                          = "IPO"
        "Mou"                          = "MOU"
        "Tpp"                          = "TPP"
        "Asean"                        = "ASEAN"
        "Nafta"                        = "NAFTA"
        "Ttip"                         = "TTIP"
        "Cisfta"                       = "CISFTA"

        # Social terminology
        "Expressregret"               = "Express Regret"
        "Ussecurityagencies"           = "U.S. Security Agencies"
        "Emergingtech"                = "Emerging Technology"
        "Trafficaccident"             = "Traffic Accident"
        "Diplomrecog"                = "Diplomatic Recognition"
        "Econcoop"                    = "Economic Cooperation"
        "Refugeecamp"                = "Refugee Camp"
        "Agingpopulation"             = "Aging Population"
        "Expresssupport"               = "Express Support"
        "Technologysector"             = "Technology Sector"
        "Suspiciousactivity"          = "Suspicious Activity"
        "Policemilitarization"         = "Police Militarization"
        "Earlymarriage"               = "Early Marriage"
        "Suspiciouspeople"            = "Suspicious People"
        "Intelsharing"                = "Intelligence Sharing"
        "Aidassistance"               = "Aid Assistance"
        "Degradingtreatment"           = "Degrading Treatment"
        "Selfimmolation"               = "Self-Immolation"
        "Massmigration"               = "Mass Migration"
        "Childsoldier"               = "Child Soldier"
        "Servicedisruption"           = "Service Disruption"
        "Forcedrelocation"            = "Forced Relocation"
        "Judicialcoop"                = "Judicial Cooperation"
        "Burialpractices"            = "Burial Practices"
        "Counterfeitfood"             = "Counterfeit Food"
        "Diplomcoop"                 = "Diplomatic Cooperation"
        "Indservitude"                = "Indentured Servitude"
        "Sexjihad"                    = "Sex Jihad"

        # Environment and energy
        "Climatechange"               = "Climate Change"
        "Naturalgas"                  = "Natural Gas"
        "Windpower"                   = "Wind Power"
        "Speciesendangered"            = "Endangered Species"
        "Nuclearpower"                = "Nuclear Power"
        "Carboncapture"               = "Carbon Capture"
        "Speciesextinct"               = "Extinct Species"
        "Biofuel"                     = "Biofuel"
        "Agriculharminsects"          = "Agricultural Harmful Insects"

        # Disease and taxonomy
        "Plantdisease"                = "Plant Disease"
        "Chronicdisease"              = "Chronic Disease"
        "Specialdeath"                = "Special Death"

        # Final targeted corrections
        "Makestatement"               = "Make Statement"
        "Emergencyroom"                = "Emergency Room"
        "Sextransdisease"              = "Sexually Transmitted Disease"
        "Expresident"                  = "Ex-President"
        "Selfemployed"                 = "Self-Employed"

        # CrisisLex
        "Specialissues"                = "Special Issues"
        "Updatessympathy"             = "Updates and Sympathy"
        "Responseagenciesatcrisis"     = "Response Agencies at Crisis"
        "Missingfoundtrappedpeople"    = "Missing, Found or Trapped People"
        "Displacedrelocatedevacuated" = "Displaced, Relocated or Evacuated"
        "Servicesneededoffered"        = "Services Needed or Offered"
        "Needsof"                      = "Needs of"
    }

    foreach ($key in $wordCorrections.Keys) {
        $pattern = '\b' + [regex]::Escape($key) + '\b'
        $text = $text -replace $pattern, $wordCorrections[$key]
    }

    # -----------------------------------------------------------------------
    # ACRONYM AND CONVENTIONAL CASING CORRECTIONS
    # -----------------------------------------------------------------------

    $text = $text -replace '\bIct\b', 'ICT'
    $text = $text -replace '\bMsm\b', 'MSM'
    $text = $text -replace '\bEpu\b', 'EPU'
    $text = $text -replace '\bUngp\b', 'UNGP'
    $text = $text -replace '\bUn\b', 'UN'
    $text = $text -replace '\bUs\b', 'U.S.'
    $text = $text -replace '\bUsa\b', 'USA'
    $text = $text -replace '\bIpo\b', 'IPO'
    $text = $text -replace '\bMou\b', 'MOU'
    $text = $text -replace '\bTpp\b', 'TPP'
    $text = $text -replace '\bAsean\b', 'ASEAN'
    $text = $text -replace '\bNafta\b', 'NAFTA'
    $text = $text -replace '\bTtip\b', 'TTIP'
    $text = $text -replace '\bCisfta\b', 'CISFTA'
    $text = $text -replace '\bNato\b', 'NATO'
    $text = $text -replace '\bEu\b', 'EU'
    $text = $text -replace '\bImf\b', 'IMF'
    $text = $text -replace '\bWto\b', 'WTO'
    $text = $text -replace '\bWho\b', 'WHO'
    $text = $text -replace '\bWfp\b', 'WFP'
    $text = $text -replace '\bUnicef\b', 'UNICEF'
    $text = $text -replace '\bUnhcr\b', 'UNHCR'
    $text = $text -replace '\bOecd\b', 'OECD'
    $text = $text -replace '\bGdp\b', 'GDP'
    $text = $text -replace '\bFdi\b', 'FDI'
    $text = $text -replace '\bNgo\b', 'NGO'
    $text = $text -replace '\bNgos\b', 'NGOs'
    $text = $text -replace '\bUae\b', 'UAE'
    $text = $text -replace '\bUk\b', 'UK'
    $text = $text -replace '\bUkr\b', 'UKR'

    # Restore conventional casing for CrisisLex.
    $text = $text -replace '\bCrisislex\b', 'CrisisLex'

    # Lowercase common connecting words where appropriate.
    $text = $text -replace '\bAnd\b', 'and'
    $text = $text -replace '\bOf\b', 'of'
    $text = $text -replace '\bFor\b', 'for'
    $text = $text -replace '\bThe\b', 'the'

    # Collapse adjacent repeated words.
    $text = $text -replace '\b(\w+)(\s+\1\b)+', '$1'

    return $text
}

# ---------------------------------------------------------------------------
# FUNCTION: Get-ThemeLabel
# ---------------------------------------------------------------------------

function Get-ThemeLabel([string]$code) {

    # Exact mappings for known family-level codes and exceptions.
    $exactLabels = @{
        "TAX_FNCACT"                 = "Functional Role"
        "ARMEDCONFLICT"              = "Armed Conflict"
        "TAX_ETHNICITY"               = "Ethnicity"
        "TAX_WORLDLANGUAGES"          = "World Languages"
        "TAX_WORLDMAMMALS"           = "World Mammals"
        "TAX_WORLDINSECTS"           = "World Insects"
        "TAX_WORLDBIRDS"             = "World Birds"
        "TAX_WORLDFISH"              = "World Fish"
        "TAX_WORLDREPTILES"           = "World Reptiles"
        "TAX_WORLDCRUSTACEANS"        = "World Crustaceans"
        "TAX_WORLDARACHNIDS"          = "World Arachnids"
        "TAX_DISEASE"                 = "Disease"
        "TAX_RELIGION"                = "Religion"
        "TAX_ECON"                    = "Economic Topic"
        "TAX_FOODSTAPLES"             = "Food Staples"
        "TAX_POLITICAL_PARTY"         = "Political Party"
        "SOC_POINTSOFINTEREST"        = "Points of Interest"
        "CRISISLEX_CRISISLEXREC"      = "CrisisLex: Crisis-Related Term"
        "EPU_POLICY"                  = "Economic Policy"
        "EPU_ECONOMY"                = "Economy"
        "EPU_UNCERTAINTY"            = "Economic Policy Uncertainty"
        "EPU_POLICY_POLICY"           = "Economic Policy"
        "USPEC_POLICY1"               = "U.S.-Specific: Policy 1"
        "USPEC_UNCERTAINTY1"          = "U.S.-Specific: Uncertainty 1"
        "USPEC_POLITICS_GENERAL1"      = "U.S.-Specific: General Politics 1"
        "MEDIA_MSM"                  = "Mainstream Media"
        "ECON_DIESELPRICE"            = "Economy: Diesel Price"
        "ECON_GASOLINEPRICE"          = "Economy: Gasoline Price"
        "ECON_HEATINGOIL"             = "Economy: Heating Oil"
        "FUELPRICES"                 = "Fuel Prices"
        "EPU_ECONOMY_HISTORIC"       = "Historical Economic Conditions"

        # CrisisLex readability corrections
        "CRISISLEX_C03_WELLBEING_HEALTH" = "CrisisLex Category: Well-being and Health"
        "CRISISLEX_C04_LOGISTICS_TRANSPORT" = "CrisisLex Category: Logistics and Transport"
        "CRISISLEX_C06_WATER_SANITATION" = "CrisisLex Category: Water and Sanitation"
        "CRISISLEX_C02_NEEDSPROVIDE_FOOD" = "CrisisLex Category: Needs and Provision of Food"
        "CRISISLEX_T08_MISSINGFOUNDTRAPPEDPEOPLE" = "CrisisLex Term: Missing, Found or Trapped People"
        "CRISISLEX_T09_DISPLACEDRELOCATEDEVACUATED" = "CrisisLex Term: Displaced, Relocated or Evacuated"
        "CRISISLEX_T07_SERVICESNEEDEDOFFERED" = "CrisisLex Term: Services Needed or Offered"
        "CRISISLEX_T11_UPDATSSYMPATHY" = "CrisisLex Term: Updates and Sympathy"
        "CRISISLEX_O02_RESPONSEAGENCIESATCRISIS" = "CrisisLex Other: Response Agencies at Crisis"

        # Biological compound-name corrections
        "TAX_WORLDBIRDS_WHITENECKED_RAVEN" = "Bird: White-necked Raven"
        "TAX_WORLDBIRDS_CINNAMONCHESTED_BEEEATER" = "Bird: Cinnamon-chested Bee-eater"
        "TAX_WORLDBIRDS_SWALLOWTAILED_KITE" = "Bird: Swallow-tailed Kite"
        "TAX_WORLDBIRDS_YELLOWNOSED_ALBATROSS" = "Bird: Yellow-nosed Albatross"
    }

    if ($exactLabels.ContainsKey($code)) {
        return $exactLabels[$code]
    }

    # World Bank theme codes contain a numeric identifier followed by a name.
    if ($code -match '^WB_\d+_(.+)$') {
        return ConvertTo-ReadableWords $Matches[1]
    }

    # Theme family rules. More specific patterns must appear before general ones.
    $rules = @(
        @{ Pattern = '^TAX_FNCACT_(.+)$'; Label = 'Functional Role' }
        @{ Pattern = '^TAX_WORLDLANGUAGES_(.+)$'; Label = 'Language' }
        @{ Pattern = '^TAX_ETHNICITY_(.+)$'; Label = 'Ethnicity' }
        @{ Pattern = '^TAX_WORLDMAMMALS_(.+)$'; Label = 'Mammal' }
        @{ Pattern = '^TAX_WORLDFISH_(.+)$'; Label = 'Fish' }
        @{ Pattern = '^TAX_WORLDINSECTS_(.+)$'; Label = 'Insect' }
        @{ Pattern = '^TAX_WORLDBIRDS_(.+)$'; Label = 'Bird' }
        @{ Pattern = '^TAX_WORLDREPTILES_(.+)$'; Label = 'Reptile' }
        @{ Pattern = '^TAX_WORLDCRUSTACEANS_(.+)$'; Label = 'Crustacean' }
        @{ Pattern = '^TAX_WORLDARACHNIDS_(.+)$'; Label = 'Arachnid' }
        @{ Pattern = '^TAX_DISEASE_(.+)$'; Label = 'Disease' }
        @{ Pattern = '^TAX_CHRONICDISEASE_(.+)$'; Label = 'Chronic Disease' }
        @{ Pattern = '^TAX_RELIGION_(.+)$'; Label = 'Religion' }
        @{ Pattern = '^TAX_TERROR_GROUP_(.+)$'; Label = 'Terror Group' }
        @{ Pattern = '^TAX_AIDGROUPS_(.+)$'; Label = 'Aid Group' }
        @{ Pattern = '^TAX_SPECIAL_ISSUES_(.+)$'; Label = 'Special Issue' }
        @{ Pattern = '^TAX_POLITICAL_PARTY_(.+)$'; Label = 'Political Party' }
        @{ Pattern = '^TAX_MILITARY_TITLE_(.+)$'; Label = 'Military Title' }
        @{ Pattern = '^TAX_WEAPONS_(.+)$'; Label = 'Weapon' }
        @{ Pattern = '^TAX_FOODSTAPLES_(.+)$'; Label = 'Food Staple' }
        @{ Pattern = '^TAX_ECON_(.+)$'; Label = 'Economic Topic' }
        @{ Pattern = '^TAX_(.+)$'; Label = 'Taxonomy' }

        @{ Pattern = '^CRISISLEX_C(\d+)_(.+)$'; Label = 'CrisisLex Category' }
        @{ Pattern = '^CRISISLEX_T(\d+)_(.+)$'; Label = 'CrisisLex Term' }
        @{ Pattern = '^CRISISLEX_O(\d+)_(.+)$'; Label = 'CrisisLex Other' }
        @{ Pattern = '^CRISISLEX_(.+)$'; Label = 'CrisisLex' }

        @{ Pattern = '^EPU_POLICY_(.+)$'; Label = 'Economic Policy' }
        @{ Pattern = '^EPU_CATS_(.+)$'; Label = 'Economic Policy Uncertainty Category' }
        @{ Pattern = '^EPU_ECONOMY_(.+)$'; Label = 'Economic Topic' }
        @{ Pattern = '^EPU_(.+)$'; Label = 'Economic Policy Uncertainty' }

        @{ Pattern = '^UNGP_(.+)$'; Label = 'UN Guiding Principles' }
        @{ Pattern = '^USPEC_POLITICS_(.+)$'; Label = 'U.S.-Specific Politics' }
        @{ Pattern = '^USPEC_(.+)$'; Label = 'U.S.-Specific' }

        @{ Pattern = '^ACT_(.+)$'; Label = 'Act' }
        @{ Pattern = '^SLFID_(.+)$'; Label = 'SLFID' }
        @{ Pattern = '^MED_(.+)$'; Label = 'Medical' }
        @{ Pattern = '^HEALTH_(.+)$'; Label = 'Health' }

        @{ Pattern = '^SOC_POINTSOFINTEREST_(.+)$'; Label = 'Point of Interest' }
        @{ Pattern = '^SOC_(.+)$'; Label = 'Social' }
        @{ Pattern = '^ECON_(.+)$'; Label = 'Economy' }

        @{ Pattern = '^NATURAL_DISASTER_(.+)$'; Label = 'Natural Disaster' }
        @{ Pattern = '^NATURAL_DISASTER$'; Label = 'Natural Disaster' }

        @{ Pattern = '^MEDIA_(.+)$'; Label = 'Media' }
        @{ Pattern = '^ENV_(.+)$'; Label = 'Environment' }
    )

    foreach ($rule in $rules) {
        if ($code -match $rule.Pattern) {

            # Use the captured suffix as the theme description.
            $suffix = $Matches[1]

            # Remove numeric identifiers from CrisisLex labels.
            if ($code -match '^CRISISLEX_[CTO]\d+_(.+)$') {
                $suffix = $Matches[1]
            }

            $readable = ConvertTo-ReadableWords $suffix
            return "$($rule.Label): $readable"
        }
    }

    # Fallback for codes that do not match a known family.
    return ConvertTo-ReadableWords $code
}

# ---------------------------------------------------------------------------
# INITIALISE COLLECTIONS
# ---------------------------------------------------------------------------

$entries = [System.Collections.Generic.List[object]]::new()

$seen = [System.Collections.Generic.HashSet[string]]::new(
    [System.StringComparer]::OrdinalIgnoreCase
)

# ---------------------------------------------------------------------------
# READ AND PROCESS THE GDELT LOOKUP FILE
# ---------------------------------------------------------------------------

foreach ($line in [System.IO.File]::ReadLines($inputPath)) {

    if ([string]::IsNullOrWhiteSpace($line)) {
        continue
    }

    $parts = $line -split "`t", 2

    if ($parts.Count -ne 2) {
        continue
    }

    $code = $parts[0].Trim()
    $count = 0L

    if (
        -not $code -or
        -not [long]::TryParse($parts[1].Trim(), [ref]$count)
    ) {
        continue
    }

    if (-not $seen.Add($code)) {
        continue
    }

    $label = Get-ThemeLabel $code

    $entries.Add([PSCustomObject]@{
        code            = $code
        label           = $label
        occurrenceCount  = $count
    })
}

# ---------------------------------------------------------------------------
# PREPARE THE OUTPUT DIRECTORY
# ---------------------------------------------------------------------------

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

$json = ConvertTo-Json -InputObject @($entries) -Depth 4

[System.IO.File]::WriteAllText(
    $outputPath,
    $json,
    [System.Text.UTF8Encoding]::new($false)
)

# ---------------------------------------------------------------------------
# DISPLAY GENERATION RESULTS
# ---------------------------------------------------------------------------

Write-Host "`n--- Theme Dictionary Generated ---"
Write-Host "Entries: $($entries.Count)"
Write-Host "Output:  $outputPath"

Write-Host "`n--- Sample Labels ---"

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
    "EDUCATION",
    "ECON_CENTRALBANK",
    "ECON_DEVELOPMENTORGS",
    "ECON_OILPRICE",
    "ECON_MONEYLAUNDERING",
    "ECON_ELECTRICALGENERATION",
    "ECON_FREETRADE",
    "ECON_MIDDLECLASS",
    "ECON_EMERGINGECON",
    "ECON_FOREIGNINVEST",
    "ECON_WORKINGCLASS",
    "ECON_GOLDPRICE",
    "ECON_ELECTRICALGRID",
    "ECON_ELECTRICALPRICE",
    "ECON_EARNINGSREPORT",
    "ECON_NATGASPRICE",
    "ECON_ELECTRICALDEMAND",
    "ECON_FOREIGNBANKS",
    "ECON_IDENTITYTHEFT",
    "ECON_PRICECONTROL",
    "ECON_PRICEGOUGE",
    "ECON_PRICEMANIPULATION",
    "SOC_EXPRESSREGRET",
    "SOC_USSECURITYAGENCIES",
    "SOC_EMERGINGTECH",
    "SOC_TRAFFICACCIDENT",
    "SOC_DIPLOMRECOG",
    "SOC_ECONCOOP",
    "SOC_REFUGEECAMP",
    "SOC_AGINGPOPULATION",
    "SOC_EXPRESSSUPPORT",
    "SOC_TECHNOLOGYSECTOR",
    "SOC_SUSPICIOUSACTIVITY",
    "SOC_POLICEMILITARIZATION",
    "SOC_EARLYMARRIAGE",
    "SOC_SUSPICIOUSPEOPLE",
    "SOC_INTELSHARING",
    "SOC_AIDASSISTANCE",
    "SOC_DEGRADINGTREATMENT",
    "SOC_SELFIMMOLATION",
    "SOC_MASSMIGRATION",
    "SOC_CHILDSOLDIER",
    "SOC_SERVICEDISRUPTION",
    "SOC_FORCEDRELOCATION",
    "SOC_JUDICIALCOOP",
    "SOC_BURIALPRACTICES",
    "SOC_COUNTERFEITFOOD",
    "SOC_DIPLOMCOOP",
    "SOC_SEXJIHAD",
    "ACT_MAKESTATEMENT",
    "SLFID_ECONOMIC_DEVELOPMENTAID",
    "MED_EMERGENCYROOM",
    "HEALTH_SEXTRANSDISEASE",
    "ARMEDCONFLICT",
    "TAX_FNCACT_EXPRESIDENT",
    "TAX_FNCACT_SELFEMPLOYED",
    "ECON_SUSPICIOUSACTIVITYREPORT",
    "ENV_CLIMATECHANGE",
    "ENV_NATURALGAS",
    "ENV_WINDPOWER",
    "ENV_BIOFUEL",
    "ENV_SPECIESENDANGERED",
    "ENV_NUCLEARPOWER",
    "ENV_CARBONCAPTURE",
    "ENV_SPECIESEXTINCT"
)

$entries |
    Where-Object { $_.code -in $sampleCodes } |
    Format-Table code, label, occurrenceCount -AutoSize
