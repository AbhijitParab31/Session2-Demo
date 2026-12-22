using Payroll.Core;

namespace Payroll.Tests;

// About this file: the tests the payroll code has today.
public sealed class LeaveDeductionTests
{
    [Fact]
    public void Monday_to_Friday_is_five_days()
    {
        Assert.Equal(5, LeaveDeduction.DaysToDeduct(new(2027, 1, 4), new(2027, 1, 8)));
    }

    [Fact]
    public void One_day_is_one_day()
    {
        Assert.Equal(1, LeaveDeduction.DaysToDeduct(new(2027, 1, 12), new(2027, 1, 12)));
    }

    [Fact]
    public void Last_day_before_first_day_is_refused()
    {
        Assert.Throws<ArgumentException>(() => LeaveDeduction.DaysToDeduct(new(2027, 1, 8), new(2027, 1, 4)));
    }

    [Fact]
    public void Report_has_a_title_one_line_per_record_and_a_total()
    {
        var lines = PayrollReport.Build("January 2027", [new LeaveRecord("E-101", "Asha", new(2027, 1, 4), new(2027, 1, 8))]);

        Assert.Equal(3, lines.Count);
        Assert.Equal("January 2027 leave deductions", lines[0]);
        Assert.StartsWith("Total", lines[2]);
    }
}
