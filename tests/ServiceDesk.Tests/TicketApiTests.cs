using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using ServiceDesk.Api;

namespace ServiceDesk.Tests;

// About this file: API tests. Each sends a real HTTP request to the API running in memory.
public sealed class TicketApiTests(WebApplicationFactory<Program> factory)
    : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task Get_tickets_returns_the_sample_tickets()
    {
        var tickets = await _client.GetFromJsonAsync<List<TicketView>>("/api/tickets");

        Assert.NotNull(tickets);
        Assert.Contains(tickets, t => t.Id == "T-104");
    }

    [Fact]
    public async Task Get_ticket_by_id_returns_the_ticket()
    {
        var ticket = await _client.GetFromJsonAsync<TicketView>("/api/tickets/T-104");

        Assert.NotNull(ticket);
        Assert.Equal("Critical", ticket.Priority);
    }

    [Fact]
    public async Task Get_unknown_ticket_returns_404()
    {
        var response = await _client.GetAsync("/api/tickets/T-999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
