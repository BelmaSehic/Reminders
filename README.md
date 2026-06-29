# Reminders

A small app for scheduling reminders. You write a message, pick a date and time, and the system delivers it to email if you provide it, and if not, writes it to console.


## How it's built

Backend structure:

- Reminders.Domain: the Reminder entity and its status (Scheduled - Sent/Failed). 
- Reminders.Application: the use-cases - ReminderService (create/list) and ReminderProcessorService (the logic that delivers due reminders). This layer uses only abstractions (IReminderRepo, IEmailService).
- Reminders.Infrastructure: the implementations - EF Core + SQLite repository, EF migrations, and Brevo email service.
- Reminders.Api: minimal-API endpoints, CORS, and hosted background service.

Frontend structure: 
A single Angular component: a form on the left to schedule a reminder, and a live queue on the right.

## Notes

* **The background worker polls every 10 seconds.**
  ReminderBackgroundService runs for the lifetime of the API (every 10 seconds). On each cycle it asks the processor to handle anything due, then sleeps. 

* **Each reminder is committed on its own.**
  The processor loops through due reminders and saves the outcome, either Sent or Failed. Thatž way a failure on one reminder cannot roll back or accidentally re-send the ones already handled in the same cycle.

* **Email is optional; no email means console delivery.**
  If a reminder has an email address, it is sent through Brevo. If the field is empty, the delivery is the console log.

* **Everything is stored in UTC.**
  The API works in DateTime.UtcNow and the database holds UTC timestamps to keep it accurate.

* **The clock shows Sarajevo (BiH) local time.**
  On the frontend, the live header clock was switched from UTC to Europe/Sarajevo using Intl.DateTimeFormat, so it reflects Bosnia and Herzegovina local time and handles summer/winter time automatically, no matter what timezone the browser machine uses. 

* **The database sets itself up.**
  On startup the API runs db.Database.Migrate(), so it creates reminders.db and applies the structure automatically. 

* **Design language.**
  The UI has a minimal look: one typeface, Manrope, hairline rules instead of heavy cards, and status shown as small colored dots and labels.

## How to run it
### Requirements

.NET 8 SDK
Node.js (with npm) and the Angular CLI

### 1. Get the code

```bash
git clone https://github.com/BelmaSehic/Reminders.git
cd Reminders
```

### 2. Start the backend

```bash
cd backend/Reminders.Api
dotnet run
```

The API starts on http://localhost:5221 (Swagger UI is at /swagger). The SQLite database is created on first run.

To actually send emails, put your Brevo details in `backend/Reminders.Api/appsettings.Development.json` (this file is git-ignored):
>
> ```json
> {
>   "Brevo": {
>     "ApiKey": "your-brevo-api-key",
>     "SenderEmail": "you@example.com",
>     "SenderName": "Reminders"
>   }
> }
> ```
>
> Leave it out and reminders without an email address simply get logged to the console.

### 3. Start the frontend

In a second terminal:

```bash
cd frontend/Reminders.Client
npm install
npm start
```

Open **http://localhost:4200**.

### Notes

- The frontend expects the API at `http://localhost:5221` (set in `src/environments/environment.ts`). If you run the API on a different port, update that value.
- The backend's CORS policy allows `http://localhost:4200`. If you serve the frontend from a different origin, add it in `Program.cs`.
- Keep both terminals running.
