namespace LeaveManager.Tests;

// About this file: tests for the booking rules (task T3), one per acceptance criterion in the spec.
public sealed class LeaveServiceTests : IDisposable
{
    private readonly TestData _data = new();

    public void Dispose() => _data.Dispose();

    [Fact]
    public void Booking_saves_the_request_and_lowers_the_balance()
    {
        var service = _data.Service();

        var result = service.Book("E-102", new(2027, 1, 11), new(2027, 1, 15), "family trip");

        Assert.True(result.Booked);
        Assert.Equal("L-001", result.Request!.Id);
        Assert.Equal(7, service.FindEmployee("E-102")!.AnnualLeft);
    }

    [Fact]
    public void Booking_more_than_the_balance_is_refused()
    {
        var service = _data.Service();

        var result = service.Book("E-103", new(2027, 1, 11), new(2027, 1, 15), "holiday");

        Assert.False(result.Booked);
        Assert.StartsWith("Not enough annual leave", result.Message);
        Assert.Equal(3, service.FindEmployee("E-103")!.AnnualLeft);
    }

    [Fact]
    public void Dates_with_no_working_days_are_refused()
    {
        Assert.False(_data.Service().Book("E-101", new(2027, 1, 16), new(2027, 1, 17), "weekend").Booked);
    }

    [Fact]
    public void An_unknown_employee_is_refused()
    {
        Assert.Equal("No employee E-999.", _data.Service().Book("E-999", new(2027, 1, 11), new(2027, 1, 15), "x").Message);
    }
}
