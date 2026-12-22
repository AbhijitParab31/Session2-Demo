using PolicyServer;

namespace PolicyServer.Tests;

// About this file: tests for the policy tools, against the real files in the policies folder.
public sealed class PolicyToolsTests
{
    private readonly PolicyTools _tools = new(new PolicyStore());

    [Fact]
    public void Lists_all_four_policies()
    {
        Assert.Equal(4, _tools.ListPolicies().Count);
    }

    [Fact]
    public void Search_finds_the_carry_over_rule_in_annual_leave()
    {
        var best = _tools.SearchPolicies("carry over unused annual leave")[0];

        Assert.Equal("annual-leave", best.Policy);
        Assert.Contains("31 March", best.Text);
    }

    [Fact]
    public void Search_returns_at_most_three_passages()
    {
        Assert.True(_tools.SearchPolicies("leave days manager week").Count <= 3);
    }

    [Fact]
    public void Get_policy_never_leaves_the_policies_folder()
    {
        Assert.StartsWith("No policy", _tools.GetPolicy("../../README"));
    }
}
