using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using PalidArt.API.Common.Helpers;
using PalidArt.BL.Common.Models.MailModels;
using PalidArt.BL.DTOs.Contact;
using PalidArt.BL.Services.Abstracts.External;
using PalidArt.BL.Services.Abstracts.Internal;
using PalidArt.Core.Entities;
using PalidArt.DAL.Context;

namespace PalidArt.BL.Services.Implements.Internal;
public class ContactService : IContactService
{
    private readonly PalidArtDbContext _context;
    private readonly IEmailService _emailService;
    private readonly ILogger<ContactService> _logger;
    private readonly MailKitConfiguration _mailKitConfiguration;

    public ContactService(
        PalidArtDbContext context,
        IEmailService emailService,
        IConfiguration configuration,
        ILogger<ContactService> logger)
    {
        _logger = logger;
        _context = context;
        _emailService = emailService;
        _mailKitConfiguration = configuration.GetSection("MailKitOptions").Get<MailKitConfiguration>() ?? new();
    }

    public async Task<bool> CreateContactAsync(CreateContactDTO dto, CancellationToken cancellationToken = default)
    {
        var contact = new Contact
        {
            Id = Guid.NewGuid(),
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Email = dto.Email,
            Phone = dto.Phone,
            Message = dto.Message,
            CreatedBy= "New customer"
        };

        await _context.Contacts.AddAsync(contact, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        var fullName = $"{dto.FirstName} {dto.LastName}".Trim();
        var mailBody = EmailBodyMaker.GetContactMailBody(fullName, dto.Email, dto.Phone, dto.Message);

        EmailSendModel contactEmailModel = new()
        {
            ToEmail = _mailKitConfiguration.ReceiverEmail,
            Subject = $"Yeni Əlaqə Mesajı - {fullName}",
            Body = mailBody.BodyHTML,
            PlainTextBody = mailBody.BodyPlainText
        };

        // Mesaj artıq bazadadır (admin paneldə görünür): email xətası müştəriyə xəta kimi qayıtmasın
        try
        {
            await _emailService.SendAsync(contactEmailModel.ToEmail, contactEmailModel.Subject, contactEmailModel.Body);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Əlaqə mesajı email-i göndərilə bilmədi. ContactId: {ContactId}", contact.Id);
        }

        return true;
    }
}