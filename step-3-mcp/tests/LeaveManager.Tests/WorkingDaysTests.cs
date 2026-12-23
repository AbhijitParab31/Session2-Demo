using LeaveManager.Core;

namespace LeaveManager.Tests;

// About this file: tests for counting working days (task T1 of specs/001-leave-manager).
// January 2027: Monday 11 to Friday 15, Saturday 16, Sunday 17, Monday 18.
public sealed class WorkingDaysTests
{
    [Fact]
    public void Monday_to_Friday_is_five_days()
    {
        Assert.Equal(5, WorkingDays.Count(new(2027, 1, 11), new(2027, 1, 15)));
    }

    [Fact]
    public void Weekends_do_not_count()
    {
        Assert.Equal(6, WorkingDays.Count(new(2027, 1, 11), new(2027, 1, 18)));
    }

    [Fact]
    public void A_weekend_alone_has_no_working_days()
    {
        Assert.Equal(0, WorkingDays.Count(new(2027, 1, 16), new(2027, 1, 17)));
    }

    [Fact]
    public void Last_day_before_first_day_is_refused()
    {
        Assert.Throws<ArgumentException>(() => WorkingDays.Count(new(2027, 1, 15), new(2027, 1, 11)));
    }
}
