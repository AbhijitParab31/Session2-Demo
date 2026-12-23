---
agent: 'agent'
description: 'Step 2 of 4: turn an approved spec into a plan (how, no code yet)'
---
<!-- About this file: type /spec-plan, then the spec folder, for example
     /spec-plan specs/002-public-holidays
     It writes plan.md only. -->
Write the plan for the spec in the folder named in my message. If my message names no folder, use `specs/002-public-holidays`.

1. Read every file in that folder (`as-is.md` too, if there is one), the repo instructions and the files the spec touches.
2. Write `plan.md` from `specs/_templates/plan.md`: the files to change, the approach,
   one test for each acceptance criterion, and the risks.
3. If the plan would break anything in "Must not change", stop and tell me.
4. Save `plan.md` in that folder in the workspace, never only in the chat or in session memory.
5. Do not change any code. Stop and ask me to review the plan.
