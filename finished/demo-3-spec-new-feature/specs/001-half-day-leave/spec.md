<!-- About this file: written with /specify from requests/half-day-leave.md, then reviewed by a person. -->
# Spec: half-day leave

## Why
People want to book half a day, for example a morning for a doctor's visit. Today a request can only use whole days.

## The change
- ADDED: a request can start in the afternoon of its first day (`StartsAfternoon`).
- ADDED: a request can end at lunchtime on its last day (`EndsAtLunch`).
- ADDED: each half day takes 0.5 off the days the request uses.

## Acceptance criteria
- WHEN a request from Mon 11 to Fri 15 January 2027 starts in the afternoon THE SYSTEM SHALL count 4.5 days.
- WHEN the same request ends at lunchtime instead THE SYSTEM SHALL count 4.5 days.
- WHEN it starts in the afternoon and ends at lunchtime THE SYSTEM SHALL count 4 days.
- WHEN a one-day request on Tue 12 January is a morning only or an afternoon only THE SYSTEM SHALL count 0.5 days.
- WHEN a one-day request is both a morning only and an afternoon only THE SYSTEM SHALL refuse it.
- WHEN the half day falls on a weekend THE SYSTEM SHALL change nothing (Sat 16 to Mon 18 is 1 day).

## Must not change
- `WorkingDays.Between` and its rules: weekdays only, first and last day included.
- Requests without half days: every existing test passes unchanged.
- No new NuGet packages.

## Tests that change on purpose
- None.

## Out of scope
- Public holidays. Half days for sick leave.

## Open questions
- None.
