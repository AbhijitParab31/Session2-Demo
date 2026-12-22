namespace Payroll.Core;

// About this file: how many leave days payroll deducts for one leave record.
// Weekends are not deducted (specs/001-weekends-deducted).
public static class LeaveDeduction
{
    /// <summary>The leave days to deduct for a request: working days only (Monday to Friday), first and last day included.</summary>
    public static int DaysToDeduct(DateOnly from, DateOnly to)
    {
        if (to < from)
        {
            throw new ArgumentException("The last day is before the first day.", nameof(to));
        }

        var days = 0;
        for (var day = from; day <= to; day = day.AddDays(1))
        {
            if (day.DayOfWeek is not (DayOfWeek.Saturday or DayOfWeek.Sunday))
            {
                days++;
            }
        }

        return days;
    }
}
