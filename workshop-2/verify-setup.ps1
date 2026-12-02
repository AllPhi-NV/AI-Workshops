# verify-setup.ps1
# Run this script before Workshop 2 to confirm your environment is correctly configured.
#
# Usage:  cd workshop-2; .\verify-setup.ps1
#
# Note: native commands (dotnet, git) signal failure through $LASTEXITCODE, not by throwing,
# so Check() inspects both. A try/catch alone would report a failed build as a pass.

$pass = 0
$fail = 0
$warn = 0
$errors = @()
$warnings = @()

function Check($label, [scriptblock]$cmd) {
    try {
        $global:LASTEXITCODE = 0
        & $cmd 2>&1 | Out-Null
        if ($LASTEXITCODE -ne 0) { throw "exit code $LASTEXITCODE" }
        Write-Host "  OK    $label" -ForegroundColor Green
        $script:pass++
    } catch {
        Write-Host "  FAIL  $label" -ForegroundColor Red
        $script:errors += "FAIL: $label"
        $script:fail++
    }
}

# Like Check(), but a failure is advisory rather than blocking. Returns $true/$false.
function Check-Optional($label, [scriptblock]$cmd) {
    try {
        $global:LASTEXITCODE = 0
        & $cmd 2>&1 | Out-Null
        if ($LASTEXITCODE -ne 0) { throw "exit code $LASTEXITCODE" }
        Write-Host "  OK    $label" -ForegroundColor Green
        $script:pass++
        return $true
    } catch {
        Write-Host "  --    $label (not detected)" -ForegroundColor DarkGray
        return $false
    }
}

Write-Host ""
Write-Host "=== AllPhi.ProjectManager - Workshop 2 Setup Verification ===" -ForegroundColor Cyan
Write-Host ""

# --- Working directory -------------------------------------------------------
# Workshop 2 works inside workshop-2/, not the repository root. Everything below
# assumes that, so fail fast and loudly if the script was launched elsewhere.
if (-not (Test-Path "AllPhi.ProjectManager.sln")) {
    Write-Host "This script must be run from the workshop-2 folder." -ForegroundColor Red
    Write-Host "You are in: $(Get-Location)"
    Write-Host ""
    Write-Host "Run:  cd workshop-2; .\verify-setup.ps1"
    Write-Host ""
    exit 1
}
Write-Host "Working directory: $(Get-Location)"
Write-Host ""

Write-Host "Checking tools..."
Check ".NET 10 SDK installed" { if (-not ((dotnet --version) -match "^10\.")) { throw "wrong version" } }
Check "Git installed"         { git --version }

Write-Host ""
Write-Host "Checking project..."
Check "Dependencies restore"  { dotnet restore }
Check "Project builds"        { dotnet build --no-restore -v quiet }
Check "Unit tests pass"       { dotnet test tests/AllPhi.ProjectManager.UnitTests --no-build -v quiet }

# --- Workshop 2 additions ----------------------------------------------------
# Modules 2 and 3 use agent mode, ideally including a CLI-based agent. Which tool
# that is varies per participant, so detect any of the common ones rather than
# mandating one. Not finding a CLI agent is a warning, not a failure.
Write-Host ""
Write-Host "Checking agent access (Workshop 2)..."
$agentFound = $false
if (Check-Optional "Claude Code CLI"    { claude --version })       { $agentFound = $true }
if (Check-Optional "Codex CLI"          { codex --version })        { $agentFound = $true }
if (Check-Optional "GitHub Copilot CLI" { gh copilot --version })   { $agentFound = $true }
if (Check-Optional "Cursor CLI"         { cursor-agent --version }) { $agentFound = $true }

if (-not $agentFound) {
    Write-Host ""
    Write-Host "  No CLI-based agent detected." -ForegroundColor Yellow
    $warnings += "No CLI-based agent found. Modules 2 and 3 are easier with one."
    $warn++
}

# Module 3 needs the project-instructions file present; Module 2 Round 1 needs it
# absent. Report what is there and let the participant match it to their branch.
Write-Host ""
Write-Host "Project-instructions files present in workshop-2:"
$instructionFiles = 0
foreach ($f in @(".github/copilot-instructions.md", "CLAUDE.md", "AGENTS.md", ".cursorrules")) {
    if (Test-Path $f) {
        Write-Host "  * $f"
        $instructionFiles++
    }
}
if ($instructionFiles -eq 0) {
    Write-Host "  (none - correct for exercise/w2-module2 Round 1, wrong for exercise/w2-module3)"
}

# A project-instructions file at the repository root would be picked up by tools
# that resolve upward from the workspace, silently contaminating Module 2 Round 1.
if ((Test-Path "../.github/copilot-instructions.md") -or (Test-Path "../CLAUDE.md") -or (Test-Path "../AGENTS.md")) {
    Write-Host ""
    Write-Host "  WARNING: a project-instructions file exists at the repository root." -ForegroundColor Yellow
    Write-Host "  Move it aside for the duration of Workshop 2 - it will contaminate Module 2." -ForegroundColor Yellow
    $warnings += "Project-instructions file found at repository root."
    $warn++
}

# --- Summary -----------------------------------------------------------------
Write-Host ""
if ($fail -eq 0) {
    Write-Host "All required checks passed ($pass). You are ready for the workshop." -ForegroundColor Green
    if ($warn -gt 0) {
        Write-Host ""
        Write-Host "$warn warning(s):" -ForegroundColor Yellow
        $warnings | ForEach-Object { Write-Host "  $_" -ForegroundColor Yellow }
    }
} else {
    Write-Host "$fail check(s) failed:" -ForegroundColor Red
    $errors | ForEach-Object { Write-Host "  $_" -ForegroundColor Red }
    Write-Host ""
    Write-Host "Please fix the above issues before the workshop."
    Write-Host "If you need help, contact the organiser in advance."
    exit 1
}
Write-Host ""
