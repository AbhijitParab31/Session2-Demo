using LeaveManager.Core;
using LeaveManager.Mcp;

namespace LeaveManager.Mcp.Tests;

// About this file: tests for the MCP tools. Each test copies the data folder first, so the demo data never changes.
public sealed class LeaveToolsTests : IDisposable
{
    private readonly string _folder = Path.Combine(Path.GetTempPath(), "mcp-tests-" + Guid.NewGuid().ToString("N"));
    private readonly LeaveTools _tools;

    public LeaveToolsTests()
    {
        Directory.CreateDirectory(_folder);
        foreach (var file in Directory.GetFiles(new JsonLeaveStore().Folder, "*.json"))
        {
            File.Copy(file, Path.Combine(_folder, Path.GetFileName(file)));
        }

        var store = new JsonLeaveStore(_folder);
        _tools = new LeaveTools(new LeaveService(store), store);
        Environment.SetEnvironmentVariable("HR_API_KEY", "test-key");
    }

    public void Dispose() => Directory.Delete(_folder, recursive: true);

    [Fact]
    public void Policy_search_finds_the_public_holiday_rule()
    {
        var best = new PolicyTools(new PolicyStore()).SearchPolicies("are public holidays deducted from annual leave")[0];

        Assert.Equal("annual-leave", best.Policy);
    }

    [Fact]
    public void Balance_shows_annual_and_sick_leave()
    {
        Assert.Equal("Rahul (E-102): 12 days of annual leave and 6 days of sick leave left.", _tools.GetLeaveBalance("E-102"));
    }

    [Fact]
    public void Booking_uses_the_app_rules_so_26_January_is_not_deducted()
    {
        var answer = _tools.ApplyLeave("E-102", "2027-01-25", "2027-01-29", "family trip");

        Assert.Contains("4 working days", answer);
        Assert.Contains("Annual leave left: 8", answer);
    }

    [Fact]
    public void Booking_more_than_the_balance_is_refused()
    {
        Assert.StartsWith("Not enough annual leave", _tools.ApplyLeave("E-103", "2027-01-25", "2027-01-29", "holiday"));
    }
}
