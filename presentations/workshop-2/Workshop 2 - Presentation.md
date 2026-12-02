---
marp: true
theme: default
paginate: true
backgroundColor: #FAFAFA
color: #0F2B3D
style: |
  section {
    font-family: 'Calibri', 'Segoe UI', sans-serif;
    font-size: 1.6em;
  }
  section.lead {
    background: linear-gradient(135deg, #0F2B3D 0%, #1A4A6B 100%) !important;
    color: #F8FAFC;
    text-align: center;
  }
  section.lead h1 {
    color: #F8FAFC;
    font-size: 2.4em;
  }
  section.lead h2 {
    color: #1E9AD6;
    font-weight: 400;
    font-size: 1.3em;
  }
  section.lead h3 {
    color: #F8FAFC;
  }
  section.dark {
    background: #0F2B3D !important;
    color: #F8FAFC;
  }
  section.dark h1 {
    color: #F8FAFC;
  }
  section.dark h2 {
    color: #1E9AD6;
  }
  section.dark p,
  section.dark li,
  section.dark span {
    color: #F8FAFC !important;
  }
  section.dark strong {
    color: #1E9AD6 !important;
  }
  section.dark em {
    color: #A0AEC0 !important;
  }
  /* Tables keep their light row background even inside dark slides,
     so cell text must stay dark for contrast — not light like the rest of the slide. */
  section.dark table td {
    color: #0F2B3D !important;
  }
  section.dark table td strong {
    color: #1E9AD6 !important;
  }
  section.dark table td em {
    color: #4E81A4 !important;
  }
  section.dark table th {
    color: #FFFFFF !important;
  }
  section.dark blockquote {
    color: #F8FAFC;
    border-left-color: #1E9AD6;
  }
  section.dark blockquote em {
    color: #D6E6F0;
  }
  section.dark code {
    background: #1A4A6B;
    color: #F8FAFC;
  }
  section.accent {
    background: #4E81A4 !important;
    color: #F8FAFC;
  }
  section.accent h1 {
    color: #F8FAFC;
    font-size: 2em;
  }
  section.accent h2 {
    color: #D6E6F0;
    font-weight: 400;
  }
  section.accent h3,
  section.accent h3 em,
  section.accent em {
    color: #F8FAFC;
  }
  section.accent footer,
  section.accent::after {
    color: #D6E6F0;
  }
  h1 {
    color: #4E81A4;
    font-size: 1.6em;
  }
  h2 {
    color: #4E81A4;
    font-size: 1.2em;
  }
  h3 {
    color: #4E81A4;
    font-size: 1em;
  }
  table {
    font-size: 0.75em;
  }
  th {
    background: #4E81A4;
    color: white;
    font-weight: 600;
  }
  td {
    border-bottom: 1px solid #D6DEE6;
  }
  blockquote {
    border-left: 4px solid #1E9AD6;
    color: #5A5D61;
    font-style: italic;
    padding-left: 1em;
  }
  strong {
    color: #1E9AD6;
  }
  code {
    background: #EDF2F7;
    color: #4E81A4;
    padding: 0.1em 0.3em;
    border-radius: 4px;
  }
  em {
    color: #8C8F93;
  }
  img {
    display: block;
    margin: 0 auto;
  }
  .columns {
    display: flex;
    gap: 2em;
  }
  .col {
    flex: 1;
  }
  .small {
    font-size: 0.7em;
  }
  footer {
    color: #8C8F93;
    font-size: 0.6em;
  }
footer: AllPhi — Workshop 2: Advanced AI-Assisted Development
---

<!-- _class: lead -->
<!-- _footer: "" -->

# Workshop 2
## Advanced AI-Assisted Development
### From the Sprint to Multi-Agent Orchestration

<br><br>

![w:400](assets/allphi-logo.png)

---

# Today's Programme

| Time | Module |
|------|--------|
| 09:00 – 10:30 | Module 1: AI Across the Scrum Cycle |
| 10:30 – 10:45 | Break |
| 10:45 – 12:15 | Module 2: The Agentic Coding Landscape |
| 12:15 – 13:15 | Lunch |
| 13:15 – 15:15 | Module 3: Multi-Agent Orchestration |
| 15:15 – 15:30 | Break |
| 15:30 – 16:00 | Module 4: Token & Context Management |
| 16:00 – 16:15 | Break |
| 16:15 – 17:00 | Module 5: Wrap-up and Next Steps |

---

<!-- _class: dark -->

# Before We Begin

![bg right:30% 80%](assets/repo-qr.png)

- Everything from Workshop 1: your AI coding assistant installed, authenticated, sample repo building
- **CLI-based agent access**, if your tool provides one (e.g. Copilot CLI, Claude Code, Codex CLI)
  - Confirm you can run a basic command and get a response
- Sample repository on latest `main` — `dotnet build` passes
- https://github.com/AllPhi-NV/AI-Workshops

> If your CLI-based agent access is not working, flag it now. Module 2 and Module 3 depend on it — this is a hard gate, not a nice-to-have.

---

<!-- _class: accent -->

# Module 1
## AI Across the Scrum Cycle
*09:00 — 10:30*

---

# From AI at the Keyboard to AI Across the Sprint

- Workshop 1: comfortable using an AI assistant **while writing code**
- Workshop 2: AI participates across **the whole sprint cycle** — not just development
- Refinement → Planning → Daily Scrum → Development → Definition of Done → Review → Retro

> Where in your sprint are you already using AI? Where haven't you tried it yet?

---

# Product Backlog Refinement

- AI reads a backlog item and asks the questions a **BA** would ask
  - *"What happens if the user enters an invalid value?"*
  - *"What are the edge cases?"*
  - *"Is this consistent with what was described earlier?"*
- Not a replacement for domain expertise — it catches obvious omissions before a story ever reaches planning
- Also useful for drafting user stories from a rough item — treat the output as a starting point to tighten, not to accept verbatim

> **Good prompt:** *"Here is a backlog item. Identify any ambiguities, missing requirements, or edge cases that should be resolved before this goes into sprint planning."*

---

# Sprint Planning

- AI can translate a backlog item into a **proposed technical approach**
  - Which entities are needed
  - What API endpoints make sense
  - What the data flow looks like
- Ask for a **subtask breakdown** with rough complexity — useful input to planning poker, not a replacement for it
- Demo: take a new item, ask the assistant to propose a design within the existing CQRS architecture

> **Caveat:** AI designs in generalities. It doesn't know your conventions, performance constraints, or integration points unless you tell it.

---

# Daily Scrum

- Ask your assistant to draft a standup update from **yesterday's commits, PRs, and ticket movement**
- Frees the actual conversation to focus on **blockers and decisions**, not reciting what happened
- AllPhi already has a Standup skill that does exactly this — a working example of the pattern, not just theory

---

# During the Sprint — Code Review

- Pattern: open a file or paste a diff, ask for a **structured review**
- Useful review prompts:
  - *"Review this code for bugs and incorrect error handling."*
  - *"Identify any N+1 query problems in this handler."*
  - *"Are there any security issues in this controller action?"*
  - *"Does this implementation follow CQRS correctly?"*
- A **running practice** throughout the sprint, not a one-time phase gate

> AI review first, human review second — a supplement, not a replacement.

---

# Definition of Done (From a dev standpoint)

- Before calling a story done, run it through a **DoD checklist pass** with AI
  - Are docs updated?
  - Is there an ADR if this was an architectural decision?
  - Is the changelog entry accurate?
- Beyond XML docs and READMEs (Workshop 1): architectural documentation — sequence diagrams in Mermaid, C4 context descriptions, ADRs
- Pattern: describe what you built and why, ask AI to structure it — genuinely faster than a blank page

---

# Sprint Review & Retrospective

- **Sprint Review:** AI drafting release notes and demo talking points from a commit range — *"what changed, in plain English"*
- **Retrospective:** AI summarising sprint activity as retro input
- Add a standing retro question: **where did AI use help this sprint — and where did it hurt?**

> Brief treatment today — but this closes the loop on the whole cycle, and it's a thread Module 5 picks back up.

---

<!-- _class: dark -->

# Exercise 1.1 — The Full Upstream

**Branch:** `exercise/w2-module1` · **Duration: 40 minutes**

> *"Users should be able to archive a project. Archived projects are hidden from the default project list but can be retrieved via a specific filter. Archiving a project also archives all its open tasks. The action should be reversible."*

1. **Backlog refinement (10 min):** paste the item into your assistant — ask it to find gaps, ambiguities, and edge cases. Is this ready for sprint planning?
2. **Sprint planning (10 min):** generate user stories, then ask for a proposed technical design within the existing CQRS architecture and a subtask breakdown
3. **Development / code review (10 min):** this branch has a partial, flawed implementation of the archive feature — review it and list every issue found
4. **Definition of Done check (10 min):** run the finished work through a DoD pass — changelog entry needed? docs updated? anything missed?

**Debrief:** Which Scrum event did AI help most in? Where did your own judgement matter more than AI's suggestion?

---

<!-- _class: accent -->

# Module 2
## The Agentic Coding Landscape
*10:45 — 12:15*

---

# What Makes Something "Agentic"?

- Single prompt → single response is **not** agentic
- An **agent** takes a goal, breaks it into steps, executes them — reading files, writing code, running commands — observes results, and continues until the goal is met
- This loop is the same whichever product implements it

<div class="columns">
<div class="col">

### Regular Chat
You read the response and decide what to do next

</div>
<div class="col">

### Agent Mode
The tool does that loop itself — you set the goal, it figures out the steps

</div>
</div>

---

# Agent Modes Across Tools

- **IDE-embedded agents** — agent mode inside your editor, tightly coupled to the files you have open
- **CLI-native agents** — Claude Code, Codex CLI, Copilot CLI: run from the terminal, often better suited to scripted or repeatable workflows
- Same underlying loop, different surface — the choice is about **workflow fit**, not capability

> A quick IDE-embedded change and a scripted, repeatable multi-step task call for different modes — not a "better" and "worse" tool.

---

# The Project-Instructions File — One Idea, Many Names

| Tool | File |
|---|---|
| GitHub Copilot | `.github/copilot-instructions.md` |
| Claude Code | `CLAUDE.md` |
| OpenAI Codex | `AGENTS.md` |
| Cursor | `.cursorrules` / `.cursor/rules` |

- Every tool converges on the same idea: give the agent **project context** so you don't repeat it in every prompt
- The agent already knows: use CQRS, put handlers in Application, use FluentValidation, follow these naming conventions

---

# MCP — Extending What Agents Can Reach

- **Model Context Protocol**: an emerging standard for giving agents access to **tools and data beyond your codebase**
- Tickets, docs, calendars, internal systems — anything an MCP server exposes becomes something the agent can read or act on
- The direction of travel: agents that reach into your team's actual systems, not just the files on disk

> You don't need to build an MCP server today — just recognise it when you see it, and know it's why "just the codebase" is becoming the exception, not the rule.

---

<!-- _class: dark -->

# When Agents Go Wrong

| Failure mode | Mitigation |
|---|---|
| **Hallucinated file paths** — confidently reads/writes a path that doesn't exist | Check the file tree, review the plan step |
| **Breaking existing tests** — implements the feature but doesn't run tests | Include "ensure all existing tests still pass" in the goal |
| **Scope creep** — "helpfully" refactors things you didn't ask for | Be specific about what is in scope |
| **Stale context** — later steps assume earlier steps were correct | Review intermediate outputs, not just the final result |
| **Silent drift** — fixed text or rules get changed without anyone noticing | Add a **scripted check** — a script, not the model, gives the verdict |

> **Scripted checks are deterministic.** Same input, same verdict, every run — no persuasion, no "looks fine to me". Use them for what must never change (hard-coded text, contract values, generated files) and for rules that can be checked mechanically (linting, coding-guideline validation, naming conventions, architecture boundaries).

---

# Safe Agent Usage Practices

- Always work on a **feature branch**, never `main`
- **Review the proposed plan** before approving execution
- **Run the test suite** after agent work — not just eyeballing the output
- For large tasks: break into **smaller agent runs** with human review in between

---

# Choosing and Combining Tools

- There is no single "best" tool — different tools suit different tasks
- A quick inline completion, an autonomous multi-file build, and a scripted terminal task are three different jobs
- Switching cost is low **if you understand the underlying concepts** — agent modes, instructions files, plan-before-execute — rather than memorising one product's UI

> Learn the concepts in this module once. Apply them to whichever tool your project, client, or team standardises on.

---

<!-- _class: dark -->

# Exercise 2.1 — With and Without Project Instructions

**Branch:** `exercise/w2-module2` · **Duration: 40 minutes**

1. **Without instructions (10 min):** in a fresh agent session, with no project-instructions file present, give the goal: *"Add a new endpoint that returns overdue tasks, including the handler, validator, and controller action."* Observe the output — where does it violate the project's conventions?
2. **Write the file (10 min):** create the project-instructions file for the sample repo (whichever filename your tool uses) — capture the CQRS pattern, handler location, validation library, and naming conventions
3. **With instructions (15 min):** in a new fresh session, repeat the exact same goal with the file present. Compare.
4. **Debrief (5 min):** what changed? What would you add to the file for your own team's repo?

---

<!-- _class: accent -->

# Module 3
## Multi-Agent Orchestration
*13:15 — 15:15*

---

# Why Orchestrate at All?

- A single agent on a single task is Module 2
- Orchestration combines multiple agent runs for work that's **too large, too parallel, or too risky** for one agent to do unsupervised in one pass

> This module is mostly hands-on. The talking points are short on purpose — you'll build all four patterns yourself in the exercise.

---

# Four Orchestration Patterns

| Pattern | Shape |
|---|---|
| **Pipeline / handoff** | One agent plans, a fresh agent implements from the plan, a fresh agent reviews |
| **Fan-out / parallel** | Independent sub-tasks run as separate concurrent agent sessions, then merge |
| **Orchestrator–worker** | One agent plans and delegates sub-tasks to worker agents, aggregates results |
| **Reviewer / critic** | A second agent's sole job is critiquing the first agent's output before a human sees it |

> Each fresh session starts with clean context — a wrong assumption in stage 1 doesn't automatically poison stage 2.

---

# Pattern 1 — Pipeline / Handoff

![w:800](assets/pattern-pipeline.svg)

- Sequential stages: plan → implement → review — each stage hands its output forward, not its context
- Every arrow is a **fresh agent session** — a wrong assumption in stage 1 doesn't automatically poison stage 2
- Best fit for work where each stage genuinely depends on the previous one being reviewed first
- **Trade-off:** strictly sequential — no parallelism, so total time is the sum of every stage

> You'll build this as stage 1 of the Exercise 3 build: an agent drafts the plan that later stages hand off from.

---

# Pattern 2 — Fan-out / Parallel

![w:800](assets/pattern-fanout.svg)

- Independent sub-tasks run **at the same time**, each agent in its own isolated workspace — a branch or git worktree
- Cuts wall-clock time on large, decomposable work — three endpoints built concurrently instead of one after another
- Requires a deliberate **integration step**: parallel agents rarely agree on shared details (response shape, naming) unless told to
- **Trade-off:** conflicting edits and integration overhead scale with how many branches run in parallel

> Isolation is what makes this safe — without separate workspaces, concurrent agents step on each other's changes.

---

# Pattern 3 — Orchestrator–Worker

![w:800](assets/pattern-orchestrator-worker.svg)

- One agent owns the **plan and delegation**; worker agents execute narrow sub-tasks and report back
- Similar shape to fan-out, but the orchestrator — not a human — decides the breakdown and reconciles the results
- Needs orchestration tooling most cohorts won't have configured for this workshop: a way for one agent session to spawn and monitor others
- **Named as a concept today, not built hands-on** — a strong candidate for a follow-up deep-dive session

---

# Pattern 4 — Reviewer / Critic

![w:800](assets/pattern-reviewer-critic.svg)

- A second, fresh agent's **only job is to critique** the first agent's output — it never touches the implementation itself
- Catches issues the implementing agent is blind to, since the critic inherited none of its assumptions
- Cheap insurance: one extra agent session before a human review pass, not instead of one
- **Trade-off:** an extra full agent run — token cost and time — worth paying only when the stakes justify it

> You'll build this as the final stage of Exercise 3, critiquing the merged, integrated result against the plan and project conventions.

---

# Isolation and Automation

- **Isolation:** parallel or piped agents need separated workspaces — branches or git worktrees — to avoid stepping on each other's changes
- **Orchestration in CI/CD:** agents triggered on PR open (auto-review), scheduled agents (nightly dependency or doc-sync runs) — always gated by required build/test checks before anything is trusted

> Isolation is what makes fan-out safe. Gating is what makes CI/CD automation safe. Neither is optional.

---

# Sharing Memory and Context Between Agents

- Each fresh agent session starts with **clean context by design** — but the next stage still needs to know what the previous one decided
- The answer isn't a longer chat history — it's **plain markdown files**, written by one stage and read by the next
- Scope the file to the unit of work: **per task** (a scratch plan for one agent run), **per ticket** (a working folder that follows the ticket from start to finish), or **per epic** (one shared architecture/plan document every child ticket reads)
- Each stage reads only the file(s) it actually needs — not the whole history — which keeps context small and cheap, on purpose
- Markdown works precisely because it's the cheapest possible format: human-readable, git-diffable, and a person can open it and check it without any tooling

> Plain files, not shared memory in the model sense — the "memory" is the artifact on disk, not anything carried inside an agent's context window.

---

<!-- _class: dark -->

# Multi-Agent Failure Modes and Practices

- **Conflicting parallel edits** — two agents touch the same file independently 
- **Compounding hallucination** — a later stage trusts an earlier stage's wrong output uncritically
- **Coordination overhead** — the orchestration cost outweighs the parallelism gained
- **Multiplied token cost** — every agent session is its own bill

**Practices:** isolate every agent's workspace · keep each stage's task boundary explicit and narrow · insert a human checkpoint *between* stages, not just at the end · treat the orchestrator's plan as a reviewable artifact, same as a single agent's plan

---

<!-- _class: dark -->

# Exercise 3 — End-to-End Multi-Agent Build

**Branch:** `exercise/w2-module3` · **Duration: 90 minutes**

**Scenario:** build a reporting backend — three independent report endpoints plus a shared aggregation piece.

1. **Plan (15 min) — pipeline:** an agent drafts a design for all three endpoints plus the shared aggregation. Review and edit the plan.
2. **Fan-out (35 min) — parallel:** each of the three endpoints is implemented by a separate, concurrent agent session on its own branch/worktree, all working from the same plan document.
3. **Integrate (15 min):** merge the three branches. The endpoints will not agree on response shape — resolve it.
4. **Review (20 min) — critic:** a fresh agent reviews the merged result against the plan and the project's conventions. Triage the findings.
5. *(5 min buffer)*

**Debrief:** Where did the shared plan hold up across the parallel agents — and where did they diverge in ways the plan didn't anticipate? What would you add to the plan next time to prevent that?

---

# From the Exercise to Production — a Real Ticket Loop

![w:920](assets/real-world-agent-loop.svg)

---

# How the Loop Actually Works

- **Fully autonomous, end to end:** picks a JIRA ticket, plans, implements, tests, commits — no human sees anything until it's done
- **Adaptive, not fixed:** Stage 3 only runs if the ticket's own plan isn't already solid — skipping unnecessary work is itself a design decision, not a shortcut
- **Every gate can send work back:** max 2 attempts per gate, with the reviewer's concrete `{issue, fix}` pairs passed forward — never vague prose
- **Guardrails exist because nobody is watching:** never weaken a test to get green, never push or open a PR, never mark a ticket Done, never guess at a product decision — a ticket needing one exits at Stage 1 instead
- **Model tier matches the job:** opus for the one cold-start reasoning stage, sonnet for execution, haiku for bounded checklist-style gates — cost discipline built into the design, not bolted on after
- **`done` means "ready for review," not "shipped"** — a human still tests and opens the PR

> Typical run: 7–8 agents. Worst case with every retry used: ~14. One ticket per invocation, deliberately — a compounding early mistake should never be allowed to drain an entire epic unattended.

---

<!-- _class: accent -->

# Module 4
## Token & Context Management
*15:30 — 16:00*

---

# Why This Matters at Scale

- Workshop 1: a small sample project. Real projects: **hundreds of files, thousands of lines**
- You just felt this in Module 3 — three parallel agent sessions, each with its own context, none aware of the others' work in progress
- As context fills up: **quality degrades**, responses become **less focused**

---

# What Fills the Context Window — and What It Costs

- The **current file**, files **open** in the IDE, files referenced with **`#file:`**, the **project-instructions file**, your **chat history**, the (invisible) **system prompt**

| Scenario | Approx. input tokens | Context size |
|---|---|---|
| Ask about a specific method, relevant file only open | ~800 | 1× |
| Same question, 5 large files open | ~8,000 | 10× |
| Same question, full project in context | ~40,000+ | 50×+ |

- Every token in the window is **processed** on every request, whether it helps or not
- More context means more to read, more latency, and a **larger bill when it isn't cached** (next slide)

> The answer is not 50× better in scenario 3 — it is often **worse**. Whatever the billing model, extra context buys you **lower quality and less room**, and caching only changes what that extra context costs.

---

# Prompt Caching — What It Changes

- Providers **cache the repeated start** of a request: system prompt, tool definitions, instructions file, earlier conversation
- A cached prefix is **read at a fraction of the normal price, and faster** — an agent session re-sending its history every turn is much cheaper than it looks
- It only works on a **stable prefix**, and the cache **expires** after minutes of inactivity

| Still true with caching | What caching adds |
|---|---|
| Large context **lowers quality** | Cost depends on **what changed**, not just on size |
| The window **has a limit** | First turn and any **changed prefix** pay full price |
| Usage caps may count tokens their own way | A **new session** starts with a cold cache |

**Cache-friendly habits:** keep the start of the session stable · don't edit the instructions file or change the tool set mid-session · work in one continuous run rather than pausing for long · start a new session at a **task boundary**

---

# Strategies for Managing Context

<div class="columns">
<div class="col">

### Scoping
Only include what's relevant. Close unrelated files. Reference files explicitly.

### Summarising
For large files, tell the model where to focus: *"the relevant section is `CalculateOverdueTasks` at line 420."*

</div>
<div class="col">

### Breaking tasks down
Split large tasks into context-appropriate sub-tasks, review each before the next.

### Starting fresh
A long chat session degrades quality. New task → new session.

</div>
</div>

---

# Context Poisoning, and Reading Your Usage

> **Context poisoning:** when bad or misleading context leads to consistently bad output — an earlier wrong implementation keeps getting referenced, or a file with a known anti-pattern gets copied. **The fix:** start a new session.

- Know where your tool shows context/token usage
- Near the limit is a signal to **start a new session** — not to keep going
- Keep your project-instructions file concise — every line costs tokens on every request

---

<!-- _class: accent -->

# Module 5
## Wrap-up and Next Steps
*16:15 — 17:00*

---

<!-- _class: dark -->

# Key Takeaway 1

> "AI's value compounds across the Scrum cycle, not just at the keyboard."

The earlier in the cycle you apply it — refinement, planning — the higher the leverage. A gap caught in refinement costs nothing; the same gap caught in production costs everything.

---

<!-- _class: dark -->

# Key Takeaway 2

> "The concepts transfer, the interface doesn't."

Agent modes, project-instructions files, MCP — these are converging patterns across every tool. Picking a specific product matters less than understanding the underlying loop.

---

<!-- _class: dark -->

# Key Takeaway 3

> "Orchestration multiplies leverage and risk together."

Parallel or piped agents get more done, but errors compound faster without isolation and checkpoints between stages. Review the plan and the handoffs — not just the final output.

---

<!-- _class: dark -->

# Key Takeaway 4

> "Context is a resource. Manage it deliberately."

Bad context produces bad output consistently. Scoping, summarising, and starting fresh are habits, not one-off fixes.

---

# Building an AI-Assisted Development Culture

- **Shared prompt and instructions libraries:** across team repos, compounding the Module 2 payoff team-wide
- **AI in code review:** run an AI review pass before requesting human review — catch the easy things so humans focus on the hard things
- **Retrospecting on AI usage:** a standing Sprint Retrospective item — what worked this sprint, what didn't
- **Measuring impact:** time to first draft, review cycle time, bugs caught pre-review — *not* raw lines of code generated

---

<!-- _class: dark -->

# Follow-up Sessions

Run **4–6 weeks** after this workshop. Format: 45 min experience sharing, 45 min deep-dive (voted by the group), 30 min retrospective.

**Potential deep-dive topics:**
- Orchestrator-worker patterns at scale (sub-agents, task delegation frameworks)
- Agents in CI/CD beyond what Module 3 covered (auto-review bots, scheduled agents)
- Building custom MCP tool integrations for your own agents
- AI for legacy code migration
- Team-level orchestration playbooks — codifying pipeline/fan-out patterns per repo

> Vote on topics via the shared form between now and the follow-up session.

---

# Q&A — Common Questions

- *"How do I convince my team to use this?"* — Start with one practice: AI-assisted code review before human review. Low risk, immediate value, no process change.
- *"What if AI-generated code causes a bug in production?"* — Code ownership hasn't changed. The developer who commits it owns it.
- *"Will the tools keep changing?"* — Yes. Design habits around principles, not specific products or UI features.
- *"Is there a risk of skill atrophy?"* — Real concern. Use AI to accelerate work you understand — if you can't read and explain it, don't commit it.
- *"Is running multiple agents worth the extra complexity and cost?"* — Not by default. Reserve orchestration for work that's genuinely large or parallelizable, not everyday features.

---

<!-- _class: lead -->
# Questions?

---

<!-- _class: lead -->
<!-- _footer: "" -->

# Thank You

## Complete the feedback form before you leave

*Don't forget to vote on your preferred follow-up session topic.*

<br><br>

![w:400](assets/allphi-logo.png)

