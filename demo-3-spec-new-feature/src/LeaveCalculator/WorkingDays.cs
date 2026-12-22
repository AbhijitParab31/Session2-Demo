namespace LeaveCalculator;

// About this file: counts the working days (Monday to Friday) from one date to another, both included.
public static class WorkingDays
{
    public static int Between(DateOnly from, DateOnly to)
    {
        if (to < from)
        {
            throw new ArgumentException("The last day is before the first day.", nameof(to));
        }

        var days = 0;
        for (var day = from; day <= to; day = day.AddDays(1))
        {
            if (IsWorkingDay(day))
            {
                days++;
            }
        }

        return days;
    }

    public static bool IsWorkingDay(DateOnly day) => day.DayOfWeek is not (DayOfWeek.Saturday or DayOfWeek.Sunday);
}
