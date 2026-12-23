---
agent: 'agent'
description: 'Step 4 of 4: do one task from tasks.md, test first, then stop'
---
<!-- About this file: type /spec-implement in Copilot Chat. It does ONE task, so you review each change before the next. -->
Do task ${input:task:T1} from the folder ${input:folder:specs/001-leave-manager}.

1. Read `spec.md`, `plan.md` and `tasks.md` in that folder.
2. Do only this task. Write the test first and run `dotnet test`, so we see it fail.
3. Make the smallest change that makes it pass. Follow the repo instructions.
4. Run `dotnet test` again and show the summary line.
5. Tick the task in `tasks.md`, then stop. Do not start the next task.

Respect "Must not change" in the spec. If the spec is unclear, ask instead of guessing.
