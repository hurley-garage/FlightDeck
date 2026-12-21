$sandboxesRoot = "./Sandboxes"

if (Test-Path -Path $sandboxesRoot) {
    Get-ChildItem -Path $sandboxesRoot -Directory | ForEach-Object {
        $agentFolder = $_.FullName
        Get-ChildItem -Path $agentFolder -Recurse -Force | Remove-Item -Recurse -Force
        Write-Host "Cleared: $($_.Name)" -ForegroundColor Green
    }
    Write-Host "`nAll Sandboxes cleared successfully." -ForegroundColor Cyan
} else {
    Write-Host "Sandboxes root directory not found: $sandboxesRoot" -ForegroundColor Red
}