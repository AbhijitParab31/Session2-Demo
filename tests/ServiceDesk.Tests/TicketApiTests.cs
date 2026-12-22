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

    [Fact]
    public async Task Comment_without_an_api_key_returns_401()
    {
        var response = await _client.PostAsJsonAsync("/api/tickets/T-103/comments", new { text = "Hello" });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Comment_with_a_key_is_added_to_the_ticket()
    {
        var request = new HttpRequestMessage(HttpMethod.Post, "/api/tickets/T-103/comments")
        {
            Content = JsonContent.Create(new { text = "Paper tray refilled." }),
        };
        request.Headers.Add("X-Api-Key", "test-key");

        var response = await _client.SendAsync(request);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var ticket = await response.Content.ReadFromJsonAsync<TicketView>();
        Assert.True(ticket!.CommentCount >= 1);
    }

    [Fact]
    public async Task Filter_by_priority_returns_only_that_priority()
    {
        var tickets = await _client.GetFromJsonAsync<List<TicketView>>("/api/tickets?priority=critical");

        Assert.NotNull(tickets);
        Assert.NotEmpty(tickets);
        Assert.All(tickets, t => Assert.Equal("Critical", t.Priority));
    }

    [Fact]
    public async Task Unknown_priority_returns_400()
    {
        foreach (var value in new[] { "Urgent", "2" })
        {
            var response = await _client.GetAsync($"/api/tickets?priority={value}");

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }
    }
}
