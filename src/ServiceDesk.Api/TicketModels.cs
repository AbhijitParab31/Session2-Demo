namespace ServiceDesk.Api;

// About this file: the data shapes. All tickets are made up.
public enum Priority { Low, Medium, High, Critical }

public enum TicketStatus { Open, InProgress, Resolved }

public sealed record Comment(string Author, string Text, DateTimeOffset At);

/// <summary>A ticket as it is stored.</summary>
public sealed record Ticket(string Id, string Title, Priority Priority, TicketStatus Status, DateTimeOffset CreatedAt, List<Comment> Comments);

/// <summary>A ticket as the API returns it, with its age and SLA worked out.</summary>
public sealed record TicketView(
    string Id, string Title, string Priority, string Status,
    double AgeHours, int SlaHours, bool SlaBreached, int CommentCount);

/// <summary>The two numbers at the top of the page.</summary>
public sealed record TicketSummary(int Open, int SlaBreached);

/// <summary>What a caller sends to comment on a ticket. Author is optional.</summary>
public sealed record NewComment(string? Text, string? Author);
