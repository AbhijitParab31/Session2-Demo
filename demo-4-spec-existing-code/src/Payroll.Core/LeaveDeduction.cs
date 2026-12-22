namespace Payroll.Core;

// About this file: how many leave days payroll deducts for one leave record.
public static class LeaveDeduction
{
    /// <summary>The leave days to deduct for a request, counting both the first and the last day.</summary>
    public static int DaysToDeduct(DateOnly from, DateOnly to)
    {
        if (to < from)
        {
            throw new ArgumentException("The last day is before the first day.", nameof(to));
        }

        return to.DayNumber - from.DayNumber + 1;
    }
}
