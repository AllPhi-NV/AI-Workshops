# Module 1 — AI Across the Scrum Cycle

> **Branch:** `exercise/w2-module1`
> **Time allocation:** 40 minutes total

## Before you start

1. Check out the exercise branch: `git checkout exercise/w2-module1`
2. Open `workshop-2/` as your editor workspace (not the repository root) and run everything below
   from that folder: `cd workshop-2`
3. Build the project: `dotnet build`
4. **Expect `dotnet test` to fail on this branch.** It is a deliberately flawed starting point and
   some existing tests fail against the flaws. Do not fix the tests — finding what is wrong is the
   exercise.
5. Read the feature brief below.

---

## The feature brief (treat it as a backlog item)

> *"Users should be able to archive a project. Archived projects are hidden from the default
> project list but can be retrieved via a specific filter. Archiving a project also archives
> all its open tasks. The action should be reversible."*

---

## Exercise 1.1 — The full upstream (40 minutes)

### Part A — Backlog refinement (8 minutes)

1. Paste the feature brief into your AI assistant.
2. Ask: _"Identify any ambiguities, missing requirements, or edge cases in this backlog item that
   should be resolved before it goes into sprint planning."_
3. Note what it finds. Are there any gaps you had not noticed?

### Part B — Sprint planning (10 minutes)

1. Ask your assistant to generate user stories from the item.
2. Review the stories: what is missing? What is incorrectly framed?
3. Ask for a proposed technical design within a .NET CQRS project using MediatR (the project has
   Projects, TaskItems, and Comments entities), plus a rough subtask breakdown with complexity.
4. Review the proposal against the actual project structure. What does it get right? What does
   it miss?

### Part C — Development / code review (12 minutes)

1. This branch contains a partial implementation of the archive feature.
2. Open the following files:
   - `Application/Projects/Commands/ArchiveProject/ArchiveProjectCommandHandler.cs`
   - `Domain/Entities/Project.cs`
   - `Api/Controllers/ProjectsController.cs`
3. Ask your assistant to review the implementation for bugs, missing logic, and convention
   violations. Use a specific prompt: _"Review this code for: correctness of the archive logic,
   missing error handling, HTTP conventions, and any issues compared to the rest of the codebase."_
4. Make a list of every issue it identifies.

### Part D — Definition of Done check (5 minutes)

1. Treat the (still-flawed) implementation as if it were finished.
2. Ask your assistant to run it through a DoD pass: is a changelog entry needed? Are docs updated?
   Is anything missing before this could be called done?

### Debrief (5 minutes)

**Debrief questions:**
- Which Scrum event did AI help most in?
- Where did your own judgement matter more than AI's suggestion?
- How many issues did AI find in the code review? How many did you find that AI missed?
