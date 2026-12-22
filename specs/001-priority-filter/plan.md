<!-- About this file: written with /plan from spec.md, then reviewed by a person. -->
# Plan: filter tickets by priority

## Files to change
| File | Change |
|---|---|
| `src/ServiceDesk.Api/TicketService.cs` | `GetAll` takes an optional `Priority?` |
| `src/ServiceDesk.Api/TicketEndpoints.cs` | read `priority`, check it, return 400 if unknown |
| `web/src/api.ts` | `getTickets(priority?)` adds `?priority=` |
| `web/src/components/PriorityFilter.tsx` | new drop-down |
| `web/src/App.tsx` | keep the chosen priority, reload the tickets when it changes |

## Approach
The service filters; the endpoint only turns the text into a `Priority` and rejects unknown values
with a `ValidationProblem`. Numbers such as `priority=2` are rejected too. The page loads the summary once
and the tickets each time the priority changes.

## Tests
| Acceptance criterion | Test |
|---|---|
| Only Critical tickets | `Filter_by_priority_returns_only_that_priority` (API) |
| Unknown value gives 400 | `Unknown_priority_returns_400` (API) |
| No priority gives all | existing `Get_tickets_returns_the_sample_tickets` |
| Drop-down filters the page | `App.test.tsx`: choosing High asks for `?priority=High` |
| Numbers stay for all tickets | `App.test.tsx`: summary is fetched once |

## Risks
- `Enum.TryParse` accepts numbers such as "2". The endpoint matches names only.
