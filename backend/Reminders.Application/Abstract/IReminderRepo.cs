using Reminders.Domain.Entities;

namespace Reminders.Application.Abstract;

public interface IReminderRepo
{
    Task AddAsync(Reminder reminder, CancellationToken cancellationToken = default);

    Task<List<Reminder>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<List<Reminder>> GetDueScheduledRemindersAsync(DateTime currentTime, CancellationToken cancellationToken = default);

    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}