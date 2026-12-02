# AllPhi.ProjectManager — Workshop 2

Training codebase for the AllPhi "AI For Developers" Workshop 2 (Advanced Automation). A copy of
the Workshop 1 solution as delivered, plus the archive/unarchive, overdue-tasks, bulk-update, and
reporting features that back the Workshop 2 exercises.

**Open this folder (`workshop-2/`) as your editor workspace and agent working directory — not the
repository root.** Project-instructions files (`.github/copilot-instructions.md`, `CLAUDE.md`,
`AGENTS.md`) are discovered relative to the workspace root, and several exercises depend on your
tool finding (or not finding) them at exactly this level.

## Getting started

```bash
cd workshop-2
dotnet restore
dotnet build
dotnet test
```

Or run the setup verification script for your OS, which does the above plus a few extra checks:

```bash
./verify-setup.sh      # macOS/Linux
./verify-setup.ps1      # Windows
```

## Conventions

See [`.github/copilot-instructions.md`](.github/copilot-instructions.md) for the CQRS/MediatR
architecture, folder and naming conventions, and data-access rules this codebase is taught
with. `CLAUDE.md` and `AGENTS.md` point to the same file so every tool reads identical
conventions.

## Exercises

Participant-facing exercise instructions live in [`exercises/`](exercises/):

- [`module-1-scrum-cycle.md`](exercises/module-1-scrum-cycle.md)
- [`module-2-agentic-landscape.md`](exercises/module-2-agentic-landscape.md)
- [`module-3-orchestration.md`](exercises/module-3-orchestration.md)

## Architecture decisions

Recorded ADRs live in [`docs/adr/`](docs/adr/).
