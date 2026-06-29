using Microsoft.Extensions.Logging;
using Reminders.Application.Abstract;

namespace Reminders.Application.Reminders;

public class ReminderProcessorService
{
    private readonly IReminderRepo _reminderRepo;
    private readonly IEmailService _emailService;
    private readonly ILogger<ReminderProcessorService> _logger;

    public ReminderProcessorService(
        IReminderRepo reminderRepo,
        IEmailService emailService,
        ILogger<ReminderProcessorService> logger)
    {
        _reminderRepo = reminderRepo;
        _emailService = emailService;
        _logger = logger;
    }

    public async Task<int> ProcessDueRemindersAsync(CancellationToken cancellationToken = default)
    {
        var currentTime = DateTime.UtcNow;

        var dueReminders = await _reminderRepo.GetDueScheduledRemindersAsync(
            currentTime,
            cancellationToken);

        var processed = 0;

        foreach (var reminder in dueReminders)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(reminder.Email))
                {
                    await _emailService.SendReminderEmailAsync(
                        reminder.Email,
                        "Reminder notification",
                        reminder.Message,
                        cancellationToken);
                }

                reminder.MarkAsSent();

                // For reminders without an email this log line IS the delivery
                // (the spec's "log the sent reminder to console" option); for emailed
                // reminders it is the delivery confirmation.
                _logger.LogInformation(
                    "Reminder {ReminderId} sent: {Message}",
                    reminder.Id,
                    reminder.Message);
            }
            catch (Exception ex)
            {
                reminder.MarkAsFailed();
                _logger.LogError(
                    ex,
                    "Failed to deliver reminder {ReminderId}: {Message}",
                    reminder.Id,
                    reminder.Message);
            }

            try
            {
                // Persist each reminder's outcome immediately. Committing per item
                // (rather than one batch at the end) means a failure on a later
                // reminder cannot roll back — or trigger re-delivery of — earlier ones.
                await _reminderRepo.SaveChangesAsync(cancellationToken);
                processed++;
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Failed to persist status for reminder {ReminderId}.",
                    reminder.Id);
            }
        }

        return processed;
    }
}
