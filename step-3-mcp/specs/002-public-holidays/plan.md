<!-- About this file: written by the planner agent, then reviewed by a person. -->
# Plan: don't deduct public holidays

## Files to change
| File | Change |
|---|---|
| `tests/LeaveManager.Tests/PublicHolidayCharacterisationTests.cs` | new: pin today's numbers (T1), then the new ones (T2) |
| `src/LeaveManager.Core/JsonLeaveStore.cs` | `LoadPublicHolidays()` reads `public-holidays.json` |
| `src/LeaveManager.Core/WorkingDays.cs` | optional list of holidays to skip; without one, nothing changes |
| `src/LeaveManager.Core/LeaveService.cs` | `CountDays` passes the holidays in |

## Approach
`WorkingDays.Count` gets an optional third parameter, so every existing call and test behaves exactly as before.
Only `LeaveService.CountDays` passes the holidays, and everything else already goes through it.

## Tests
| Acceptance criterion | Test |
|---|---|
| 25 to 29 Jan: 4 | `Week_with_26_January` |
| 11 to 18 Jan: still 6 | `Week_with_no_public_holiday` |
| 26 Jan alone: 0 | `Republic_Day_alone` |

## Risks
- A date typed wrongly in `public-holidays.json`: the T1 tests read the real file, so they would show it.
