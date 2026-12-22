<!-- About this file: written by the spec-writer agent, then reviewed by a person. -->
# Spec: SLA rules

## Why
The "SLA breached" number is too high because resolved tickets still count, and the
Critical SLA changes from 4 hours to 2.

## The change
- MODIFIED: a ticket with status Resolved is never breached.
- MODIFIED: the Critical SLA is 2 hours. High 8, Medium 24 and Low 72 stay.
- ADDED: on the page, the SLA column says "Closed" for a resolved ticket.

## Acceptance criteria
- WHEN a ticket is Resolved THE SYSTEM SHALL report it as not breached, whatever its age.
- WHEN a Critical ticket is not resolved and is older than 2 hours THE SYSTEM SHALL report it as breached.
- WHEN a Critical ticket is younger than 2 hours THE SYSTEM SHALL report it as not breached.
- WHEN the summary is asked for THE SYSTEM SHALL count only breached tickets that are not resolved
  (with the sample data: 2, T-101 and T-104).
- WHEN a ticket is Resolved THE PAGE SHALL show "Closed" in the SLA column.

## Must not change
- SLA hours for High, Medium and Low.
- The Open number (5 with the sample data).
- Routes, fields, the priority filter and the comments route.
- No new packages.

## Tests that change on purpose
- `Sla_hours_depend_on_priority`: Critical becomes 2.
- `Characterisation_breached_tickets_today` and `Characterisation_summary_today` (added in T1):
  they pin today's behaviour, so T2 changes them to the new numbers.

## Out of scope
- Pausing the SLA clock while a ticket waits for the caller.

## Open questions
- None. The lead confirmed "2 hours from creation" for Critical.
