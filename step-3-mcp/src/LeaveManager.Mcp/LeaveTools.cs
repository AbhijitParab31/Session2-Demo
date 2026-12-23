using System.ComponentModel;
using System.Globalization;
using LeaveManager.Core;
using ModelContextProtocol.Server;

namespace LeaveManager.Mcp;

// About this file: the Leave Manager's tools for Copilot. They call LeaveService, the same rules the app uses,
// so public holidays and balances are handled exactly as in steps 1 and 2.
// - get_leave_balance and list_public_holidays only read, so ReadOnly = true: they just run.
// - apply_leave CHANGES data, so it is not read-only: Copilot shows the call and waits for your Allow.
// - apply_leave also needs the HR system key, which .vscode/mcp.json asks for in a password box and passes
//   in as HR_API_KEY. The key is never written in a file, a prompt or the chat.
[McpServerToolType]
public sealed class LeaveTools(LeaveService leave, JsonLeaveStore store)
{
    [McpServerTool(Name = "get_leave_balance", ReadOnly = true)]
    [Description("Returns an employee's name and the annual and sick leave days they have left.")]
    public string GetLeaveBalance([Description("Employee id, for example E-102.")] string employeeId)
    {
        var e = leave.FindEmployee(employeeId);
        return e is null
            ? $"No employee {employeeId}."
            : $"{e.Name} ({e.Id}): {e.AnnualLeft} days of annual leave and {e.SickLeft} days of sick leave left.";
    }

    [McpServerTool(Name = "list_public_holidays", ReadOnly = true)]
    [Description("Lists the public holidays HR has published. They are not deducted from leave.")]
    public string ListPublicHolidays() =>
        string.Join(Environment.NewLine, store.LoadPublicHolidays().Order().Select(LeaveService.Show));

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

        if (!TryDate(from, out var first) || !TryDate(to, out var last))
        {
            return "Dates must be written as yyyy-MM-dd, for example 2027-01-25.";
        }

        return leave.Book(employeeId, first, last, reason).Message;
    }

    private static bool TryDate(string text, out DateOnly date) =>
        DateOnly.TryParseExact(text.Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out date);
}
