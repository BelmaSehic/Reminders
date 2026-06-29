using Reminders.Domain.Entities;

namespace Reminders.Application.Reminders;

public sealed record ReminderResponse(
    Guid Id,
    string Message,
    DateTime SendAt,
    string? Email,
    string Status,
    DateTime CreatedAt,
    DateTime? SentAt
)
{
    public static ReminderResponse FromEntity(Reminder reminder)
    {
        return new ReminderResponse(
            reminder.Id,
            reminder.Message,
            reminder.SendAt,
            reminder.Email,
            reminder.Status.ToString(),
            reminder.CreatedAt,
            reminder.SentAt
        );
    }
}