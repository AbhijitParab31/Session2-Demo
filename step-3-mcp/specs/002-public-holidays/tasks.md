<!-- About this file: written by the planner agent. The implementer agent ticked each task when it was done. -->
# Tasks: don't deduct public holidays

- [x] T1 Characterisation tests: pin what the code does today
  - Files: `tests/LeaveManager.Tests/PublicHolidayCharacterisationTests.cs`
  - Test first: 25 to 29 Jan is 5; 11 to 18 Jan is 6; 26 Jan alone is 1
  - Done when: the new tests pass on today's code (15 tests pass)
- [x] T2 Change the pinned numbers to the new ones
  - Files: `PublicHolidayCharacterisationTests.cs`
  - Test first: 4, 6 and 0
  - Done when: 2 tests fail (the 4 and the 0) and every other test passes
- [x] T3 Skip public holidays
  - Files: `JsonLeaveStore.cs`, `WorkingDays.cs`, `LeaveService.cs`
  - Done when: `dotnet test` passes (15 tests) and `days 2027-01-25 2027-01-29` prints 4 working days
