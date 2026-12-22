using Payroll.Core;

namespace Payroll.Tests;

// About this file: characterisation tests from specs/001-weekends-deducted.
// Task T1 pinned what the code did BEFORE the change: 8, 4 and 2 days, and a January total of 17.
// Task T2 changed them to the numbers the spec asks for, so they failed until task T3 fixed the code.
public sealed class LeaveDeductionCharacterisationTests
{
    [Fact]
    public void Monday_to_next_Monday()
    {
        Assert.Equal(6, LeaveDeduction.DaysToDeduct(new(2027, 1, 11), new(2027, 1, 18)));
    }

    [Fact]
    public void Friday_to_Monday()
    {
        Assert.Equal(2, LeaveDeduction.DaysToDeduct(new(2027, 1, 22), new(2027, 1, 25)));
    }

    [Fact]
    public void Weekend_only()
    {
        Assert.Equal(0, LeaveDeduction.DaysToDeduct(new(2027, 1, 16), new(2027, 1, 17)));
    }

    [Fact]
    public void January_report_total()
    {
        var lines = PayrollReport.Build("January 2027",
        [
            new LeaveRecord("E-101", "Asha", new(2027, 1, 4), new(2027, 1, 8)),
            new LeaveRecord("E-102", "Rahul", new(2027, 1, 11), new(2027, 1, 18)),
            new LeaveRecord("E-103", "Meera", new(2027, 1, 22), new(2027, 1, 25)),
        ]);

        Assert.EndsWith("13 days", lines[^1]);
    }
}
