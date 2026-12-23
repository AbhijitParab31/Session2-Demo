<!-- About this file: written by the spec-writer agent, then reviewed by a person. -->
# Spec: don't deduct public holidays

## Why
Our leave policy says public holidays inside your leave are not deducted, but the Leave Manager counts them.

## The change
- MODIFIED: `LeaveService.CountDays` skips the dates in `data/public-holidays.json`, as well as weekends.

## Acceptance criteria
- WHEN leave runs from Mon 25 to Fri 29 Jan 2027 THE SYSTEM SHALL count 4 working days (26 Jan is Republic Day).
- WHEN leave runs from Mon 11 to Mon 18 Jan 2027 THE SYSTEM SHALL still count 6.
- WHEN the dates cover only Tue 26 Jan 2027 THE SYSTEM SHALL count 0 and refuse to book them.

## Must not change
- `WorkingDays.Count(from, to)` with no holidays, and its 4 tests.
- Booking rules, messages, the console output layout and the JSON layout.
- No new NuGet packages.

## Tests that change on purpose
- The characterisation tests added in T1 (they pin 5 and 1). T2 changes them to 4 and 0; the 6 stays.

## Out of scope
- Holidays that differ by office. Moving a holiday that falls on a weekend.

## Open questions
- None.
