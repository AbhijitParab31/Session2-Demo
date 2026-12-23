<!-- About this file: what this folder is for. The full presenter steps are in the README one level up. -->
# Step 3 · MCP: connect the Leave Manager to Copilot

This is the Leave Manager after step 2 (public holidays are no longer deducted), plus an MCP server in
`src/LeaveManager.Mcp` that reuses the app's own rules. Copilot can search the HR policies in `policies/`,
read balances and public holidays, and book leave, but only after you click Allow.

After the demo: **Terminal > Run Task > Reset demo data**.
