namespace ServiceDesk.Tests;

// About this file: a clock that only moves when a test moves it, so tests about ticket age
// give the same result every day.
public sealed class FixedTime(DateTimeOffset now) : TimeProvider
{
    public DateTimeOffset Now { get; set; } = now;

    public override DateTimeOffset GetUtcNow() => Now;
}
