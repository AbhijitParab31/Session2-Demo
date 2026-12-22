<!-- About this file: written by the spec-writer agent from requests/002-sla-rules.md, then reviewed by a person. -->
# As-is: SLA rules

## What the code does today
- `TicketService.SlaHours(priority)`: Critical 4 hours, High 8, Medium 24, Low 72.
- `TicketService.IsBreached(ticket)`: true when the ticket is older than its SLA hours.
  It does not look at the status, so a **resolved** ticket can count as breached.
- `TicketService.GetSummary()`: `SlaBreached` counts every ticket where `IsBreached` is true.
- `TicketView.SlaBreached` and `SlaHours` come from the same two methods, so the page,
  the API and the MCP tools all show the same answer.

## Numbers with the sample data
- Breached today: T-101 (High, 10 h), T-105 (Critical, resolved, 6 h), T-106 (Medium, resolved, 40 h).
- The page shows **Open 5** and **SLA breached 3**.

## Tests that cover it today
- `Sla_hours_depend_on_priority`: the four SLA hours.
- `Open_ticket_older_than_its_sla_is_breached`: T-101 is breached.
- `Summary_counts_tickets_that_are_not_resolved`: Open is 5.

## Gaps
- No test says what happens to a resolved ticket.
- No test pins which tickets are breached, or the summary's breached number.
