using System.Text.Json;

namespace LeaveManager.Core;

// About this file: reads and writes the JSON files in the data folder.
// - employees.json: each employee's leave balance
// - leave-requests.json: the requests booked so far
// The folder comes from LEAVE_DATA_PATH, or is found by walking up from the app to a "data" folder.
public sealed class JsonLeaveStore
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web) { WriteIndented = true };

    public JsonLeaveStore() : this(FindFolder()) { }

    public JsonLeaveStore(string folder) => Folder = folder;

    public string Folder { get; }

    public List<Employee> LoadEmployees() => Load<List<Employee>>("employees.json");

    public List<LeaveRequest> LoadRequests() => Load<List<LeaveRequest>>("leave-requests.json");

    public void SaveEmployees(List<Employee> employees) => Save("employees.json", employees);

    public void SaveRequests(List<LeaveRequest> requests) => Save("leave-requests.json", requests);

    /// <summary>The public holidays HR publishes in public-holidays.json.</summary>
    public IReadOnlyCollection<DateOnly> LoadPublicHolidays() =>
        Load<List<PublicHoliday>>("public-holidays.json").Select(h => h.Date).ToHashSet();

    private T Load<T>(string file) => JsonSerializer.Deserialize<T>(File.ReadAllText(Path.Combine(Folder, file)), Json)!;

    private void Save<T>(string file, T value) =>
        File.WriteAllText(Path.Combine(Folder, file), JsonSerializer.Serialize(value, Json) + Environment.NewLine);

    private static string FindFolder()
    {
        var fromSettings = Environment.GetEnvironmentVariable("LEAVE_DATA_PATH");
        if (!string.IsNullOrWhiteSpace(fromSettings) && Directory.Exists(fromSettings)) return fromSettings;

        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
        {
            var candidate = Path.Combine(dir.FullName, "data");
            if (File.Exists(Path.Combine(candidate, "employees.json"))) return candidate;
        }

        throw new DirectoryNotFoundException("Can't find the data folder. Set LEAVE_DATA_PATH.");
    }
}

public sealed record PublicHoliday(DateOnly Date, string Name);
