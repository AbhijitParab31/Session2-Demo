using System.ComponentModel;
using ModelContextProtocol.Server;

namespace LeaveManager.Mcp;

// About this file: the policy tools Copilot can call. All three only read, so ReadOnly = true.
// [McpServerToolType] marks the class; each [McpServerTool] method is one tool. The [Description]
// text is how Copilot decides when to use a tool, so it says what the tool is for.
[McpServerToolType]
public sealed class PolicyTools(PolicyStore store)
{
    [McpServerTool(Name = "list_policies", ReadOnly = true)]
    [Description("Lists the company's HR policies: annual leave, sick leave, working from home, public holidays.")]
    public IReadOnlyList<string> ListPolicies() => store.Names();

    [McpServerTool(Name = "search_policies", ReadOnly = true)]
    [Description("Searches the company's HR policies and returns the best matching passages, each with its policy name. Use it before answering any question about leave or working rules, and name the policy you used.")]
    public IReadOnlyList<PolicyPassage> SearchPolicies(
        [Description("The question in a few words, for example 'carry over annual leave'.")] string query) =>
        store.Search(query);

    [McpServerTool(Name = "get_policy", ReadOnly = true)]
    [Description("Returns one whole policy. Use a name from list_policies, for example sick-leave.")]
    public string GetPolicy([Description("The policy name, for example sick-leave.")] string name) =>
        store.Read(name) ?? $"No policy called '{name}'. Use list_policies to see the names.";
}
