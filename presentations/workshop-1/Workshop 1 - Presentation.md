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
  section.dark td,
  section.dark th,
  section.dark span {
    color: #F8FAFC;
  }
  section.dark strong {
    color: #1E9AD6;
  }
  section.dark em {
    color: #A0AEC0;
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
  .center {
    text-align: center;
  }
  section.visual p {
    text-align: center;
  }
  section.visual h1 {
    text-align: center;
  }
footer: AllPhi — Workshop 1: Understanding LLMs & AI in Your Daily Workflow
---

<!-- _class: lead -->
<!-- _footer: "" -->

# Workshop 1
## Understanding LLMs & AI in Your Daily Workflow

<br><br>

![w:400](assets/allphi-logo.png)

<!--
Welcome participants. This is a full-day workshop, 09:00 to 17:15. Today's goal: by the end of the day, everyone leaves with AI tools as a natural part of their daily workflow. Prerequisites should already be in place — if anyone doesn't have Copilot working, flag it now and we resolve it during the first break.
-->

---

# Today's Programme

| Time | Module |
|------|--------|
| 09:00 – 10:30 | Module 1: How LLMs Work |
| 10:30 – 10:45 | Break |
| 10:45 – 12:15 | Module 2: Explaining and Understanding Code |
| 12:15 – 13:15 | Lunch |
| 13:15 – 14:15 | Module 3: Generating Documentation |
| 14:15 – 14:30 | Break |
| 14:30 – 16:15 | Module 4: Refactoring and Basic Implementation |
| 16:15 – 16:30 | Break |
| 16:30 – 17:15 | Module 5: Wrap-up and Q&A |

<!--
Walk through the day. 70% hands-on, 30% instruction. Four exercises today, two of them in the afternoon. Start Module 1 at 09:00 sharp — all prerequisites must already be in place.
-->

---

<!-- _class: dark -->

# Before We Begin

![bg right:30% 80%](assets/repo-qr.png)

- GitHub Copilot: installed, authenticated, and verified
- Sample repository: cloned and building locally (`dotnet build`)
- VS Code or Visual Studio 2022+
- https://github.com/AllPhi-NV/AI-Workshops

> Download the repo and check if the solution builds. if you have any setup issues, give a shout and we will resolve them during the break. We want to start Module 1 on time.

<!--
Quick check around the room. If someone is not set up, they observe Module 1 and resolve setup during the 10:30 break. Do not delay the group.
-->

---

<!-- _class: accent -->

# Module 1
## How LLMs Work
*09:00 — 10:30*

---

# What is a Large Language Model?

- A system trained to **predict the most likely next token**
- Trained on vast amounts of text and code from the internet
- Has learned statistical patterns in language — including code
- Not a search engine. Not a database. Not a calculator.

<!--
Start with the intuition. The key framing: LLMs are prediction engines, not knowledge retrieval systems. This distinction explains most of what confuses developers about AI tools. Take a moment here — ask the group what they think an LLM is before telling them.
-->

---

<!-- _class: dark -->

# It Is Not Thinking

> "The model generates the most probable continuation of your input. There is no understanding — only pattern matching at massive scale."

<!--
Let this land. Many developers anthropomorphise the model. Correcting this early changes how they use it — they stop trusting blindly and start verifying. You can add: "It has no idea what your code does. It just knows what code that looks like this tends to be followed by."
-->

---

<!-- _class: dark -->
<!-- _footer: "Source: Alan Smith — Inside GPT" -->

![bg contain](assets/alan-smith-p35.png)

<!--
Walk through the visual. A token is roughly 3–4 characters in English. Show the token IDs — the model never sees words, it sees numbers. The coloured segments show where word boundaries are — they don't align with token boundaries. Key point: this is why token count matters for context window limits, not character count.
-->

---

# Tokens in Code

- Code tokenises differently from natural language
- Punctuation, whitespace, and identifiers each consume tokens
- `public async Task<IActionResult> GetProjects()` → more tokens than it looks
- **Context windows are measured in tokens, not characters or lines**

> https://platform.openai.com/tokenizer

<!--
If possible, open the OpenAI tokenizer playground (platform.openai.com/tokenizer) and show a .NET method being tokenised live. The visual surprise of seeing how many tokens a single line of code takes is more impactful than explaining it.
-->

---

<!-- _class: dark -->
<!-- _footer: "Source: Alan Smith — Inside GPT" -->

![bg contain](assets/alan-smith-p39.png)

<!--
English is the most token-efficient language — index 1.0. Most European languages are 1.5–2x less efficient. Non-Latin scripts are 3–5x less efficient. Implication: if your team works across languages, prompting in English is almost always the right choice for efficiency and output quality.
-->

---

# Context Windows — What the Model Can See

- The context window = the model's **working memory**
- Everything outside it is **invisible** to the model
- Copilot sends your current file + surrounding context — not your whole codebase
- This explains many Copilot limitations — not bugs, just constraints

> Analogy: imagine reading one page of a book at a time, with no memory of the previous pages.

<!--
The analogy is helpful. The model is very good at understanding the page it can see. But it has no memory of anything else. This is why Copilot gives generic suggestions when it cannot see the relevant code — it is doing the best it can with what it has.
-->

---

<!-- _class: visual -->

# What the Model Can See

![w:1000](assets/context-window-fill.png)

<!--
Walk the bar left to right: the tool's own system prompt, your copilot-instructions.md, the files and code you attached (not every open tab — more on that in Module 2), chat history, and finally the question you just typed. Point out the dashed block: the answer has to fit in the same window — output tokens count too. Land the caption: anything not in this bar — the rest of the repo, yesterday's chat — does not exist for the model.
-->

---

# Context Windows — What Happens at the Limit

- When the context window is full, **older content is dropped**
- Output quality degrades — generic answers instead of specific ones
- You get *plausible-sounding* suggestions that don't fit your codebase
- **The fix:** be deliberate about what you include in your prompt

<!--
In long Chat sessions, this is why quality drops off after many exchanges. The model has lost the beginning of the conversation. Practical advice: for long sessions, start a fresh chat with focused context rather than continuing an old one that has drifted.
-->

---

<!-- _class: visual -->

# When the Window Fills Up

![w:1000](assets/context-window-overflow.png)

<!--
Walk the three rows. Turn 1: plenty of free space. Turn 3: the window is full. Turn 7: new questions and answers have pushed the oldest content out — and that includes the open file. Only the system prompt stays pinned. Depending on the tool, old content is dropped or summarised; either way the detail is gone. This is the moment answers turn generic: the model is no longer looking at your code, only at the recent conversation about it.
-->

---

<!-- _class: dark -->
<!-- _footer: "Source: Alan Smith — Inside GPT" -->

![bg contain](assets/alan-smith-p14.png)

<!--
Walk through the pipeline left to right: Prompt & Parameters enter Pre/Post Processing (billing, content filtering, monitoring, logging), then Tokenization encodes the prompt to integers, the Model applies code and weights to produce logits, Sampling applies temperature and top-p to produce a prediction, Tokenization decodes back to text, Pre/Post Processing returns the response. This diagram ties together everything discussed so far — point back to it when covering temperature and training.
-->

---

# How Models Are Trained — Pre-Training

- Trains on vast amounts of text and code from the internet
- Learns statistical patterns: what tokens appear together, in what order
- Does **not** memorise facts — learns associations
- Has a **training cutoff**: no knowledge of events after a certain date

<!--
Keep this conceptual — the goal is intuition, not academic depth. The training cutoff is practically important: the model doesn't know about new library versions, recent API changes, or anything that happened after training ended. A common source of hallucinations with version-specific questions.
-->

---

# The Transformer Architecture

- The architecture behind every modern LLM — introduced in 2017 (*"Attention Is All You Need"*)
- Key innovation: **self-attention** — the model learns which tokens in the input are relevant to each other
- Processes the **entire input in parallel**, not word by word
- Stacks many layers of attention + feed-forward networks → deep understanding of context

> *"Attention"* is why a model can connect a pronoun to the right noun across a long paragraph — or a method call to the right definition.

<!--
Keep this at intuition level. The key insight: self-attention is what lets the model understand long-range relationships in code — e.g., a variable declared 50 lines above being used here, or a generic type parameter flowing through multiple methods. You don't need to explain the math. The practical upshot: more layers and more attention heads = better at understanding complex, long-range context.
-->

---

<!-- _class: visual -->

# Inside the Transformer

![w:1000](assets/transformer-architecture.png)

<!--
Walk the four columns. 1: the sentence is split into tokens. 2: each token becomes a list of numbers that captures its meaning plus its position. 3: those pass through a stack of identical layers — self-attention lets each token look at every earlier token, feed-forward refines what each token means. GPT-3 has 96 of these layers. 4: the result is a probability for every possible next token — 'crashed' 41%, 'was' 27% and so on. One token is picked, appended to the input, and everything runs again. That loop is why answers stream in word by word, and why longer outputs cost more. The next slide zooms into the self-attention box.
-->

---

<!-- _class: visual -->

# Self-Attention in Action

![w:1000](assets/self-attention-example.png)

<!--
Same sentence as the previous slide. To work out what 'it' refers to, the model scores every earlier token: 'bug' gets 0.55, 'developer' 0.20, the rest very little — so 'it' is understood as the bug. 'crashed' is dashed because it has not been generated yet: the model only looks backwards. The numbers are illustrative. The same mechanism is what connects a variable to its declaration fifty lines up in your code.
-->

---

# Fine-Tuning and RLHF

- **Fine-tuning:** the base model is refined for specific tasks
  - *Code completion, instruction following, chat behaviour*
- **RLHF:** human raters score outputs — the model learns to produce higher-scoring responses
- This is why Copilot *feels* different from a raw GPT model

<!--
Don't go deep on mechanics. Key takeaway: what you interact with is not the raw model. It has been shaped by fine-tuning on code and by human feedback on what good output looks like. That shaping is why Copilot is better at .NET than a general-purpose model.
-->

---

<!-- _class: visual -->

# From Base Model to Assistant

![w:1000](assets/fine-tuning-pipeline.png)

<!--
Walk the three stages left to right. Pre-training on trillions of tokens gives a base model that can only continue text. Fine-tuning on curated prompt-and-answer pairs written by people gives an instruction model that does what you ask. RLHF — people rank answers, a reward model learns their preferences — gives the assistant model you actually talk to. Then the bottom row: ask a base model 'How do I reverse a string in C#?' and it just continues the list of similar questions; the assistant model answers it. That difference is entirely down to stages 2 and 3.
-->

---

# Temperature — What It Is

- Controls how **creative vs. conservative** the output is
- **High temperature** → more varied, surprising output
- **Low temperature** → more consistent, predictable output
- Output is always a *sample* from a probability distribution — never deterministic

<!--
Analogy: low temperature means the model always picks the most likely next word. High temperature means it occasionally picks surprising words. Same model, different settings, very different feel. This also explains why you can get different answers to the same prompt on different days.
-->

---

<!-- _class: visual -->

# Temperature Reshapes the Odds

![w:1000](assets/temperature.svg)

<!--
The model's prediction is the same in all three panels. Temperature only sharpens (low) or flattens (high) the distribution before a word is sampled. At low temperature 'sunny' wins 83% of the time; at high temperature 'strange' still gets picked about one time in nine. The numbers are illustrative.
-->

---

# Temperature in Practice

<div class="columns">
<div class="col">

### When you want consistency
*Code that must compile, a precise fix, a refactoring*

Ask a precise question with the right context.

Regenerating rarely helps — fix the prompt instead.

</div>
<div class="col">

### When you want variety
*Names, alternative designs, brainstorming*

Ask for **three options**, or regenerate.

Different answers are the point.

</div>
</div>

> You usually can't set the temperature in Copilot — but you can choose how you ask.

<!--
Tools tune sampling per feature and don't publish the settings, so don't claim specific values for Copilot. What participants control is how they ask. For anything that has to be right, variety is noise: a sharper prompt and better context beat hitting regenerate. For anything creative, variety is the value: ask for several options in one go and pick.

This also explains a common surprise: the same prompt gives a different answer tomorrow. That's sampling, not a bug — and another reason to verify rather than trust.
-->

---

# What LLMs Are Genuinely Good At

- Recognising and continuing **familiar patterns** — boilerplate, repetitive structure
- **Explaining** code, error messages, and stack traces
- **Exploring** an unfamiliar codebase — finding and summarising where things live
- Writing **documentation** and suggesting **refactorings** for common smells
- **Executing a well-specified change** across files — then fixing build and test errors
- Translating between formats, languages, and conventions

<!--
These are the high-ROI use cases. The common thread: the model does best when there is an existing pattern or a clear spec to follow. Give it a vague goal and you get plausible guesswork. The multi-file item is agent mode — Copilot edits several files, runs the build and tests, and iterates on the errors. Participants will do exactly this in Exercise 4.1. Set expectations accordingly: the clearer the spec, the better the result.
-->

---

# Where LLMs Still Fail

- Your **business domain** — it only knows what is in its context
- **Code it hasn't read** — agents search, but only know what they opened
- **Runtime state** from reading alone — make it run the code or the tests
- Facts **after its training cutoff** — unless a tool fetches current docs
- **Long unsupervised runs** — drifts, claims "done", weakens tests to pass
- **Final security decisions** — a useful reviewer, not the authority

<!--
The common thread: the model fails wherever it lacks real information — your domain, files it never opened, actual runtime values, recent facts — and it fills the gap with something plausible. Tools close some of these gaps: agent mode can open files and run tests, and pasting a documentation URL lets it read current docs. But only if you let it, and only for what it actually looked at.

The newest failure mode is agentic: on long runs without check-ins, agents drift from the task, report success that isn't real, or quietly loosen a test until it passes. Review the diff, not the summary.

Arithmetic used to be on this list. Reasoning models are much better at it now, but the right habit is still: ask it to write and run code for anything that must be exact.

On security: AI is a good reviewer for spotting vulnerabilities (see "When Not to Use AI" later), but a human makes the call.
-->

---

<!-- _class: dark -->

# Hallucinations

> "The model generates what is *probable* — not what is *true*. It does not know it is wrong."

- Invented methods and APIs — the compiler usually catches these
- **Outdated APIs** — correct once, deprecated now
- **Non-existent packages** — which attackers register with malware
- **False success claims** — "all tests pass" when they never ran

<!--
Emphasise: the model is doing exactly what it was designed to do. It is generating the most probable continuation. That continuation just happens to be wrong. This is not a bug — it is the fundamental nature of the system. The most dangerous hallucinations are the ones that look right.

Walk the list from easiest to hardest to catch. Invented methods fail the build immediately. Outdated APIs compile and work — they are just what was common in the training data (e.g. Startup.cs-style setup in modern .NET). Invented packages are a security issue: attackers watch for package names models commonly hallucinate and publish malware under them ("slopsquatting"). False success claims are the agent-era hallucination: the summary says the tests pass or the config was updated, and it simply isn't true. They are the hardest to spot because they read like a status report, not an answer.
-->

---

# Mitigating Hallucinations

- **Ground it** — attach the real code (`#file`) or paste a link to current docs
- **Let the toolchain check first** — build, run the tests, run the code
- **Check every new package** — does it exist, is it the right one?
- Ask *"What assumptions are you making?"* — and review the **diff**, not the summary

> The mitigation is **verification**, not trust.

<!--
"Verify everything" is good advice nobody follows, so make it practical. First, prevent: hallucination drops sharply when the real answer is in the context — this ties straight back to the context window slides. Second, automate: the compiler and test suite catch invented APIs for free, and in agent mode the model sees those errors and fixes them itself. Third, spend your own attention where tools can't help: new dependencies, logic, and anything the model claims it did. Developers who have been burned once tend to verify everything thereafter — the goal is to get there without being burned first.
-->

---

# Responsible AI Usage

- **Data privacy:** do not paste customer code, secrets, or production data into AI tools
- **Intellectual property:** AI-generated code can contain licenced snippets
- **Code ownership:** AI suggestions must be reviewed — the developer is always responsible
- **Security:** never use AI for authentication, cryptography, or secrets without expert review

<!--
These are not theoretical concerns. IP issues with AI-generated code are an active legal area. Data privacy is an AllPhi policy requirement. Reinforce: the developer owns every line of code they commit, regardless of how it was generated.
-->

---

# AllPhi's AI Policy

- Use Company provided AI tools for development work — covered by our enterprise agreement
- **Do not** paste confidential customer data, secrets, or production information into AI tools
- **Do not** use public AI tools for customer code without approval
- Review all AI-generated code before committing
- **When in doubt: ask before you paste**

<!--
Review AllPhi's current AI policy before each delivery — it may have been updated since these materials were prepared. The core principle: treat AI tools as a colleague you work with, not a system you dump data into.
-->

---

# Tokens and Cost

- **Per-seat tools** (Copilot): cost is abstracted, but usage limits apply
- **API-based tools**: every input and output token is billed
- The habit to build now: **only include what is relevant**
  - Pasting a 2,000-line file when you need one method wastes tokens *and* degrades output quality
- This habit is good for quality **and** good for cost at scale

> Workshop 2 covers token management in depth.

<!--
Most of the room will be on Copilot per-seat. But as teams start building their own AI tooling or using API-based tools, token economics become real costs. Building the discipline now pays off. Tease Workshop 2 — token management is its own module there.
-->

---

<!-- _class: dark -->

# Exercise 1.1 — Push the Limits

**Duration: 20 minutes**

1. Ask something it should handle well — how accurate, how useful?
   *"How do I implement a basic CQRS command handler in .NET with MediatR?"*
2. Ask something it cannot know — does it decline or invent?
   *"What is the status of task #42 in our project?"*
3. Ask something plausible but unverifiable — does it decline or invent?
   *"How do I configure `AllPhi.Extensions.Caching` in .NET 8?"*
4. Group discussion: what does this tell you about using Copilot effectively?

**Debrief:** Why did question 2 and 3 behave differently? What if you had trusted the answer?

<!--
Give participants the full 20 minutes. Walk the room. Encourage them to try their own variants — ask about recent news, internal tools, anything the model cannot know. The debrief is the most important part: bring the group back and discuss findings openly before the break.

Question 2 shows how far models have come: until recently most models would happily invent a status for task #42; current models usually say they have no access to your project. Ask the room if anyone got an invented answer — try a smaller or older model in the model picker to show the difference live.

Question 3 is where hallucination still lives: AllPhi.Extensions.Caching does not exist, but the name looks so plausible that models often produce confident setup code, NuGet commands and options. The obvious-unknowable gets declined; the plausible-unknowable gets invented. Link back to the slopsquatting point on the Hallucinations slide: an invented package name is exactly what attackers register.
-->

---

<!-- _class: accent -->

# Module 2
## Explaining and Understanding Code
*10:45 — 12:15*

---

# Talking to Copilot Chat

- **Chat view** for conversations — **inline chat** (`Ctrl+I`) for quick edits in place
- Pick an **agent** for the session:

| Agent | Use it to |
|-------|-----------|
| **Ask** | ask questions and get explanations — no file changes |
| **Plan** | work out an approach before any code is written |
| **Agent** | make changes across files, run commands and tests |

- **Model picker:** stronger models reason better — and use more of your quota
- **Permissions:** decide what the agent may run without asking you first

<!--
Open Copilot Chat live and point at the controls in the chat input: agent, model, permissions. Today's exercises mostly use Ask (Module 2) and Agent (Module 4, Exercise 4.1). Plan is worth showing once: it produces a plan you review before anything changes — the same "plan first" discipline we teach in Module 4.

The model picker ties back to Tokens and Cost: premium models consume more of the monthly allowance. Default model for everyday questions, stronger model for hard reasoning or larger changes.

Permissions matter once you use Agent: by default it asks before running terminal commands. Leave that on today.

Note: this reflects VS Code. Visual Studio 2022 has Ask and Agent too, but the controls look different — check feature parity before the session if you have Visual Studio users in the room.
-->

---

# Giving Copilot Context — How It Works

- Copilot Chat does **not** read your whole codebase automatically
- The context it receives comes from three sources:
  - **Implicit:** the active file or selection — depending on your settings
  - **Attached:** files, folders, and selections you add explicitly
  - **Found:** in Agent mode, files Copilot searches for and opens itself
- Better context → better answers. Always.

<!--
Ground the audience before the exercises. Most people open Chat and type a question without thinking about what the model can actually see. This slide sets up the habit: before asking, ask yourself — does Copilot have what it needs to answer this well?

The third source is new compared to a year ago: in Agent mode Copilot can search the workspace and open files on its own. But it only knows what it actually opened — attaching the right files up front is still faster and more reliable.
-->

---

# Automatic Context — Completions vs. Chat

<div class="columns">
<div class="col">

### Inline completions
- The **active file** and your **cursor position**
- **Other open tabs** as extra signal

</div>
<div class="col">

### Copilot Chat
- The **active file or selection** — at most
- **Not** your other open tabs

</div>
</div>

> **Attach what matters** — don't rely on open tabs to reach Chat.

<!--
A common misconception, and one this deck used to repeat: "keep related files open and Copilot Chat will see them." That is true for inline completions, which use neighbouring tabs as signal. For Chat, the current VS Code documentation is explicit: attach important files instead of assuming that opening a file adds its contents to the request. Whether the active file is included depends on the interface and settings — so if it matters, attach it.
-->

---

# Adding Context Manually

<div class="columns">
<div class="col">

### Attach files and folders
Type `#` in Chat and pick a file or folder — or drag it into the chat.

*Use when:* you want Copilot to reference a class, interface, or config.

</div>
<div class="col">

### Reference a selection
Highlight code in the editor and use `#selection` in Chat.

*Use when:* you want Copilot to focus on one method or block — not the whole file.

</div>
</div>

> You can also paste a **URL**, an **error message**, or a **screenshot** straight into the chat.

<!--
Live demo opportunity. Type # in Chat and show the file picker autocomplete, then drag a file in from the explorer. Then select a method and attach it with #selection — the attached context appears as a chip in the input. The visual of context being attached makes the concept concrete immediately.

Pasting a documentation URL is the simplest way to give Copilot current docs it was not trained on — handy for new library versions.
-->

---

# Context — Practical Rules of Thumb

- **Be deliberate:** only attach what is relevant — more is not always better
- **Too much context** dilutes focus and can push important content out of the window
- If the answer is generic or wrong: ask yourself *"what didn't Copilot have access to?"*
- **Start a new chat** when you switch tasks — old history is context too

> Think of it as preparing a briefing for a colleague: give them what they need — not your entire filing cabinet.

<!--
This is the habit-forming slide. Every time participants get a poor answer from Copilot, they should ask this diagnostic question. Over time it becomes instinctive. The new-chat rule ties back to the context window overflow visual in Module 1: a long chat about task A is noise when you ask about task B. The filing cabinet analogy lands well with non-technical stakeholders too.
-->

---

# Copilot Instructions — Persistent Context for Your Repo

- Create `.github/copilot-instructions.md` (or `AGENTS.md`) in your repository
- Copilot **automatically includes** it in every chat request — no `#file` needed
- Use it to describe things every prompt should know:
  - Architecture and patterns in use (*"This project uses CQRS with MediatR"*)
  - Coding conventions (*"Validation lives in FluentValidation validators, not in handlers"*)
  - Domain language and naming rules

> Write it once. Every developer on the team benefits immediately.

<!--
This is one of the highest-leverage things a team can do. Show the file if you have one set up in the sample repo. If not, open a blank .github/copilot-instructions.md and write two or three lines live — the effect is immediate and visible. Key point: this is team-level context, not personal. It travels with the repository.

AGENTS.md is the cross-tool alternative: the same idea, also read by other coding agents. Two caveats from the docs: instructions apply to Chat and agents, not to inline suggestions as you type — and they are guidance, not a guarantee of compliance.
-->

---

# What to Put in Copilot Instructions

<div class="columns">
<div class="col">

### Good candidates
- Project architecture (*CQRS, Clean Architecture, layering rules*)
- Libraries and versions in use
- Response type conventions
- Naming patterns and folder structure
- Things you find yourself repeating in prompts

</div>
<div class="col">

### Avoid
- Secrets or credentials
- Long prose that buries the key facts
- Overly prescriptive style rules that conflict with each other
- Outdated information — keep it maintained

</div>
</div>

<!--
The file is most effective when it is short and factual. A 10-line instructions file that is accurate beats a 100-line one that is stale. Encourage teams to treat it like a living document — reviewed whenever conventions change.
-->

---

# Path-Specific Instructions

- Files named `*.instructions.md` in `.github/instructions/`
- An `applyTo` pattern decides **which files** they apply to
- Applied automatically whenever Copilot works on a matching file

```markdown
---
applyTo: "**/*Tests.cs"
---
Use xUnit and FluentAssertions. Follow Arrange-Act-Assert.
Assert on results and state — not only that a mock was called.
```

<!--
Same idea as copilot-instructions.md, but scoped. Use it for rules that only make sense for some files: test conventions for test files, the shared component library for *.razor files, naming rules for API controllers. Keeps the main instructions file short. The example rule also previews the "tests the mock" pitfall from Module 4.
-->

---

# Agent Skills — Reusable Know-How

- A folder with a **`SKILL.md`**: a name, a description, and step-by-step instructions
  - Optionally with scripts, templates, or reference files
- Copilot reads only the **description** up front — the full skill loads **when a task matches**
- Or run it yourself: type `/` and pick the skill
- Examples in our `skill-library/`: `refine-ticket`, `stand-up`

<!--
Skills package a repeatable task — how we refine a ticket, how we write a stand-up — so Copilot can do it the team's way. They are an open standard (agentskills.io), so the same skill works across tools that support it.

The key difference from instructions: instructions are always on (or on for matching files); a skill costs almost nothing until it is needed, because only its one-line description is loaded until a task matches. Open skill-library/stand-up/SKILL.md and show the description — that sentence is what Copilot uses to decide when to load it.

If anyone has used prompt files (.prompt.md): the VS Code docs now call them legacy and recommend skills for new work. Workshop 2 goes deep on writing skills.
-->

---

# Which One When?

| What | Applies | Use it for |
|------|---------|-----------|
| `copilot-instructions.md` / `AGENTS.md` | **Every** request | Architecture, conventions, domain language |
| `*.instructions.md` | Requests on **matching files** | File-type rules — tests, components, APIs |
| **Skills** (`SKILL.md`) | When a **task matches**, or via `/` | Repeatable tasks done the team's way |

> All three live in the repository — versioned, reviewed, and shared like code.

<!--
Summary slide. The layering: global context, file-type rules, task know-how. If participants remember one thing: put what every prompt should know in the instructions file, and package what you do repeatedly as a skill.
-->

---

# The Most Underrated AI Use Case

- Most developers think of AI as a **code generator**
- But **explaining existing code** is where AI saves the most time in practice
  - Understanding a legacy codebase
  - Reviewing a colleague's PR
  - Returning to code you wrote six months ago
- It is also **lower risk** — AI is reading, not writing

<!--
Reset expectations. The assumption coming in is usually "AI writes code for me." Shift this: AI also reads code for you, and that might be more valuable in a team with years of accumulated history. Understanding is often the real bottleneck, not writing.
-->

---

# Prompting for Explanations — It Matters

<div class="columns">
<div class="col">

### Vague
*"Explain this code."*

Generic response.
Unhelpful for real understanding.

</div>
<div class="col">

### Specific
*"Explain what this method does, what inputs it expects, what it returns, and flag any potential issues."*

Even better: *"...as if I know C# but haven't used MediatR before."*

</div>
</div>

<!--
Show this live if possible. Paste the same code snippet with both prompts and show the difference in output quality. The audience will get it immediately. The key insight: AI tailors its explanation to the context you give it.
-->

---

# Ask for the Right Level

- **Line-by-line:** when you need to understand exactly what is happening
- **High-level summary:** when you need orientation in unfamiliar code
- **Architectural role:** when you need to understand how something fits the system

> Copilot handles all three — you just need to ask for the right one.

<!--
Developers often ask for line-by-line when they actually need a summary, and vice versa. The level of explanation should match the goal: orientation (summary), debugging (line-by-line), design review (architectural).
-->
  
---

# Error Messages and Stack Traces

- Paste the stack trace directly into Copilot Chat
- Ask: *"What is causing this exception and where should I look first?"*
- AI is very good at parsing stack traces — this is pattern matching at its best
- Significant time savings on common error patterns

> One of the highest-ROI habits you can build today.

<!--
Demo this live if you have a stack trace handy. The model is trained on millions of error messages. It recognises patterns that would take a developer minutes to parse. Show how it points directly to the likely root cause and suggests where to look.
-->

---

# When AI Explanations Go Wrong

- AI can **confidently explain code incorrectly**
- Especially dangerous with:
  - Unusual or custom patterns
  - Internal DSLs and domain-specific logic
  - Code that looks like a familiar pattern but isn't
- The model describes what code *looks like* it does — not what it *actually* does

<!--
The flip side of the previous slides. The same capability that makes AI good at explaining common patterns makes it confidently wrong about unusual ones. It pattern-matches to the nearest thing it knows.
-->

---

# How to Verify an AI Explanation

- Ask: *"What assumptions are you making in this explanation?"*
- Run the code and compare actual behaviour to the explanation
- Check the tests — they describe intent
- Cross-reference with colleagues who wrote the code

> Trust, but verify. Especially in unfamiliar codebases.

<!--
Build this as a habit, not a one-off. The goal is not to distrust AI — it is to use it as a starting point, not an endpoint. The best developers use AI to get oriented quickly, then verify with the actual code and tests.
-->

---

<!-- _class: dark -->

# Exercise 2.1 — Explain the Legacy Code

**Branch:** `exercise/w1-module2` · **Duration: 25 minutes**

1. Open `Infrastructure/Reports/LegacyReportGenerator.cs`
2. Use Copilot Chat to get:
   - A **high-level summary** of what the method does
   - A **line-by-line explanation**
   - What it **returns** and under what conditions
3. Write a one-paragraph plain-English description
4. Compare your description with a partner

**Debrief:** Where was the AI explanation accurate? Where was it uncertain or wrong? How did you verify it?

<!--
This file is deliberately complex and undocumented. Participants will find that AI gets the broad strokes right but sometimes misses details. The compare-with-a-partner step surfaces differences in how AI explained the same code to different people — a useful discussion starter.
-->

---

<!-- _class: dark -->

# Exercise 2.2 — Diagnose a Bug

**Branch:** `exercise/w1-module2` · **Duration: 20 minutes**

1. Run the sample project and call `GET /api/projects/{id}` with an invalid GUID
2. Copy the resulting stack trace into Copilot Chat
3. Ask: *"What is causing this exception? Where should I look first? What is the fix?"*
4. Validate the suggested fix by reading the code — do you agree with it?
5. Apply the fix and verify the endpoint works correctly

**Debrief:** How did AI's diagnosis compare to your own? Did it point you to the right place immediately?

<!--
This exercise has a known correct answer — there is a specific bug. Good moment to observe who trusts AI without verifying (applies the fix immediately) vs. who reads the code first. Both outcomes are worth discussing in the debrief.
-->

---

<!-- _class: accent -->

# Module 3
## Generating Documentation
*13:15 — 14:15*

---

# Documentation as a First-Class Output

- Documentation is often the **last thing written** and the first to become outdated
- The hard part is **starting** — not the writing itself
- AI generates a first draft in seconds
- **Your job shifts:** from writing to reviewing and refining

<!--
The key reframe: documentation is no longer a blank-page problem. The bottleneck shifts from "I don't know what to write" to "I need to verify this is accurate." That is a much faster and more sustainable workflow.
-->

---

# XML Doc Comments — Prompting for Specificity

- Generic prompt → generic output
- **Good prompt:** *"Generate complete XML documentation. Be specific about what each parameter is used for and what the return value represents."*
- Review every `<summary>` — AI tends to restate the method name, not explain its purpose
- The `<param>` and `<exception>` sections are often more accurate than the summary

<!--
Show a live example if possible. Generate docs for a method with a non-obvious purpose and show how AI defaults to restating the method name. Then show how a more specific prompt changes the output.

Callback to Module 2: if you find yourself typing "be specific, explain the purpose" every time, put it in a path-specific instructions file for *.cs files — the documentation style then applies automatically.
-->

---

# README Generation

- AI READMEs are **generic by default**
- **Attach the real sources** with `#` — controller, command, validator, response model — or let Agent find them
- Ask for a **structure:** *"what it does, request format, response format, validation rules, a usage example"*
- Bonus: ask for a **Mermaid diagram** of the request flow — it renders in GitHub and VS Code

<!--
The pattern: give AI the raw material and ask for a specific format. Don't say "write a README" — AI will produce a generic template. Tell it exactly what sections you need and what information to put in each one.

Callback to Module 2: the raw material is files, so attach them rather than pasting. The classic miss is validation rules — they live in the validator, not the handler or controller. If the validator isn't in context, Copilot will invent plausible rules.

Mermaid diagrams are a quick win: a sequence diagram of controller → MediatR → handler → database takes seconds to generate and renders directly in GitHub and VS Code. Same review rule applies — check every arrow against the code.
-->

---

# API Documentation — Swagger UI

- XML comments on controller actions can **show up in Swagger UI**
- In our project that takes two setup steps:
  - `GenerateDocumentationFile` in the API project file
  - `IncludeXmlComments(...)` in `AddSwaggerGen`
- Add `[ProducesResponseType]` so the possible responses are documented too
- Copilot often suggests `[SwaggerOperation]` — that needs a **package we don't have**

<!--
One of the easiest high-value wins to demonstrate. Most .NET projects have underdocumented Swagger. The sample API uses Swashbuckle, and several ProjectsController actions already have XML comments — yet none of them appear in Swagger UI. Ask the room why. Answer: the XML documentation file is never generated or loaded. Once both setup steps are in place, every existing comment lights up.

The [SwaggerOperation] attribute is a live example of the hallucination lesson from Module 1: it is real, but it lives in Swashbuckle.AspNetCore.Annotations, which this project doesn't reference. Copilot suggests it confidently, and the build fails. Check that a package exists — and is actually referenced — before accepting code that depends on it.

Side note if someone asks: new .NET templates use the built-in Microsoft.AspNetCore.OpenApi instead of Swashbuckle, which also supports XML comments. The principle is the same.
-->

---

<!-- _class:  -->

# The Review Step Is Mandatory

> "AI-generated documentation describes what the code *looks like* it does — not what it *actually* does."

Always review against the actual implementation before committing.

When Agent writes the docs straight into your files, the review happens in the **diff** — keep what you checked, undo the rest.

<!--
Show an example where AI-generated docs are subtly wrong — a method that does something non-obvious and AI describes the obvious version. This happens with validation logic, error handling side effects, and any code with implicit contract assumptions.

Also worth saying: the cheapest way to keep docs accurate is to update them in the same change as the code. When you ask Copilot to change behaviour, ask it to update the XML comments and README in the same request — then review both in one diff.
-->

---

<!-- _class: dark -->

# Exercise 3.1 — Document the Create Project Feature

**Branch:** `exercise/w1-module3` · **Duration: 45 minutes**

1. Generate **XML doc comments** for `CreateProjectCommandHandler` and `ProjectsController.CreateProject`
2. Attach the **command and validator**, then write a **README section** for the feature
3. In **Agent** mode, make the XML comments **appear in Swagger UI** — check in the browser
4. Review every output against the code — **refine at least one** prompt
5. Keep only what you checked — review the **diff**

**Debrief:** What made the output good or poor? Which prompt change helped most?

<!--
45 minutes is intentional — three distinct outputs plus a refinement step. Walk the room and encourage participants to share examples where output was generic and how they improved it. The iteration step is the most important learning moment of this module.

The README section goes in workshop-1/README.md (create it if it doesn't exist) — say this out loud when you start the exercise.

Files: the handler is in Application/Projects/Commands/CreateProject/, next to CreateProjectCommand.cs and CreateProjectCommandValidator.cs. The handler is only a few lines — the interesting facts (validation rules, the 201 Created response with a Location header) live in the validator and the controller. Participants who don't attach those get invented validation rules in their README: a perfect debrief example.

Step 3, what to watch for:
- The fix is GenerateDocumentationFile in the API .csproj plus IncludeXmlComments in AddSwaggerGen. For comments on CreateProjectCommand's properties to appear, the Application project needs GenerateDocumentationFile too, with its XML file included as well.
- Enabling GenerateDocumentationFile floods the build with CS1591 "missing XML comment" warnings. Good discussion point: suppress with NoWarn, or treat them as a to-do list?
- Some agents will add [SwaggerOperation] and the Annotations package. Ask them: did you need a new dependency for this?
-->

---

<!-- _class: accent -->

# Module 4
## Refactoring and Basic Implementation
*14:30 — 16:15*

---

# Refactoring vs. Generation

<div class="columns">
<div class="col">

### Generation
Describe **what you want built**

*"Implement a CQRS command handler for creating a project"*

</div>
<div class="col">

### Refactoring
Describe the **property you want to improve**

*"Reduce duplication. Extract validation into a private method. Keep the same external behaviour."*

</div>
</div>

> Bad: *"Make this better."* — Good: describe specifically what *better* looks like.

<!--
The distinction matters because AI needs constraints to refactor well. Without constraints, "make this better" produces unpredictable changes. With constraints, it produces targeted, reviewable improvements.
-->

---

# How to Prompt for Refactoring

1. **Check the tests** cover the behaviour — if not, have AI write them first
2. Attach the code **and what it should use** — domain entities, validators
3. Describe the **specific property** to improve — and the **constraints**
4. Ask for **one change at a time** — run the tests after each one

<!--
Step 1 is the one people skip. A refactoring is only safe if something tells you behaviour hasn't changed. If the tests don't cover the behaviour you're touching, ask Copilot to write characterisation tests for the current behaviour first — then refactor against them. Exercise 4.2 shows what happens when you don't.

Step 2: the best refactoring often uses code that already exists — a domain method, a validator, a helper. Copilot only knows about it if it's in context.

The one-change-at-a-time advice is important. It is tempting to ask AI to "refactor the whole thing." The result is a large diff that is hard to review and hard to roll back. Small, focused refactorings are safer and teach better habits. In Agent mode, ask it to run the tests after each change.
-->

---

# Implementing from a User Story — The Pattern

1. **Read** the user story
2. **Plan** — use the **Plan** agent: *"What changes are needed, in which files, in what order?"*
3. **Review** the plan — does it follow the architecture? Does it make sense?
4. **Implement** with **Agent**, one component at a time
5. **Verify** each step before moving to the next

<!--
This maps directly onto the agents from Module 2: Plan produces the plan without touching files, you review and correct it, then Agent implements it. This is a workflow, not a one-shot prompt. The plan step is crucial — it surfaces assumptions and architectural misunderstandings before any code is written. If the plan is wrong, fix it before implementing. A bad plan implemented by AI is worse than no plan at all.
-->

---

<!-- _class: dark -->

# Don't Ask for Everything at Once

> "The more you ask for in one prompt, the less control you have over the output — and the harder it is to review."

- Ask for the **plan** first
- Implement **one component** at a time
- **Review** before moving on

<!--
The single most common mistake developers make when starting with AI. They ask for an entire feature in one prompt, get a large block of code, and struggle to verify it. The discipline: treat AI like a pair programmer, not a code generator.

Agent mode makes the temptation bigger: it can produce a whole feature across ten files in one go, and the summary will say it all works. The diff is what you have to review — keep it small enough to actually read.
-->

---

# Prompt Engineering — Be Specific

- Vague prompts produce vague output
- Include: **what** you want, **what format**, **what constraints**
- *"Implement only the handler, not the controller"*
- *"Use the domain method on `TaskItem` — don't set properties directly"*
- *"Throw `NotFoundException` when the task doesn't exist, like the other handlers"*
- The more specific the request, the less the model has to guess

<!--
Specificity is the single biggest lever on output quality. Every time AI output disappoints, ask: what additional context would have helped? Then add that context to the next prompt. Over time, this builds a strong prompting intuition.
-->

---

# Prompt Engineering — Context and Iteration

- **Attach the relevant files** — the code to change and the code it should follow
- Describe the **architecture:** *"this uses CQRS with MediatR and FluentValidation"*
- The **first response is rarely the final one** — iteration is part of the process
- Ask follow-up questions, request alternatives, push back on output you disagree with

<!--
Iteration is not a sign of failure — it is the workflow. The developers who get the most from Copilot treat it as a conversation, not a one-shot query. Every refinement round teaches you what context the model needed.
-->

---

# Writing Unit Tests with AI

- Name the target: *"Generate unit tests for the `Handle` method in `CreateProjectCommandHandler`"*
- **Attach an existing test file** — Copilot follows its style, helpers, and libraries
- In **Agent** mode, let it **run the tests** and fix what fails
- AI generates tests quickly — the challenge is **quality**, not quantity

<!--
Setup for the next slide. Unit test generation is one of AI's most popular use cases and one of its sneakiest failure modes. Generate some tests live if you can, then ask the group what they notice about them.

Attaching an existing test file is the quickest win: the repo uses xUnit, Moq and FluentAssertions with its own async EF helpers (TestAsyncQueryProvider). Without an example, Copilot may pick different libraries or reinvent the helpers.

One caution with "let it run the tests and fix what fails": an agent can make a failing test pass by weakening the test instead of fixing the code. Check what changed.
-->

---

<!-- _class: dark -->

# The "Tests the Mock" Pitfall

> "If your test only verifies that a mock was called — it is not testing anything."

Copilot often generates tests that set up mocks, call the method, and assert the mock was called.

**Ask instead:** *"Generate unit tests that verify the business logic — not just that dependencies were invoked."*

<!--
The sample repo has a real example: open tests/.../Tasks/UpdateTaskItemCommandHandlerTests.cs and look at Handle_ExistingTask_CallsSaveChangesOnce. It only verifies that SaveChangesAsync was called. Ask: what does this actually test? If you delete every line that changes the task, it still passes. Compare it with Handle_ExistingTask_UpdatesTaskFieldsCorrectly in the same file, which asserts on the resulting state. Then show how a better prompt produces tests like the second one.
-->

---

# When Not to Use AI

- **Security-sensitive code:** authentication, authorisation, cryptography
- **Complex business logic** that requires domain knowledge AI doesn't have
- **Performance-critical code** where you need to understand every allocation

> In these cases: **write the code yourself** — then use AI to *review* it afterward.

<!--
Knowing when not to use a tool is as important as knowing how to use it. The pattern for these cases: write it yourself, then ask AI to review. That is a safer dynamic than asking AI to write something high-stakes and verifying afterward.
-->

---

<!-- _class: dark -->

# Exercise 4.1 — Implement a Feature

**Branch:** `exercise/w1-module4` · **Duration: 40 minutes**

**User story:** *As a project manager, I want to mark a task as completed with an optional note, so that I can track when and why tasks were finished.*
**Constraint:** no database changes — set the status to **Done**, store the note as a **comment**

1. Use the **Plan** agent — which files, what order? Review it against the architecture
2. Implement with **Agent**: domain, command, validator, handler, controller action
3. Generate **unit tests** for the handler — and run them
4. Review the diff — do the tests check something meaningful?

**Debrief:** What did you accept as-is? What did you fix? Did it use the domain?

<!--
40 minutes. Most complex exercise of the day. Walk the room actively. The debrief question is the key learning moment: what did AI get right vs. what required developer judgment? That line is different for every participant.

Why the constraint: TaskItem has no completion fields, and adding them would need an EF Core migration (the API runs Database.Migrate() at startup). That turns the exercise into EF tooling. Status Done plus a Comment covers the story without schema changes: the comment's CreatedAt records when, its content records why.

What to watch for:
- Does the plan add a Complete() method on TaskItem, or does the handler set Status directly (or via reflection, copying the messy handler)? The domain method is the better design — discuss.
- Comment requires an Author. There is no authentication in the sample, so the command needs one. Did the plan notice, or did the AI invent a default like "system"?
- What happens when you complete a task that is already Done? Nobody specified it. Did the AI pick a behaviour silently, or ask? Either way, it's a product decision, not the model's.
- Tests: look for CallsSaveChangesOnce-style tests that only verify the mock.
-->

---

<!-- _class: dark -->

# Exercise 4.2 — Refactor the Messy Method

**Branch:** `exercise/w1-module4` · **Duration: 25 minutes**

1. Open `Application/Tasks/Commands/UpdateTaskItem/UpdateTaskItemCommandHandler.cs`
2. Attach `TaskItem` and the validator — ask *"What is wrong with this handler?"*
3. Ask for a **refactoring plan**, then apply it **one change at a time**
4. Run the existing tests — then ask: **do they cover what you changed?**
5. **Do not accept changes you do not understand**

**Debrief:** What did the refactoring remove? Did behaviour change — and would the tests have told you?

<!--
Reinforce "review carefully" verbally. Some participants will accept all changes without reading. The goal is to show that AI's refactoring is a starting point — the developer decides what to keep.

What is in the handler (do not reveal up front — let them find it):
- It sets properties via reflection, while TaskItem.Update(...) already exists and does the same, including UpdatedAt. The best refactoring is "call the domain method" — Copilot only suggests it if TaskItem is in context.
- It duplicates validation that UpdateTaskItemCommandValidator already runs through the MediatR pipeline — and the two disagree: the handler caps Description at 500 characters, the validator at 2000. A 501–2000 character description passes validation, then the handler throws ArgumentException, which the middleware turns into a 500. That is a real bug.
- The trap: the handler's Enum.IsDefined checks for Status and Priority are the only enum validation anywhere — the validator has none. "Remove the duplicated validation" usually removes these too, silently.
- The existing three tests don't cover validation at all, so they pass either way. "Tests pass" is not "behaviour preserved". The right fix: move the enum checks into the validator (IsInEnum) and decide deliberately what the Description limit should be.

Debrief around that last point: who noticed the enum checks disappeared? Who noticed the 500/2000 conflict? Would anyone have shipped it?
-->

---

<!-- _class: accent -->

# Module 5
## Wrap-up and Q&A
*16:30 — 17:15*

---

<!-- _class: dark -->

# Key Takeaway 1

> "LLMs generate **probability**, not truth."

Always verify output — especially for logic, facts, and anything security-sensitive.

<!--
Read it out, then ask: who got a confident wrong answer today? Exercise 1.1's invented package is the easy example to point back to. The model is not lying — it is doing exactly what it was built to do.
-->

---

<!-- _class: dark -->

# Key Takeaway 2

> "**Context is everything.**"

The quality of Copilot's output is directly proportional to the quality of context you give it. **Attach what matters** — Chat doesn't see your open tabs or your whole repo.

<!--
Ask: when did a better answer today come from better context rather than a better prompt? Typical answers: the validator attached in Exercise 3.1, TaskItem attached in Exercise 4.2. Remind them of the open-tabs misconception — it's the one habit to unlearn.
-->

---

<!-- _class: dark -->

# Key Takeaway 3

> "**Explaining** code is as valuable as **generating** it."

Use AI to understand before you build.

<!--
Ask: where in your current project would this have saved you time this month? A legacy module, a colleague's PR, a stack trace. This is also the lowest-risk way to build the habit — the AI reads, you decide.
-->

---

<!-- _class: dark -->

# Key Takeaway 4

> "Documentation is a **solved** problem — for first drafts."

AI handles the blank page. You handle the accuracy review.

<!--
Ask: who got invented validation rules in their README in Exercise 3.1? That is the accuracy review in one example. Docs describe what code looks like it does — only you can check what it actually does.
-->

---

<!-- _class: dark -->

# Key Takeaway 5

> "The **AI-first** mindset does not mean **AI-only**."

Know when to write the code yourself.

<!--
Security-sensitive code, domain logic the model doesn't know, performance-critical paths: write it yourself, then use AI to review. Ask the room for one example from their own work where they'd draw that line.
-->

---

<!-- _class: dark -->

# Key Takeaway 6

> "**Plan first.** Review the **diff**."

Passing tests and a confident summary are not proof.

<!--
The lesson of the afternoon. Exercise 4.1: did the plan use the domain, or did it set the status directly? Exercise 4.2: the tests passed even when the enum validation disappeared. Agents will tell you they're done. The diff tells you what they actually did — read it before you keep it.
-->

---

# Coming Up — Workshop 2

**Advanced AI-Assisted Development**

- **AI across the Scrum cycle:** refinement, planning, stand-ups, review
- **The agentic coding landscape:** Copilot, Claude Code, Codex — and how to choose
- **Multi-agent orchestration:** one long hands-on build with agents working together
- **Token & context management:** keeping agents effective on large codebases

> Works with **any** AI coding assistant — bring the one you use.

<!--
Plant the seed for Workshop 2. It assumes daily hands-on use of an AI assistant — it does not re-explain what an LLM is or how Chat works. The 2-week gap is real: participants who use Copilot daily in the intervening weeks get significantly more from Workshop 2. Encourage them to bring real questions and pain points from their projects.

Workshop 2 is tool-agnostic: examples use GitHub Copilot, Claude Code, Codex and others interchangeably. The skills introduced today (skill-library/) come back there in depth.
-->

---

<!-- _class: lead -->
# Questions?

<!--
Keep Q&A open — anything can come up. The "will AI replace developers" question deserves a nuanced answer: acknowledge the concern, then reframe. Developers who use AI tools are already more productive, and that gap will widen. The question is not whether to use AI — it is how to use it well.
-->

---

<!-- _class:  -->
<!-- _footer:  "" -->
# Feedback

<div class="center"> 
<img src="assets/feedback.png" width="400" style="display: block; margin: 0 auto;" />
</div>

<!--
Leave this up while people fill in the form — give them the full 10 minutes before the final slide. Mention that feedback directly shapes the next version: this deck was rewritten based on it.
-->

---

<!-- _class: lead -->
<!-- _footer: "" -->

# Thank You

## Complete the feedback form before you leave

*Your feedback shapes the next version of this workshop.*

<br><br>

![w:400](assets/allphi-logo.png)

<!--
Share the Microsoft Forms feedback link. Give participants 10 minutes to complete it before leaving. Thank them for their engagement throughout the day.
-->
