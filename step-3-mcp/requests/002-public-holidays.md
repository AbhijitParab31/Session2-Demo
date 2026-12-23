<!-- About this file: a change request to EXISTING behaviour (brownfield). The spec-writer agent turns it into as-is.md and spec.md. -->
# Request: don't deduct public holidays

HR now publishes the year's public holidays in `data/public-holidays.json`.
Rahul wants leave from Monday 25 to Friday 29 January 2027. The Leave Manager says 5 days, but Tuesday 26 January
is Republic Day, a public holiday, so it should be 4. Our leave policy says public holidays inside your leave are not deducted.

- Public holidays in `data/public-holidays.json` don't count as leave days.
- Weekends still don't count. Everything else stays as it is.
