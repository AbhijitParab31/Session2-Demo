using System.ComponentModel;
using ModelContextProtocol.Server;

namespace ServiceDesk.Mcp;

// About this file: the runbook tools Copilot can call. All three only read, so ReadOnly = true.
// [McpServerToolType] marks the class; each [McpServerTool] method is one tool; the [Description]
// text is how Copilot decides when to use a tool, so it says what the tool is for.
[McpServerToolType]
public sealed class RunbookTools(RunbookStore store)
{
    [McpServerTool(Name = "list_runbooks", ReadOnly = true)]
    [Description("Lists the service desk's runbooks: how-to guides for common tickets.")]
    public IReadOnlyList<string> ListRunbooks() => store.Names();

    [McpServerTool(Name = "search_runbooks", ReadOnly = true)]
    [Description("Searches the service desk's runbooks and returns the best matching passages, each with its runbook name. Use it before answering how to fix a ticket, and quote the runbook you used.")]
    public IReadOnlyList<RunbookPassage> SearchRunbooks(
        [Description("The problem in a few words, for example 'vpn keeps disconnecting'.")] string query) =>
        store.Search(query);

    [McpServerTool(Name = "get_runbook", ReadOnly = true)]
    [Description("Returns one whole runbook. Use a name from list_runbooks, for example disk-full.")]
    public string GetRunbook([Description("The runbook name, for example disk-full.")] string name) =>
        store.Read(name) ?? $"No runbook called '{name}'. Use list_runbooks to see the names.";
}
