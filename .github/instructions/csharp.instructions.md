---
applyTo: '**/*.cs'
---
<!-- About this file: C# rules. applyTo means Copilot uses them only for .cs files. -->
# C# rules
- Business rules live in `TicketService`. Endpoints only turn an HTTP call into a service call.
- Endpoints return `TypedResults`. Bad input returns a `ValidationProblem` (400).
- Get the time from the injected `TimeProvider`, never `DateTime.Now`.
- MCP tools: a clear `[Description]` on every tool and parameter; read-only tools say `ReadOnly = true`.
- Test names describe the behaviour, for example `Resolved_ticket_never_breaches`.
