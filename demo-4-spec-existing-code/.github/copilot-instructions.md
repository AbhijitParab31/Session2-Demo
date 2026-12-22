<!-- About this file: repo-wide instructions. Copilot adds them to every chat request in this folder. -->
# Copilot instructions: payroll leave rules

- Existing code: a .NET 10 class library (`src/Payroll.Core`), a console app that prints the report (`src/Payroll.Cli`)
  and xUnit tests (`tests/Payroll.Tests`). All data is made up.
- Changes start with a spec in `specs/` (see `specs/README.md`). For existing behaviour, pin it with tests first.
- Every change comes with tests. Run `dotnet test` in this folder.
- Keep changes small. No new NuGet packages without asking.
- Never commit, push or merge. A person reviews every change.
