<!-- About this file: written by the planner agent. The implementer agent ticks each task when it is done. -->
# Tasks: SLA rules

- [x] T1 Characterisation tests: pin what the code does today
  - Files: `tests/ServiceDesk.Tests/SlaCharacterisationTests.cs`
  - Test first: breached tickets are T-101, T-105, T-106; summary says Open 5, breached 3; SLA hours for High, Medium and Low
  - Done when: the new tests pass on today's code, without changing it
- [ ] T2 Tests for the new rules (they fail at first)
  - Files: `TicketServiceTests.cs`, `SlaCharacterisationTests.cs`
  - Test first: `Resolved_ticket_never_breaches`, `Critical_ticket_breaches_after_two_hours`;
    change the characterisation tests and `Sla_hours_depend_on_priority` as the spec says
  - Done when: the new and changed tests fail, and every other test passes
- [ ] T3 Change the rules
  - Files: `TicketService.cs` (`SlaHours`, `IsBreached` only)
  - Done when: `dotnet test ServiceDesk.slnx` passes and the page shows SLA breached 2
- [ ] T4 Page: "Closed" for resolved tickets
  - Files: `web/src/components/TicketTable.tsx`, `web/src/__tests__/TicketTable.test.tsx`
  - Test first: `shows Closed for a resolved ticket`
  - Done when: `npm test` passes and T-105 and T-106 say Closed on the page
