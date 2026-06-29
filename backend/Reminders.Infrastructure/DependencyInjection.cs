using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Reminders.Application.Abstract;
using Reminders.Infrastructure.Database;
using Reminders.Infrastructure.Email;
using Reminders.Infrastructure.Repositories;

namespace Reminders.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' was not found.");

        services.AddDbContext<AppDBContext>(options =>
        {
            options.UseSqlite(connectionString);
        });

        services.AddScoped<IReminderRepo, ReminderRepo>();

        services.Configure<BrevoSettings>(
            configuration.GetSection("Brevo")
        );

        services.AddHttpClient<IEmailService, BrevoEmailService>(client =>
        {
            client.BaseAddress = new Uri("https://api.brevo.com/v3/");
        });

        return services;
    }
}