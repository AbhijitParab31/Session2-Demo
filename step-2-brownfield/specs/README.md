<!-- About this file: how this repo writes specs. -->
# Specs

Every change that is more than a one-line fix starts here, as a folder: `specs/NNN-short-name/`.

| File | Written by | Says |
|---|---|---|
| `as-is.md` | spec-writer agent (existing code only) | What the code does today, with real numbers |
| `spec.md` | `/spec-write` or the spec-writer agent | What should change and why, as testable criteria |
| `plan.md` | `/spec-plan` or the planner agent | How: files, approach, tests, risks |
| `tasks.md` | `/spec-tasks` or the planner agent | Small steps, each with its test first; for existing code, T1 pins today's behaviour |

A person reviews each file before the next step. The templates are in `specs/_templates/`.
