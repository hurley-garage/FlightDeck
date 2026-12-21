$root = (Get-Location).Path
$out  = Join-Path $root "Directory_File_Structure.md"

# Refined exclusion array: Allows Directory_File_Structure.md to track itself
$excludeFiles = @(
    "Create_Directory_File_Structure.ps1",
    "Run_Powershell_Script_Directory_File_Structure.bat"
)

$lines = [System.Collections.Generic.List[string]]::new()

function Add-Tree {
    param(
        [Parameter(Mandatory = $true)]
        [string]$Path,

        [string]$Prefix = ""
    )

    $items = @(
        Get-ChildItem -LiteralPath $Path -Force |
        Where-Object {
            $_.Name -notin $excludeFiles
        } |
        Sort-Object `
            @{ Expression = { -not $_.PSIsContainer }; Ascending = $true },
            Name
    )

    for ($i = 0; $i -lt $items.Count; $i++) {

        $item = $items[$i]
        $last = ($i -eq ($items.Count - 1))

        if ($last) {
            $connector  = "\-- "
            $nextPrefix = "$Prefix    "
        }
        else {
            $connector  = "+-- "
            $nextPrefix = "$Prefix|   "
        }

        $lines.Add("$Prefix$connector$($item.Name)")

        if ($item.PSIsContainer) {
            Add-Tree -Path $item.FullName -Prefix $nextPrefix
        }
    }
}

# ------------------------------------------------------------
# MEMORY HEADER
# ------------------------------------------------------------

$lines.Add("MEMORY")
$lines.Add("|")
$lines.Add("\-- .\")

# ------------------------------------------------------------
# STARTUP STATE
# ------------------------------------------------------------

$startup = Join-Path $root ".\"

if (-not (Test-Path -LiteralPath $startup -PathType Container)) {
    Write-Error "STARTUP STATE directory not found: $startup"
    exit 1
}

Add-Tree -Path $startup -Prefix "    "

# ------------------------------------------------------------
# WRITE REFERENCE DOCUMENT
# ------------------------------------------------------------

Set-Content `
    -LiteralPath $out `
    -Value $lines `
    -Encoding UTF8

Write-Host ""
Write-Host "UPDATED: $out"
Write-Host "SOURCE:  $startup"
Write-Host ""
