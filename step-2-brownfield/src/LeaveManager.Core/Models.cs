namespace LeaveManager.Core;

// About this file: the data the Leave Manager keeps. All names and numbers in the data folder are made up.
public sealed class Employee
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public int AnnualLeft { get; set; }
    public int SickLeft { get; set; }
}

/// <summary>A booked leave request. Days is the number of leave days it used.</summary>
public sealed record LeaveRequest(string Id, string EmployeeId, DateOnly From, DateOnly To, int Days, string Reason);

/// <summary>The answer to a booking: either the saved request, or the reason it was refused.</summary>
public sealed record BookingResult(bool Booked, string Message, LeaveRequest? Request = null);
