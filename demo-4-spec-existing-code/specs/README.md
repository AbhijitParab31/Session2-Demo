<!-- About this file: how this folder writes specs. -->
# Specs

Every change that is more than a one-line fix starts here, as a folder: `specs/NNN-short-name/`.

| File | Written by | Says |
|---|---|---|
| `as-is.md` | spec-writer agent | What the code does today, with real numbers |
| `spec.md` | spec-writer agent | What should change and why, as testable criteria |
| `plan.md` | planner agent | How: files, approach, tests, risks |
| `tasks.md` | planner agent | Small steps, each with its test; T1 pins today's behaviour |

A person reviews each file before the next agent runs. The implementer agent then does one task at a time.
The templates are in `specs/_templates/`.
