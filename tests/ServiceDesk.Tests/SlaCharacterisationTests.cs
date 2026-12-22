using ServiceDesk.Api;

namespace ServiceDesk.Tests;

// About this file: characterisation tests. They pin what the SLA code does TODAY, right or wrong,
// so a change shows exactly which behaviour moved. See specs/002-sla-rules.
public sealed class SlaCharacterisationTests
{
    private readonly TicketService _service = new(new FixedTime(new DateTimeOffset(2026, 3, 10, 12, 0, 0, TimeSpan.Zero)));

    [Fact]
    public void Characterisation_breached_tickets_today()
    {
        var breached = _service.GetAll().Where(t => t.SlaBreached).Select(t => t.Id).Order();

        Assert.Equal("T-101, T-105, T-106", string.Join(", ", breached));
    }

    [Fact]
    public void Characterisation_summary_today()
    {
        Assert.Equal(new TicketSummary(5, 3), _service.GetSummary());
    }

    [Fact]
    public void Characterisation_sla_hours_for_high_medium_low()
    {
        Assert.Equal(8, TicketService.SlaHours(Priority.High));
        Assert.Equal(24, TicketService.SlaHours(Priority.Medium));
        Assert.Equal(72, TicketService.SlaHours(Priority.Low));
    }
}
