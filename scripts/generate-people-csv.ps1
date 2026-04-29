param(
    [string]$Output = 'data/people_5000.csv'
)

# Ensure output directory exists
$dir = Split-Path -Parent $Output
if (-not [string]::IsNullOrEmpty($dir)) {
    New-Item -ItemType Directory -Path $dir -Force | Out-Null
}

$rows = New-Object System.Collections.Generic.List[string]
$rows.Add('id, first_name, last_name, age, home-county')

$counties = @(
    'Orange',
    'Los Angeles',
    'King',
    'Cook',
    'Harris',
    'Maricopa',
    'San Diego',
    'Miami-Dade',
    'Bexar',
    'Clark'
)

for ($i = 1; $i -le 5000; $i++) {
    $first = "First$i"
    $last = "Last$i"
    # Age between 18 and 90
    $age = 18 + (($i * 7) % 73)
    $county = $counties[($i - 1) % $counties.Length]
    $rows.Add("$i, $first, $last, $age, $county")
}

# Write as UTF8 without BOM
[System.IO.File]::WriteAllLines($Output, $rows, [System.Text.Encoding]::UTF8)

Write-Output "Wrote $($rows.Count - 1) data lines to '$Output'"

