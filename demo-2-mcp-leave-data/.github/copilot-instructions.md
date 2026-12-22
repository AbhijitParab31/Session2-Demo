<!-- About this file: repo-wide instructions. Copilot adds them to every chat request in this folder. -->
# Copilot instructions: leave helper

- This folder holds an MCP server in C# (`src/LeaveServer`), the HR policies (`policies/`) and sample leave data (`data/`). All data is made up.
- Check the policy with `search_policies` before booking leave, and say which policy you used.
- Never book leave without showing the employee, the dates and the number of days first.
- Every code change comes with xUnit tests. Run `dotnet test` in this folder.
- No secrets, keys or personal data in code, settings or prompts.
