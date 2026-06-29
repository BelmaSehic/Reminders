using System.Net.Mail;
using Reminders.Application.Abstract;
using Reminders.Domain.Entities;

namespace Reminders.Application.Reminders;

public class ReminderService
{
    private const int MaxMessageLength = 500;

    private readonly IReminderRepo _reminderRepo;

    public ReminderService(IReminderRepo reminderRepo)
    {
        _reminderRepo = reminderRepo;
    }

    public async Task<ReminderResponse> CreateAsync(
        CreateReminderRequest request,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Message))
        {
            throw new ArgumentException("Message is required.");
        }

        var message = request.Message.Trim();

        if (message.Length > MaxMessageLength)
        {
            throw new ArgumentException($"Message must be {MaxMessageLength} characters or fewer.");
        }

        if (request.SendAt == default)
        {
            throw new ArgumentException("SendAt is required.");
        }

        string? email = null;
        if (!string.IsNullOrWhiteSpace(request.Email))
        {
            email = request.Email.Trim();

            if (!MailAddress.TryCreate(email, out _))
            {
                throw new ArgumentException("Email is not a valid email address.");
            }
        }

        // Normalize to UTC. The API contract is ISO-8601 UTC; a value with an
        // unspecified kind is assumed to already be UTC rather than silently
        // shifted by the server's local offset. A time in the past is allowed and
        // will be delivered on the next processing cycle.
        var sendAtUtc = request.SendAt.Kind switch
        {
            DateTimeKind.Utc => request.SendAt,
            DateTimeKind.Local => request.SendAt.ToUniversalTime(),
            _ => DateTime.SpecifyKind(request.SendAt, DateTimeKind.Utc)
        };

        var reminder = new Reminder(message, sendAtUtc, email);

        await _reminderRepo.AddAsync(reminder, cancellationToken);
        await _reminderRepo.SaveChangesAsync(cancellationToken);

        return ReminderResponse.FromEntity(reminder);
    }

    public async Task<List<ReminderResponse>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        var reminders = await _reminderRepo.GetAllAsync(cancellationToken);

        return reminders
            .Select(ReminderResponse.FromEntity)
            .ToList();
    }
}
