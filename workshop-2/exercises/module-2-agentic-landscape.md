# Module 2 — The Agentic Coding Landscape

> **Branch:** `exercise/w2-module2`
> **Time allocation:** 40 minutes

## Before you start

1. Check out the exercise branch: `git checkout exercise/w2-module2`
2. **Open `workshop-2/` as your workspace, not the repository root**, and run every command below
   from there: `cd workshop-2`. This matters more than usual today: your assistant looks for its
   project-instructions file relative to the workspace root, and Round 1 only works if it finds
   none.
3. Build and verify tests pass: `dotnet build && dotnet test`
4. **Important:** Create your own feature branch before running any agents:
   `git checkout -b feature/your-name-w2-exercises`
   Agent runs will create and modify files — work on your own branch, not the exercise branch.
5. Confirm your assistant's agent mode (or agentic CLI) is available and responding.
6. Confirm there is no project-instructions file anywhere your tool would look — `.github/copilot-instructions.md`,
   `CLAUDE.md`, `AGENTS.md`, in `workshop-2/` **and** at the repository root. If you find one, move it
   aside until Round 3.

---

## Exercise 2.1 — With and without project instructions (40 minutes)

### Round 1 — no instructions file (10 minutes)

Give your assistant this goal, in a fresh session, with no project-instructions file present:

> "Add a new endpoint that returns overdue tasks, including the handler, validator, and controller
> action. A task is overdue if its DueDate is in the past and its Status is Todo or InProgress.
> The endpoint should be GET /api/tasks/overdue."

Observe the output. Where does it violate the project's conventions (CQRS folder structure,
validation pattern, EF Core-translatable queries)?

### Round 2 — write the instructions file (10 minutes)

Create the project-instructions file for this repo, using whichever filename matches your tool
(`.github/copilot-instructions.md`, `CLAUDE.md`, `AGENTS.md`, etc.). Capture the CQRS pattern,
handler location, FluentValidation convention, and naming conventions.

### Round 3 — with instructions file (15 minutes)

In a new, fresh agent session, repeat the exact same goal with the file present. Compare the two
outputs side by side.

### Debrief (5 minutes)

- What changed between Round 1 and Round 3?
- What would you add to the file for your own team's repo?
