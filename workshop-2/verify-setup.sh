#!/usr/bin/env bash
# verify-setup.sh
# Run this script before Workshop 2 to confirm your environment is correctly configured.
#
# Usage:  cd workshop-2 && ./verify-setup.sh
#
# Note: deliberately does NOT use `set -e`. Every check reports pass/fail and the script
# continues, so you get the full picture in one run instead of stopping at the first failure.

set -uo pipefail

PASS=0
FAIL=0
WARN=0
ERRORS=()
WARNINGS=()

check() {
    local label="$1"
    local cmd="$2"
    if eval "$cmd" > /dev/null 2>&1; then
        echo "  ✓ $label"
        PASS=$((PASS + 1))
    else
        echo "  ✗ $label"
        ERRORS+=("FAIL: $label")
        FAIL=$((FAIL + 1))
    fi
}

# Like check(), but a failure is advisory rather than blocking.
check_optional() {
    local label="$1"
    local cmd="$2"
    if eval "$cmd" > /dev/null 2>&1; then
        echo "  ✓ $label"
        PASS=$((PASS + 1))
        return 0
    else
        echo "  – $label (not detected)"
        return 1
    fi
}

echo ""
echo "=== AllPhi.ProjectManager — Workshop 2 Setup Verification ==="
echo ""

# --- Working directory -------------------------------------------------------
# Workshop 2 works inside workshop-2/, not the repository root. Everything below
# assumes that, so fail fast and loudly if the script was launched elsewhere.
if [ ! -f "AllPhi.ProjectManager.sln" ]; then
    echo "This script must be run from the workshop-2/ folder."
    echo "You are in: $(pwd)"
    echo ""
    echo "Run:  cd workshop-2 && ./verify-setup.sh"
    echo ""
    exit 1
fi
echo "Working directory: $(pwd)"
echo ""

echo "Checking tools..."
check ".NET 10 SDK installed"  "dotnet --version | grep -E '^10\.'"
check "Git installed"          "git --version"

echo ""
echo "Checking project..."
check "Dependencies restore"   "dotnet restore"
check "Project builds"         "dotnet build --no-restore -v quiet"
check "Unit tests pass"        "dotnet test tests/AllPhi.ProjectManager.UnitTests --no-build -v quiet"

# --- Workshop 2 additions ----------------------------------------------------
# Modules 2 and 3 use agent mode, ideally including a CLI-based agent. Which tool
# that is varies per participant, so detect any of the common ones rather than
# mandating one. Not finding a CLI agent is a warning, not a failure: an
# IDE-embedded agent is enough to follow along.
echo ""
echo "Checking agent access (Workshop 2)..."
AGENT_FOUND=0
check_optional "Claude Code CLI"      "claude --version"          && AGENT_FOUND=1
check_optional "Codex CLI"            "codex --version"           && AGENT_FOUND=1
check_optional "GitHub Copilot CLI"   "gh copilot --version"      && AGENT_FOUND=1
check_optional "Cursor CLI"           "cursor-agent --version"    && AGENT_FOUND=1

if [ "$AGENT_FOUND" -eq 0 ]; then
    echo ""
    echo "  No CLI-based agent detected."
    WARNINGS+=("No CLI-based agent found. Modules 2 and 3 are easier with one.")
    WARN=$((WARN + 1))
fi

# Module 3 needs the project-instructions file present; Module 2 Round 1 needs it
# absent. Report what is there and let the participant match it to the branch they
# are on rather than guessing which is correct.
echo ""
echo "Project-instructions files present in workshop-2/:"
INSTRUCTION_FILES=0
for f in ".github/copilot-instructions.md" "CLAUDE.md" "AGENTS.md" ".cursorrules"; do
    if [ -f "$f" ]; then
        echo "  • $f"
        INSTRUCTION_FILES=$((INSTRUCTION_FILES + 1))
    fi
done
if [ "$INSTRUCTION_FILES" -eq 0 ]; then
    echo "  (none — correct for exercise/w2-module2 Round 1, wrong for exercise/w2-module3)"
fi

# A project-instructions file at the repository root would be picked up by tools
# that resolve upward from the workspace, silently contaminating Module 2 Round 1.
if [ -f "../.github/copilot-instructions.md" ] || [ -f "../CLAUDE.md" ] || [ -f "../AGENTS.md" ]; then
    echo ""
    echo "  WARNING: a project-instructions file exists at the repository root."
    echo "  Move it aside for the duration of Workshop 2 — it will contaminate Module 2."
    WARNINGS+=("Project-instructions file found at repository root.")
    WARN=$((WARN + 1))
fi

# --- Summary -----------------------------------------------------------------
echo ""
if [ "$FAIL" -eq 0 ]; then
    echo "All required checks passed ($PASS). You are ready for the workshop."
    if [ "$WARN" -gt 0 ]; then
        echo ""
        echo "$WARN warning(s):"
        for w in "${WARNINGS[@]}"; do echo "  $w"; done
    fi
else
    echo "$FAIL check(s) failed:"
    for err in "${ERRORS[@]}"; do echo "  $err"; done
    echo ""
    echo "Please fix the above issues before the workshop."
    echo "If you need help, contact the organiser in advance."
    exit 1
fi
echo ""
