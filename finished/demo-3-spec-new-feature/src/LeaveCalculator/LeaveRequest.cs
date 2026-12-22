namespace LeaveCalculator;

// About this file: one leave request and the number of leave days it uses.
// Half days (specs/001-half-day-leave): a request can start in the afternoon of its first day
// and/or end at lunchtime on its last day; each half day takes 0.5 off.
public sealed record LeaveRequest(string EmployeeId, DateOnly From, DateOnly To, bool StartsAfternoon = false, bool EndsAtLunch = false)
{
    /// <summary>The leave days this request uses: working days only, first and last day included, less any half days.</summary>
    public decimal Days
    {
        get
        {
            if (From == To && StartsAfternoon && EndsAtLunch)
            {
                throw new InvalidOperationException("A one-day request can't start in the afternoon and also end at lunchtime.");
            }

            decimal days = WorkingDays.Between(From, To);
            if (StartsAfternoon && WorkingDays.IsWorkingDay(From))
            {
                days -= 0.5m;
            }

            if (EndsAtLunch && WorkingDays.IsWorkingDay(To))
            {
                days -= 0.5m;
            }

            return days;
        }
    }
}
