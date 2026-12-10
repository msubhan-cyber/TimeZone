using System;
using System.Collections.Generic;
using System.Text;

namespace TimeZone.Application.Interfaces.Services
{
    public interface IEmailService
    {
        Task SendAsync(string toEmail, string subject, string htmlBody);
    }
}
