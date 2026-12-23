<!-- About this file: repo-wide instructions (the team's "constitution"). Copilot adds them to every chat request in this folder. -->
# Copilot instructions: Leave Manager

- A .NET 10 app: rules and data access in `src/LeaveManager.Core`, a console app in `src/LeaveManager.Cli`,
  xUnit tests in `tests/LeaveManager.Tests`, and an MCP server in `src/LeaveManager.Mcp`. Data is JSON in `data/`. All names and numbers are made up.
- Leave rules live in `LeaveService`. Nothing else decides how many days a request uses or whether it can be booked.
- Changes that are more than a one-line fix start with a spec in `specs/` (see `specs/README.md`).
- Specs, plans and task lists are project files in `specs/`, never only chat text or session memory.
  For this workflow use the `/spec-...` prompt files or the custom agents, not the built-in Plan mode (`/plan`).
- Every change comes with tests. Run `dotnet test` in this folder.
- Keep changes small. No new NuGet packages without asking. No secrets in code, settings or prompts.
- Never commit, push or merge. A person reviews every change.
