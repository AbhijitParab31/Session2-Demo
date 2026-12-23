---
agent: 'agent'
description: 'Step 1 of 4: turn a request into a spec (what and why, no code)'
---
<!-- About this file: type /spec-write, then the request file and the spec folder, for example
     /spec-write requests/002-public-holidays.md specs/002-public-holidays
     It writes the spec files and stops. It never writes code. -->
Write a spec for the request named in my message, in the spec folder named in my message.
If my message names no request, use `requests/002-public-holidays.md`. If it names no folder, use `specs/002-public-holidays`.

1. Read the request, `.github/copilot-instructions.md`, `specs/README.md` and the code the request touches.
2. If the request changes code that already exists, first write `as-is.md` from `specs/_templates/as-is.md`:
   what the code does today, with real method and test names, and the numbers the app gives today.
3. Write `spec.md` from `specs/_templates/spec.md`. Describe what and why, not how. Mark each change ADDED or MODIFIED.
   Write each acceptance criterion as WHEN ... THE SYSTEM SHALL ... with real dates and numbers,
   so each one can become a test.
4. Fill in "Must not change". If an existing test must change on purpose, name it under "Tests that change on purpose".
   Put anything you are unsure about under "Open questions". Never guess.
5. Save every file in the spec folder in the workspace, never only in the chat or in session memory.
6. Do not write a plan or any code. Stop and ask me to review the spec.
