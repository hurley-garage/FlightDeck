$sourceDir = ".\InitialState"
$targetDir = ".\State"

if (-not (Test-Path -Path $sourceDir)) {
    Write-Error "Source directory '$sourceDir' does not exist."
    exit 1
}

# Recursively copy all files and folders, overwriting destination files
Copy-Item -Path "$sourceDir\*" -Destination $targetDir -Recurse -Force

Write-Host "State successfully reset from InitialState." -ForegroundColor Green