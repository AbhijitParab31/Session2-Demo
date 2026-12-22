<!-- About this file: what this demo folder is for. The full presenter steps are in the README one level up. -->
# Demo 2 · MCP: Copilot reads and changes live data, safely

The same kind of C# MCP server as demo 1, plus three tools over sample leave data in `data/`:
`get_leave_balance` and `list_leave_requests` (read-only) and `apply_leave` (changes data, so Copilot asks first).

1. Open this folder on its own in VS Code (**File > Open Folder**).
2. **Terminal > Run Task > Run tests**. Expect `Passed: 4`.
3. Open `.vscode/mcp.json` and click **Start** above `"leave"`. Type any text in the password box. Expect **Running** and **6 tools**.
4. After the demo: **Terminal > Run Task > Reset demo data**.
