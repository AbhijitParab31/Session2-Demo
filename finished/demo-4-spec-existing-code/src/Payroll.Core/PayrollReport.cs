using System.Globalization;

namespace Payroll.Core;

// About this file: the monthly leave report that payroll uses. One line per leave record, then a total.
public sealed record LeaveRecord(string EmployeeId, string Name, DateOnly From, DateOnly To);

public static class PayrollReport
{
    public static IReadOnlyList<string> Build(string month, IEnumerable<LeaveRecord> records)
    {
        var lines = new List<string> { $"{month} leave deductions" };
        var total = 0;
        foreach (var r in records)
        {
            var days = LeaveDeduction.DaysToDeduct(r.From, r.To);
            total += days;
            lines.Add($"{r.EmployeeId} {r.Name,-6} {Show(r.From)} to {Show(r.To)}  {days,2} days");
        }

        lines.Add($"{"Total",-49}{total,2} days");
        return lines;
    }

    private static string Show(DateOnly date) => date.ToString("ddd dd MMM yyyy", CultureInfo.InvariantCulture);
}
