using LeaveManager.Core;

namespace LeaveManager.Tests;

// About this file: gives each test its own copy of the data folder, so the real demo data never changes.
public sealed class TestData : IDisposable
{
    public TestData()
    {
        Folder = Path.Combine(Path.GetTempPath(), "leave-tests-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(Folder);
        foreach (var file in Directory.GetFiles(new JsonLeaveStore().Folder, "*.json"))
        {
            File.Copy(file, Path.Combine(Folder, Path.GetFileName(file)));
        }
    }

    public string Folder { get; }

    public LeaveService Service() => new(new JsonLeaveStore(Folder));

    public void Dispose() => Directory.Delete(Folder, recursive: true);
}
