using LeaveManager.Core;

namespace LeaveManager.Tests;

// About this file: tests for what the console app prints (task T4).
public sealed class CommandsTests : IDisposable
{
    private readonly TestData _data = new();

    public void Dispose() => _data.Dispose();

    [Fact]
    public void Days_prints_the_dates_and_the_working_days()
    {
        Assert.Equal("Mon 11 Jan 2027 to Mon 18 Jan 2027: 6 working days", Commands.Days(_data.Service(), "2027-01-11", "2027-01-18"));
    }

    [Fact]
    public void Balances_lists_every_employee()
    {
        var lines = Commands.Balances(_data.Service());

        Assert.Equal(3, lines.Count);
        Assert.StartsWith("E-102 Rahul", lines[1]);
    }
}
