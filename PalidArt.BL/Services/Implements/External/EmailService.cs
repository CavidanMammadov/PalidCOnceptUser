using Microsoft.Extensions.Options;
using PalidArt.BL.Services.Abstracts.External;
using PalidArt.Core.Entities.Identity;
using System.Net;
using System.Net.Mail;

namespace PalidArt.BL.Services.Implements.External;

public class EmailService(IOptions<SmtpSettings> smtpOptions) : IEmailService
{
    public async Task SendAsync(string recipientEmail, string subject, string htmlBody)
    {
        var settings = smtpOptions.Value;

        Console.WriteLine($"[SMTP DEBUG] Host='{settings.Host}' Port={settings.Port} User='{settings.UserName}' Pass='{settings.Password}' From='{settings.FromEmail}'");

        if (string.IsNullOrWhiteSpace(settings.Host) ||
            string.IsNullOrWhiteSpace(settings.UserName) ||
            string.IsNullOrWhiteSpace(settings.Password) ||
            string.IsNullOrWhiteSpace(settings.FromEmail))
        {
            throw new InvalidOperationException("SMTP settings are incomplete.");
        }

        using var message = new MailMessage
        {
            From = new MailAddress(settings.FromEmail, settings.FromName),
            Subject = subject,
            Body = htmlBody,
            IsBodyHtml = true
        };
        message.To.Add(recipientEmail);

        using var client = new SmtpClient(settings.Host, settings.Port)
        {
            EnableSsl = settings.EnableSsl,
            UseDefaultCredentials = false,
            Credentials = new NetworkCredential(settings.UserName, settings.Password)
        };

        await client.SendMailAsync(message);
    }


   
}
