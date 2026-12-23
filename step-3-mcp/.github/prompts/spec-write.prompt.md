---
agent: 'agent'
description: 'Step 1 of 4: turn a request into a spec (what and why, no code)'
---
<!-- About this file: type /spec-write in Copilot Chat. It writes spec.md and stops. It never writes code. -->
Write a spec for the request in ${input:request:requests/001-leave-manager.md}.
Put it in the folder ${input:folder:specs/001-leave-manager}.

1. Read the request, `.github/copilot-instructions.md` and the code the request touches.
2. Write `spec.md` from `specs/_templates/spec.md`. Describe what and why, not how.
   Write each acceptance criterion as WHEN ... THE SYSTEM SHALL ... with real dates and numbers,
   so each one can become a test.
3. Fill in "Must not change". Put anything you are unsure about under "Open questions". Never guess.
4. Do not write a plan or any code. Stop and ask me to review the spec.
