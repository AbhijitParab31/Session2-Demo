using LeaveCalculator;

namespace LeaveCalculator.Tests;

// About this file: tests for half-day leave, one per acceptance criterion in specs/001-half-day-leave/spec.md.
// Dates are in January 2027: Monday 11 to Friday 15, Saturday 16, Sunday 17, Monday 18.
public sealed class HalfDayTests
{
    [Fact]
    public void Starting_in_the_afternoon_counts_half_the_first_day()
    {
        Assert.Equal(4.5m, new LeaveRequest("E-102", new(2027, 1, 11), new(2027, 1, 15), StartsAfternoon: true).Days);
    }

    [Fact]
    public void Ending_at_lunchtime_counts_half_the_last_day()
    {
        Assert.Equal(4.5m, new LeaveRequest("E-102", new(2027, 1, 11), new(2027, 1, 15), EndsAtLunch: true).Days);
    }

    [Fact]
    public void Half_days_at_both_ends_take_off_one_day()
    {
        Assert.Equal(4m, new LeaveRequest("E-102", new(2027, 1, 11), new(2027, 1, 15), StartsAfternoon: true, EndsAtLunch: true).Days);
    }

    [Fact]
    public void A_morning_only_is_half_a_day()
    {
        Assert.Equal(0.5m, new LeaveRequest("E-102", new(2027, 1, 12), new(2027, 1, 12), EndsAtLunch: true).Days);
    }

    [Fact]
    public void An_afternoon_only_is_half_a_day()
    {
        Assert.Equal(0.5m, new LeaveRequest("E-102", new(2027, 1, 12), new(2027, 1, 12), StartsAfternoon: true).Days);
    }

    [Fact]
    public void Morning_and_afternoon_flags_on_one_day_are_refused()
    {
        var request = new LeaveRequest("E-102", new(2027, 1, 12), new(2027, 1, 12), StartsAfternoon: true, EndsAtLunch: true);

        Assert.Throws<InvalidOperationException>(() => request.Days);
    }

    [Fact]
    public void A_half_day_on_a_weekend_changes_nothing()
    {
        Assert.Equal(1m, new LeaveRequest("E-102", new(2027, 1, 16), new(2027, 1, 18), StartsAfternoon: true).Days);
    }
}
