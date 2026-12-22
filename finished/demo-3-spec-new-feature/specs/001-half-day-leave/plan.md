<!-- About this file: written with /plan from spec.md, then reviewed by a person. -->
# Plan: half-day leave

## Files to change
| File | Change |
|---|---|
| `src/LeaveCalculator/LeaveRequest.cs` | two optional settings, `StartsAfternoon` and `EndsAtLunch`; `Days` takes 0.5 off for each |
| `tests/LeaveCalculator.Tests/HalfDayTests.cs` | new: one test per acceptance criterion |

## Approach
Add the two settings as optional record parameters (default `false`), so every existing call still compiles and
counts the same. `Days` starts from `WorkingDays.Between` and takes 0.5 off for each half day that falls on a working day.
A one-day request with both settings is refused with an `InvalidOperationException`.

## Tests
| Acceptance criterion | Test |
|---|---|
| Afternoon start: 4.5 | `Starting_in_the_afternoon_counts_half_the_first_day` |
| Lunchtime end: 4.5 | `Ending_at_lunchtime_counts_half_the_last_day` |
| Both: 4 | `Half_days_at_both_ends_take_off_one_day` |
| One morning or afternoon: 0.5 | `A_morning_only_is_half_a_day`, `An_afternoon_only_is_half_a_day` |
| Both on one day refused | `Morning_and_afternoon_flags_on_one_day_are_refused` |
| Weekend half day: no change | `A_half_day_on_a_weekend_changes_nothing` |

## Risks
- Callers that build a `LeaveRequest` by position: the new parameters are last and optional, so they still work.
