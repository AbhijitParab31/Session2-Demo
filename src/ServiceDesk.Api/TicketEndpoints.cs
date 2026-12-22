using Microsoft.AspNetCore.Http.HttpResults;

namespace ServiceDesk.Api;

// About this file: the HTTP layer. Maps each /api/tickets route to a TicketService method.
// Each method returns TypedResults, so the status code and body type are fixed and easy to test.
// Adding a comment changes data, so it needs an API key in the X-Api-Key header.
public static class TicketEndpoints
{
    public static IEndpointRouteBuilder MapTicketEndpoints(this IEndpointRouteBuilder app)
    {
        var tickets = app.MapGroup("/api/tickets").WithTags("Tickets");
        tickets.MapGet("/", GetAll);
        tickets.MapGet("/summary", GetSummary);
        tickets.MapGet("/{id}", GetById);
        tickets.MapPost("/{id}/comments", AddComment);
        return app;
    }

    // priority is optional. Only the names Low, Medium, High and Critical are accepted (any case);
    // numbers such as "2" are rejected, although Enum.TryParse would accept them.
    internal static Results<Ok<IReadOnlyList<TicketView>>, ValidationProblem> GetAll(string? priority, TicketService service)
    {
        if (string.IsNullOrWhiteSpace(priority))
        {
            return TypedResults.Ok(service.GetAll());
        }

        var name = Enum.GetNames<Priority>().FirstOrDefault(n => n.Equals(priority.Trim(), StringComparison.OrdinalIgnoreCase));
        if (name is null)
        {
            return TypedResults.ValidationProblem(new Dictionary<string, string[]>
            {
                ["priority"] = [$"Use one of: {string.Join(", ", Enum.GetNames<Priority>())}."],
            });
        }

        return TypedResults.Ok(service.GetAll(Enum.Parse<Priority>(name)));
    }

    internal static Ok<TicketSummary> GetSummary(TicketService service) => TypedResults.Ok(service.GetSummary());

    internal static Results<Ok<TicketView>, NotFound> GetById(string id, TicketService service) =>
        service.GetById(id) is { } ticket ? TypedResults.Ok(ticket) : TypedResults.NotFound();

    // The key the API expects comes from the SERVICEDESK_API_KEY setting. On a developer PC with no
    // setting, any non-empty key is accepted, so the demo works without storing a key anywhere.
    internal static Results<Created<TicketView>, UnauthorizedHttpResult, ValidationProblem, NotFound> AddComment(
        string id, NewComment input, HttpRequest request, IConfiguration config, TicketService service)
    {
        var sent = request.Headers["X-Api-Key"].ToString();
        var expected = config["SERVICEDESK_API_KEY"];
        if (string.IsNullOrEmpty(sent) || (!string.IsNullOrEmpty(expected) && sent != expected))
        {
            return TypedResults.Unauthorized();
        }

        if (string.IsNullOrWhiteSpace(input.Text))
        {
            return TypedResults.ValidationProblem(new Dictionary<string, string[]> { ["text"] = ["Text is required."] });
        }

        var author = string.IsNullOrWhiteSpace(input.Author) ? "Service desk" : input.Author.Trim();
        return service.AddComment(id, author, input.Text.Trim()) is { } ticket
            ? TypedResults.Created($"/api/tickets/{ticket.Id}", ticket)
            : TypedResults.NotFound();
    }
}
