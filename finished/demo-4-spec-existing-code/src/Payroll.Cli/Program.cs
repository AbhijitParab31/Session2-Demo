// About this file: prints the January 2027 leave report for three sample employees (made-up data).
// Run it with Terminal > Run Task > Show the January leave report.
using Payroll.Core;

var january = new[]
{
    new LeaveRecord("E-101", "Asha", new(2027, 1, 4), new(2027, 1, 8)),
    new LeaveRecord("E-102", "Rahul", new(2027, 1, 11), new(2027, 1, 18)),
    new LeaveRecord("E-103", "Meera", new(2027, 1, 22), new(2027, 1, 25)),
};

foreach (var line in PayrollReport.Build("January 2027", january))
{
    Console.WriteLine(line);
}
