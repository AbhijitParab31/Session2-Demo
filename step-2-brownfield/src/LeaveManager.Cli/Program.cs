// About this file: the Leave Manager console app.
//   dotnet run --project src/LeaveManager.Cli -- days 2027-01-25 2027-01-29
//   dotnet run --project src/LeaveManager.Cli -- balances
// In VS Code: Terminal > Run Task > "Show leave days, 25 to 29 Jan 2027" or "Show balances".
using LeaveManager.Core;

var service = new LeaveService(new JsonLeaveStore());

switch (args.FirstOrDefault())
{
    case "days" when args.Length == 3:
        Console.WriteLine(Commands.Days(service, args[1], args[2]));
        break;
    case "balances":
        foreach (var line in Commands.Balances(service))
        {
            Console.WriteLine(line);
        }
        break;
    default:
        Console.WriteLine("Use: days <from yyyy-MM-dd> <to yyyy-MM-dd>, or balances");
        break;
}
