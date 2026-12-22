<!-- About this file: repo-wide instructions. Copilot adds them to every chat request in this folder. -->
# Copilot instructions: HR policy helper

- This folder holds an MCP server in C# (`src/PolicyServer`) and the HR policies it searches (`policies/`). All data is made up.
- When asked about leave or working rules, use the `search_policies` tool and name the policy you used. Never guess a rule.
- Every code change comes with xUnit tests. Run `dotnet test` in this folder.
- No secrets, keys or personal data in code, settings or prompts.
