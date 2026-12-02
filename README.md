# AllPhi AI Workshops — Attendee Edition

Everything you need to take part in the AllPhi "AI For Developers" workshop series: the slides, the
hands-on training codebases and a small library of reusable agent skills.

The codebase is **AllPhi.ProjectManager**, a small local-only ASP.NET Core Web API for managing
projects, tasks and comments. It is built with CQRS and MediatR on .NET 10 and EF Core (SQLite).
You will use it as the playground for working with AI coding assistants.

## What's where

```text
.
├── presentations/            Slides for each session
│   ├── workshop-1/           Workshop 1 – Zero to Every Day
│   ├── workshop-2/           Workshop 2 – Advanced Automation
│   └── hackathon/            Hackathon
├── skill-library/            Reusable agent skills you can copy into your own projects
│   ├── refine-ticket/
│   └── stand-up/
├── workshop-1/               Training codebase for Workshop 1
└── workshop-2/               Training codebase for Workshop 2
```

### `presentations/`

| Folder | Contents |
|--------|----------|
| `workshop-1/` | `Workshop 1 - Presentation.md` (Marp source), a PDF export, and `assets/` (images used by the slides) |
| `workshop-2/` | `Workshop 2 - Presentation.md` (Marp source) and `assets/` (logo and pattern diagrams) |
| `hackathon/`  | `Hackathon - Presentation.md` (Marp source) and `assets/` |

The `.md` files are [Marp](https://marp.app/) slide decks. Open them with the Marp for VS Code
extension, or export them with the Marp CLI:

```bash
npx @marp-team/marp-cli "presentations/workshop-2/Workshop 2 - Presentation.md" --pdf
```

### `skill-library/`

Agent skills from Workshop 2. Each skill is a self-contained folder with a single `SKILL.md`, so you
can copy a folder as it is into your own project or your tool's skills directory.

| Skill | What it does |
|-------|--------------|
| [`refine-ticket`](skill-library/refine-ticket/SKILL.md) | Turns a thin ticket into one that can be planned: reads the ticket, interviews you one question at a time, then writes a description and testable acceptance criteria. |
| [`stand-up`](skill-library/stand-up/SKILL.md) | Drafts a short stand-up (yesterday, today, blockers) from your commits, pull requests and ticket moves. You review it before sharing. |

### `workshop-1/` — Workshop 1 codebase

The baseline solution, as delivered at the start of Workshop 1.

| Path | Contents |
|------|----------|
| `AllPhi.ProjectManager.sln` | Solution file |
| `src/AllPhi.ProjectManager.Api` | Controllers, middleware, `Program.cs` |
| `src/AllPhi.ProjectManager.Application` | MediatR commands, queries, handlers, validators, DTOs |
| `src/AllPhi.ProjectManager.Domain` | Entities and enums |
| `src/AllPhi.ProjectManager.Infrastructure` | EF Core `DbContext`, migrations, seed data |
| `tests/AllPhi.ProjectManager.UnitTests` | Unit tests for the domain and handlers |
| `tests/AllPhi.ProjectManager.IntegrationTests` | API-level integration tests |

### `workshop-2/` — Workshop 2 codebase

A copy of the Workshop 1 solution plus the archive/unarchive, overdue-tasks, bulk-update and
reporting features behind the Workshop 2 exercises. It has the same `src/` and `tests/` layout as
`workshop-1/`, plus:

| Path | Contents |
|------|----------|
| `README.md` | Setup and conventions for this codebase |
| `exercises/` | Participant instructions: `module-1-scrum-cycle.md`, `module-2-agentic-landscape.md`, `module-3-orchestration.md` |
| `.github/copilot-instructions.md` | The project instructions: architecture, folder and naming conventions, data-access rules |
| `CLAUDE.md`, `AGENTS.md` | Pointers to the file above, so every AI tool reads the same conventions |
| `docs/adr/` | Architecture decision records (e.g. partial success for bulk operations) |
| `verify-setup.sh`, `verify-setup.ps1` | Environment check scripts for macOS/Linux and Windows |

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- Git
- An AI coding assistant. The workshops are tool-agnostic: GitHub Copilot, Claude Code, Codex,
  Cursor or similar. Workshop 2 works best if you have access to a CLI-based agent.

## Getting started

Run the setup check before Workshop 2. It restores, builds, runs the unit tests and looks for
installed agent CLIs:

```bash
cd workshop-2
./verify-setup.sh        # macOS / Linux
./verify-setup.ps1       # Windows (PowerShell)
```

Or do it by hand:

```bash
cd workshop-2
dotnet restore
dotnet build
dotnet test
```

The same commands work in `workshop-1/`.

### Open the right folder

**Open `workshop-1/` or `workshop-2/` — not the repository root — as your editor workspace and
agent working directory.** AI tools look for project-instruction files (`CLAUDE.md`, `AGENTS.md`,
`.github/copilot-instructions.md`) relative to the workspace root, and several exercises depend on
your tool finding, or not finding, them at exactly that level.

## Exercises

Workshop 2's exercise instructions are in [`workshop-2/exercises/`](workshop-2/exercises/):

1. [Module 1 — AI Across the Scrum Cycle](workshop-2/exercises/module-1-scrum-cycle.md)
2. [Module 2 — The Agentic Coding Landscape](workshop-2/exercises/module-2-agentic-landscape.md)
3. [Module 3 — Multi-Agent Orchestration](workshop-2/exercises/module-3-orchestration.md)

Each exercise starts by checking out an exercise branch (for example `exercise/w2-module1`).
Create your own feature branch before running any agents, so the exercise branches stay clean.

## Conventions

The architecture and coding conventions this codebase is taught with are in
[`workshop-2/.github/copilot-instructions.md`](workshop-2/.github/copilot-instructions.md). In
short: commands are writes and queries are reads, every command has a FluentValidation validator,
controllers stay thin, and `Application` never references `Infrastructure`.
