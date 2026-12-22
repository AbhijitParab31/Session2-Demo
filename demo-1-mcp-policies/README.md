<!-- About this file: what this demo folder is for. The full presenter steps are in the README one level up. -->
# Demo 1 · MCP: Copilot answers from our own documents

An MCP server written in C# (`src/PolicyServer`) gives Copilot three read-only tools over the HR policies in `policies/`:
`list_policies`, `search_policies` and `get_policy`.

1. Open this folder on its own in VS Code (**File > Open Folder**).
2. **Terminal > Run Task > Run tests**. Expect `Passed: 4`.
3. Open `.vscode/mcp.json` and click **Start** above `"policies"`. Expect **Running** and **3 tools**.
4. In Copilot Chat (**Agent** mode) ask:
   `How many days of annual leave can I carry over, and by when must I use them? Use our HR policies and name the policy.`
   Expect: 5 days, used by 31 March, from the **annual-leave** policy.
