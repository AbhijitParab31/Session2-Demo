using System.Globalization;

namespace LeaveManager.Core;

// About this file: the text the console app prints. Kept here, not in Program.cs, so it can be tested.
public static class Commands
{
    /// <summary>"days 2027-01-25 2027-01-29": how many leave days those dates use.</summary>
    public static string Days(LeaveService service, string from, string to)
    {
        if (!TryDate(from, out var first) || !TryDate(to, out var last))
        {
            return "Dates must be written as yyyy-MM-dd, for example 2027-01-25.";
        }

        if (last < first)
        {
            return "The last day is before the first day.";
        }

        return $"{LeaveService.Show(first)} to {LeaveService.Show(last)}: {service.CountDays(first, last)} working days";
    }

    /// <summary>"balances": every employee's annual and sick leave left.</summary>
    public static IReadOnlyList<string> Balances(LeaveService service) =>
        service.Employees().Select(e => $"{e.Id} {e.Name,-6} annual {e.AnnualLeft,2}  sick {e.SickLeft,2}").ToList();

    private static bool TryDate(string text, out DateOnly date) =>
        DateOnly.TryParseExact(text.Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out date);
}
