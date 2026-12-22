using System.Text.Json;

namespace LeaveServer;

// About this file: the "live system" for this demo: two JSON files in the data folder.
// - employees.json holds each employee's leave balance.
// - leave-requests.json holds the requests made so far.
// In real life this would be the HR system's API; the JSON files keep the demo simple and repeatable
// (Terminal > Run Task > Reset demo data puts them back).
public sealed class Employee
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public int AnnualLeft { get; set; }
    public int SickLeft { get; set; }
}

public sealed record LeaveRequest(string Id, string EmployeeId, DateOnly From, DateOnly To, int Days, string Reason);

public sealed class LeaveData
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web) { WriteIndented = true };
    private readonly object _gate = new();

    public LeaveData() : this(FindFolder()) { }

    public LeaveData(string folder) => Folder = folder;

    public string Folder { get; }

    public Employee? FindEmployee(string id) =>
        Load<List<Employee>>("employees.json").FirstOrDefault(e => e.Id.Equals(id.Trim(), StringComparison.OrdinalIgnoreCase));

    public IReadOnlyList<LeaveRequest> RequestsFor(string id) =>
        Load<List<LeaveRequest>>("leave-requests.json").Where(r => r.EmployeeId.Equals(id.Trim(), StringComparison.OrdinalIgnoreCase)).ToList();

    /// <summary>Saves a new request and takes its days off the employee's annual leave.</summary>
    public LeaveRequest Add(string employeeId, DateOnly from, DateOnly to, int days, string reason)
    {
        lock (_gate)
        {
            var employees = Load<List<Employee>>("employees.json");
            var requests = Load<List<LeaveRequest>>("leave-requests.json");
            var employee = employees.First(e => e.Id.Equals(employeeId.Trim(), StringComparison.OrdinalIgnoreCase));

            var request = new LeaveRequest($"L-{requests.Count + 1:000}", employee.Id, from, to, days, reason);
            requests.Add(request);
            employee.AnnualLeft -= days;

            Save("employees.json", employees);
            Save("leave-requests.json", requests);
            return request;
        }
    }

    private T Load<T>(string file) => JsonSerializer.Deserialize<T>(File.ReadAllText(Path.Combine(Folder, file)), Json)!;

    private void Save<T>(string file, T value) => File.WriteAllText(Path.Combine(Folder, file), JsonSerializer.Serialize(value, Json) + Environment.NewLine);

    private static string FindFolder()
    {
        var fromSettings = Environment.GetEnvironmentVariable("LEAVE_DATA_PATH");
        if (!string.IsNullOrWhiteSpace(fromSettings) && Directory.Exists(fromSettings)) return fromSettings;

        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
        {
            var candidate = Path.Combine(dir.FullName, "data");
            if (File.Exists(Path.Combine(candidate, "employees.json"))) return candidate;
        }

        throw new DirectoryNotFoundException("Can't find the data folder. Set LEAVE_DATA_PATH in .vscode/mcp.json.");
    }
}
