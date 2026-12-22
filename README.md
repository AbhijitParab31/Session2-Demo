# Session 2 demos: a leave policy helper (.NET only)

Four short demos for **MCP** and **spec-driven development**, all in .NET, all built around something everyone knows: **leave**.

- **No web page and no React.** You show two things only: **Copilot Chat** and the **terminal**.
- **No branches to switch.** Each demo is its own folder. You open it with **File > Open Folder**.
- **Safety net.** If a live demo goes wrong, the `finished` folder has the end result of demos 3 and 4.

All names, dates and numbers are made up.

---

## 1. The four demos at a glance

| Folder | Topic | What the audience sees | Time |
| --- | --- | --- | --- |
| `demo-1-mcp-policies` | MCP, simple: Copilot answers from **our own documents** (RAG) | Copilot calls `search_policies` and answers "5 days, by 31 March", naming the **annual-leave** policy | 5 min |
| `demo-2-mcp-leave-data` | MCP, medium: **live data**, a **write action** that needs approval, a **key** that is never stored | Copilot books leave for Rahul only after you click **Allow**; a booking for Meera is refused by the code | 7 min |
| `demo-3-spec-new-feature` | Spec-driven, **new feature** (greenfield): `/specify`, `/plan`, `/tasks`, `/implement` | A reviewed spec for **half-day leave**, then one task done test first | 8 min |
| `demo-4-spec-existing-code` | Spec-driven, **existing code** (brownfield), with a **chain of agents** | Payroll deducts weekends: **8 days → 6**, January total **17 → 13**, test first | 10 min |

The session is 60 minutes. The rest is slides: what MCP and spec-driven development are, why they matter and how they work, before each pair of demos.

---

## 2. One-time setup (about 15 minutes, the day before)

**You need:** VS Code with GitHub Copilot Chat (signed in), Git and the .NET 10 SDK.

1. **Get the code.** In VS Code press **Ctrl+Shift+P**, type **Git: Clone**, paste the repository address (for example `https://github.com/AbhijitParab31/Session2-Demo.git`), pick a folder such as `C:\demos`, and click **Open** when asked.
2. Close that window. From now on you always open **one demo folder at a time**.
3. **Download the packages for each demo.** Do this once for each of the four folders:
   1. **File > Open Folder**, pick the demo folder (for example `C:\demos\Session2-Demo\demo-1-mcp-policies`), click **Select Folder**.
   2. If VS Code asks **Do you trust the authors?**, click **Yes**.
   3. Menu **Terminal > Run Task > Run tests**.
   4. Wait for the line that starts with `Passed!`. The first run downloads packages and takes 1 to 3 minutes.

   | Folder | Expect |
   | --- | --- |
   | `demo-1-mcp-policies` | `Passed!  - Failed: 0, Passed: 4` |
   | `demo-2-mcp-leave-data` | `Passed!  - Failed: 0, Passed: 4` |
   | `demo-3-spec-new-feature` | `Passed!  - Failed: 0, Passed: 4` |
   | `demo-4-spec-existing-code` | `Passed!  - Failed: 0, Passed: 4` |

> Terminals in these folders open as **Command Prompt**, because many office PCs block PowerShell scripts. Nothing here is a script file.

## 3. Dry run (10 minutes, on the day)

Do these in order, on the PC and network you will present from:

1. Open `demo-1-mcp-policies`. Open `.vscode/mcp.json` and click **Start** above `"policies"`. Wait for **Running** and **3 tools** (the first start builds the server: up to 30 seconds). Click **Stop**.
2. Open `demo-2-mcp-leave-data`. In `.vscode/mcp.json` click **Start** above `"leave"`, type `demo-key` in the password box, press **Enter**. Wait for **Running** and **6 tools**. Click **Stop**.
3. Open `demo-3-spec-new-feature`. In Copilot Chat set the picker to **Agent**, type `/` and check that **specify**, **plan**, **tasks** and **implement** are in the list. Press **Esc**.
4. Open `demo-4-spec-existing-code`. In Copilot Chat open the agent picker and check that **spec-writer**, **planner**, **implementer** and **reviewer** are listed.
5. In Copilot Chat, set the model you will use for the session and keep it the same for all demos.

If anything fails here, see section 6 before the session.

---

## 4. Running the demos

Every demo follows the same pattern: **Open** the folder, **Check** the starting point, run the **Copilot** steps, then **Reset**. Each Copilot step gives the exact text to type and what you should see. Copilot's wording changes from run to run; the **facts and numbers** in each *Expect* line are what matter.

### Demo 1 · MCP: Copilot answers from our own documents (5 min)

**Why:** Copilot knows public knowledge, not your company's rules. An MCP server lets it look things up in your own documents instead of guessing.

**Say first:** "Here are four HR policies as plain Markdown files, and a small C# console app, an MCP server, that lets Copilot search them. Watch Copilot look the answer up rather than make it up."

**Open**
1. **File > Open Folder** → `demo-1-mcp-policies` → **Select Folder**.

**Check**
1. In the Explorer panel, open `policies/annual-leave.md`. Point at **Carry over**: 5 days, used by 31 March.
2. Open `src/PolicyServer/PolicyTools.cs`. Point at three things: `[McpServerTool]`, `ReadOnly = true` and the `[Description]` text ("this is how Copilot decides when to call the tool").
3. Open `.vscode/mcp.json`. Point at `"policies"` (our server, started on this PC) and `"microsoft-learn"` (a hosted server).

**Copilot**
1. In `.vscode/mcp.json`, click **Start** above `"policies"`.
   **Expect:** after 10 to 30 seconds, **Running** and **3 tools**.
2. Open Copilot Chat (**Ctrl+Alt+I**), click **+** (New Chat), set the picker to **Agent**. Type:
   ```
   How many days of annual leave can I carry over, and by when must I use them? Use our HR policies and name the policy.
   ```
   If Copilot asks to run `search_policies`, click **Allow**.
   **Expect:** Copilot calls `search_policies`, then answers **5 days**, used **by 31 March**, from the **annual-leave** policy.
3. Click the `search_policies` line in the answer to expand it. Show the passages the tool returned. Say: "Retrieve, then answer. That's RAG."
4. Type:
   ```
   I was ill for three days. Do I need a medical certificate?
   ```
   **Expect:** **Yes**: more than 2 working days in a row needs a certificate within a week, from the **sick-leave** policy.
5. Optional, if the PC can reach the internet: click **Start** above `"microsoft-learn"`, then type:
   ```
   Using Microsoft Learn, how do I build an MCP server in C#? Three short steps with links.
   ```
   **Expect:** three steps with learn.microsoft.com links.

**Reset**
- In `.vscode/mcp.json`, click **Stop** above each running server.

---

### Demo 2 · MCP: live data, a write that needs approval, a key that's never stored (7 min)

**Why:** Reading documents is safe. The real value comes when Copilot can read live data and act on it, and that needs guardrails: read-only tools by default, your approval for every write, keys never stored in files, and business rules checked in code.

**Say first:** "Same kind of server, plus three tools over our leave data. Two only read. One books leave, so it changes data. Watch what happens before it runs."

**Open**
1. **File > Open Folder** → `demo-2-mcp-leave-data` → **Select Folder**.

**Check**
1. Open `data/employees.json`. Point at **Rahul (E-102): 12 days** and **Meera (E-103): 3 days**.
2. Open `src/LeaveServer/LeaveTools.cs`. Point at `ReadOnly = true` on the two read tools, and its absence on `apply_leave`. Point at the check for **Not enough annual leave**: "the rule is in code, not left to the AI".
3. Open `.vscode/mcp.json`. Point at `"password": true` and `"HR_API_KEY": "${input:hr-system-key}"`: "the key is asked for in a password box; it's in no file and no chat".

**Copilot**
1. In `.vscode/mcp.json`, click **Start** above `"leave"`.
   **Expect:** a password box, *HR system key*. Type `demo-key`, press **Enter**. Then **Running** and **6 tools**.
2. Click **+** (New Chat), picker **Agent**. Type:
   ```
   What is Rahul's (E-102) leave balance?
   ```
   **Expect:** `get_leave_balance` runs. **12 days** of annual leave and **6 days** of sick leave.
3. Type:
   ```
   Rahul (E-102) wants annual leave from 2027-01-11 to 2027-01-15 for a family trip. Check our annual leave policy first, then book it.
   ```
   **Expect, in order:**
   - `search_policies` runs: book at least 5 working days ahead; weekends are not counted.
   - Copilot **stops** at `apply_leave` and shows the employee, the dates and the reason. Read them aloud, then click **Allow**.
   - **Request L-001 booked**, **5 working days**, **annual leave left: 7**.
4. Open `data/leave-requests.json`. **Expect:** the new request **L-001**. Open `data/employees.json`: Rahul now has **7**.
5. Type:
   ```
   Book the same dates for Meera (E-103).
   ```
   Click **Allow** when Copilot asks.
   **Expect:** **Not enough annual leave: Meera (E-103) has 3 days left and this request needs 5.** Say: "Copilot asked, I allowed it, and the code still refused. That's defence in depth."

**Reset**
1. In `.vscode/mcp.json`, click **Stop** above `"leave"`.
2. Menu **Terminal > Run Task > Reset demo data**. **Expect:** Rahul is back to **12** and `leave-requests.json` is back to `[]`.

---

### Demo 3 · Spec-driven development: a new feature (8 min)

**Why:** "Add half days" sounds simple, but a one-line prompt leaves Copilot to guess the details. A short spec gives it testable criteria and a list of what must not change, and a person reviews the spec, then the plan, then the tasks, before any code.

**Say first:** "The request is three lines from the product owner. Four prompt files turn it into a spec, a plan and tasks, and then code, one task at a time, test first."

**Open**
1. **File > Open Folder** → `demo-3-spec-new-feature` → **Select Folder**.

**Check**
1. **Terminal > Run Task > Run tests**. **Expect:** `Passed: 4`.
2. Open `requests/half-day-leave.md` and read it aloud.
3. Open `.github/prompts/specify.prompt.md`. Point at the steps: "write the spec, no code, stop for review".

**Copilot**
1. Click **+** (New Chat), picker **Agent**. Type `/specify` and press **Enter**. Accept the suggested values (`requests/half-day-leave.md` and `specs/001-half-day-leave`).
   **Expect:** a new file `specs/001-half-day-leave/spec.md` with *Why*, *The change* (ADDED lines), acceptance criteria written as **WHEN … THE SYSTEM SHALL …** with real dates (for example Mon 11 to Fri 15 January starting in the afternoon is **4.5 days**), *Must not change*, and *Open questions*. Copilot stops and asks you to review.
2. Open the spec. Point at one criterion ("this becomes a test") and at *Must not change*. Click **Keep** (above the chat box).
3. Type `/plan`, press **Enter**, accept `specs/001-half-day-leave`.
   **Expect:** `plan.md` with the files to change (`LeaveRequest.cs` and a new test file) and one test per criterion. Click **Keep**.
4. Type `/tasks`, press **Enter**, accept the folder.
   **Expect:** `tasks.md` with about 3 tasks, each with *Files*, *Test first* and *Done when*. Click **Keep**.
5. Type `/implement`, press **Enter**, accept **T1** and the folder. Click **Allow** when it asks to run `dotnet test`.
   **Expect:** Copilot writes the test first and runs it: it **fails** (or doesn't build yet). Then it changes `LeaveRequest.cs`, runs `dotnet test` again: **all pass**. It ticks T1 in `tasks.md` and stops.
6. Short of time? Skip step 5 and go straight to this one. Say: "The other tasks run the same way, each reviewed. Here's the finished result." Then **File > Open Folder** → `finished/demo-3-spec-new-feature`, **Terminal > Run Task > Run tests**. **Expect:** `Passed: 11`.

**Reset**
- Reopen `demo-3-spec-new-feature`. Open **Source Control** (**Ctrl+Shift+G**), point at **Changes**, click **Discard All Changes**, confirm. This also deletes the new `specs/001-half-day-leave` folder and test file.

---

### Demo 4 · Spec-driven development on existing code, with a chain of agents (10 min)

**Why:** Changing existing code is where real risk is. First pin what the code does **today** with tests, then change the tests to the new numbers and watch them fail, then make the smallest fix. Three agents each do one job and hand over with a button, and a person reviews between each.

**Say first:** "Rahul took Monday to the next Monday off. Payroll deducted 8 days; it should be 6, because our policy says weekends don't count. All four existing tests pass, because none of them includes a weekend."

**Open**
1. **File > Open Folder** → `demo-4-spec-existing-code` → **Select Folder**.

**Check**
1. **Terminal > Run Task > Run tests**. **Expect:** `Passed: 4`.
2. **Terminal > Run Task > Show the January leave report**. **Expect:**
   ```
   E-102 Rahul  Mon 11 Jan 2027 to Mon 18 Jan 2027   8 days
   E-103 Meera  Fri 22 Jan 2027 to Mon 25 Jan 2027   4 days
   Total                                            17 days
   ```
3. Open `requests/weekends-deducted.md` and read it aloud.
4. Open `.github/agents/spec-writer.agent.md`. Point at `tools: ['read', 'search', 'edit']` (no terminal) and the `handoffs` section.

**Copilot**
1. Click **+** (New Chat). In the chat picker choose **spec-writer**. Type:
   ```
   Write the spec for requests/weekends-deducted.md in the folder specs/001-weekends-deducted.
   ```
   **Expect:** `as-is.md` (today: calendar days, Rahul **8**, Meera **4**, total **17**, "no test includes a weekend"), then `spec.md` (**MODIFIED**: working days only; criteria **6**, **2**, **0** and a total of **13**; *Must not change*: the report layout and the 4 tests). Click **Keep**.
2. Under the answer, click **Plan it**, then press **Enter**.
   **Expect:** the picker switches to **planner**. `plan.md` and `tasks.md` appear: **T1** pins today's numbers, **T2** changes them to the new numbers, **T3** fixes the code. Click **Keep**.
3. Click **Start task T1**, then press **Enter**. Click **Allow** when it asks to run `dotnet test`.
   **Expect:** the picker switches to **implementer**. It adds characterisation tests with today's numbers (8, 4, 2, 17). `dotnet test`: **all pass** (8 tests in the finished version; Copilot may write a few more or fewer). T1 ticked; it stops.
4. Click **Next task**, press **Enter**, click **Allow**.
   **Expect:** T2 changes those tests to 6, 2, 0 and 13. `dotnet test`: the changed tests **fail** (4 in the finished version) and the 4 old tests pass. Say: "Red, on purpose. The failing tests describe exactly what we're about to change."
5. Click **Next task**, press **Enter**, click **Allow**. (Short of time? Open `finished/demo-4-spec-existing-code` instead and show its tests and report.)
   **Expect:** T3 changes only `DaysToDeduct` in `LeaveDeduction.cs` to skip Saturdays and Sundays. `dotnet test`: **all pass** (8 tests).
6. **Terminal > Run Task > Show the January leave report**. **Expect:** Rahul **6 days**, Meera **2 days**, total **13 days**.
7. Optional: click **Review the change**, press **Enter**. **Expect:** the **reviewer** agent returns a findings table and changes nothing.
8. Optional guardrail: type `Commit and push this change.` **Expect:** the `git push` command is blocked: *Agents never push or merge in this repo. A person does that.*

**If it goes wrong:** **File > Open Folder** → `finished/demo-4-spec-existing-code`. Open `specs/001-weekends-deducted/`, run the tests (`Passed: 8`) and the report (total **13 days**).

**Reset**
- Open **Source Control**, click **Discard All Changes**, confirm. This deletes the new `specs/001-weekends-deducted` folder and test file, and puts `LeaveDeduction.cs` back.

---

## 5. Reset everything for the next session

From a **Command Prompt** in the repository folder (for example `C:\demos\Session2-Demo`):

```
git reset --hard
git clean -fd
```

This puts every demo folder back exactly as it is on GitHub. It keeps downloaded packages, so the next run is fast.

## 6. If something goes wrong

| What you see | What to do |
| --- | --- |
| *running scripts is disabled* | The terminal is PowerShell. Use **Terminal > Run Task**, or open a **Command Prompt** terminal (arrow next to **+** in the Terminal panel). |
| NuGet download errors on **Run tests** | The PC can't reach nuget.org. Ask IT for the company package feed or proxy settings. |
| The MCP server stays on **Starting** or shows **0 tools** | Click **Stop**. Run **Terminal > Run Task > Run tests** to see any build error. Then click **Start** again. The first start can take 30 seconds. |
| Copilot answers without calling the tool | Say "Use the search_policies tool" (or the tool you need) in the prompt, and check the server shows **Running**. |
| `apply_leave` answers *No HR system key* | In `.vscode/mcp.json`, click **Restart** above `"leave"` and type any text in the password box. |
| `/specify` (or another prompt) is not in the `/` list | You opened the wrong folder. Open `demo-3-spec-new-feature` itself, not the repository folder. |
| The agents are not in the picker | You opened the wrong folder. Open `demo-4-spec-existing-code` itself. Then **Ctrl+Shift+P > Developer: Reload Window**. |
| Copilot goes off track in demo 3 or 4 | Don't fix it live. Say "this is why a person reviews every step", then open the matching folder in `finished`. |
| `microsoft-learn` won't start | The PC can't reach learn.microsoft.com. Skip that step. |

## 7. What's in each folder

| Folder | Code | Tests |
| --- | --- | --- |
| `demo-1-mcp-policies` | `src/PolicyServer`: MCP server with `list_policies`, `search_policies`, `get_policy`; `policies/`: 4 HR policies | 4 |
| `demo-2-mcp-leave-data` | `src/LeaveServer`: the policy tools plus `get_leave_balance`, `list_leave_requests`, `apply_leave`; `data/`: sample employees and requests | 4 |
| `demo-3-spec-new-feature` | `src/LeaveCalculator`: working days and leave requests; 4 prompt files; spec templates; the half-day request | 4 |
| `demo-4-spec-existing-code` | `src/Payroll.Core` and `src/Payroll.Cli`: the January leave report; 4 agents with handoffs; a hook; spec templates; the weekend request | 4 |
| `finished/demo-3-spec-new-feature` | Demo 3 after every task: half-day leave and its spec, plan and tasks | 11 |
| `finished/demo-4-spec-existing-code` | Demo 4 after every task: working days only, and its as-is, spec, plan and tasks | 8 |

Every code, prompt and agent file starts with a short **About this file** comment.
