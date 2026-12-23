<!-- About this file: written with /spec-plan from spec.md, then reviewed by a person. -->
# Plan: Leave Manager

## Files to change
| File | Change |
|---|---|
| `src/LeaveManager.Core/WorkingDays.cs` | count Monday to Friday between two dates |
| `src/LeaveManager.Core/Models.cs` | `Employee`, `LeaveRequest`, `BookingResult` |
| `src/LeaveManager.Core/JsonLeaveStore.cs` | read and save `employees.json` and `leave-requests.json` |
| `src/LeaveManager.Core/LeaveService.cs` | `CountDays`, `FindEmployee`, `Book` with every rule |
| `src/LeaveManager.Core/Commands.cs` | the text for `days` and `balances` |
| `src/LeaveManager.Cli/Program.cs` | calls `Commands` |
| `tests/LeaveManager.Tests/*` | one test per acceptance criterion; each test copies the data folder |

## Approach
All rules sit in `LeaveService`, so the console app (and anything later) can't count days differently.
The console app only prints what `Commands` returns, which keeps the output testable.

## Tests
| Acceptance criterion | Test |
|---|---|
| Mon 11 to Fri 15: 5 | `Monday_to_Friday_is_five_days` |
| Mon 11 to Mon 18: 6 | `Weekends_do_not_count` |
| Weekend only: 0, refused | `A_weekend_alone_has_no_working_days`, `Dates_with_no_working_days_are_refused` |
| Last day first: refused | `Last_day_before_first_day_is_refused` |
| Rahul books: L-001, 7 left | `Booking_saves_the_request_and_lowers_the_balance` |
| Meera: refused | `Booking_more_than_the_balance_is_refused` |
| Unknown employee | `An_unknown_employee_is_refused` |
| `days` output | `Days_prints_the_dates_and_the_working_days` |
| `balances` output | `Balances_lists_every_employee` |

## Risks
- Tests changing the real data: each test works on a temporary copy of `data/`.
