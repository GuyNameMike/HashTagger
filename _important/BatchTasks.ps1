param(
    [string]$Model = "lmstudio/Qwen",
    [string]$ChecklistPath = "_important\CheckList.md",
    [string]$DefaultPromptPath = "_important\DefaultPrompt.md",
    [string]$LayoutPath = "_important\layout.md"
)

$ErrorActionPreference = "Stop"

if (-not (Test-Path $ChecklistPath)) {
    Write-Error "Checklist not found at $ChecklistPath. Run Phase 1 planning first."
    exit 1
}

function Get-NextTask {
    $lines = Get-Content -Path $ChecklistPath -Encoding UTF8
    for ($i = 0; $i -lt $lines.Count; $i++) {
        if ($lines[$i] -match '^- \[ \] (Task \d+:.*)$') {
            $taskTitle = $Matches[1]
            $block = @($lines[$i])
            for ($j = $i + 1; $j -lt $lines.Count; $j++) {
                if ($lines[$j] -match '^- \[[ xX]\] Task \d+:' -or $lines[$j] -match '^## ') {
                    break
                }
                $block += $lines[$j]
            }
            return [PSCustomObject]@{
                Title = $taskTitle
                Body  = ($block -join "`n").Trim()
            }
        }
    }
    return $null
}

Write-Host "=== Starting OpenCode Batch Runner ($Model) ===" -ForegroundColor Cyan

while ($true) {
    $task = Get-NextTask
    if ($null -eq $task) {
        Write-Host "`nAll tasks in $ChecklistPath are complete!" -ForegroundColor Green
        break
    }

    Write-Host "`n>>> Executing: $($task.Title)" -ForegroundColor Yellow

    $prompt = @"
Read `$DefaultPromptPath` and `$LayoutPath` first, then execute ONLY this task from `$ChecklistPath`:

$($task.Body)

Rules:
- Skip any indented sub-steps already marked [x] and resume at the first unchecked [ ] sub-step.
- Update `$ChecklistPath` by replacing `  - [ ] ` with `  - [x] ` IN PLACE as you finish each sub-step (never append duplicate task lines).
- Once all sub-steps, build, and the 4-second smoke test pass, replace `- [ ] $($task.Title)` with `- [x] $($task.Title)` in place and stop.
"@

    opencode run -m $Model $prompt
    if ($LASTEXITCODE -ne 0) {
        Write-Error "OpenCode exited with code $LASTEXITCODE on $($task.Title). Stopping batch."
        exit $LASTEXITCODE
    }

    # Guarantee the top-level checkbox is toggled in place even if the LLM forgot or appended a duplicate
    $content = Get-Content -Path $ChecklistPath -Raw -Encoding UTF8
    $escapedTitle = [Regex]::Escape($task.Title)
    $content = [Regex]::Replace($content, "(?m)^- \[ \] $escapedTitle", "- [x] $($task.Title)", 1)
    Set-Content -Path $ChecklistPath -Value $content -Encoding UTF8 -NoNewline

    # Auto-save Git checkpoint if inside a Git repo
    if (Test-Path ".git") {
        git add -A | Out-Null
        git commit -m "Complete $($task.Title)" --allow-empty | Out-Null
    }

    Write-Host "<<< Completed & Committed: $($task.Title)" -ForegroundColor Green
}
