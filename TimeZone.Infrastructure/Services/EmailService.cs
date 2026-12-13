using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using TimeZone.Application.Interfaces.Services;

namespace TimeZone.Infrastructure.Services;

public class EmailService : IEmailService
{
    private readonly IConfiguration _config;
    private readonly IHostEnvironment _env;
    private readonly ILogger<EmailService> _logger;

    public EmailService(IConfiguration config, IHostEnvironment env, ILogger<EmailService> logger)
    {
        _config = config;
        _env = env;
        _logger = logger;
    }

    public async Task SendAsync(string toEmail, string subject, string htmlBody)
    {
        var host = _config["Email:Host"];

        // No SMTP host configured: development mode, save the email to a file
        if (string.IsNullOrWhiteSpace(host))
        {
            await SaveToFileAsync(toEmail, subject, htmlBody);
            return;
        }

        var port = int.TryParse(_config["Email:Port"], out var p) ? p : 587;
        var useSsl = !bool.TryParse(_config["Email:UseSsl"], out var ssl) || ssl;
        var username = _config["Email:Username"];
        var password = _config["Email:Password"];
        var from = _config["Email:From"] ?? username
            ?? throw new InvalidOperationException("Email:From is not configured.");

        using var client = new SmtpClient(host, port) { EnableSsl = useSsl };
        if (!string.IsNullOrWhiteSpace(username))
            client.Credentials = new NetworkCredential(username, password);

        using var message = new MailMessage(from, toEmail, subject, htmlBody) { IsBodyHtml = true };
        await client.SendMailAsync(message);
    }

    private async Task SaveToFileAsync(string toEmail, string subject, string htmlBody)
    {
        var folder = Path.Combine(_env.ContentRootPath, "App_Data", "emails");
        Directory.CreateDirectory(folder);

        var safeName = string.Concat(toEmail.Select(c => Path.GetInvalidFileNameChars().Contains(c) ? '_' : c));
        var path = Path.Combine(folder, $"{DateTime.UtcNow:yyyyMMdd-HHmmss-fff}_{safeName}.html");

        var content = $"<!-- To: {toEmail} | Subject: {subject} -->{Environment.NewLine}{htmlBody}";
        await File.WriteAllTextAsync(path, content);

        _logger.LogInformation("Email to {To} ({Subject}) saved to {Path}", toEmail, subject, path);
    }
}