# setup-demo-book.ps1
# Creates the required Brain\Book\03_Chapters structure and placeholder files for FlightDeck demos.

$chaptersDir = Join-Path (Get-Location) "Brain\Book\03_Chapters"
New-Item -ItemType Directory -Force -Path $chaptersDir | Out-Null

$files = @(
    @{
        Name    = "Chapter_01_The_Spark.md"
        Content = "# Chapter 01: The Spark`r`n`r`n(Paste or add your Chapter 1 content here.)`r`n"
    },
    @{
        Name    = "Chapter_12_AI_Collaboration.md"
        Content = "# Chapter 12: AI Collaboration`r`n`r`n(Paste or add your Chapter 12 content here.)`r`n"
    },
    @{
        Name    = "Chapter_13_TruthEngine.md"
        Content = "# Chapter 13: TruthEngine`r`n`r`n(Paste or add your Chapter 13 content here.)`r`n"
    },
    @{
        Name    = "_Chapter_Manifest.md"
        Content = "# Chapter Manifest`r`n`r`n- Chapter_01_The_Spark.md`r`n- Chapter_12_AI_Collaboration.md`r`n- Chapter_13_TruthEngine.md`r`n"
    }
)

foreach ($file in $files) {
    $path = Join-Path $chaptersDir $file.Name
    if (-not (Test-Path $path)) {
        Set-Content -Path $path -Value $file.Content -Encoding UTF8
        Write-Host "Created: $path"
    } else {
        Write-Host "Already exists (skipped): $path"
    }
}
