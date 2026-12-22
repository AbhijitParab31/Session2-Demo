<!-- About this file: written with /specify from requests/001-priority-filter.md, then reviewed by a person. -->
# Spec: filter tickets by priority

## Why
The service desk lead wants to see only the Critical tickets during the morning stand-up.

## The change
- ADDED: `GET /api/tickets` takes an optional `priority` (Low, Medium, High or Critical, any case).
- ADDED: a "Priority" drop-down above the ticket table: All, Critical, High, Medium, Low.

## Acceptance criteria
- WHEN `GET /api/tickets?priority=Critical` is called THE SYSTEM SHALL return only Critical tickets.
- WHEN the priority is not a known value THE SYSTEM SHALL return 400 with a message that lists the allowed values.
- WHEN no priority is given THE SYSTEM SHALL return all tickets, as today.
- WHEN a person chooses a priority in the drop-down THE SYSTEM SHALL show only tickets with that priority.
- WHEN a priority is chosen THE SYSTEM SHALL keep the numbers at the top for all tickets.

## Must not change
- The fields each ticket returns, and the order (priority, then oldest first).
- `GET /api/tickets/summary`, `GET /api/tickets/{id}` and the comments route.
- Every existing test. No new packages.

## Out of scope
- Choosing more than one priority. Filtering by status.

## Open questions
- None.
