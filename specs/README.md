<!-- About this file: how this repo writes specs. -->
# Specs

Every change that is more than a one-line fix starts here, as a folder: `specs/NNN-short-name/`.

| File | Written by | Says |
|---|---|---|
| `as-is.md` | `/specify`, only for a change to existing code | What the code does today |
| `spec.md` | `/specify` | What should change and why, as testable criteria |
| `plan.md` | `/plan` | How: files, approach, tests, risks |
| `tasks.md` | `/tasks` | Small steps, each with its test |

A person reviews each file before the next prompt runs. `/implement` then does one task at a time.

The templates are in `specs/_templates/`.
