<!-- About this file: written by the spec-writer agent from requests/002-public-holidays.md, then reviewed by a person. -->
# As-is: public holidays

## What the code does today
- `WorkingDays.Count(from, to)` counts Monday to Friday, first and last day included.
- `LeaveService.CountDays` calls it; `Book`, the `days` command and the tests all go through `CountDays`.
- `data/public-holidays.json` exists but no code reads it.

## Numbers with the sample data
- `days 2027-01-25 2027-01-29` prints **5 working days**, although Tue 26 Jan is Republic Day.
- Tue 26 Jan alone counts as **1** day.
- Mon 11 to Mon 18 Jan is 6 days (no public holiday that week).

## Tests that cover it today
- `WorkingDaysTests` (4), `JsonLeaveStoreTests` (2), `LeaveServiceTests` (4), `CommandsTests` (2): 12 tests.

## Gaps
- No test uses a date in `public-holidays.json`.
