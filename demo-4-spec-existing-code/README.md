<!-- About this file: what this demo folder is for. The full presenter steps are in the README one level up. -->
# Demo 4 · Spec-driven development on existing code (brownfield), with a chain of agents

The payroll code deducts weekends. Monday 11 to Monday 18 January 2027 shows 8 days; it should be 6.
Three agents work from the request in `requests/weekends-deducted.md`: spec-writer, then planner, then implementer.
A hook stops any agent from running `git push` or `git merge`.

1. Open this folder on its own in VS Code (**File > Open Folder**).
2. **Terminal > Run Task > Run tests**. Expect `Passed: 4` (no test covers weekends).
3. **Terminal > Run Task > Show the January leave report**. Expect Rahul `8 days` and a total of `17 days`.

The finished result is in `finished/demo-4-spec-existing-code` (one level up), in case you need it.
