---
agent: 'agent'
description: 'Step 4 of 4: do one task from tasks.md, test first, then stop'
---
<!-- About this file: type /spec-implement, then the task and the spec folder, for example
     /spec-implement T1 specs/002-public-holidays
     It does ONE task, so you review each change before the next. -->
Do the one task named in my message, from `tasks.md` in the folder named in my message.
If my message names no task, do the first unticked task. If it names no folder, use `specs/002-public-holidays`.

1. Read `spec.md`, `plan.md` and `tasks.md` in that folder (`as-is.md` too, if there is one).
2. Do only this task. Write or change its test first and run `dotnet test`.
3. Make the smallest change the task needs. Follow the repo instructions.
4. Run `dotnet test` again and show the summary line.
5. Tick the task in `tasks.md`, then stop. Do not start the next task.

Respect "Must not change" in the spec. Change an existing test only if the spec names it under
"Tests that change on purpose". Never skip, delete or loosen a test to make it pass.
If the spec is unclear, ask instead of guessing. Never commit, push or merge.
