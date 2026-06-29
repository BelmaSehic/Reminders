using Microsoft.EntityFrameworkCore;
using Reminders.Application.Abstract;
using Reminders.Domain.Entities;
using Reminders.Infrastructure.Database;

namespace Reminders.Infrastructure.Repositories;

public class ReminderRepo : IReminderRepo
{
    private readonly AppDBContext _context;

    public ReminderRepo(AppDBContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Reminder reminder, CancellationToken cancellationToken = default)
    {
        await _context.Reminders.AddAsync(reminder, cancellationToken);
    }

    public async Task<List<Reminder>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Reminders
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<Reminder>> GetDueScheduledRemindersAsync(
        DateTime currentTime,
        CancellationToken cancellationToken = default)
    {
        return await _context.Reminders
            .Where(r => r.Status == ReminderStatus.Scheduled && r.SendAt <= currentTime)
            .OrderBy(r => r.SendAt)
            .ToListAsync(cancellationToken);
    }

    public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}