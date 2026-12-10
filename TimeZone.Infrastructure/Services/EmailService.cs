using TimeZone.Application.Interfaces.Services;

namespace TimeZone.Infrastructure.Services;

public class EmailService : IEmailService
{
    public Task SendAsync(string toEmail, string subject, string htmlBody)
        => throw new NotImplementedException();
}