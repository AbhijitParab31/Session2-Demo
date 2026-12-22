---
agent: 'agent'
description: 'Step 2 of 4: turn an approved spec into a plan (how, no code yet)'
---
<!-- About this file: type /plan in Copilot Chat after you have reviewed spec.md. It writes plan.md only. -->
Write the plan for the spec in ${input:folder:specs/001-priority-filter}.

1. Read `spec.md` (and `as-is.md` if it is there) in that folder, the repo instructions,
   and the files the spec touches.
2. Write `plan.md` from `specs/_templates/plan.md`: the files to change, the approach,
   the tests for each acceptance criterion, and the risks.
3. Follow the repo rules: rules in `TicketService`, API calls in `web/src/api.ts`,
   no new packages.
4. If the plan would break anything in "Must not change", stop and tell me.
5. Do not change any code. Stop and ask me to review the plan.
