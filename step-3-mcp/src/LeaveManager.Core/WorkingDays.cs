namespace LeaveManager.Core;

// About this file: counts the working days from one date to another, both included.
// Weekends never count. Public holidays don't count when a list of them is passed in
// (specs/002-public-holidays).
public static class WorkingDays
{
    public static int Count(DateOnly from, DateOnly to, IReadOnlyCollection<DateOnly>? publicHolidays = null)
    {
        if (to < from)
        {
            throw new ArgumentException("The last day is before the first day.", nameof(to));
        }

        var days = 0;
        for (var day = from; day <= to; day = day.AddDays(1))
        {
            if (IsWeekday(day) && (publicHolidays is null || !publicHolidays.Contains(day)))
            {
                days++;
            }
        }

        return days;
    }

    public static bool IsWeekday(DateOnly day) => day.DayOfWeek is not (DayOfWeek.Saturday or DayOfWeek.Sunday);
}
