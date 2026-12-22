<!-- About this file: written by the planner agent. The implementer agent ticked each task when it was done. -->
# Tasks: deduct working days only

- [x] T1 Characterisation tests: pin what the code does today
  - Files: `tests/Payroll.Tests/LeaveDeductionCharacterisationTests.cs`
  - Test first: Mon 11 to Mon 18 is 8; Fri 22 to Mon 25 is 4; Sat 16 to Sun 17 is 2; January total 17
  - Done when: the new tests pass on today's code, without changing it (8 tests pass)
- [x] T2 Change the characterisation tests to the new numbers
  - Files: `LeaveDeductionCharacterisationTests.cs`
  - Test first: 6, 2, 0 and 13
  - Done when: those 4 tests fail and the 4 old tests pass
- [x] T3 Deduct working days only
  - Files: `src/Payroll.Core/LeaveDeduction.cs`
  - Done when: `dotnet test` passes (8 tests) and the report shows a total of 13 days
