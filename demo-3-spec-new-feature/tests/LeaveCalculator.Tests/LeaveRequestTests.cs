using LeaveCalculator;

namespace LeaveCalculator.Tests;

// About this file: tests for the leave calculator. Dates are in January 2027: Monday 11 to Monday 18.
public sealed class LeaveRequestTests
{
    [Fact]
    public void Monday_to_Friday_is_five_days()
    {
        Assert.Equal(5m, new LeaveRequest("E-102", new(2027, 1, 11), new(2027, 1, 15)).Days);
    }

    [Fact]
    public void Monday_to_next_Monday_is_six_days()
    {
        Assert.Equal(6m, new LeaveRequest("E-102", new(2027, 1, 11), new(2027, 1, 18)).Days);
    }

    [Fact]
    public void A_weekend_uses_no_leave()
    {
        Assert.Equal(0m, new LeaveRequest("E-102", new(2027, 1, 16), new(2027, 1, 17)).Days);
    }

    [Fact]
    public void Last_day_before_first_day_is_refused()
    {
        Assert.Throws<ArgumentException>(() => WorkingDays.Between(new(2027, 1, 15), new(2027, 1, 11)));
    }
}
