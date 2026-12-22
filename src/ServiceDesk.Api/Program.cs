using ServiceDesk.Api;

// About this file: start-up. Registers the real clock and TicketService (one shared instance,
// tickets in memory), then maps the /api/tickets endpoints. Runs on http://localhost:5080.
// Restarting the API resets the tickets to the sample data.
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton<TicketService>();

var app = builder.Build();
app.MapTicketEndpoints();
app.Run();

public partial class Program { }
