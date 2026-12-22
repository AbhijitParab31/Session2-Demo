<!-- About this file: written with /tasks from plan.md. Each task was done with /implement and ticked. -->
# Tasks: half-day leave

- [x] T1 Half day at the start or the end
  - Files: `LeaveRequest.cs`, `HalfDayTests.cs`
  - Test first: afternoon start 4.5, lunchtime end 4.5, both 4
  - Done when: `dotnet test` passes
- [x] T2 One-day half days
  - Files: `LeaveRequest.cs`, `HalfDayTests.cs`
  - Test first: morning only 0.5, afternoon only 0.5, both refused
  - Done when: `dotnet test` passes
- [x] T3 Half days on a weekend
  - Files: `LeaveRequest.cs`, `HalfDayTests.cs`
  - Test first: Sat 16 afternoon to Mon 18 is 1 day
  - Done when: `dotnet test` passes, 11 tests
