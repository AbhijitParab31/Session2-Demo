<!-- About this file: written with /spec-tasks from plan.md. Each task was done with /spec-implement and ticked. -->
# Tasks: Leave Manager

- [x] T1 Count working days
  - Files: `WorkingDays.cs`, `WorkingDaysTests.cs`
  - Test first: Mon 11 to Fri 15 is 5; Mon 11 to Mon 18 is 6; weekend only is 0; last day first is refused
  - Done when: `dotnet test` passes (4 tests)
- [x] T2 Read and save the JSON files
  - Files: `Models.cs`, `JsonLeaveStore.cs`, `TestData.cs`, `JsonLeaveStoreTests.cs`
  - Test first: reads 3 employees; a saved request reads back
  - Done when: `dotnet test` passes (6 tests)
- [x] T3 Booking rules
  - Files: `LeaveService.cs`, `LeaveServiceTests.cs`
  - Test first: Rahul gets L-001 and 7 left; Meera refused; weekend refused; unknown employee refused
  - Done when: `dotnet test` passes (10 tests)
- [x] T4 Console commands
  - Files: `Commands.cs`, `Program.cs`, `CommandsTests.cs`
  - Test first: `days` prints the dates and 6 working days; `balances` lists 3 employees
  - Done when: `dotnet test` passes (12 tests) and both Run Tasks print the expected lines
