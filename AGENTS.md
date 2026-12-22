<!-- About this file: how to build, test and run this repo, for AI agents. -->
# AGENTS.md

## Build and test
- .NET: `dotnet test ServiceDesk.slnx`
- React: `npm install` once inside `web/`, then `npm test`

## Run
- In VS Code: Terminal > Run Task > "Start demo (API + page)"
- API: http://localhost:5080 · Page: http://localhost:5173

## Where things live
- `src/ServiceDesk.Api`: endpoints, `TicketService` (rules and data), models
- `src/ServiceDesk.Mcp`: the MCP server (from step 2)
- `docs/runbooks`: how-to guides for common tickets
- `specs/`: specs for changes (from step 4)
