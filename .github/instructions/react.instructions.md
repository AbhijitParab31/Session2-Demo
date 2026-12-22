---
applyTo: 'web/**'
---
<!-- About this file: React rules. applyTo means Copilot uses them only for files under web/. -->
# React rules
- Function components only, TypeScript strict.
- Every call to the API lives in `web/src/api.ts`.
- Show loading, error and data states. Keys are stable ids.
- Tests use Vitest and Testing Library and find elements by role, label or text.
