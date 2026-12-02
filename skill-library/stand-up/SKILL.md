---
name: stand-up
description: Prepare a short, honest stand-up update — reads what actually happened (commits, branches, pull requests, ticket moves) and turns it into yesterday, today and blockers, then lets the developer correct it before sharing. Use whenever someone says they want to prepare, write, draft or summarise a stand-up, daily, scrum update or status, or asks what they did yesterday. Also use when a team wants a combined update for the whole sprint board.
---

# Stand-up

A stand-up is two minutes in which the team learns what has moved, what is about to, and where help is needed. Most of the time it is spent trying to remember yesterday. This skill reads the trail the work already left, so you can say what happened instead of reconstructing it.

It drafts. The developer owns the update and decides what is shared.

## When to use it

Someone says "prepare my stand-up", "what did I do yesterday", "daily update", or "summarise the board for the stand-up". Also when a scrum master wants a per-person overview before the meeting starts.

## Procedure

### 1. Decide the window

Default to the last working day: on Monday, from Friday morning; otherwise from yesterday morning to now. If the developer names another window ("since the sprint started", "since Thursday"), use that one.

State the window you are using in one line, so a wrong guess is caught immediately.

### 2. Read the trail

Collect, for the developer and the window:

- **Commits** on all of their branches, not just the current one.
- **Pull requests** opened, updated, reviewed, merged, or waiting on review.
- **Tickets** moved, commented on, or assigned to them, from the tracker if one is connected.
- **Local state**: uncommitted changes and unpushed branches. Work that is not on the remote is invisible to everybody else, so it is worth naming.

Use whichever of these sources are available and say which you could not reach. If there is no tracker, work from git alone and say so.

Group the evidence by ticket or by feature, not by commit. Ten commits on one branch are one line in a stand-up.

### 3. Draft in three parts

- **Yesterday** — what moved, in outcomes, not activity. "Archive endpoint merged" beats "worked on archive endpoint". If something took longer than expected, say so briefly.
- **Today** — what the developer plans next. Propose it only from evidence: the open branch, the ticket in progress, the pull request waiting on a reply. Mark each item as proposed so the developer confirms it rather than skims it.
- **Blockers** — anything stopping progress, with the name of who can unblock it. Look for: a pull request unreviewed for more than a day, a ticket with an unanswered question, a failing pipeline, a dependency on another team.

Keep the whole update to what can be said in about two minutes. Three to six lines per part is plenty.

### 4. Ask, do not guess

Evidence shows what changed, not what mattered or what comes next. After the draft, ask one question at a time, only where it helps:

- Is anything missing that does not leave a trail: a meeting, an investigation, a pairing session, time spent helping someone?
- Is today's plan right?
- Is there a blocker you did not mention because it feels like complaining?

Do not ask what the evidence already answers.

### 5. Hand over

Present the final update as plain text, ready to read out or paste into the team channel. Do not post it anywhere. Where it goes is the developer's decision.

## Team view

When a scrum master or a team wants the overview for everyone, run the same procedure per person and then add one summary line on top: what moved on the sprint goal, and the blockers that need somebody's decision today. Keep each person's update as they wrote it; do not rewrite their words.

## Rules

- Draft from evidence. Never invent work, a plan or a blocker.
- Mark anything proposed rather than observed.
- Outcomes over activity: no list of commit messages.
- Never post or send the update. The developer does that.
- Say which sources you could not read.
- Keep it short enough to say aloud in two minutes.
