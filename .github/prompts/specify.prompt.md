---
agent: 'agent'
description: 'Step 1 of 4: turn a request into a spec (what and why, no code)'
---
<!-- About this file: type /specify in Copilot Chat. It writes spec.md (and as-is.md for a change to existing code). It never writes code. -->
Write a spec for the request in ${input:request:requests/001-priority-filter.md}.
Put it in the folder ${input:folder:specs/001-priority-filter}.

1. Read the request, `.github/copilot-instructions.md` and the code the request touches.
2. If the request changes behaviour that already exists (brownfield), first write `as-is.md`
   from `specs/_templates/as-is.md`: what the code does today, with file and method names,
   real numbers from the sample data, and the tests that cover it.
3. Write `spec.md` from `specs/_templates/spec.md`. Describe what and why, not how.
   Write acceptance criteria as WHEN ... THE SYSTEM SHALL ... so each one can become a test.
4. Fill in "Must not change". Put anything you are unsure about under "Open questions".
   Never guess.
5. Do not write a plan or any code. Stop and ask me to review the spec.
