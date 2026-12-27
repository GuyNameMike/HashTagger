$ErrorActionPreference = "Stop"

$FixListFile = "_important\FixList.md"
$DefaultPromptFile = "_important\DefaultPrompt.md"
$LayoutFile = "_important\layout.md"
$GlobalInstructions = "C:\AI\Instructions.md"

if (-not (Test-Path $FixListFile)) {
    Write-Error "Missing $FixListFile. Run the FixPrompt planner first."
    exit 1
}

$Lines = Get-Content $FixListFile
$PendingTasks = @()

foreach ($Line in $Lines) {
    if ($Line -match '^\- \[ \] (Task \d+:.*)$') {
        $PendingTasks += $Matches[1].Trim()
    }
}

if ($PendingTasks.Count -eq 0) {
    Write-Host "All tasks in $FixListFile are already complete!" -ForegroundColor Green
    exit 0
}

$PendingTasks = @($PendingTasks | Sort-Object { [int]($_ -replace '^Task (\d+):.*$', '$1') })

Write-Host "Found $($PendingTasks.Count) pending fix task(s) in $FixListFile (sorted lowest-to-highest).`n" -ForegroundColor Cyan

foreach ($TaskTitle in $PendingTasks) {
    Write-Host "==========================================================" -ForegroundColor Yellow
    Write-Host "Starting: $TaskTitle" -ForegroundColor Yellow
    Write-Host "==========================================================" -ForegroundColor Yellow

    $Prompt = @"
Read '$GlobalInstructions', '$DefaultPromptFile', '$LayoutFile', and '$FixListFile'.
Execute ONLY '$TaskTitle' and all of its indented sub-steps from '$FixListFile'.
- Do NOT touch or implement any other unchecked tasks yet.
- Keep zero hardcoded (X, Y) coordinates, preserve full dark/light theming, and keep data paths relative to the executable directory.
- After completing and verifying '$TaskTitle' (including build + 4-second HasExited boot check), update '$FixListFile' in place by changing '- [ ]' to '- [x]' for '$TaskTitle' and its sub-steps, and update '$LayoutFile' / '_important/Changelog.md' if required by the task.
"@

    opencode run $Prompt

    if ($LASTEXITCODE -ne 0) {
        Write-Error "OpenCode failed on '$TaskTitle' (exit code $LASTEXITCODE). Stopping batch."
        exit $LASTEXITCODE
    }

    Write-Host "`nCompleted: $TaskTitle`n" -ForegroundColor Green
}

Write-Host "All fix tasks completed successfully!" -ForegroundColor Green
