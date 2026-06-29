using System.Net.Http.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Reminders.Application.Abstract;

namespace Reminders.Infrastructure.Email;

public class BrevoEmailService : IEmailService
{
    private readonly HttpClient _httpClient;
    private readonly BrevoSettings _settings;
    private readonly ILogger<BrevoEmailService> _logger;

    public BrevoEmailService(
        HttpClient httpClient,
        IOptions<BrevoSettings> options,
        ILogger<BrevoEmailService> logger)
    {
        _httpClient = httpClient;
        _settings = options.Value;
        _logger = logger;
    }

    public async Task SendReminderEmailAsync(
        string to,
        string subject,
        string message,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(_settings.ApiKey) ||
            string.IsNullOrWhiteSpace(_settings.SenderEmail))
        {
            _logger.LogWarning(
                "Brevo is not configured. Reminder email was logged instead. To: {To}, Subject: {Subject}, Message: {Message}",
                to,
                subject,
                message
            );

            return;
        }

        var payload = new
        {
            sender = new
            {
                email = _settings.SenderEmail,
                name = _settings.SenderName
            },
            to = new[]
            {
                new
                {
                    email = to
                }
            },
            subject,
            htmlContent = $"<p>{System.Net.WebUtility.HtmlEncode(message)}</p>"
        };

        using var request = new HttpRequestMessage(HttpMethod.Post, "smtp/email");
        request.Headers.Add("api-key", _settings.ApiKey);
        request.Content = JsonContent.Create(payload);

        var response = await _httpClient.SendAsync(request, cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            var responseBody = await response.Content.ReadAsStringAsync(cancellationToken);

            throw new InvalidOperationException(
                $"Brevo email sending failed. Status code: {response.StatusCode}. Response: {responseBody}"
            );
        }
    }
}