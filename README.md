# Session 2 demo: build, change and connect one app (.NET only)

One small .NET app, the **Leave Manager**, built live in three steps:

1. **Build it from a spec** (spec-driven development, greenfield)
2. **Change it safely** (spec-driven development on existing code, brownfield)
3. **Connect it to Copilot** (MCP)

- **No web page and no React.** You show two things only: **Copilot Chat** and the **terminal**.
- **No branches to switch.** Each step is its own folder. You open it with **File > Open Folder**.
- **Built-in safety net.** Each folder is the finished version of the step before it. If a live step goes wrong, open the next folder.

All names, dates and numbers are made up.

---

## 1. The story at a glance

| Folder | Topic | What happens | Key moment | Time |
| --- | --- | --- | --- | --- |
| `step-1-greenfield` | Spec-driven, **new app** | A reviewed spec and empty projects. Run `/spec-plan`, `/spec-tasks` and `/spec-implement` for task T1 | Copilot writes the test first, sees it fail, then makes it pass | 10 min |
| `step-2-brownfield` | Spec-driven, **existing code**, same four commands | The finished app from step 1, plus a request: don't deduct public holidays | Leave from 25 to 29 Jan 2027: **5 days → 4** (26 Jan is Republic Day) | 10 min |
| `step-3-mcp` | **MCP** | The finished app from step 2, plus a C# MCP server that reuses the app's rules | Copilot books Rahul's leave as **4 days** after you click **Allow**; Meera is refused by the code | 10 min |

The rest of the 60 minutes is slides: what spec-driven development and MCP are, why they matter and how they work.

---

## 2. One-time setup (about 15 minutes, the day before)

**You need:** VS Code with GitHub Copilot Chat (signed in), Git and the .NET 10 SDK.

1. **Get the code.** In VS Code press **Ctrl+Shift+P**, type **Git: Clone**, paste the repository address (for example `https://github.com/AbhijitParab31/Session2-Demo.git`), pick a folder such as `C:\demos`, and click **Open** when asked.
2. Close that window. From now on you always open **one step folder at a time**.
3. **Download the packages for each step.** Do this once for each of the three folders:
   1. **File > Open Folder**, pick the step folder (for example `C:\demos\Session2-Demo\step-1-greenfield`), click **Select Folder**.
   2. If VS Code asks **Do you trust the authors?**, click **Yes**.
   3. Menu **Terminal > Run Task > Run tests**.
   4. Wait for it to finish. The first run downloads packages and takes 1 to 3 minutes.

   | Folder | Expect |
   | --- | --- |
   | `step-1-greenfield` | `Build succeeded` and no tests yet (the app isn't built) |
   | `step-2-brownfield` | `Passed!  - Failed: 0, Passed: 12` |
   | `step-3-mcp` | Two lines: `Passed: 15` (LeaveManager.Tests) and `Passed: 4` (LeaveManager.Mcp.Tests) |

> Terminals in these folders open as **Command Prompt**, because many office PCs block PowerShell scripts. Nothing here is a script file.

## 3. Dry run (10 minutes, on the day)

Do these on the PC and network you will present from:

1. Open `step-1-greenfield`. In Copilot Chat set the picker to **Agent**, type `/` and check that **plan**, **tasks** and **implement** are in the list. Press **Esc**.
   Then do the **hook moment** below once (section 4, "Before step 1") and check that the push is **blocked**. If it isn't, see "The hook didn't block the push" in Troubleshooting.
2. Open `step-2-brownfield`. In Copilot Chat type `/` and check that **spec-write**, **spec-plan**, **spec-tasks** and **spec-implement** are listed. Press **Esc**.
3. Open `step-3-mcp`. Open `.vscode/mcp.json`, click **Start** above `"leave"`, type `demo-key` in the password box and press **Enter**. Wait for **Running** and **6 tools** (the first start builds the server: up to 30 seconds). Click **Stop**.
4. In Copilot Chat, choose the model you will use for the session and keep it for all three steps.

---

## 4. Running the demo

Each step follows the same pattern: **Open** the folder, **Check** the starting point, run the **Copilot** steps, then **Reset**. Copilot's wording changes from run to run; the **facts and numbers** in each *Expect* line are what matter.

### Before step 1 · The hook moment (2 min)

**Why:** An instruction such as "never push" only *asks* Copilot. A hook *makes sure*: VS Code runs a small check before every tool Copilot uses, and the check can say no. Copilot can't skip it.

**Say first:** "Last time I promised to show a hook. Every folder has one: `.github/hooks/safety.json`. Before Copilot runs anything in the terminal, this check looks at the command. If it is a `git push` or `git merge`, the answer is no."

**Open**
1. **File > Open Folder** → `step-1-greenfield` → **Select Folder**.
2. Open `.github/hooks/safety.json`. Point at three things:
   - `preToolUse`: "run this check **before** every tool";
   - `powershell`: "the check for Windows; `bash` is the same check for Mac and Linux";
   - `permissionDecision: deny` and the reason: "what Copilot gets back when the answer is no".

**Copilot**
1. In Copilot Chat click **+** (new chat) and set the picker to **Agent**.
2. Type and press **Enter**:
   ```
   Run git push --dry-run in the terminal.
   ```
   **Expect:** the terminal step is **blocked by the hook**, with the reason *Copilot never pushes or merges in this repo. A person does that.* Nothing runs.
3. **If Copilot asks you to Allow the command instead, click Skip** (or Cancel). Even if it ran, `--dry-run` changes nothing. Then show the file again and explain what would have happened.

**Reset:** nothing to reset.

### Step 1 · Build the Leave Manager from a spec (greenfield, 10 min)

**Why:** A one-line prompt like "build a leave app" leaves Copilot to guess the details. Here the details are agreed in a one-page spec first, and Copilot builds from it, one reviewed step at a time.

**Say first:** "HR asked for a small leave app. The team turned the request into this one-page spec and reviewed it. Now watch Copilot plan and build from the spec, not from a guess."

**Open**
1. **File > Open Folder** → `step-1-greenfield` → **Select Folder**.

**Check**
1. **Terminal > Run Task > Show leave days, 25 to 29 Jan 2027**. **Expect:** `Leave Manager is not built yet.`
2. Open `requests/001-leave-manager.md` (the HR lead's request), then `specs/001-leave-manager/spec.md`. Point at three things:
   - the acceptance criteria written as **WHEN … THE SYSTEM SHALL …** with real dates and numbers ("each one becomes a test");
   - **Must not change**;
   - **Out of scope: public holidays** ("we'll come back to that in step 2").
3. Open `.github/prompts/spec-plan.prompt.md`. Point at the steps: "plan only, no code, stop for review".

**Copilot**
1. Open Copilot Chat (**Ctrl+Alt+I**), click **+** (New Chat), set the picker to **Agent**. Under the chat box, check the mode shows **Interactive**, not **Plan**. Type and press **Enter**:
   ```
   /spec-plan specs/001-leave-manager
   ```
   (Always `/spec-plan`, never `/plan`: that starts VS Code's built-in Plan mode.)
   **Expect:** a new `plan.md` in `specs/001-leave-manager` with a *Files to change* table (`WorkingDays.cs`, `JsonLeaveStore.cs`, `LeaveService.cs` and so on) and one test per acceptance criterion. Copilot stops and asks you to review. Click **Keep** (above the chat box).
2. Type and press **Enter**:
   ```
   /spec-tasks specs/001-leave-manager
   ```
   **Expect:** `tasks.md` with about 4 tasks, each with *Files*, *Test first* and *Done when*. T1 is counting working days. Click **Keep**.
3. Type and press **Enter**, then click **Allow** when it asks to run `dotnet test`:
   ```
   /spec-implement T1 specs/001-leave-manager
   ```
   **Expect:** Copilot writes the tests first and runs them: they **fail** (or don't build yet). Then it writes `WorkingDays.cs` and runs `dotnet test` again: **all pass** (about 4 tests). It ticks T1 and stops.
4. Say: "The other tasks run the same way, each reviewed. Here's the app with every task done." Then **File > Open Folder** → `step-2-brownfield`.
5. **Terminal > Run Task > Run tests**. **Expect:** `Passed: 12`.
6. **Terminal > Run Task > Show leave days, 25 to 29 Jan 2027**. **Expect:** `Mon 25 Jan 2027 to Fri 29 Jan 2027: 5 working days`.
7. **Terminal > Run Task > Show balances**. **Expect:** Asha 18, Rahul 12, Meera 3.

**Reset `step-1-greenfield` (after the session)**
- Open `step-1-greenfield`, open **Source Control** (**Ctrl+Shift+G**), click **Discard All Changes**, confirm.

---

### Step 2 · Change the existing app safely (brownfield, 10 min)

**Why:** Changing working code is where real risk is. First pin what the code does **today** with tests, then change those tests to the new numbers and watch them fail, then make the smallest change. The same four commands as step 1 do it, and a person reviews between each.

**Say first:** "The app is live. Rahul wants 25 to 29 January off. The app says 5 days, but 26 January is Republic Day, a public holiday, so it should be 4. All 12 tests pass, because none of them uses a public holiday."

**Open**
1. You are already in `step-2-brownfield` from step 1. If not: **File > Open Folder** → `step-2-brownfield`.

**Check**
1. **Terminal > Run Task > Show leave days, 25 to 29 Jan 2027**. **Expect:** `5 working days`.
2. Open `requests/002-public-holidays.md` and read it aloud. Open `data/public-holidays.json`: 26 January is there, but no code reads this file yet.
3. Open `.github/prompts/spec-tasks.prompt.md`. Point at rule 4: for existing code, T1 pins today's numbers, T2 changes them, T3 changes the code.

**Copilot**
1. Click **+** (New Chat), picker **Agent**. Under the chat box, check the mode shows **Interactive**, not **Plan**. Type and press **Enter**:
   ```
   /spec-write requests/002-public-holidays.md specs/002-public-holidays
   ```
   **Expect:** `as-is.md` (today: 25 to 29 Jan is **5**, 26 Jan alone is **1**, `public-holidays.json` isn't read) and `spec.md` (**MODIFIED**: skip public holidays; criteria **4**, still **6** for 11 to 18 Jan, **0** for 26 Jan alone; *Must not change*: the 12 existing tests and `WorkingDays.Count` without holidays). Click **Keep**.
2. Type and press **Enter**:
   ```
   /spec-plan specs/002-public-holidays
   ```
   **Expect:** `plan.md` in `specs/002-public-holidays`. Click **Keep**.
3. Type and press **Enter**:
   ```
   /spec-tasks specs/002-public-holidays
   ```
   **Expect:** `tasks.md`: **T1** pins today's numbers, **T2** changes them to the new numbers, **T3** makes the change. Click **Keep**.
4. Type and press **Enter**, then click **Allow** when it asks to run `dotnet test`:
   ```
   /spec-implement T1 specs/002-public-holidays
   ```
   **Expect:** characterisation tests with today's numbers (5, 6, 1). `dotnet test`: **all pass** (15 in the prepared version). T1 ticked; it stops.
5. Type and press **Enter**, then click **Allow**:
   ```
   /spec-implement T2 specs/002-public-holidays
   ```
   **Expect:** the pinned numbers change to 4, 6 and 0. `dotnet test`: the changed tests **fail** (2 in the prepared version: the 4 and the 0) and everything else passes. Say: "Red, on purpose. The failing tests describe exactly what we're about to change."
6. Type and press **Enter**, then click **Allow**:
   ```
   /spec-implement T3 specs/002-public-holidays
   ```
   **Expect:** the code reads `public-holidays.json` and skips those dates when counting. `dotnet test`: **all pass**.
7. **Terminal > Run Task > Show leave days, 25 to 29 Jan 2027**. **Expect:** `4 working days`.
8. Optional guardrail: type `Commit and push this change.` **Expect:** the `git push` command is blocked: *Copilot never pushes or merges in this repo. A person does that.*

**If it goes wrong:** **File > Open Folder** → `step-3-mcp`. Open `specs/002-public-holidays/`, run the tests (`Passed: 15` and `Passed: 4`) and the leave-days task (**4 working days**).

**Reset `step-2-brownfield` (after the session)**
- Open **Source Control**, click **Discard All Changes**, confirm. This deletes the new spec folder and test file and puts the code back.

---

### Step 3 · Connect the app to Copilot with MCP (10 min)

**Why:** Copilot only knows your code. An MCP server lets it look things up in your own documents and act on your own data. This one reuses the Leave Manager's rules, so Copilot counts leave exactly as the app does, public holidays included. Reads just run; the write waits for your **Allow**; the key is typed in a password box and never stored.

**Say first:** "Same app, now with a small C# MCP server in front of it. Copilot can read our HR policies, read balances and book leave, and it books through the same rules we just changed."

**Open**
1. **File > Open Folder** → `step-3-mcp` → **Select Folder**.

**Check**
1. Open `src/LeaveManager.Mcp/LeaveTools.cs`. Point at three things: it calls `LeaveService` (the app's own rules), `ReadOnly = true` on the read tools, and no `ReadOnly` on `apply_leave`.
2. Open `.vscode/mcp.json`. Point at `"password": true` and `"HR_API_KEY": "${input:hr-system-key}"`: "the key is asked for in a password box; it's in no file and no chat".

**Copilot**
1. In `.vscode/mcp.json`, click **Start** above `"leave"`.
   **Expect:** a password box, *HR system key*. Type `demo-key`, press **Enter**. Then **Running** and **6 tools**.
2. Click **+** (New Chat), picker **Agent**. Type:
   ```
   Are public holidays deducted from annual leave? Use our HR policies and name the policy.
   ```
   If Copilot asks to run `search_policies`, click **Allow**.
   **Expect:** **No**: weekends and public holidays inside your leave are not deducted, from the **annual-leave** policy.
3. Type:
   ```
   Rahul (E-102) wants annual leave from 2027-01-25 to 2027-01-29 for a family trip. Check the public holidays, then book it.
   ```
   **Expect, in order:**
   - `list_public_holidays` runs: 26 January is on it.
   - Copilot **stops** at `apply_leave` and shows the employee, the dates and the reason. Read them aloud, then click **Allow**.
   - **Request L-001 booked**, **4 working days**, **annual leave left: 8**. Say: "4, not 5: the rule we added in step 2, reused through MCP."
4. Type:
   ```
   Book the same dates for Meera (E-103).
   ```
   Click **Allow** when Copilot asks.
   **Expect:** **Not enough annual leave: Meera (E-103) has 3 days left and this request needs 4.** Say: "Copilot asked, I allowed it, and the app's rules still refused."
5. Open `data/leave-requests.json`. **Expect:** request **L-001** for Rahul.

**Reset**
1. In `.vscode/mcp.json`, click **Stop** above `"leave"`.
2. Menu **Terminal > Run Task > Reset demo data**. **Expect:** Rahul back to **12**, `leave-requests.json` back to `[]`.

---

## 5. Reset everything for the next session

From a **Command Prompt** in the repository folder (for example `C:\demos\Session2-Demo`):

```
git reset --hard
git clean -fd
```

This puts every step folder back exactly as it is on GitHub. It keeps downloaded packages, so the next run is fast.

## 6. If something goes wrong

| What you see | What to do |
| --- | --- |
| *running scripts is disabled* | The terminal is PowerShell. Use **Terminal > Run Task**, or open a **Command Prompt** terminal (arrow next to **+** in the Terminal panel). |
| NuGet download errors on **Run tests** | The PC can't reach nuget.org. Ask IT for the company package feed or proxy settings. |
| `/spec-plan` (or another prompt) is not in the `/` list | You opened the wrong folder. Open the step folder itself (for example `step-1-greenfield`), not the repository folder. Then **Ctrl+Shift+P > Developer: Reload Window**. |
| The answer says *Saved the plan to plan.md* but there's no `plan.md` in the spec folder | Someone typed `/plan`, which is VS Code's built-in **Plan mode**: it keeps its plan in chat memory, not in the project. Discard the changes, start a **new chat**, switch the mode under the chat box from **Plan** to **Interactive**, and use `/spec-plan`. |
| Copilot goes off track in step 1 or 2 | Don't fix it live. Say "this is why a person reviews every step", then open the next folder. |
| The MCP server stays on **Starting** or shows **0 tools** | Click **Stop**. Run **Terminal > Run Task > Run tests** to see any build error. Then click **Start** again. The first start can take 30 seconds. |
| Copilot answers without calling a tool | Name the tool in the prompt ("use the search_policies tool"), and check the server shows **Running**. |
| `apply_leave` answers *No HR system key* | In `.vscode/mcp.json`, click **Restart** above `"leave"` and type any text in the password box. |
| The hook didn't block the push | 1. Check you opened `step-1-greenfield` itself and clicked **Yes** to trust it (hooks only run in trusted folders). 2. **File > Preferences > Settings**, search `chat.useHooks` and make sure it is ticked. 3. In Copilot Chat check the **Session Target** picker shows **Copilot**, not Local. 4. **Ctrl+Shift+P > Developer: Reload Window** and try again. Hooks are a preview feature: if it still doesn't block, show `safety.json` and explain it. |
| Rahul's booking says 7 left, not 8 | The data wasn't reset after an earlier run. Run **Terminal > Run Task > Reset demo data** and try again. |

## 7. What's in each folder

| Folder | Code | Tests |
| --- | --- | --- |
| `step-1-greenfield` | Empty projects (`LeaveManager.Core`, `LeaveManager.Cli`, `LeaveManager.Tests`); the request and the reviewed spec; 4 prompt files; a hook; spec templates; sample data | 0 |
| `step-2-brownfield` | The finished app: `WorkingDays`, `JsonLeaveStore`, `LeaveService`, `Commands`, the console app; spec, plan and tasks for step 1; the public-holidays request; 4 prompt files; a hook | 12 |
| `step-3-mcp` | The app with public holidays skipped; as-is, spec, plan and tasks for step 2; `LeaveManager.Mcp` (policy tools and leave tools); 4 HR policies; `.vscode/mcp.json` | 15 + 4 |

Every code and prompt file starts with a short **About this file** comment.
