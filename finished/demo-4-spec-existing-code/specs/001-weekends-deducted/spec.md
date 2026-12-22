<!-- About this file: written by the spec-writer agent, then reviewed by a person. -->
# Spec: deduct working days only

## Why
Payroll deducts weekends, which breaks the annual leave policy ("only working days count").
Rahul lost 2 days and Meera 2 days in January.

## The change
- MODIFIED: `DaysToDeduct` counts Monday to Friday only. The first and last day are still included.

## Acceptance criteria
- WHEN leave runs from Mon 11 to Mon 18 January 2027 THE SYSTEM SHALL deduct 6 days.
- WHEN leave runs from Fri 22 to Mon 25 January 2027 THE SYSTEM SHALL deduct 2 days.
- WHEN a request covers only Sat 16 and Sun 17 January 2027 THE SYSTEM SHALL deduct 0 days.
- WHEN the January 2027 report is printed THE SYSTEM SHALL show a total of 13 days.

## Must not change
- Monday to Friday in one week is still 5 days; one weekday is still 1 day.
- A last day before the first day is still refused.
- The report's layout: title, one line per record, total line.
- The four existing tests pass unchanged. No new NuGet packages.

## Tests that change on purpose
- The characterisation tests added in T1 (they pin today's 8, 4, 2 and 17). T2 changes them to 6, 2, 0 and 13.

## Out of scope
- Public holidays (a separate request).

## Open questions
- None.
