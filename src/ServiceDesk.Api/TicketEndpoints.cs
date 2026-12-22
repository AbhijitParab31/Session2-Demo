using Microsoft.AspNetCore.Http.HttpResults;

namespace ServiceDesk.Api;

// About this file: the HTTP layer. Maps each /api/tickets route to a TicketService method.
// Each method returns TypedResults, so the status code and body type are fixed and easy to test.
public static class TicketEndpoints
{
    public static IEndpointRouteBuilder MapTicketEndpoints(this IEndpointRouteBuilder app)
    {
        var tickets = app.MapGroup("/api/tickets").WithTags("Tickets");
        tickets.MapGet("/", GetAll);
        tickets.MapGet("/summary", GetSummary);
        tickets.MapGet("/{id}", GetById);
        return app;
    }

    internal static Ok<IReadOnlyList<TicketView>> GetAll(TicketService service) => TypedResults.Ok(service.GetAll());

    internal static Ok<TicketSummary> GetSummary(TicketService service) => TypedResults.Ok(service.GetSummary());

    internal static Results<Ok<TicketView>, NotFound> GetById(string id, TicketService service) =>
        service.GetById(id) is { } ticket ? TypedResults.Ok(ticket) : TypedResults.NotFound();
}
