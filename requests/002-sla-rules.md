<!-- About this file: a change request to EXISTING behaviour (brownfield). The spec-writer agent turns it into as-is.md and spec.md. -->
# Request: SLA breaches are counted wrong

The service desk lead says the "SLA breached" number is too high: tickets that are already resolved
still count as breached. Also, from next month Critical tickets must be fixed within 2 hours, not 4.

- A resolved ticket never counts as breached.
- Critical SLA: 2 hours. High, Medium and Low stay as they are.
- Nothing else on the page or in the API should change.
