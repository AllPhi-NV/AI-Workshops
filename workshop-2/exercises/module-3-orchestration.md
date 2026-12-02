# Module 3 — Multi-Agent Orchestration

> **Branch:** `exercise/w2-module3`
> **Time allocation:** 90 minutes

## Before you start

1. Check out the exercise branch: `git checkout exercise/w2-module3`
2. Open `workshop-2/` as your workspace and run everything from there: `cd workshop-2`
3. Build and verify tests pass: `dotnet build && dotnet test`
4. Confirm `workshop-2/.github/copilot-instructions.md` (or your tool's equivalent filename) is
   present and that your assistant actually reports reading it. Today the whole exercise depends on
   all three agent sessions sharing the same conventions.
5. You will need to isolate each fan-out session on its own branch or git worktree — set this up
   as you reach Stage 2, not in advance, since the exact split depends on your Stage 1 plan.

---

## Scenario

Build a small reporting backend: three independent report endpoints (tasks-by-status,
overdue-by-project, throughput-by-week) plus a shared aggregation piece.

## Stage 1 — Plan (15 minutes, pipeline pattern)

Give an agent the brief above. Ask it to produce a design covering all three endpoints, the
shared aggregation helper's contract, and each endpoint's response shape. Review and edit the
plan — this is the artifact every later stage works from.

## Stage 2 — Fan-out (35 minutes, parallel pattern)

Split into three concurrent workstreams (or simulate sequentially on one machine): each report
endpoint is implemented by a separate, fresh agent session, each on its own branch/worktree, each
given the Stage 1 plan document as context. Do not let the three sessions see each other's work.

## Stage 3 — Integrate (15 minutes)

Merge the three branches into one integration branch. Resolve any inconsistencies between the
three endpoints — pay particular attention to whether they agree on field naming for equivalent
data.

## Stage 4 — Review (20 minutes, reviewer/critic pattern)

In a fresh agent session that did not participate in Stages 1–3, ask it to review the merged
result against the Stage 1 plan and the project's conventions. Flag anything inconsistent across
the three endpoints, anything that deviates from the plan, and any convention violations. Triage
the findings.

## Buffer (5 minutes)

**Debrief questions:**
- Where did the shared plan hold up across the three parallel agents, and where did they diverge
  in ways the plan didn't anticipate?
- What would you add to the plan next time to prevent that divergence?
- Did the Stage 4 reviewer agent catch the inconsistency, or did you already know about it from
  Stage 3?
