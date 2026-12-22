<!-- About this file: written with /tasks from plan.md. Each task was done with /implement and ticked. -->
# Tasks: filter tickets by priority

- [x] T1 API filter
  - Files: `TicketService.cs`, `TicketEndpoints.cs`, `TicketApiTests.cs`
  - Test first: `Filter_by_priority_returns_only_that_priority`, `Unknown_priority_returns_400`
  - Done when: `dotnet test ServiceDesk.slnx` passes
- [x] T2 Drop-down component
  - Files: `PriorityFilter.tsx`, `PriorityFilter.test.tsx`
  - Test first: shows the five choices and reports the one chosen
  - Done when: `npm test` passes
- [x] T3 Wire it into the page
  - Files: `api.ts`, `App.tsx`, `App.test.tsx`
  - Test first: choosing High asks the API for `?priority=High`; the summary is fetched once
  - Done when: `npm test` passes and the page shows only High tickets after choosing High
