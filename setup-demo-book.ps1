# setup-demo-book.ps1
# Creates the required Brain\Book\03_Chapters and legacy EXP_CuriosityRemains_Book
# structures and placeholder files for FlightDeck demos.

$rootDir = Get-Location

# 1. Brain\Book\03_Chapters (used by Job_Book_Reviewer.json)
$chaptersDir = Join-Path $rootDir "Brain\Book\03_Chapters"
New-Item -ItemType Directory -Force -Path $chaptersDir | Out-Null

$bookFiles = @(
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

foreach ($file in $bookFiles) {
    $path = Join-Path $chaptersDir $file.Name
    if (-not (Test-Path $path)) {
        Set-Content -Path $path -Value $file.Content -Encoding UTF8
        Write-Host "Created: $path"
    } else {
        Write-Host "Already exists (skipped): $path"
    }
}

# 2. Brain\Experiments\EXP_CuriosityRemains_Book (referenced by AgentConfigs, Job_Auditor, Job_Manager)
$expDir = Join-Path $rootDir "Brain\Experiments\EXP_CuriosityRemains_Book"
$step1Dir = Join-Path $expDir "EXP_CuriosityRemains_Book_STEP_1_Review"
New-Item -ItemType Directory -Force -Path $step1Dir | Out-Null

$expFiles = @(
    @{
        Dir     = $expDir
        Name    = "_Chapter_Manifest.md"
        Content = "# Chapter Manifest`r`n`r`n- Chapter_01_The_Spark.md`r`n- Chapter_12_AI_Collaboration.md`r`n- Chapter_13_TruthEngine.md`r`n"
    },
    @{
        Dir     = $step1Dir
        Name    = "TARS_BookReviewer_Review.md"
        Content = "# TARS Book Reviewer Review`r`n"
    },
    @{
        Dir     = $step1Dir
        Name    = "TARS_BookReviewer_Observation.md"
        Content = "# TARS Book Reviewer Observation`r`n"
    },
    @{
        Dir     = $step1Dir
        Name    = "Spock_ReviewValidator_Validation.md"
        Content = "# Spock Review Validator Validation`r`n"
    }
)

foreach ($file in $expFiles) {
    $path = Join-Path $file.Dir $file.Name
    if (-not (Test-Path $path)) {
        Set-Content -Path $path -Value $file.Content -Encoding UTF8
        Write-Host "Created: $path"
    } else {
        Write-Host "Already exists (skipped): $path"
    }
}
