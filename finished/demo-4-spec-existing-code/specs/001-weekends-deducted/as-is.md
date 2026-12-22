<!-- About this file: written by the spec-writer agent from requests/weekends-deducted.md, then reviewed by a person. -->
# As-is: leave deductions

## What the code does today
- `LeaveDeduction.DaysToDeduct(from, to)` returns every calendar day from the first to the last, both included.
  Saturdays and Sundays are counted.
- `PayrollReport.Build` adds one line per record using `DaysToDeduct`, then a total line.

## Numbers with the sample data (January 2027 report)
- Asha, Mon 4 to Fri 8: 5 days
- Rahul, Mon 11 to Mon 18: **8 days**
- Meera, Fri 22 to Mon 25: **4 days**
- Total: **17 days**

## Tests that cover it today
- `Monday_to_Friday_is_five_days`, `One_day_is_one_day`, `Last_day_before_first_day_is_refused`,
  `Report_has_a_title_one_line_per_record_and_a_total`.

## Gaps
- No test includes a weekend, which is why all 4 tests pass.
