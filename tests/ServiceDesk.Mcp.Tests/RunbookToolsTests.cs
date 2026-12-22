using ServiceDesk.Mcp;

namespace ServiceDesk.Mcp.Tests;

// About this file: tests for the runbook tools, against the real runbooks in docs/runbooks.
public sealed class RunbookToolsTests
{
    private readonly RunbookTools _tools = new(new RunbookStore());

    [Fact]
    public void Lists_every_runbook()
    {
        Assert.Equal(6, _tools.ListRunbooks().Count);
    }

    [Fact]
    public void Search_puts_the_matching_runbook_first()
    {
        Assert.Equal("password-reset", _tools.SearchRunbooks("password reset for a new joiner")[0].Runbook);
        Assert.Equal("disk-full", _tools.SearchRunbooks("build server disk is full")[0].Runbook);
    }

    [Fact]
    public void Search_returns_at_most_three_passages()
    {
        Assert.True(_tools.SearchRunbooks("ticket fix check").Count <= 3);
    }

    [Fact]
    public void Get_runbook_never_leaves_the_runbooks_folder()
    {
        Assert.StartsWith("No runbook", _tools.GetRunbook("../../AGENTS"));
    }
}
