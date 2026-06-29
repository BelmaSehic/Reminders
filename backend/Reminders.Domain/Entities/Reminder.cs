namespace Reminders.Domain.Entities;


public class Reminder
{
    public Guid Id { get; private set; } = Guid.NewGuid();

    public string Message { get; private set; } = string.Empty;

    public DateTime SendAt { get; private set; }

    public string? Email { get; private set; }

    public ReminderStatus Status { get; private set; } = ReminderStatus.Scheduled;

    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;

    public DateTime? SentAt { get; private set; }

    private Reminder()
    {
    }

    public Reminder(string message, DateTime sendAt, string? email)
    {
        Message = message;
        SendAt = sendAt;
        Email = email;
        Status = ReminderStatus.Scheduled;
        CreatedAt = DateTime.UtcNow;
    }

    public void MarkAsSent()
    {
        Status = ReminderStatus.Sent;
        SentAt = DateTime.UtcNow;
    }

    public void MarkAsFailed()
    {
        Status = ReminderStatus.Failed;
    }
}