---
marp: true
theme: default
paginate: true
backgroundColor: #FAFAFA
color: #0F2B3D
style: |
  section {
    font-family: 'Calibri', 'Segoe UI', sans-serif;
    font-size: 1.4em;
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
footer: AllPhi — Hackathon: Building Together with AI
---

<!-- _class: lead -->
<!-- _footer: "" -->

# Hackathon
## Building Together with AI
### Team Collaboration, Shared Prompts, and the Pitfalls of Agents at Team Scale

<br><br>

![w:400](assets/allphi-logo.png)

---

# Today's Program (Half-Day)

| Time | Block |
|------|-------|
| 09:00 – 09:20 | Kickoff & Briefing |
| 09:20 – 10:20 | Round 1: Uncoordinated Sprint |
| 10:20 – 10:40 | Integration Checkpoint 1 |
| 10:40 – 10:55 | Debrief & Coordination Techniques |
| 10:55 – 11:10 | Break |
| 11:10 – 12:10 | Round 2: Coordinated Sprint |
| 12:10 – 12:30 | Integration Checkpoint 2 + Demo |
| 12:30 – 13:00 | Retrospective |

> **Running the full-day version?** See the Full-Day Extension at the end of this deck — Round 3, a cross-team show & tell, and an extended retro producing a written Team AI Working Agreement.

---

<!-- _class: dark -->

# Before We Begin

![bg right:30% 80%](assets/repo-qr.png)

- Workshop 1 and Workshop 2 completed, or equivalent daily agent-mode experience
- Your own AI coding assistant installed, authenticated, agent mode working
- Sample repository on latest `main` — build passes
- This is your real team — not a cross-team mix
- https://github.com/AllPhi-NV/AI-Workshops

> If your agent access isn't working, flag it now. Every round of today depends on it.

---

<!-- _class: accent -->

# Why This Session Exists

*09:00 — 09:20*

---

# From "Me and My Agent" to "Us and Our Agents"

- Workshop 1: using an AI assistant well, individually
- Workshop 2: orchestrating **multiple agent sessions**, still one person driving
- Today: **multiple people**, each running their own agent, shipping **one thing together**

> Workshop 2 asked "how do I coordinate several agents?" Today asks "how do we coordinate several *people*, each with an agent, without the coordination cost eating the productivity gain?"

---

# The Challenge

Extend the sample project with a **Team Activity & Notifications** feature, in interdependent parts:

| Part | What it does |
|---|---|
| **A — Notification triggers** | Fire a notification when a task is completed, assigned, or archived |
| **B — Activity feed API** | An aggregated, paginated feed of recent actions per project |
| **C — Digest summary** | A daily/weekly digest endpoint combining notifications + activity into one summary |
| **D — Notification preferences** *(12-person cohorts only)* | Lets a viewer mute notifications for a project or task |

- B and C both **depend on A's data shape** — and, with Part D running, on D's mute-check too
- **9 people:** Parts A–C, three trios. **12 people:** Parts A–D, four trios — one per part
- This is not independent features, it's one feature built by several sub-teams

---

# Team Rules

- Form **three or four trios** — 9 people run Parts A–C, 12 run Parts A–D — one per part
- Each trio uses **its own AI tool and workflow** — don't standardise yet, that comes later
- Work on your own branch: `exercise/hackathon-round1-a`, `-b`, `-c` (and `-d` for a 12-person cohort)
- You may talk to each other whenever you want — **nothing stops you from coordinating**
- Facilitator will call time for each round; integration happens together, live

> Nothing in Round 1's rules *forbids* coordination. Watch what the team does with that freedom.

---

<!-- _class: dark -->

# Round 1 — Uncoordinated Sprint

**Branches:** `exercise/hackathon-round1-a/b/c` (+ `-d` for 12 people) · **Duration: 60 minutes**

1. Each trio reads the feature brief for their own part only
2. Each trio uses their own agent, in their own way, to design and implement their part
3. No shared instructions file. No agreed interface contract. No prompt sharing — unless a trio chooses to do it unprompted
4. Build to a working state on your own branch by the end of the hour


---

![w:720](assets/pattern-fanout.svg)

# What Just Happened, Structurally

- Three or four independent workstreams, running **at the same time**, **no shared plan**, **no shared conventions**
- The same shape as Workshop 2's fan-out pattern — except every branch is now a **different person's judgement calls**, not one person's fresh agent sessions
- Nothing prevented misalignment; nothing actively caused alignment either

---

<!-- _class: dark -->

# Integration Checkpoint 1

**Duration: 20 minutes**

1. Merge all three (or four) branches into one integration branch, live, in front of the room
2. Try to run the combined feature end to end
3. Don't fix anything yet — just **surface every mismatch**: naming, response shape, duplicated logic, conflicting assumptions about what "recent" or "digest period" means


---

# Debrief — Name What Broke

- Where did the parts disagree, and why?
- Did anyone talk to another trio during Round 1? What stopped the others?
- Whose agent's conventions "won" once things got merged — and was that a decision, or an accident?
- What would one shared artifact, agreed *before* coding started, have prevented?

---

<!-- _class: accent -->

# Coordination Techniques

*10:40 — 10:55*

---

# Four Team-Scale Practices

<div class="columns">
<div class="col">

### Shared instructions file
One project-instructions file for the **whole team**, agreed together — not one per person

### Interface contract, agreed first
Before splitting up: agree the shapes, names, and boundaries every part must honour

</div>
<div class="col">

### A prompt-sharing board
A shared, low-friction place to paste a prompt that worked — not locked in one person's history

### A mid-round sync
5 minutes, once, mid-sprint: "what has your agent decided or assumed so far?"

</div>
</div>

---

# Writing the Interface Contract

- Before Round 2 starts: the whole team spends a few minutes agreeing, out loud, on the shapes and names Parts A, B, and C must share
- Write it down — a short markdown file in the repo, **not** a verbal agreement everyone half-remembers
- This is the same idea as Workshop 2's shared plan document — except authored **by the team together**, not by one agent for one person

> A team-level plan document is cheap to write and expensive to skip — exactly like Workshop 2's single-agent version, just with more stakeholders.

---

<!-- _class: dark -->

# Round 2 — Coordinated Sprint

**Branches:** `exercise/hackathon-round2-a/b/c` (+ `-d` for 12 people) · **Duration: 60 minutes**

1. Same trios, same parts — extend or rebuild on the interface contract you just agreed
2. Use the shared instructions file — everyone's agent works from the same conventions now
3. Post at least one prompt or technique to the shared prompt board
4. Run the 5-minute mid-round sync at the halfway mark
5. Build to a working state by the end of the hour

---

<!-- _class: dark -->

# Integration Checkpoint 2 + Demo

**Duration: 20 minutes**

1. Merge all branches again, live
2. Run the combined feature end to end — demo it working
3. Compare directly against Checkpoint 1: what mismatches didn't happen this time? What still did?

> Some friction won't fully disappear — that's a valid and useful finding, not a failed exercise.

---

# Retrospective

- Which pitfalls from Round 1 recurred in Round 2, and which ones the coordination techniques actually fixed
- Which of the four practices felt like real overhead versus real leverage, for a team this size
- What's the one practice this team takes back and uses starting **next sprint** — not eventually
- Where's the line between "enough coordination" and "coordination overhead eating the AI speed gain"?
- *(If running Part D)* Adding one more part added a second dependency to B and C, not just one more workstream — did the team notice that happening in the moment, or only in hindsight?

---

<!-- _class: dark -->

# Team AI Pitfalls — Full Catalogue

| Pitfall | Surfaces when |
|---|---|
| **Parallel-agent merge collisions** | Multiple people's agents edit overlapping code with no awareness of each other |
| **Instruction-file drift** | Each person's local conventions diverge — same codebase, inconsistent style |
| **Prompt silos** | A good prompt or technique stays with one person instead of being shared |
| **Review bottleneck** | One senior becomes the sole verifier of everyone's AI output |
| **False shared understanding** | The team assumes alignment because "the AI agreed" — with each person's agent, separately |
| **Duplicate agentic work** | Two people's agents solve the same problem differently, unknowingly |
| **Tooling knowledge silos** | Some team members master agent modes/MCP while others lag, unnoticed until crunch |
| **Coordination overhead** | Orchestrating people and agents costs more than a quick conversation would have |

---

# Key Takeaway

> "Orchestrating agents is a solved problem you just practised. Orchestrating **people who each have an agent** is the actual hard part — and it's a team-process problem, not a tooling problem."

The fixes today were never about the AI tooling itself: a shared file, an agreed contract, a five-minute sync. The tooling just made the cost of skipping them show up faster and louder than it used to.

---

<!-- _class: accent -->

# Full-Day Extension

*Continue here only if running the full-day version*

---

# Today's Program (Full-Day Extension)

| Time | Block |
|------|-------|
| 13:00 – 14:00 | Lunch |
| 14:00 – 14:15 | Round 3 Briefing — The Complication |
| 14:15 – 15:15 | Round 3: Coordinated Sprint, With a Handoff |
| 15:15 – 15:35 | Integration Checkpoint 3 + Demo |
| 15:35 – 15:50 | Break |
| 15:50 – 16:30 | Show & Tell — Swap Prompt Libraries & Instructions Files |
| 16:30 – 17:00 | Extended Retro — Team AI Working Agreement |

---

<!-- _class: dark -->

# Round 3 — The Complication: Mid-Task Handoff

**Branches:** `exercise/hackathon-round3-a/b/c` (+ `-d` for 12 people) · **Duration: 60 minutes**

1. Same challenge, extended with a new requirement touching every part in play (announced at the briefing)
2. **20 minutes in:** each trio must hand their in-progress branch to a *different* trio, who continues it — with only what's written down, no verbal handoff
3. The receiving trio picks up: what does the interface contract, instructions file, and any notes actually tell them? What's missing?
4. Finish the round with whoever's holding each branch at the end

---

# Integration Checkpoint 3 + Demo

**Duration: 20 minutes**

- Merge and demo, same as Checkpoints 1 and 2
- New debrief question: **what did the receiving trio wish had been written down that wasn't?**
- Compare all three checkpoints — where did the team's practices hold up under a handoff, and where did they only work when the same person stayed on the same part throughout?

---

# Show & Tell

- Each team (or each trio, if running as one team) presents: their instructions file, their best shared prompt, and one pitfall they hit that isn't on the reference table
- Everyone leaves having seen at least one practice they didn't invent themselves
- Add anything genuinely new to the pitfalls catalogue on the spot

---

# Extended Retro — Team AI Working Agreement

Produce one page, written during the session, covering:

- The team's shared instructions file location and update owner
- The interface-contract habit: when is it required, who writes it
- Where the prompt-sharing board lives, going forward
- The review practice the team is adopting (who reviews what, at what risk tier)
- One thing this team will stop doing

---

<!-- _class: lead -->
# Questions?

---

<!-- _class: lead -->
<!-- _footer: "" -->

# Thank You

## Complete the feedback form before you leave

*Bring your Team AI Working Agreement (or today's retro notes) back to your next sprint retrospective.*

<br><br>

![w:400](assets/allphi-logo.png)

