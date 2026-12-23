using System.Globalization;

namespace LeaveManager.Core;

// About this file: the leave rules. Everything that reads or books leave goes through here,
// so the console app, the tests and (later) the MCP server all follow the same rules.
public sealed class LeaveService(JsonLeaveStore store)
{
    /// <summary>Working days from one date to another, both included. Weekends and public holidays don't count.</summary>
    public int CountDays(DateOnly from, DateOnly to) => WorkingDays.Count(from, to, store.LoadPublicHolidays());

    public Employee? FindEmployee(string id) =>
        store.LoadEmployees().FirstOrDefault(e => e.Id.Equals(id.Trim(), StringComparison.OrdinalIgnoreCase));

    public IReadOnlyList<Employee> Employees() => store.LoadEmployees();

    public IReadOnlyList<LeaveRequest> RequestsFor(string id) =>
        store.LoadRequests().Where(r => r.EmployeeId.Equals(id.Trim(), StringComparison.OrdinalIgnoreCase)).ToList();

    /// <summary>Books annual leave if every rule allows it, and takes the days off the balance.</summary>
    public BookingResult Book(string employeeId, DateOnly from, DateOnly to, string reason)
    {
        var employees = store.LoadEmployees();
        var employee = employees.FirstOrDefault(e => e.Id.Equals(employeeId.Trim(), StringComparison.OrdinalIgnoreCase));
        if (employee is null)
        {
            return new(false, $"No employee {employeeId}.");
        }

        if (to < from)
        {
            return new(false, "The last day is before the first day.");
        }

        var days = CountDays(from, to);
        if (days == 0)
        {
            return new(false, "Those dates have no working days, so there is nothing to book.");
        }

        if (days > employee.AnnualLeft)
        {
            return new(false, $"Not enough annual leave: {employee.Name} ({employee.Id}) has {employee.AnnualLeft} days left and this request needs {days}.");
        }

        var requests = store.LoadRequests();
        var request = new LeaveRequest($"L-{requests.Count + 1:000}", employee.Id, from, to, days, reason.Trim());
        requests.Add(request);
        employee.AnnualLeft -= days;
        store.SaveRequests(requests);
        store.SaveEmployees(employees);

        return new(true, $"Request {request.Id} booked for {employee.Name} ({employee.Id}): {Show(from)} to {Show(to)}, {days} working days. Annual leave left: {employee.AnnualLeft}.", request);
    }

    public static string Show(DateOnly date) => date.ToString("ddd d MMM yyyy", CultureInfo.InvariantCulture);
}
