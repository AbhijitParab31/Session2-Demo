using LeaveServer;

namespace LeaveServer.Tests;

// About this file: tests for the leave tools. Each test copies the data folder to a temporary
// folder first, so the real demo data never changes.
public sealed class LeaveToolsTests : IDisposable
{
    private readonly string _folder = Path.Combine(Path.GetTempPath(), "leave-tests-" + Guid.NewGuid().ToString("N"));
    private readonly LeaveTools _tools;

    public LeaveToolsTests()
    {
        var real = new LeaveData().Folder;
        Directory.CreateDirectory(_folder);
        foreach (var file in Directory.GetFiles(real, "*.json"))
        {
            File.Copy(file, Path.Combine(_folder, Path.GetFileName(file)));
        }

        _tools = new LeaveTools(new LeaveData(_folder));
        Environment.SetEnvironmentVariable("HR_API_KEY", "test-key");
    }

    public void Dispose() => Directory.Delete(_folder, recursive: true);

    [Fact]
    public void Balance_shows_annual_and_sick_leave()
    {
        Assert.Equal("Rahul (E-102): 12 days of annual leave and 6 days of sick leave left.", _tools.GetLeaveBalance("E-102"));
    }

    [Fact]
    public void Booking_takes_working_days_off_the_balance()
    {
        var answer = _tools.ApplyLeave("E-102", "2027-01-11", "2027-01-15", "family trip");

        Assert.Contains("5 working days", answer);
        Assert.Contains("Annual leave left: 7", answer);
        Assert.StartsWith("Rahul (E-102): 7 days", _tools.GetLeaveBalance("E-102"));
    }

    [Fact]
    public void Booking_more_than_the_balance_is_refused()
    {
        var answer = _tools.ApplyLeave("E-103", "2027-01-11", "2027-01-15", "holiday");

        Assert.StartsWith("Not enough annual leave", answer);
        Assert.StartsWith("Meera (E-103): 3 days", _tools.GetLeaveBalance("E-103"));
    }

    [Fact]
    public void Weekends_are_not_counted()
    {
        Assert.Equal(6, WorkingDays.Between(new DateOnly(2027, 1, 11), new DateOnly(2027, 1, 18)));
    }
}
