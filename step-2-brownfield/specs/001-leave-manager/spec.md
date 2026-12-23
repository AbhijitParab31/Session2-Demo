<!-- About this file: the starting spec for the Leave Manager, written by the HR lead and the team, and reviewed.
     /spec-plan, /spec-tasks and /spec-implement build the app from it. -->
# Spec: Leave Manager

## Why
HR tracks annual leave in a spreadsheet. People ask "how many days have I got left?" and the answers are often wrong,
because weekends get counted by hand. We want a small app that counts leave the same way every time.

## The change
- ADDED: count the working days between two dates (Monday to Friday, first and last day included).
- ADDED: read each employee's leave balance from `data/employees.json`.
- ADDED: book annual leave: save it in `data/leave-requests.json` and take the days off the balance.
- ADDED: a console app with two commands: `days <from> <to>` and `balances`.

## Acceptance criteria
- WHEN leave runs from Mon 11 to Fri 15 Jan 2027 THE SYSTEM SHALL count 5 working days.
- WHEN leave runs from Mon 11 to Mon 18 Jan 2027 THE SYSTEM SHALL count 6 working days (the weekend doesn't count).
- WHEN the dates cover only Sat 16 and Sun 17 Jan 2027 THE SYSTEM SHALL count 0 and refuse to book them.
- WHEN the last day is before the first day THE SYSTEM SHALL refuse.
- WHEN Rahul (E-102, 12 days left) books Mon 11 to Fri 15 Jan 2027 THE SYSTEM SHALL save request L-001 and leave him 7 days.
- WHEN Meera (E-103, 3 days left) asks for 5 days THE SYSTEM SHALL refuse, saying she has 3 days left and needs 5.
- WHEN the employee id is unknown THE SYSTEM SHALL refuse with "No employee <id>."
- WHEN `days 2027-01-11 2027-01-18` is run THE SYSTEM SHALL print "Mon 11 Jan 2027 to Mon 18 Jan 2027: 6 working days".
- WHEN `balances` is run THE SYSTEM SHALL print one line per employee with annual and sick days left.

## Must not change
- The JSON files' layout in `data/`. No new NuGet packages beyond xUnit. .NET 10.

## Tests that change on purpose
- None (new app).

## Out of scope
- Public holidays (a later change), half days, booking sick leave, a web page.

## Open questions
- None.
