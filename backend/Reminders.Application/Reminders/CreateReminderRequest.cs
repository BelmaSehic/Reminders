namespace Reminders.Application.Reminders;

public sealed record CreateReminderRequest(
    string Message,
    DateTime SendAt,
    string? Email
);