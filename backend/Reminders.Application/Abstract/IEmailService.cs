namespace Reminders.Application.Abstract;

public interface IEmailService
{
    Task SendReminderEmailAsync(
        string to,
        string subject,
        string message,
        CancellationToken cancellationToken = default
    );
}