using ServiceDesk.Api;

namespace ServiceDesk.Tests;

// About this file: unit tests for the rules, with a fixed clock.
public sealed class TicketServiceTests
{
    private readonly TicketService _service = new(new FixedTime(new DateTimeOffset(2026, 3, 10, 12, 0, 0, TimeSpan.Zero)));

    [Fact]
    public void Sla_hours_depend_on_priority()
    {
        Assert.Equal(4, TicketService.SlaHours(Priority.Critical));
        Assert.Equal(8, TicketService.SlaHours(Priority.High));
        Assert.Equal(24, TicketService.SlaHours(Priority.Medium));
        Assert.Equal(72, TicketService.SlaHours(Priority.Low));
    }

    [Fact]
    public void Open_ticket_older_than_its_sla_is_breached()
    {
        Assert.True(_service.GetById("T-101")!.SlaBreached); // High, 10 hours old
    }

    [Fact]
    public void Summary_counts_tickets_that_are_not_resolved()
    {
        Assert.Equal(5, _service.GetSummary().Open);
    }
}
