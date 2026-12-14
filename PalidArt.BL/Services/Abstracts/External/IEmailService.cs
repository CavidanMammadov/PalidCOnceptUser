using PalidArt.BL.Common.Models.MailModels;

namespace PalidArt.BL.Services.Abstracts.External;

public interface IEmailService
{
    Task SendAsync(string recipientEmail, string subject, string htmlBody);
}
