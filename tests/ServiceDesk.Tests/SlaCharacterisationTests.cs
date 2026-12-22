using ServiceDesk.Api;

namespace ServiceDesk.Tests;

// About this file: characterisation tests. They pinned what the SLA code did before the change;
// in task T2 the first two were changed to the new numbers, as specs/002-sla-rules says.
// The third pins what the spec says must not change.
public sealed class SlaCharacterisationTests
{
    private readonly TicketService _service = new(new FixedTime(new DateTimeOffset(2026, 3, 10, 12, 0, 0, TimeSpan.Zero)));

    [Fact]
    public void Characterisation_breached_tickets_today()
    {
        var breached = _service.GetAll().Where(t => t.SlaBreached).Select(t => t.Id).Order();

        Assert.Equal("T-101, T-104", string.Join(", ", breached));
    }

    [Fact]
    public void Characterisation_summary_today()
    {
        Assert.Equal(new TicketSummary(5, 2), _service.GetSummary());
    }

    [Fact]
    public void Characterisation_sla_hours_for_high_medium_low()
    {
        Assert.Equal(8, TicketService.SlaHours(Priority.High));
        Assert.Equal(24, TicketService.SlaHours(Priority.Medium));
        Assert.Equal(72, TicketService.SlaHours(Priority.Low));
    }
}
