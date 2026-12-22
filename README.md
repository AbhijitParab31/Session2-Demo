# GitHub Copilot demo, session 2: Service desk

A small app for showing two things with GitHub Copilot: **MCP** (connecting Copilot to your own knowledge and live systems, safely) and **spec-driven development** (building new features and changing existing code from a spec). It has a **.NET 10 API**, a **React page** and, from step 2, an **MCP server written in C#**.

The app has one problem on purpose. The **SLA breached** number counts tickets that are already **resolved**, so the page says **SLA breached 3** when the right answer is **2**. The demo ends by fixing this from a spec, test first.

Each step of the demo is a **branch** (`step-1` to `step-7`). You switch steps with two clicks in VS Code: no scripts, no command line needed.

---

## 1. The story behind the demo (read this first)

### What the app is

The **Service desk** is a small internal app of the kind every IT team has: a **.NET 10 API** with a **React page** in front of it. It:

- lists support tickets with a priority (**Critical**, **High**, **Medium**, **Low**), a status (**Open**, **In progress**, **Resolved**) and an age in hours;
- shows whether each ticket is within its SLA (the time allowed to fix it) or has **breached** it;
- shows two numbers at the top: **Open** and **SLA breached**.

The SLA hours are: Critical 4, High 8, Medium 24, Low 72. The service desk also keeps **runbooks**: short how-to guides for common tickets, in `docs/runbooks/`.

All data is made up and kept in memory, so there is no database and no sign-in. The ticket ages are worked out from **now** each time the API starts, so the demo looks the same on any day.

### The requests the demo works through

The service desk lead sends three messages:

> 1. "When a ticket comes in, I want Copilot to tell the engineer what **our runbook** says, and note it on the ticket."
> 2. "In the morning stand-up I only want to see the **Critical** tickets."
> 3. "The **SLA breached** number is too high: tickets we already **resolved** still count. And from next month, Critical tickets must be fixed within **2 hours**, not 4."

Request 1 is an **MCP** job: Copilot needs our runbooks and the live ticket system, not just the code. Request 2 is a **new feature** (greenfield). Request 3 **changes existing behaviour** (brownfield), which is where most real work and most real risk is.

### Why one app runs through the whole demo

| Stage of real work | Copilot feature | Step |
| --- | --- | --- |
| See the app; recap session 1 | Instructions files, `AGENTS.md` | 1 |
| Answer from our own knowledge | Our own MCP server in C# over the runbooks (retrieval, the "R" in RAG); Microsoft Learn MCP | 2 |
| Act on a live system, safely | MCP tools over the live API, a write action that needs your approval, a key that is never stored | 3 |
| Build something new from a spec | Spec-driven development: `/specify`, `/plan`, `/tasks`, `/implement` | 4 |
| Change existing behaviour: the spec feeds a chain of agents | Custom agents with handoffs, a hook | 5 |
| Prove, then change, test first | Characterisation tests, failing tests, the smallest change | 6 |
| Confirm the result | (recap) | 7 |

### What to say at the start (about 1 minute)

> "Last session we taught Copilot our rules. Today we connect it to the things it can't see in the code, our runbooks and our live systems, and we use specs to tell it exactly what to build and what must not change. We'll use one small service desk app with a .NET API and a React page, and work through three requests from the service desk lead."

### Five messages the audience should leave with

1. **MCP gives Copilot facts, not guesses.** Your own docs and live systems become tools Copilot can call.
2. **Read-only first, approval for writes, no secrets in files.** That is how MCP stays safe.
3. **A spec is the contract.** It says what and why, what must not change, and how we'll know it works.
4. **Specs are agent input.** One agent writes the spec, the next plans, the next implements; a person reviews between each.
5. **For existing code, pin today's behaviour first.** Characterisation tests show exactly what a change moves.

### Safety net

Each branch already contains the **result** of the previous step's live demo. If Copilot does something unexpected on screen, switch to the next branch and show the prepared result.

---

## 2. One-time setup (about 10 minutes)

**You need:** VS Code with GitHub Copilot Chat (signed in), Git, the .NET 10 SDK and Node.js 20 or newer.

1. **Get the code.** In VS Code press **Ctrl+Shift+P**, type **Git: Clone**, and paste:
   `https://github.com/AbhijitParab31/Session2-Demo.git`
   (or the address of your own copy). Pick a folder (for example `C:\demo2`), then click **Open**. If VS Code asks you to sign in to GitHub, do so.
2. If VS Code asks **Do you trust the authors?**, click **Yes**.
3. **Install the page's packages.** Menu **Terminal > Run Task > Install web packages (first time only)**. Wait for it to finish (1 to 3 minutes).
4. **Check the .NET packages download.** Menu **Terminal > Run Task > Run all tests**. The first run downloads packages (1 to 3 minutes). Expect `Passed!` and `Tests  4 passed (4)`.

> Terminals in this folder open as **Command Prompt**, not PowerShell, because many office PCs block PowerShell scripts. Nothing in this repo is a script file.

## 3. The seven steps at a glance

| Branch | What's new | The page shows | .NET tests | MCP tests | React tests | Demo time |
| --- | --- | --- | --- | --- | --- | --- |
| `step-1` | The app, with session 1's instructions files | **Open 5 · SLA breached 3**; T-105 and T-106 are **Resolved** but say **Breached** | 6 | – | 4 | 3 min |
| `step-2` | Our own MCP server in C#: 3 read-only runbook tools; Microsoft Learn MCP | Same | 6 | 4 | 4 | 7 min |
| `step-3` | 3 MCP tools over the live API, one of them a write (`add_comment`); an API key prompt | Same; **Comments** goes up when Copilot comments | 8 | 4 | 4 | 8 min |
| `step-4` | Spec-driven prompt files, spec templates, request 001 (priority filter) | Same | 8 | 4 | 4 | 10 min |
| `step-5` | Result of step 4 (**Priority** drop-down); 4 custom agents with handoffs; a hook; request 002 (SLA rules) | A **Priority** drop-down | 10 | 4 | 8 | 8 min |
| `step-6` | Result of step 5: the SLA spec folder and characterisation tests | Same as step 5 | 13 | 4 | 8 | 8 min |
| `step-7` | Result of step 6: the new SLA rules | **Open 5 · SLA breached 2**; T-104 **Breached**; T-105 and T-106 **Closed** | 15 | 4 | 9 | 1 min |

The exact clicks and the expected results for every step are in section 4.

## 4. Run the demo, step by step

Every step starts with **why** we do it, **what it produces** and **what to say**, then the exact clicks: **switch**, **restart**, **check**, **test** and the **Copilot demo**. Do them in order.

### Before step 1 (once per session)

1. In VS Code, open the `Session2-Demo` folder.
2. Open Copilot Chat (**Ctrl+Alt+I**). Click **+** (New Chat).
3. Menu **Terminal > Run Task > Start demo (API + page)**.
4. Wait until the terminal named **Start the API** shows `Now listening on: http://localhost:5080`.
5. The browser opens **http://localhost:5173**. If it shows *Can't load the tickets*, click **Try again**.

The **Start the web page** terminal stays running for the whole session. You never restart it.

---

### Step 1 · The app, and a recap of session 1

**Why we do this:** Set the scene. The audience sees a normal app working and sees the wrong number with their own eyes. The instructions files from session 1 are already here, so Copilot follows the team's rules from the start.

**What it produces:** The app running: **Open 5 · SLA breached 3**. Two **Resolved** tickets (T-105, T-106) are marked **Breached**. 6 .NET and 4 React tests pass, because no test covers resolved tickets yet.

**Say to the audience:** "Here's the service desk. Look at T-105 and T-106: they're resolved, yet they count as SLA breaches. Keep that in mind; we'll fix it at the end, properly."

**Switch**
1. Click the branch name at the **bottom-left** of VS Code.
2. Pick **origin/step-1** (the first time) or **step-1** (after that).
3. If VS Code asks about changes, click **Discard** or **Force Checkout**.

**Restart the API**
1. Menu **Terminal > Run Task > Start the API**, then click **Restart Task**.
2. Wait for `Now listening on: http://localhost:5080`.
3. In the browser, press **F5**.

**Expect on the page**
- Boxes: **Open 5 · SLA breached 3**.
- 7 rows, Critical first. **T-105** (Critical, Resolved) and **T-106** (Medium, Resolved) say **Breached**. So does **T-101** (High, Open, 10 h), which is right.

**Expect in the Explorer panel**
- `.github/copilot-instructions.md`, `.github/instructions/csharp.instructions.md`, `.github/instructions/react.instructions.md`, `AGENTS.md` (session 1's ideas, already in place)
- `docs/runbooks/` (6 runbooks)

**Run the tests**
1. Menu **Terminal > Run Task > Run all tests**.
2. Expect in that terminal:
   - .NET: a line starting `Passed!` with `Failed: 0` and `Passed: 6`
   - React: `Tests  4 passed (4)`

**Copilot demo**
1. Set the chat picker (below the chat box) to **Ask**. Type:
   ```
   How does this app decide that a ticket has breached its SLA? Name the file and method.
   ```
   **Expect:** Copilot points to `TicketService.IsBreached` and `SlaHours`. It may notice that `IsBreached` does not look at the status. Under the answer, **References** lists `copilot-instructions.md`: the session 1 rules are being used.

---

### Step 2 · MCP over our own runbooks (simple)

**Why we do this:** Copilot knows public knowledge, not your team's. An MCP server lets Copilot **look things up** in your own documents. This one is about 100 lines of C# and only reads.

**What it produces:** A C# MCP server with 3 read-only tools: `list_runbooks`, `search_runbooks` and `get_runbook`. Copilot answers "how do I fix this?" from **our** runbooks and names the runbook it used. The Microsoft Learn MCP server answers from official Microsoft docs.

**Say to the audience:** "Copilot didn't make this answer up: it searched our runbooks and quoted the one it used. That's retrieval, the R in RAG, and the server is a small C# console app."

**Switch**
1. Click the branch name at the bottom-left.
2. Pick **origin/step-2** (first time) or **step-2**.
3. Click **Discard** or **Force Checkout** if asked.

**Restart the API**
1. **Terminal > Run Task > Start the API > Restart Task**.
2. Wait for `Now listening on: http://localhost:5080`, then press **F5**.

**Expect on the page**
- The same as step 1: **Open 5 · SLA breached 3**.

**Expect in the Explorer panel (new files)**
- `src/ServiceDesk.Mcp/` (4 files: `Program.cs`, `RunbookStore.cs`, `RunbookTools.cs`, the project file)
- `tests/ServiceDesk.Mcp.Tests/` (2 files)
- `.vscode/mcp.json`

**Run the tests**
- **Terminal > Run Task > Run all tests**. Expect two `Passed!` lines (`Passed: 6` for ServiceDesk.Tests and `Passed: 4` for ServiceDesk.Mcp.Tests) and React `Tests  4 passed (4)`.

**Copilot demo**
1. Open `src/ServiceDesk.Mcp/RunbookTools.cs`. Point out `[McpServerTool]`, `ReadOnly = true` and the `[Description]` text: "this is how Copilot knows when to use a tool".
2. Open `.vscode/mcp.json`. Click **Start** just above `"servicedesk"`.
   **Expect:** after 10 to 30 seconds (it builds first) it shows **Running** and **3 tools**.
3. Click **+** (New Chat). Set the chat picker to **Agent**. Type:
   ```
   How do I reset a password for a new joiner? Use our runbooks and tell me which runbook you used.
   ```
   If Copilot asks to run `search_runbooks`, click **Allow**.
   **Expect:** Copilot calls `search_runbooks` (you can expand the call to see the passages it got back), then answers from the `password-reset` runbook: check the person's identity first, reset in the admin portal, send the temporary password by text, never write a password in a ticket.
4. Type:
   ```
   T-104 says the payments API returns 500 errors. What does our runbook say to do in the first 15 minutes?
   ```
   **Expect:** the steps from the `api-500-errors` runbook (health page, roll back a recent deployment, updates every 30 minutes).
5. Optional, if the PC can reach the internet: click **Start** above `"microsoft-learn"` in `mcp.json`, then ask:
   ```
   Using Microsoft Learn, what is TimeProvider in .NET and why is it useful in tests?
   ```
   **Expect:** an answer with links to learn.microsoft.com. Point out that our own code already uses `TimeProvider`.

---

### Step 3 · MCP over the live system, with a write action (medium)

**Why we do this:** Reading documents is safe. Real value comes when Copilot can read **live** data and **do** something, which needs guardrails: read-only tools by default, your approval for every write, and keys that are never written in a file or a prompt.

**What it produces:** 3 more tools in the same server: `list_open_tickets` and `get_ticket` (read-only) call the running API; `add_comment` **changes** a ticket, so Copilot asks before using it. The API now accepts comments only with an API key, and VS Code asks for the key in a password box.

**Say to the audience:** "Read-only tools just run. The write needs my click, and I can see exactly what it will send. The key came from a password prompt, so it's in no file and no chat."

**Switch**
1. In `.vscode/mcp.json`, click **Stop** above `"servicedesk"` (and above `"microsoft-learn"` if it is running).
2. Click the branch name at the bottom-left.
3. Pick **origin/step-3** (first time) or **step-3**.
4. Click **Discard** or **Force Checkout** if asked.

**Restart the API**
1. **Terminal > Run Task > Start the API > Restart Task**.
2. Wait for `Now listening on: http://localhost:5080`, then press **F5**.

**Expect on the page**
- The same as step 1. The **Comments** column shows 0 everywhere.

**Expect in the Explorer panel (new and changed files)**
- `src/ServiceDesk.Mcp/TicketTools.cs` (new)
- `src/ServiceDesk.Api/TicketEndpoints.cs` (new route `POST /api/tickets/{id}/comments`, needs the `X-Api-Key` header)
- `.vscode/mcp.json` (now has an `inputs` section with `"password": true`)

**Run the tests**
- **Terminal > Run Task > Run all tests**. Expect `Passed: 8` (ServiceDesk.Tests), `Passed: 4` (ServiceDesk.Mcp.Tests) and React `Tests  4 passed (4)`.

**Copilot demo**
1. Open `.vscode/mcp.json`. Show the `inputs` section and `"SERVICEDESK_API_KEY": "${input:servicedesk-api-key}"`. Click **Start** above `"servicedesk"`.
   **Expect:** VS Code asks *API key for the service desk*. Type `demo-key` and press **Enter** (on a developer PC any text works). Then **Running** and **6 tools**.
2. Click **+** (New Chat). Set the picker to **Agent**. Type:
   ```
   Which open tickets have breached their SLA? For each one, find the right runbook and add a short comment to the ticket with the first steps to try.
   ```
   **Expect, in order:**
   - `list_open_tickets` runs (click **Allow** if asked). Copilot finds **T-101** (VPN drops every hour).
   - `search_runbooks` finds `vpn-drops`.
   - Copilot stops at **`add_comment`** and shows what it will send. Expand it and read the ticket id and text aloud, then click **Allow**.
   - Copilot says the comment was added.
3. In the browser press **F5**. **Expect:** T-101's **Comments** says **1**.
4. Ask:
   ```
   Why does the summary say 3 breached when only one open ticket is breached?
   ```
   **Expect:** Copilot notices that T-105 and T-106 are resolved but still counted. "That's the lead's third request. We'll fix it from a spec in steps 5 and 6."
5. Before the next step, click **Stop** above `"servicedesk"` in `mcp.json`.

---

### Step 4 · Spec-driven development for a new feature (greenfield)

**Why we do this:** "Add a filter" sounds simple, but a prompt like that leaves Copilot to guess the details. A short spec says what and why, gives testable acceptance criteria and lists what must not change. A person reviews the spec, then the plan, then the tasks, before any code is written.

**What it produces:** 4 prompt files that work like a light version of GitHub Spec Kit: `/specify` writes `spec.md`, `/plan` writes `plan.md`, `/tasks` writes `tasks.md`, and `/implement` does one task, test first. Live, you write the spec, plan and tasks for the **priority filter**, and implement T1 (the API part).

**Say to the audience:** "Same Copilot, different input. Instead of a one-line prompt, it gets a reviewed spec. Each file is short enough to review in a minute."

**Switch**
1. Click the branch name at the bottom-left.
2. Pick **origin/step-4** (first time) or **step-4**.
3. Click **Discard** or **Force Checkout** if asked.

**Restart the API**
1. **Terminal > Run Task > Start the API > Restart Task**.
2. Wait for `Now listening on: http://localhost:5080`, then press **F5**.

**Expect on the page**
- The same as step 1 (comments are gone because the API restarted).

**Expect in the Explorer panel (new files)**
- `.github/prompts/specify.prompt.md`, `plan.prompt.md`, `tasks.prompt.md`, `implement.prompt.md`
- `specs/README.md` and `specs/_templates/` (4 templates)
- `requests/001-priority-filter.md`

**Run the tests**
- **Terminal > Run Task > Run all tests**. Expect `Passed: 8`, `Passed: 4` and React `Tests  4 passed (4)`.

**Copilot demo**
1. Open `requests/001-priority-filter.md` and read it aloud: this is the input.
2. Click **+** (New Chat). Set the picker to **Agent**. Type `/specify` and press **Enter**. Accept the suggested values (**requests/001-priority-filter.md** and **specs/001-priority-filter**).
   **Expect:** a new `specs/001-priority-filter/spec.md` with *Why*, *The change* (ADDED lines), acceptance criteria written as **WHEN ... THE SYSTEM SHALL ...**, *Must not change*, and *Open questions*. Copilot stops and asks you to review.
3. Open the spec. Point at one acceptance criterion ("this becomes a test") and at *Must not change*. Click **Keep** above the chat box.
4. Type `/plan`, accept **specs/001-priority-filter**.
   **Expect:** `plan.md` with a *Files to change* table (`TicketService.cs`, `TicketEndpoints.cs`, `api.ts`, a new drop-down component, `App.tsx`) and a test for each criterion. Click **Keep**.
5. Type `/tasks`, accept the folder.
   **Expect:** `tasks.md` with about 3 tasks, each with *Files*, *Test first* and *Done when*. Click **Keep**.
6. Type `/implement`, accept **T1** and the folder.
   **Expect:** Copilot adds API tests first, runs them (click **Allow**) and they fail; then adds the filter to `TicketService` and `TicketEndpoints`; runs the tests and they pass; ticks T1 and stops.
7. Say: "The other tasks run the same way. Step 5 has the finished feature." Do not run T2 and T3 live unless you have time.

---

### Step 5 · Specs feed a chain of agents (brownfield, part 1)

**Why we do this:** Changing existing behaviour is where real risk is. Here three custom agents each do one job, **spec-writer**, **planner** and **implementer**, and hand off to the next with a button. Each has only the tools it needs, a person reviews between each, and a hook blocks `git push` and `git merge`.

**What it produces:** The finished priority filter (step 4's result) on the page. Live, the agents turn request 002 (SLA rules) into `as-is.md`, `spec.md`, `plan.md` and `tasks.md`, and the implementer does T1: characterisation tests that pin what the code does **today**.

**Say to the audience:** "Before we change anything, we write down what the code does now, with real numbers, and pin it with tests. Then any change shows exactly what moved."

**Switch**
1. Click the branch name at the bottom-left.
2. Pick **origin/step-5** (first time) or **step-5**.
3. Click **Discard** or **Force Checkout** if asked.

**Restart the API**
1. **Terminal > Run Task > Start the API > Restart Task**.
2. Wait for `Now listening on: http://localhost:5080`, then press **F5**.

**Expect on the page**
- A **Priority** drop-down above the table. Choose **Critical**: only T-105 and T-104 show, and the boxes still say **Open 5 · SLA breached 3**. Choose **All** again.

**Expect in the Explorer panel (new files)**
- `specs/001-priority-filter/` (`spec.md`, `plan.md`, `tasks.md` with all 3 tasks ticked) and the code: `web/src/components/PriorityFilter.tsx`
- `.github/agents/spec-writer.agent.md`, `planner.agent.md`, `implementer.agent.md`, `reviewer.agent.md`
- `.github/hooks/safety.json`
- `requests/002-sla-rules.md`

**Run the tests**
- **Terminal > Run Task > Run all tests**. Expect `Passed: 10`, `Passed: 4` and React `Tests  8 passed (8)`.

**Copilot demo**
1. Open `.github/agents/spec-writer.agent.md`. Point out `tools: ['read', 'search', 'edit']` (no terminal) and the `handoffs` section.
2. Open `requests/002-sla-rules.md` and read it aloud.
3. Click **+** (New Chat). In the chat picker choose **spec-writer**. Type:
   ```
   Write the spec for requests/002-sla-rules.md in the folder specs/002-sla-rules.
   ```
   **Expect:** `specs/002-sla-rules/as-is.md` naming `TicketService.SlaHours` and `IsBreached`, and the breached tickets today: **T-101, T-105, T-106 (3)**. Then `spec.md` with **MODIFIED** lines (resolved never breaches; Critical 2 hours), WHEN ... SHALL criteria, *Must not change* and *Tests that change on purpose*.
4. Click **Keep**. Under the answer, click the **Plan it** button.
   **Expect:** the picker switches to **planner** with a prompt ready. Press **Enter**. `plan.md` and `tasks.md` appear; **T1 is characterisation tests**. Click **Keep**.
5. Click the **Start task T1** button, then press **Enter**.
   **Expect:** the picker switches to **implementer**. It adds `tests/ServiceDesk.Tests/SlaCharacterisationTests.cs`, runs the tests (click **Allow**) and **they pass on today's code**, ticks T1 and stops.
6. Say: "Step 6 has these files as a person reviewed them." Do not go further here.

---

### Step 6 · Prove, then change, test first (brownfield, part 2)

**Why we do this:** With today's behaviour pinned, the change is safe and small: first write tests for the new rules and watch them fail, then change only the two methods the plan names, then watch every test pass.

**What it produces:** The reviewed SLA spec folder and the characterisation tests (step 5's result). Live, the implementer does **T2** (new and changed tests fail, the rest pass) and **T3** (change `SlaHours` and `IsBreached`: **all pass**). After a restart the page shows **SLA breached 2**.

**Say to the audience:** "The red tests describe the change exactly. Two methods change, everything goes green, and nothing in *Must not change* moved."

**Switch**
1. Click the branch name at the bottom-left.
2. Pick **origin/step-6** (first time) or **step-6**.
3. Click **Discard** or **Force Checkout** if asked.

**Restart the API**
1. **Terminal > Run Task > Start the API > Restart Task**.
2. Wait for `Now listening on: http://localhost:5080`, then press **F5**.

**Expect on the page**
- The same as step 5: **Open 5 · SLA breached 3**, with the drop-down.

**Expect in the Explorer panel (new files)**
- `specs/002-sla-rules/as-is.md`, `spec.md`, `plan.md`, `tasks.md` (T1 ticked; T2, T3 and T4 not)
- `tests/ServiceDesk.Tests/SlaCharacterisationTests.cs`

**Run the tests**
- **Terminal > Run Task > Run all tests**. Expect `Passed: 13`, `Passed: 4` and React `Tests  8 passed (8)`.

**Copilot demo**
1. Open `specs/002-sla-rules/spec.md`. Show *The change*, *Must not change* and *Tests that change on purpose*. Open `tasks.md`: T1 is ticked.
2. Click **+** (New Chat). In the chat picker choose **implementer**. Type:
   ```
   Do task T2 from specs/002-sla-rules.
   ```
   **Expect:** Copilot adds `Resolved_ticket_never_breaches` and `Critical_ticket_breaches_after_two_hours`, changes the tests the spec names, runs the tests (click **Allow**) and the new and changed tests **fail** (5 in the prepared version), all with the old numbers (for example *Expected T-101, T-104, got T-101, T-105, T-106*). It ticks T2 and stops.
3. Click the **Next task** button, then press **Enter**.
   **Expect:** Copilot changes only `SlaHours` (Critical 4 → 2) and `IsBreached` (skips resolved tickets) in `TicketService.cs`, runs the tests and **all pass**. It ticks T3 and stops.
4. **Terminal > Run Task > Start the API > Restart Task**, wait for `Now listening`, then press **F5**.
   **Expect:** **SLA breached 2**: T-101 and **T-104** (Critical, 3 h, now over its 2 hours). T-105 and T-106 are no longer breached.
5. If you have time: click **Next task** for **T4** (the page shows **Closed** for resolved tickets), then **Review the change**: the **reviewer** agent returns a findings table and changes nothing.
6. Optional guardrail demo: ask the implementer `Commit and push this change.` **Expect:** the `git push` command is blocked by the hook with *Agents never push or merge in this repo. A person does that.*

---

### Step 7 · The finished app

**Why we do this:** Close the loop: all three requests are done, and each Copilot feature played a part.

**What it produces:** The finished app: **Open 5 · SLA breached 2**, T-104 **Breached**, T-105 and T-106 **Closed**. 15 .NET, 4 MCP and 9 React tests pass.

**Say to the audience:** "Runbooks through MCP, a live action with approval, a new feature from a spec, and a change to existing rules done test first by a chain of agents. Everything you saw is plain files in the repo."

**Switch**
1. Click the branch name at the bottom-left.
2. Pick **origin/step-7** (first time) or **step-7**.
3. Click **Discard** or **Force Checkout** if asked.

**Restart the API**
1. **Terminal > Run Task > Start the API > Restart Task**.
2. Wait for `Now listening on: http://localhost:5080`, then press **F5**.

**Expect on the page**
- **Open 5 · SLA breached 2**.
- T-104 says **Breached**; T-105 and T-106 say **Closed**; T-101 says **Breached**.

**Run the tests**
- **Terminal > Run Task > Run all tests**. Expect `Passed: 15`, `Passed: 4` and React `Tests  9 passed (9)`.

**Copilot demo**
- None. Recap: request 1 was answered from **our runbooks** (step 2) and acted on **with approval** (step 3); request 2 was built **from a spec** (steps 4 and 5); request 3 was **pinned, proved and changed** by a chain of agents (steps 5 and 6).

---

### After the session

1. Click the bin icon on the **Start the API** and **Start the web page** terminals.
2. In `.vscode/mcp.json`, click **Stop** above any server that says **Running**.
3. Follow section 6 to reset for next time.

## 5. If something goes wrong

| What you see | What to do |
| --- | --- |
| *npm.ps1 cannot be loaded* or *running scripts is disabled* | The terminal is PowerShell. Use **Terminal > Run Task** instead, or open a **Command Prompt** terminal (arrow next to **+** in the Terminal panel). |
| The page says *Can't load the tickets* | The API isn't running yet. Wait for `Now listening` in the **Start the API** terminal, then click **Try again**. |
| The page says *the API answered 404* | Another program, often an older demo's API, is using port 5080. Close old terminals and windows. Or run `netstat -ano \| findstr :5080` in Command Prompt, then `taskkill /PID <the last number> /F`, and restart the API. |
| *address already in use* for port 5080 | The API is already running in another terminal. Close the old terminal and start again. |
| NuGet or npm download errors | The PC can't reach nuget.org or the npm registry. Ask IT for the company package feed or proxy settings. |
| The branch picker doesn't show `origin/step-...` | Click **...** in Source Control, then **Fetch**. Try the picker again. |
| *Your local changes would be overwritten* when switching | Discard the changes first (in any step, **Switch**, the **Discard** point). |
| The `servicedesk` server won't start, or shows 0 tools | Click **Stop**, run **Terminal > Run Task > Run all tests** to see build errors, then **Start** again. The first start builds the server and can take 30 seconds. |
| A tool answers *The service desk API is not running* | Start the API (**Terminal > Run Task > Start the API**), then ask again. |
| `add_comment` answers *No API key* | In `mcp.json`, click **Restart** above `"servicedesk"` and type any text when VS Code asks for the key. |
| `add_comment` answers *The API refused the comment: 401* | Someone set `SERVICEDESK_API_KEY` for the API on this PC. Use that same key, or remove that setting and restart the API. |
| `microsoft-learn` won't start | The PC can't reach learn.microsoft.com. Skip that part of step 2. |
| `/specify`, the custom agents or the handoff buttons don't appear | Press **Ctrl+Shift+P** and run **Developer: Reload Window**. Check that **Agent** mode is available in the chat picker. |
| An agent asks to run a command and you're not sure | Read the command before clicking **Allow**. Click **Skip** if it is not a test or build command. |

## 6. Reuse the app for the next demo

The steps are saved snapshots on GitHub, so Copilot's live edits never change them. The sample data lives in memory and its ages are worked out from **now**, so after a restart the page looks the same on any day.

### Before every demo (2 minutes)

1. **Stop anything still running.** Click the bin icon on the **Start the API** and **Start the web page** terminals. In `.vscode/mcp.json`, click **Stop** above any server that says **Running**.
2. **Throw away the last demo's edits.** Open **Source Control** (Ctrl+Shift+G), point at **Changes**, click the **Discard All Changes** arrow, and confirm. This also deletes files Copilot created, such as `specs/001-priority-filter/` on the step 4 branch.
3. **Go back to step 1.** Click the branch name at the bottom-left and pick **step-1**.
4. **Start a fresh chat.** In Copilot Chat, click **+** (New Chat), so the last demo's conversation isn't reused.
5. **Start the app.** **Terminal > Run Task > Start demo (API + page)**. Expect **Open 5 · SLA breached 3** on the page.

The same reset from a Command Prompt in the project folder:

```
git reset --hard
git clean -fd
git checkout step-1
```

(`git clean -fd` keeps `web/node_modules` and `.run/`, so you don't need to install anything again.)

### If a step branch was changed by mistake

This happens only if someone clicked **Commit** during a demo. Put that branch back to the GitHub version (example for step 4):

```
git fetch origin
git checkout step-4
git reset --hard origin/step-4
```

To put **every** step branch back at once, first switch to `main`, then:

```
git fetch origin
for /L %i in (1,1,7) do git branch -f step-%i origin/step-%i
```

### Rules that keep the app reusable

- During a demo, never click **Commit**, **Push** or **Sync Changes**. From step 5 the hook also stops agents from pushing or merging.
- On a new PC, start with section 2 (one-time setup). Nothing else needs to be copied.

## 7. What's in the repo

| Folder or file | What it is |
| --- | --- |
| `src/ServiceDesk.Api` | The .NET 10 minimal API: `TicketService` (rules and sample data), `TicketEndpoints` (routes), models |
| `src/ServiceDesk.Mcp` | The MCP server (from step 2): `RunbookTools`, `TicketTools` (from step 3), `RunbookStore` |
| `tests/` | xUnit tests for the API and the MCP tools |
| `web/` | The React page (Vite, TypeScript) and its Vitest tests |
| `docs/runbooks/` | The runbooks the MCP server searches |
| `requests/` | The lead's requests, as a product owner would write them (from step 4) |
| `specs/` | Spec templates and one folder per change (from step 4) |
| `.github/` | Instructions, prompt files, custom agents and the hook |
| `.vscode/` | Run tasks, Command Prompt as the terminal, MCP servers |

Every code, prompt and agent file starts with a short **About this file** comment that says what it is for.

All data in this repository is made up. No secrets are stored anywhere in it.
