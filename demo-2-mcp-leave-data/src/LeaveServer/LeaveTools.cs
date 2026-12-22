using System.ComponentModel;
using System.Globalization;
using ModelContextProtocol.Server;

namespace LeaveServer;

// About this file: tools over the leave data (the "live system").
// - get_leave_balance and list_leave_requests only read, so ReadOnly = true: they just run.
// - apply_leave CHANGES data, so it is not read-only: Copilot shows the call and waits for your Allow.
// - apply_leave also needs the HR system key, which .vscode/mcp.json asks for in a password box and passes
//   in as HR_API_KEY. The key is never written in a file, a prompt or the chat.
// - The rules a person would check (dates, enough leave left) are checked in code, not left to Copilot.
[McpServerToolType]
public sealed class LeaveTools(LeaveData data)
{
    [McpServerTool(Name = "get_leave_balance", ReadOnly = true)]
    [Description("Returns an employee's name and the annual and sick leave days they have left.")]
    public string GetLeaveBalance([Description("Employee id, for example E-102.")] string employeeId)
    {
        var e = data.FindEmployee(employeeId);
        return e is null
            ? $"No employee {employeeId}."
            : $"{e.Name} ({e.Id}): {e.AnnualLeft} days of annual leave and {e.SickLeft} days of sick leave left.";
    }

    [McpServerTool(Name = "list_leave_requests", ReadOnly = true)]
    [Description("Lists the leave requests an employee has made.")]
    public string ListLeaveRequests([Description("Employee id, for example E-102.")] string employeeId)
    {
        var requests = data.RequestsFor(employeeId);
        return requests.Count == 0
            ? $"{employeeId} has no leave requests."
            : string.Join(Environment.NewLine, requests.Select(r => $"{r.Id}: {Show(r.From)} to {Show(r.To)}, {r.Days} working days ({r.Reason})"));
    }

    [McpServerTool(Name = "apply_leave")]
    [Description("Books annual leave for an employee and takes the working days off their balance. This changes data.")]
    public string ApplyLeave(
        [Description("Employee id, for example E-102.")] string employeeId,
        [Description("First day of leave, as yyyy-MM-dd.")] string from,
        [Description("Last day of leave, as yyyy-MM-dd.")] string to,
        [Description("A short reason, for example 'family trip'. No health or personal details.")] string reason)
    {
        if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("HR_API_KEY")))
        {
            return "No HR system key. Restart the leave server from .vscode/mcp.json and enter a key when asked.";
        }

        var employee = data.FindEmployee(employeeId);
        if (employee is null)
        {
            return $"No employee {employeeId}.";
        }

        if (!TryDate(from, out var first) || !TryDate(to, out var last))
        {
            return "Dates must be written as yyyy-MM-dd, for example 2027-01-11.";
        }

        if (last < first)
        {
            return "The last day is before the first day.";
        }

        var days = WorkingDays.Between(first, last);
        if (days == 0)
        {
            return "Those dates have no working days, so there is nothing to book.";
        }

        if (days > employee.AnnualLeft)
        {
            return $"Not enough annual leave: {employee.Name} ({employee.Id}) has {employee.AnnualLeft} days left and this request needs {days}.";
        }

        var request = data.Add(employee.Id, first, last, days, reason.Trim());
        return $"Request {request.Id} booked for {employee.Name} ({employee.Id}): {Show(first)} to {Show(last)}, {days} working days. Annual leave left: {employee.AnnualLeft - days}.";
    }

    private static bool TryDate(string text, out DateOnly date) =>
        DateOnly.TryParseExact(text.Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out date);

    private static string Show(DateOnly date) => date.ToString("ddd d MMM yyyy", CultureInfo.InvariantCulture);
}
