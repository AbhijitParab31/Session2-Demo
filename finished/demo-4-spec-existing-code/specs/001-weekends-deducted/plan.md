<!-- About this file: written by the planner agent, then reviewed by a person. -->
# Plan: deduct working days only

## Files to change
| File | Change |
|---|---|
| `tests/Payroll.Tests/LeaveDeductionCharacterisationTests.cs` | new: pin today's numbers (T1), then the new ones (T2) |
| `src/Payroll.Core/LeaveDeduction.cs` | `DaysToDeduct` skips Saturdays and Sundays (T3) |

## Approach
Only `DaysToDeduct` changes. `PayrollReport` uses it, so the report follows without being touched.

## Tests
| Acceptance criterion | Test |
|---|---|
| Mon 11 to Mon 18: 6 | `Monday_to_next_Monday` |
| Fri 22 to Mon 25: 2 | `Friday_to_Monday` |
| Weekend only: 0 | `Weekend_only` |
| January total: 13 | `January_report_total` |

## Risks
- Anything else that relied on calendar days. A search finds no other caller.
