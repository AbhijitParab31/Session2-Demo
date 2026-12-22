<!-- About this file: written by the planner agent, then reviewed by a person. -->
# Plan: SLA rules

## Files to change
| File | Change |
|---|---|
| `tests/ServiceDesk.Tests/SlaCharacterisationTests.cs` | new: pin today's behaviour (T1), then the new numbers (T2) |
| `tests/ServiceDesk.Tests/TicketServiceTests.cs` | Critical SLA 2; tests for resolved tickets |
| `src/ServiceDesk.Api/TicketService.cs` | `SlaHours` and `IsBreached` only |
| `web/src/components/TicketTable.tsx` | "Closed" in the SLA column for resolved tickets |

## Approach
Only `SlaHours` and `IsBreached` change in the API. Everything else (views, summary, API, MCP tools)
reads those two methods, so it follows without being touched. The page only changes its label
for resolved tickets.

## Tests
| Acceptance criterion | Test |
|---|---|
| Resolved is never breached | `Resolved_ticket_never_breaches` |
| Critical older than 2 h is breached | `Critical_ticket_breaches_after_two_hours` |
| Critical younger than 2 h is not | `Critical_ticket_breaches_after_two_hours` (younger case) |
| Summary counts 2 | `Characterisation_summary_today` (new number) |
| Page shows "Closed" | `TicketTable.test.tsx`: `shows Closed for a resolved ticket` |

## Risks
- Other code that relied on resolved tickets counting. Search shows none.
- The fixed-clock tests use the sample data, so new sample tickets would change the numbers.
