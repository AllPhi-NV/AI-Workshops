---
name: refine-ticket
description: Turn a thin ticket into one that can be planned — reads the ticket from the tracker, interviews the developer or the room one question at a time, then writes a proper description and testable acceptance criteria back and moves the card to Ready to plan. Use whenever someone says they want to refine, groom, flesh out, clarify or scope a ticket, story, bug or work item, or names a ticket ID and asks what it would take. Also use when running a refinement or grooming session with a team.
---

# Refine a ticket

A one-line ticket is not a ticket. An agent that plans from one is guessing, and the guess is discovered three stages later as a confused pull request.

This skill turns "the export is broken" into something that can be planned: what the behaviour should be, who it affects, what the edge cases do, and what "done" means in a form somebody can test.

It is deliberately not autonomous. The human stays in the conversation the whole way, because understanding what the business needs is the one decision in this pipeline that shouldn't be delegated.

## When to use it

Someone says "refine TICKET-123", "let's groom this one", "what would it take to do this", or names a ticket and asks what's missing. Also when a team is running a refinement session and wants the questions asked out loud.

## Procedure

### 1. Read before asking

Fetch the ticket by its ID. Read all of it: description, comments, attachments, linked tickets, and the history if the description has been rewritten.

Then read the project's documentation — the index file first, then whatever covers this area. Specifically look for whether the behaviour the ticket describes is already documented, and whether what it asks for contradicts something written down.

Never ask a question the ticket or the documentation already answers. Nothing kills the usefulness of this faster than making someone retype what they already wrote.

Say in one or two lines what you understood, and what's missing. Then start.

### 2. Interview, one question at a time

Ask a single question. Wait for the answer. Then ask the next one, informed by it.

Never present a numbered list of questions. The answer to the second question usually changes the third, and a list invites one-word answers to all of them.

Cover, in roughly this order, skipping anything already settled:

- **The actual problem.** What happens now, what should happen, and who noticed. If the ticket is phrased as a solution, work back to the problem it solves — the proposed solution is often not the best one, and sometimes not the real need.
- **Who is affected.** Which users, how many, how often, and what they do today instead.
- **The business rule.** Where the rule comes from, whether it has exceptions, and whether anyone outside the room gets to decide it.
- **Edge cases.** Empty, missing, duplicate, concurrent, very large, already-deleted, mid-process. Ask about the ones this ticket plausibly meets rather than reciting the list.
- **Boundaries.** What is explicitly not part of this.
- **Done.** What a tester would do to confirm it, step by step.

When an answer contradicts the documentation, say so immediately and ask which is right. Either the docs are stale or the ticket is wrong, and both are worth knowing now rather than at the pull request.

When an answer is "I don't know", find out who does. An open question with a name attached is useful; an open question without one blocks the ticket.

Do not propose a solution. Not the approach, not the files, not the design. That is the planning agent's job, and a solution offered here gets anchored on before the problem is understood.

### 3. Know when to stop

Enough is when every acceptance criterion is testable and nothing is left that would change the approach.

Keep going when: the edge cases aren't decided, "done" is still a feeling, or the business rule has an exception nobody has pinned down.

Stop when the remaining unknowns are implementation questions. "Which table does this live in" is for planning, not refinement.

### 4. Write it up

Produce:

- **Problem** — in the user's terms, not the system's. Someone who doesn't know this codebase should understand what's wrong.
- **Acceptance criteria** — a numbered list. Each one independently testable, each one a statement about observable behaviour. "Returns within 500ms for a list of 1,000 items" passes; "should be fast" does not.
- **Out of scope** — what was explicitly excluded, so nobody re-opens it at the pull request.
- **Open questions** — each with the person who can answer it. Omit the section entirely if there are none.
- **Decisions made** — anything decided during this conversation that wasn't in the ticket before, and who decided it. This is the part people are glad of six months later.

Show it to the human and ask for corrections before writing anything back.

### 5. Write back and move the card

On approval, update the ticket with the refined content — append rather than overwrite, so the original wording survives — and move it to **Ready to plan**.

If open questions remain, say so and leave the card where it is. A ticket with unanswered questions moved to Ready to plan passes the ambiguity downstream, where it costs far more.

## Running a refinement session with a team

The same skill, used out loud. A few things change in practice:

Ask the question to the room, not to whoever is driving. The person holding the keyboard answers fastest and is not always the person who knows.

When two people answer differently, stop and make the disagreement explicit. Two developers disagreeing about how their own system behaves is the most valuable thing this will produce all session, and it only surfaces because something written down had to be accepted or refuted.

Record who decided what, in **Decisions made**. In a meeting the reasoning evaporates by the afternoon.

Keep the pace honest: if the room is quiet because nobody knows, that's an open question with a name on it, not a prompt to move faster.

## Rules

- One question at a time. Never a numbered list.
- Never ask what the ticket or the documentation already answers.
- Never propose a solution, an approach or an implementation.
- Never invent an acceptance criterion the human didn't confirm.
- Never move the card while open questions remain.
- Append to the ticket; never overwrite what someone wrote.
