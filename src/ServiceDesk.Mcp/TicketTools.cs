using System.ComponentModel;
using System.Net.Http.Json;
using System.Text.Json;
using ModelContextProtocol.Server;

namespace ServiceDesk.Mcp;

// About this file: tools over the LIVE service desk API (start the API first).
// - list_open_tickets and get_ticket only read, so ReadOnly = true.
// - add_comment CHANGES a ticket, so it is not read-only: Copilot shows the call and waits for your Allow.
// - The API key comes from SERVICEDESK_API_KEY, which .vscode/mcp.json fills from a password prompt,
//   so the key is never written in a file or a prompt.
[McpServerToolType]
public sealed class TicketTools
{
    private static readonly HttpClient Api = new() { BaseAddress = new Uri("http://localhost:5080") };
    private const string NotRunning = "The service desk API is not running. Start it with Terminal > Run Task > Start the API.";

    [McpServerTool(Name = "list_open_tickets", ReadOnly = true)]
    [Description("Lists the tickets that are not resolved, with priority, age in hours and whether the SLA is breached.")]
    public async Task<string> ListOpenTickets()
    {
        try
        {
            var all = await Api.GetFromJsonAsync<List<JsonElement>>("/api/tickets") ?? [];
            var open = all.Where(t => t.GetProperty("status").GetString() != "Resolved");
            return JsonSerializer.Serialize(open);
        }
        catch (HttpRequestException)
        {
            return NotRunning;
        }
    }

    [McpServerTool(Name = "get_ticket", ReadOnly = true)]
    [Description("Returns one ticket by id, for example T-104.")]
    public async Task<string> GetTicket([Description("Ticket id, for example T-104.")] string id)
    {
        try
        {
            var response = await Api.GetAsync($"/api/tickets/{Uri.EscapeDataString(id)}");
            return response.IsSuccessStatusCode ? await response.Content.ReadAsStringAsync() : $"No ticket {id}.";
        }
        catch (HttpRequestException)
        {
            return NotRunning;
        }
    }

    [McpServerTool(Name = "add_comment")]
    [Description("Adds a comment to a ticket, for example the runbook steps to try. This changes the ticket.")]
    public async Task<string> AddComment(
        [Description("Ticket id, for example T-104.")] string id,
        [Description("The comment text. Never include passwords or personal data.")] string text)
    {
        var key = Environment.GetEnvironmentVariable("SERVICEDESK_API_KEY");
        if (string.IsNullOrWhiteSpace(key))
        {
            return "No API key. Restart the servicedesk server from .vscode/mcp.json and enter a key when asked.";
        }

        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Post, $"/api/tickets/{Uri.EscapeDataString(id)}/comments")
            {
                Content = JsonContent.Create(new { text, author = "Copilot via MCP" }),
            };
            request.Headers.Add("X-Api-Key", key);
            var response = await Api.SendAsync(request);
            return response.IsSuccessStatusCode
                ? $"Comment added to {id}."
                : $"The API refused the comment: {(int)response.StatusCode} {response.ReasonPhrase}.";
        }
        catch (HttpRequestException)
        {
            return NotRunning;
        }
    }
}
