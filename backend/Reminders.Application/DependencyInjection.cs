using Microsoft.Extensions.DependencyInjection;
using Reminders.Application.Reminders;

namespace Reminders.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<ReminderService>();
        services.AddScoped<ReminderProcessorService>();

        return services;
    }
}