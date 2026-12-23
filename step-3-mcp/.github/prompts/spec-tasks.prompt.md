---
agent: 'agent'
description: 'Step 3 of 4: split an approved plan into small tasks'
---
<!-- About this file: type /spec-tasks, then the spec folder, for example
     /spec-tasks specs/002-public-holidays
     It writes tasks.md only. -->
Split the plan in the folder named in my message into tasks. If my message names no folder, use `specs/002-public-holidays`.

1. Read `spec.md` and `plan.md` in that folder (`as-is.md` too, if there is one).
2. Write `tasks.md` from `specs/_templates/tasks.md`. Number the tasks T1, T2 and so on.
3. Each task is small enough to review in a few minutes, names its files,
   starts with its test, and says when it is done.
4. If the change is to code that already exists (there is an `as-is.md`), use exactly these first three tasks:
   - T1: characterisation tests that pin what the code does TODAY, using the numbers in `as-is.md`. They pass.
   - T2: change those tests to the new numbers in `spec.md`. They fail at first, on purpose.
   - T3: the smallest code change that makes every test pass.
5. Save `tasks.md` in that folder in the workspace, never only in the chat or in session memory.
6. Do not change any code. Stop and show me the list.
