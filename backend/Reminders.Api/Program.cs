using Microsoft.EntityFrameworkCore;
using Reminders.Application;
using Reminders.Application.Reminders;
using Reminders.Infrastructure;
using Reminders.Infrastructure.Database;
using Reminders.Api.BackgroundServices;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AngularClient", policy =>
    {
        policy
            .WithOrigins("http://localhost:4200")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddHostedService<ReminderBackgroundService>();

var app = builder.Build();

// Apply any pending EF Core migrations on startup so the SQLite database and
// schema are created automatically on a fresh checkout (no manual `dotnet ef` step).
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDBContext>();
    db.Database.Migrate();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AngularClient");

app.MapGet("/", () => Results.Ok("Reminders API is running."));

app.MapPost("/reminders", async (
    CreateReminderRequest request,
    ReminderService reminderService,
    CancellationToken cancellationToken) =>
{
    try
    {
        var reminder = await reminderService.CreateAsync(request, cancellationToken);

        return Results.Created($"/reminders/{reminder.Id}", reminder);
    }
    catch (ArgumentException ex)
    {
        return Results.BadRequest(new
        {
            error = ex.Message
        });
    }
})
.WithName("CreateReminder")
.WithOpenApi();

app.MapGet("/reminders", async (
    ReminderService reminderService,
    CancellationToken cancellationToken) =>
{
    var reminders = await reminderService.GetAllAsync(cancellationToken);

    return Results.Ok(reminders);
})
.WithName("GetReminders")
.WithOpenApi();

app.Run();