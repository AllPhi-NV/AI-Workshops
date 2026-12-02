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
footer: AllPhi — Workshop 1: Understanding LLMs & AI in Your Daily Workflow
---

<!-- _class: lead -->
<!-- _footer: "" -->

# Workshop 1
## Understanding LLMs & AI in Your Daily Workflow

<br><br>

![w:400](assets/allphi-logo.png)

---

# Today's Programme

| Time | Module |
|------|--------|
| 09:30 – 10:30 | Module 1: How LLMs Work |
| 10:30 – 10:45 | Break |
| 10:45 – 12:15 | Module 2: Explaining and Understanding Code |
| 12:15 – 13:15 | Lunch |
| 13:15 – 14:15 | Module 3: Generating Documentation |
| 14:15 – 14:30 | Break |
| 14:30 – 16:15 | Module 4: Refactoring and Basic Implementation |
| 16:15 – 16:30 | Break |
| 16:30 – 17:00 | Module 5: Wrap-up and Q&A |

---

<!-- _class: dark -->

# Before We Begin

- GitHub Copilot: installed, authenticated, and verified
- Sample repository: cloned and building locally (`dotnet build`)
- VS Code or Visual Studio 2022+
- https://allphi-belgium-nv.ghe.com/AllPhi-Be/AI-Workshops

> Download the repo and check if the solution builds. if you have any setup issues, give a shout and we will resolve them during the break. We want to start Module 1 on time.

---

<!-- _class: accent -->

# Module 1
## How LLMs Work
*09:30 — 10:30*

---

# What is a Large Language Model?

- A system trained to **predict the most likely next token**
- Trained on vast amounts of text and code from the internet
- Has learned statistical patterns in language — including code
- Not a search engine. Not a database. Not a calculator.

---

<!-- _class: dark -->

# It Is Not Thinking

> "The model generates the most probable continuation of your input. There is no understanding — only pattern matching at massive scale."

---

<!-- _class: dark -->
<!-- _footer: "Source: Alan Smith — Inside GPT" -->

![bg contain](assets/alan-smith-p35.png)

---

# Tokens in Code

- Code tokenises differently from natural language
- Punctuation, whitespace, and identifiers each consume tokens
- `public async Task<IActionResult> GetProjects()` → more tokens than it looks
- **Context windows are measured in tokens, not characters or lines**

> https://platform.openai.com/tokenizer

---

<!-- _class: dark -->
<!-- _footer: "Source: Alan Smith — Inside GPT" -->

![bg contain](assets/alan-smith-p39.png)

---

# Context Windows — What the Model Can See

- The context window = the model's **working memory**
- Everything outside it is **invisible** to the model
- Copilot sends your current file + surrounding context — not your whole codebase
- This explains many Copilot limitations — not bugs, just constraints

> Analogy: imagine reading one page of a book at a time, with no memory of the previous pages.

---

# Context Windows — What Happens at the Limit

- When the context window is full, **older content is dropped**
- Output quality degrades — generic answers instead of specific ones
- You get *plausible-sounding* suggestions that don't fit your codebase
- **The fix:** be deliberate about what you include in your prompt

---

<!-- _class: dark -->
<!-- _footer: "Source: Alan Smith — Inside GPT" -->

![bg contain](assets/alan-smith-p14.png)

---

# How Models Are Trained — Pre-Training

- Trains on vast amounts of text and code from the internet
- Learns statistical patterns: what tokens appear together, in what order
- Does **not** memorise facts — learns associations
- Has a **training cutoff**: no knowledge of events after a certain date

---

# The Transformer Architecture

- The architecture behind every modern LLM — introduced in 2017 (*"Attention Is All You Need"*)
- Key innovation: **self-attention** — the model learns which tokens in the input are relevant to each other
- Processes the **entire input in parallel**, not word by word
- Stacks many layers of attention + feed-forward networks → deep understanding of context

> *"Attention"* is why a model can connect a pronoun to the right noun across a long paragraph — or a method call to the right definition.

---

# Fine-Tuning and RLHF

- **Fine-tuning:** the base model is refined for specific tasks
  - *Code completion, instruction following, chat behaviour*
- **RLHF:** human raters score outputs — the model learns to produce higher-scoring responses
- This is why Copilot *feels* different from a raw GPT model

---

# Temperature — What It Is

- Controls how **creative vs. conservative** the output is
- **High temperature** → more varied, surprising output
- **Low temperature** → more consistent, predictable output
- Output is always a *sample* from a probability distribution — never deterministic

---

# Temperature in Practice

<div class="columns">
<div class="col">

### Inline Completions
*Low temperature*

Consistent, predictable suggestions.

You want the same correct completion every time.

</div>
<div class="col">

### Copilot Chat
*Higher temperature*

Varied, exploratory responses.

You want ideas, alternatives, and different approaches.

</div>
</div>

---

# What LLMs Are Genuinely Good At

- Recognising and continuing **familiar code patterns**
- Generating **boilerplate** and repetitive structure
- **Explaining** code, error messages, and stack traces
- Writing **documentation** from existing code
- Suggesting **refactorings** for common code smells
- Translating between formats, languages, and conventions

---

# Where LLMs Reliably Fail

- Reasoning about **runtime state** — what does this variable hold at this point?
- Understanding your **specific business domain** and context
- Knowing about **code it cannot see** — anything outside the context window
- Anything requiring knowledge **after its training cutoff**
- **Precise arithmetic**, counting, and deterministic logic
- **Security-sensitive** reasoning

---

<!-- _class: dark -->

# Hallucinations

> "The model generates what is *probable* — not what is *true*. It does not know it is wrong."

- Invented method names and non-existent APIs
- Plausible but incorrect library versions
- Logically coherent but factually wrong explanations

---

# Mitigating Hallucinations

- **Verify everything** — especially method names, library versions, and logic
- Ask: *"What assumptions are you making in this answer?"*
- Cross-reference with official documentation, tests, and running code
- The more specific your prompt, the less room for invention

> The mitigation is **verification**, not trust.

---

# Responsible AI Usage

- **Data privacy:** do not paste customer code, secrets, or production data into AI tools
- **Intellectual property:** AI-generated code can contain licenced snippets
- **Code ownership:** AI suggestions must be reviewed — the developer is always responsible
- **Security:** never use AI for authentication, cryptography, or secrets without expert review

---

# AllPhi's AI Policy

- Use GitHub Copilot for development work — covered by our enterprise agreement
- **Do not** paste confidential customer data, secrets, or production information into AI tools
- **Do not** use public AI tools for customer code without approval
- Review all AI-generated code before committing
- **When in doubt: ask before you paste**

---

# Tokens and Cost

- **Per-seat tools** (Copilot): cost is abstracted, but usage limits apply
- **API-based tools**: every input and output token is billed
- The habit to build now: **only include what is relevant**
  - Pasting a 2,000-line file when you need one method wastes tokens *and* degrades output quality
- This habit is good for quality **and** good for cost at scale

> Workshop 2 covers token management in depth.

---

<!-- _class: dark -->

# Exercise 1.1 — Push the Limits

**Duration: 20 minutes**

1. Ask Copilot Chat something it should handle well:
   *"How do I implement a basic CQRS command handler in .NET with MediatR?"*
2. Observe the output — how accurate? How useful?
3. Now ask something it cannot know:
   *"What is the status of task #42 in our project?"*
4. Observe: does it decline, or does it hallucinate a plausible answer?
5. Group discussion: what does this tell you about how to use Copilot effectively?

**Debrief:** Where did Copilot do well? Where did it fail? What would have happened if you trusted the hallucinated answer?

---

<!-- _class: accent -->

# Module 2
## Explaining and Understanding Code
*10:45 — 12:15*

---

# Giving Copilot Context — How It Works

- Copilot Chat does **not** read your whole codebase automatically
- The context it receives is assembled from several sources:
  - **Automatic:** your currently active file, open tabs in your IDE
  - **Manual:** files, symbols, or selections you explicitly attach
- Better context → better answers. Always.

---

# Automatic Context — What Copilot Already Sees

<div class="columns">
<div class="col">

### Always included
- The **currently active file** in the editor
- Your **cursor position** (for inline completions)

</div>
<div class="col">

### Often included
- **Other open tabs** in VS Code (Copilot uses these as additional signal)
- **Workspace structure** hints (file names, folder names)

</div>
</div>

> Keep your relevant files **open** — closed files are invisible to the model.
> **Close unrelated tabs** to keep the context clean and focused.

---

# Adding Context Manually

<div class="columns">
<div class="col">

### Attach a file
Type `#file` in Copilot Chat and pick a file.
Copilot reads the full content of that file as part of your prompt.

*Use when:* you want to reference a class, interface, or config that is not currently open.

</div>
<div class="col">

### Reference a selection
Highlight code in the editor → right-click → **Copilot → Ask about selection**, or use `#selection` in Chat.

*Use when:* you have a specific method or block you want Copilot to focus on — not the whole file.

</div>
</div>

---

# Context — Practical Rules of Thumb

- **Be deliberate:** only attach what is relevant — more is not always better
- **Too much context** dilutes focus and can push important content out of the window
- If the answer is generic or wrong: ask yourself *"what didn't Copilot have access to?"*
- Closing tabs you're done with keeps the implicit context clean

> Think of it as preparing a briefing for a colleague: give them what they need — not your entire filing cabinet.

---

# Copilot Instructions — Persistent Context for Your Repo

- Create `.github/copilot-instructions.md` in your repository
- Copilot **automatically includes** this file in every Chat interaction — no `#file` needed
- Use it to describe things every prompt should know:
  - Architecture and patterns in use (*"This project uses CQRS with MediatR"*)
  - Coding conventions (*"Always use `Result<T>` instead of throwing exceptions"*)
  - Domain language and naming rules

> Write it once. Every developer on the team benefits immediately.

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

---

# Custom Prompting — Reusable Prompt Files

- Create `.prompt.md` files in `.github/prompts/` (or your workspace prompts folder)
- Attach them on demand with `#` in GitHub Copilot Chat
- Great for repeatable, team-wide tasks:
  - *Generate a unit test for this method following our AAA convention*
  - *Create a new CQRS command with handler and validator*
  - *Review this code for security issues using OWASP Top 10*
- Prompts can reference other files and use variables (`${input:description}`)

> Write once, reuse forever — and share across the team via source control.

---

# Skills — Teaching Copilot New Tricks

- **Skills** (`.instructions.md` with `applyTo`) extend Copilot's default behaviour for specific file types or tasks
- Define **how** Copilot should respond in a given context:
  - *When editing `*.razor` files, always use the project's shared component library*
  - *When writing tests, always use xUnit and FluentAssertions*
  - *When creating API endpoints, follow our RESTful naming conventions*
- Applied automatically — no need to repeat rules in every prompt

<div class="columns">
<div class="col">

### Prompt files
On-demand, explicit invocation

</div>
<div class="col">

### Skills (instructions)
Always-on, context-triggered

</div>
</div>

---

# The Most Underrated AI Use Case

- Most developers think of AI as a **code generator**
- But **explaining existing code** is where AI saves the most time in practice
  - Understanding a legacy codebase
  - Reviewing a colleague's PR
  - Returning to code you wrote six months ago
- It is also **lower risk** — AI is reading, not writing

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

---

# Ask for the Right Level

- **Line-by-line:** when you need to understand exactly what is happening
- **High-level summary:** when you need orientation in unfamiliar code
- **Architectural role:** when you need to understand how something fits the system

> Copilot handles all three — you just need to ask for the right one.

  
---

# Error Messages and Stack Traces

- Paste the stack trace directly into Copilot Chat
- Ask: *"What is causing this exception and where should I look first?"*
- AI is very good at parsing stack traces — this is pattern matching at its best
- Significant time savings on common error patterns

> One of the highest-ROI habits you can build today.

---

# When AI Explanations Go Wrong

- AI can **confidently explain code incorrectly**
- Especially dangerous with:
  - Unusual or custom patterns
  - Internal DSLs and domain-specific logic
  - Code that looks like a familiar pattern but isn't
- The model describes what code *looks like* it does — not what it *actually* does

---

# How to Verify an AI Explanation

- Ask: *"What assumptions are you making in this explanation?"*
- Run the code and compare actual behaviour to the explanation
- Check the tests — they describe intent
- Cross-reference with colleagues who wrote the code

> Trust, but verify. Especially in unfamiliar codebases.

---

<!-- _class: dark -->

# Exercise 2.1 — Explain the Legacy Code

**Branch:** `exercise/w1-module2` · **Duration: 25 minutes**

1. Open `Infrastructure/LegacyReportGenerator.cs`
2. Use Copilot Chat to get:
   - A **high-level summary** of what the method does
   - A **line-by-line explanation**
   - What it **returns** and under what conditions
3. Write a one-paragraph plain-English description
4. Compare your description with a partner

**Debrief:** Where was the AI explanation accurate? Where was it uncertain or wrong? How did you verify it?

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

---

# XML Doc Comments — Prompting for Specificity

- Generic prompt → generic output
- **Good prompt:** *"Generate complete XML documentation. Be specific about what each parameter is used for and what the return value represents."*
- Review every `<summary>` — AI tends to restate the method name, not explain its purpose
- The `<param>` and `<exception>` sections are often more accurate than the summary

---

# README Generation

- AI READMEs are **generic by default**
- Useful prompt: *"Generate a README section for the Projects API. Include: what it does, the request format, the response format, and a usage example."*
- Providing structure → specific, useful output
- Give AI the endpoint signature, request/response models, and validation rules

---

# API Documentation — Swagger

- Copilot generates `[SwaggerOperation]` summaries and descriptions for controller actions
- These feed directly into Swashbuckle → appear in the Swagger UI
- One focused prompt per controller action → quick wins across an entire API
- *"Generate a Swagger summary and description. Include: what the endpoint does, expected inputs, and possible response codes."*

---

<!-- _class:  -->

# The Review Step Is Mandatory

> "AI-generated documentation describes what the code *looks like* it does — not what it *actually* does."

Always review against the actual implementation before committing.

---

<!-- _class: dark -->

# Exercise 3.1 — Document the Service Class

**Branch:** `exercise/w1-module3` · **Duration: 45 minutes**

1. Open `Application/Projects/Commands/CreateProjectCommandHandler.cs`
2. Use Copilot Chat to generate:
   - Complete **XML doc comments** for the handler and its `Handle` method
   - A **README section** describing the Create Project feature
   - A **Swagger summary** for `ProjectsController.CreateProject`
3. Review each output: is it accurate? Specific or generic?
4. **Refine at least one** by iterating on your prompt
5. Apply the approved documentation to the files

**Debrief:** What made the output good or poor? What prompt change improved it the most?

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

---

# How to Prompt for Refactoring

1. Provide the **existing code**
2. Describe the **specific property** to improve — not just "improve it"
3. State **constraints:** *"keep the same external behaviour"*, *"do not change the method signature"*
4. Ask for **one change at a time** — easier to review, easier to reject

---

# Implementing from a User Story — The Pattern

1. **Read** the user story
2. **Ask** for an implementation plan: *"What changes are needed, in which files, in what order?"*
3. **Review** the plan — does it follow the architecture? Does it make sense?
4. **Implement** step by step, one component at a time
5. **Verify** each step before moving to the next

---

<!-- _class: dark -->

# Don't Ask for Everything at Once

> "The more you ask for in one prompt, the less control you have over the output — and the harder it is to review."

- Ask for the **plan** first
- Implement **one component** at a time
- **Review** before moving on

---

# Prompt Engineering — Be Specific

- Vague prompts produce vague output
- Include: **what** you want, **what format**, **what constraints**
- *"Implement only the handler, not the controller"*
- *"Return a `Result<T>`, not a raw domain object"*
- The more specific the request, the less the model has to guess

---

# Prompt Engineering — Context and Iteration

- Paste **relevant code** alongside your request
- Describe the **architecture:** *"this uses CQRS with MediatR and FluentValidation"*
- The **first response is rarely the final one** — iteration is part of the process
- Ask follow-up questions, request alternatives, push back on output you disagree with

---

# Writing Unit Tests with AI

- Ask Copilot to generate tests for a specific method
- Specify clearly: *"Generate unit tests for the `Handle` method in `CreateProjectCommandHandler`"*
- AI generates tests quickly — the challenge is **quality**, not quantity
- A common pitfall ahead

---

<!-- _class: dark -->

# The "Tests the Mock" Pitfall

> "If your test only verifies that a mock was called — it is not testing anything."

Copilot often generates tests that set up mocks, call the method, and assert the mock was called.

**Ask instead:** *"Generate unit tests that verify the business logic — not just that dependencies were invoked."*

---

# When Not to Use AI

- **Security-sensitive code:** authentication, authorisation, cryptography
- **Complex business logic** that requires domain knowledge AI doesn't have
- **Performance-critical code** where you need to understand every allocation

> In these cases: **write the code yourself** — then use AI to *review* it afterward.

---

<!-- _class: dark -->

# Exercise 4.1 — Implement a Feature

**Branch:** `exercise/w1-module4` · **Duration: 40 minutes**

**User story:** *As a project manager, I want to mark a task as completed with an optional completion note, so that I can track when and why tasks were finished.*

1. Ask Copilot Chat for an **implementation plan** — what changes, which files, what order?
2. Review the plan — does it follow CQRS? Does it make architectural sense?
3. Implement: the **Command, Validator, Handler**, and **Controller action**
4. Generate **unit tests** for the handler
5. Run the tests — do they pass? Do they test something meaningful?

**Debrief:** What did you accept without changes? What did you have to fix? Why?

---

<!-- _class: dark -->

# Exercise 4.2 — Refactor the Messy Method

**Branch:** `exercise/w1-module4` · **Duration: 25 minutes**

1. Open `Application/Tasks/Commands/UpdateTaskItemCommandHandler.cs`
2. Ask Copilot Chat to:
   - Identify the **logical steps** in the `Handle` method
   - Suggest a **refactoring approach** — extract methods, improve naming
   - Generate the **refactored version**
3. Review carefully — **do not accept changes you do not understand**
4. Apply the refactoring and run the existing tests to confirm behaviour is preserved

**Debrief:** Did AI's refactoring improve readability? Were there changes you rejected — and why?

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

---

<!-- _class: dark -->

# Key Takeaway 2

> "**Context is everything.**"

The quality of Copilot's output is directly proportional to the quality of context you give it.

---

<!-- _class: dark -->

# Key Takeaway 3

> "**Explaining** code is as valuable as **generating** it."

Use AI to understand before you build.

---

<!-- _class: dark -->

# Key Takeaway 4

> "Documentation is a **solved** problem — for first drafts."

AI handles the blank page. You handle the accuracy review.

---

<!-- _class: dark -->

# Key Takeaway 5

> "The **AI-first** mindset does not mean **AI-only**."

Know when to write the code yourself.

---

# Coming Up — Workshop 2

**AI Across the Full SDLC**

- AI at every phase: analysis, design, testing, code review, deployment
- **AI-powered testing:** generating tests that actually test something
- **Agent automation:** multi-step tasks, Copilot CLI, orchestration workflows
- **Token management:** context strategies for large codebases

---

<!-- _class: lead -->
# Questions?

---

<!-- _class:  -->
<!-- _footer:  "" -->
# Feedback

<div class="center"> 
<img src="assets/feedback.png" width="400" style="display: block; margin: 0 auto;" />
</div>

---

<!-- _class: lead -->
<!-- _footer: "" -->

# Thank You

## Complete the feedback form before you leave

*Your feedback shapes the next version of this workshop.*

<br><br>

![w:400](assets/allphi-logo.png)

