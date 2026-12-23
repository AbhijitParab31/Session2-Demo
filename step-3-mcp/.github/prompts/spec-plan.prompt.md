---
agent: 'agent'
description: 'Step 2 of 4: turn an approved spec into a plan (how, no code yet)'
---
<!-- About this file: type /spec-plan in Copilot Chat after you have reviewed spec.md. It writes plan.md only. -->
Write the plan for the spec in ${input:folder:specs/001-leave-manager}.

1. Read `spec.md` in that folder, the repo instructions and the files the spec touches.
2. Write `plan.md` from `specs/_templates/plan.md`: the files to change, the approach,
   one test for each acceptance criterion, and the risks.
3. If the plan would break anything in "Must not change", stop and tell me.
4. Do not change any code. Stop and ask me to review the plan.
