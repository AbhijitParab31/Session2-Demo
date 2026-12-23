using LeaveManager.Core;

namespace LeaveManager.Tests;

// About this file: tests for reading and saving the JSON files (task T2).
public sealed class JsonLeaveStoreTests : IDisposable
{
    private readonly TestData _data = new();

    public void Dispose() => _data.Dispose();

    [Fact]
    public void Reads_the_three_sample_employees()
    {
        var employees = new JsonLeaveStore(_data.Folder).LoadEmployees();

        Assert.Equal(3, employees.Count);
        Assert.Equal("Rahul", employees.Single(e => e.Id == "E-102").Name);
    }

    [Fact]
    public void Saved_requests_can_be_read_back()
    {
        var store = new JsonLeaveStore(_data.Folder);
        store.SaveRequests([new LeaveRequest("L-001", "E-102", new(2027, 1, 11), new(2027, 1, 15), 5, "test")]);

        Assert.Equal("L-001", store.LoadRequests().Single().Id);
    }
}
