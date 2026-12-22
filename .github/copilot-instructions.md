<!-- About this file: repo-wide instructions. Copilot adds them to every request in this repo. -->
# Copilot instructions: Service desk demo

A training app with made-up data: a .NET 10 minimal API in `src/ServiceDesk.Api`, a React page in `web/`,
and (from step 2) an MCP server in `src/ServiceDesk.Mcp`. Runbooks live in `docs/runbooks/`.

## Rules for every change
- Keep changes small. Change only what the task needs.
- Every change comes with tests: xUnit for .NET, Vitest and Testing Library for React.
- Run `dotnet test ServiceDesk.slnx` for .NET and `npm test` in `web/` for React.
- No new NuGet or npm packages without asking first.
- No secrets, keys or personal data in code, settings, prompts or logs.
- Never commit, push or merge. A person reviews every change.
