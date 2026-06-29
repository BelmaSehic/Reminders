using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Reminders.Domain.Entities;

namespace Reminders.Infrastructure.Database;

public class AppDBContext : DbContext
{
    public AppDBContext(DbContextOptions<AppDBContext> options)
        : base(options)
    {
    }

    public DbSet<Reminder> Reminders => Set<Reminder>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // SQLite stores DateTime as TEXT, and EF Core reads it back with
        // Kind=Unspecified — which serializes without the trailing 'Z'. This
        // converter persists UTC and re-stamps the Kind on read, so the API
        // consistently returns ISO-8601 UTC on both POST and GET.
        var utcConverter = new ValueConverter<DateTime, DateTime>(
            v => v.Kind == DateTimeKind.Local ? v.ToUniversalTime() : DateTime.SpecifyKind(v, DateTimeKind.Utc),
            v => DateTime.SpecifyKind(v, DateTimeKind.Utc));

        modelBuilder.Entity<Reminder>(entity =>
        {
            entity.HasKey(r => r.Id);

            entity.Property(r => r.Message)
                .IsRequired()
                .HasMaxLength(500);

            entity.Property(r => r.Email)
                .HasMaxLength(255);

            entity.Property(r => r.SendAt)
                .IsRequired()
                .HasConversion(utcConverter);

            entity.Property(r => r.Status)
                .IsRequired()
                .HasConversion<string>();

            entity.Property(r => r.CreatedAt)
                .IsRequired()
                .HasConversion(utcConverter);

            entity.Property(r => r.SentAt)
                .HasConversion(utcConverter);
        });
    }
}
