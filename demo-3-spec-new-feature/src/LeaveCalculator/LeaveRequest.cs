namespace LeaveCalculator;

// About this file: one leave request and the number of leave days it uses.
public sealed record LeaveRequest(string EmployeeId, DateOnly From, DateOnly To)
{
    /// <summary>The leave days this request uses: working days only, first and last day included.</summary>
    public decimal Days => WorkingDays.Between(From, To);
}
