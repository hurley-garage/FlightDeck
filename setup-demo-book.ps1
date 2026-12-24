# setup-demo-book.ps1
# Creates the required Brain\Book\03_Chapters and legacy EXP_CuriosityRemains_Book
# structures and placeholder files for FlightDeck demos.

$rootDir = Get-Location

# 1. Brain\Book\03_Chapters (used by Job_Book_Reviewer.json)
$chaptersDir = Join-Path $rootDir "Brain\Book\03_Chapters"
New-Item -ItemType Directory -Force -Path $chaptersDir | Out-Null

$manifestContent = @"
# Chapter Manifest

One chapter file path per line, in the order they should be reviewed. The Book Reviewer (TARS) reads this file first, then requests each chapter one at a time, top to bottom.

**Paths here must be full absolute paths (e.g. `C:/Users/Charlie Hurley/Documents/LP/Brain/Book/03_Chapters/Chapter_01_The_Spark.md`), not root-relative ones.** This is a workaround for a real bug: when TARS echoes a requested path back in a `[REQUEST_FILE]` line, the engine checks `File.Exists()` on that exact path with no resolution against the LP root   a root-relative path silently fails that check (no warning logged) and the turn just stalls with no reply ever sent. An absolute path always resolves correctly regardless of the app's working directory. See `Fix_Backlog.md` for the full writeup.

To add a chapter to the pipeline, add its full absolute path as a new line below   no code or job-sheet changes are needed.

{RootDir}/Brain/Book/03_Chapters/Chapter_01_The_Spark.md
"@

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
        Content = $manifestContent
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
