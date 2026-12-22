namespace ServiceDesk.Api;

// About this file: the tickets, kept in memory, and the service desk's rules.
// - The constructor creates 7 sample tickets, aged from "now", so the demo looks the same any day.
// - The clock comes from the injected TimeProvider; tests pass a fixed one.
// - SlaHours and IsBreached hold the SLA rules.
public sealed class TicketService
{
    private readonly TimeProvider _time;
    private readonly List<Ticket> _tickets;
    private readonly Lock _gate = new();

    public TicketService(TimeProvider time)
    {
        _time = time;
        var now = Now();
        _tickets =
        [
            new("T-101", "VPN drops every hour", Priority.High, TicketStatus.Open, now.AddHours(-10), []),
            new("T-102", "Password reset for a new joiner", Priority.Medium, TicketStatus.InProgress, now.AddHours(-5), []),
            new("T-103", "Printer on floor 3 is offline", Priority.Low, TicketStatus.Open, now.AddHours(-30), []),
            new("T-104", "Payments API returns 500 errors", Priority.Critical, TicketStatus.Open, now.AddHours(-3), []),
            new("T-105", "Build server disk is full", Priority.Critical, TicketStatus.Resolved, now.AddHours(-6), []),
            new("T-106", "Laptop won't charge", Priority.Medium, TicketStatus.Resolved, now.AddHours(-40), []),
            new("T-107", "Calls drop in meetings", Priority.High, TicketStatus.InProgress, now.AddHours(-2), []),
        ];
    }

    public DateTimeOffset Now() => _time.GetUtcNow();

    /// <summary>All tickets, or only those with the given priority.</summary>
    public IReadOnlyList<TicketView> GetAll(Priority? priority = null)
    {
        lock (_gate)
        {
            return _tickets
                .Where(t => priority is null || t.Priority == priority)
                .OrderByDescending(t => t.Priority)
                .ThenBy(t => t.CreatedAt)
                .Select(ToView)
                .ToList();
        }
    }

    public TicketView? GetById(string id)
    {
        lock (_gate)
        {
            var ticket = Find(id);
            return ticket is null ? null : ToView(ticket);
        }
    }

    /// <summary>Adds a comment and returns the ticket, or null when there is no such ticket.</summary>
    public TicketView? AddComment(string id, string author, string text)
    {
        lock (_gate)
        {
            var ticket = Find(id);
            if (ticket is null)
            {
                return null;
            }

            ticket.Comments.Add(new Comment(author, text, Now()));
            return ToView(ticket);
        }
    }

    public TicketSummary GetSummary()
    {
        var all = GetAll();
        return new TicketSummary(all.Count(t => t.Status != nameof(TicketStatus.Resolved)), all.Count(t => t.SlaBreached));
    }

    /// <summary>How many hours a ticket of this priority may stay unresolved.</summary>
    public static int SlaHours(Priority priority) => priority switch
    {
        Priority.Critical => 2,
        Priority.High => 8,
        Priority.Medium => 24,
        _ => 72,
    };

    /// <summary>A ticket breaches its SLA when it is not resolved and is older than its SLA hours.</summary>
    public bool IsBreached(Ticket ticket) =>
        ticket.Status != TicketStatus.Resolved
        && Now() - ticket.CreatedAt > TimeSpan.FromHours(SlaHours(ticket.Priority));

    private Ticket? Find(string id) =>
        _tickets.FirstOrDefault(t => string.Equals(t.Id, id, StringComparison.OrdinalIgnoreCase));

    private TicketView ToView(Ticket t) => new(
        t.Id, t.Title, t.Priority.ToString(), t.Status.ToString(),
        Math.Round((Now() - t.CreatedAt).TotalHours, 1), SlaHours(t.Priority), IsBreached(t), t.Comments.Count);
}
