namespace LeaveManager.Mcp;

// About this file: reads the policy files in the policies folder and finds the passages that best match a question.
// This is retrieval, the "R" in RAG: Copilot gets the right passages, then writes its answer from them.
// - The folder comes from POLICIES_PATH (set in .vscode/mcp.json), or is found by walking up from the app.
// - Search splits each policy at its "## " headings and scores each section by how many of the
//   question's words it contains. Simple on purpose: real systems often use embeddings or a search service.
public sealed record PolicyPassage(string Policy, string Section, string Text, int Score);

public sealed class PolicyStore
{
    private static readonly HashSet<string> Skip = ["the", "and", "for", "how", "what", "with", "can", "our", "does", "many", "much", "use", "you", "are"];

    public PolicyStore() : this(FindFolder()) { }

    public PolicyStore(string folder) => Folder = folder;

    public string Folder { get; }

    public IReadOnlyList<string> Names() =>
        Directory.GetFiles(Folder, "*.md").Select(f => Path.GetFileNameWithoutExtension(f)).Order().ToList();

    /// <summary>The whole policy, or null. Path.GetFileName stops names like "../secrets" leaving the folder.</summary>
    public string? Read(string name)
    {
        var path = Path.Combine(Folder, Path.GetFileName(name.Trim()) + ".md");
        return File.Exists(path) ? File.ReadAllText(path) : null;
    }

    public IReadOnlyList<PolicyPassage> Search(string query, int max = 3)
    {
        var words = query.ToLowerInvariant()
            .Split([' ', ',', '.', '?', '!', ':', ';', '-', '\'', '"'], StringSplitOptions.RemoveEmptyEntries)
            .Where(w => w.Length >= 3 && !Skip.Contains(w))
            .Distinct()
            .ToList();

        return Names()
            .SelectMany(name => Sections(name, Read(name)!))
            .Select(p => p with { Score = words.Sum(w => Count((p.Section + " " + p.Text).ToLowerInvariant(), w)) })
            .Where(p => p.Score > 0)
            .OrderByDescending(p => p.Score)
            .Take(max)
            .ToList();
    }

    private static IEnumerable<PolicyPassage> Sections(string name, string text)
    {
        var title = name;
        var section = "Overview";
        var lines = new List<string>();
        foreach (var line in text.Replace("\r", "").Split('\n'))
        {
            if (line.StartsWith("# ")) { title = line[2..].Trim(); continue; }
            if (line.StartsWith("## "))
            {
                if (lines.Any(l => l.Trim().Length > 0)) yield return new(name, $"{title} > {section}", string.Join('\n', lines).Trim(), 0);
                section = line[3..].Trim();
                lines = [];
                continue;
            }
            lines.Add(line);
        }
        if (lines.Any(l => l.Trim().Length > 0)) yield return new(name, $"{title} > {section}", string.Join('\n', lines).Trim(), 0);
    }

    private static int Count(string text, string word)
    {
        var count = 0;
        for (var i = text.IndexOf(word, StringComparison.Ordinal); i >= 0; i = text.IndexOf(word, i + word.Length, StringComparison.Ordinal)) count++;
        return count;
    }

    private static string FindFolder()
    {
        var fromSettings = Environment.GetEnvironmentVariable("POLICIES_PATH");
        if (!string.IsNullOrWhiteSpace(fromSettings) && Directory.Exists(fromSettings)) return fromSettings;

        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
        {
            var candidate = Path.Combine(dir.FullName, "policies");
            if (Directory.Exists(candidate)) return candidate;
        }

        throw new DirectoryNotFoundException("Can't find the policies folder. Set POLICIES_PATH in .vscode/mcp.json.");
    }
}
