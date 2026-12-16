using Microsoft.EntityFrameworkCore;
using PalidArt.BL.Common.Wrappers;
using PalidArt.BL.DTOs.ContactInfo;
using PalidArt.BL.Exceptions.Common;
using PalidArt.BL.Services.Abstracts.Internal;
using PalidArt.Core.Entities;
using PalidArt.DAL.Context;

namespace PalidArt.BL.Services.Implements.Internal;
public class ContactInfoService : IContactInfoService
{
    private readonly PalidArtDbContext _context;
    private readonly DbSet<ContactInfo> _contactInfos;

    public ContactInfoService(PalidArtDbContext context)
    {
        _context = context;
        _contactInfos = _context.Set<ContactInfo>();
    }

    public async Task<Response<ContactInfoGetDTO>> GetContactInfoAsync()
    {
        var contactInfo = await _contactInfos.AsNoTracking().FirstOrDefaultAsync();
        if (contactInfo is null)
            throw new NotFoundException("Əlaqə məlumatları tapılmadı.");

        var contactInfoGetDTO = new ContactInfoGetDTO
        {
            Id = contactInfo.Id,
            Email = contactInfo.Email,
            PhoneNumber = contactInfo.PhoneNumbers,
            Address = contactInfo.Address,
            FacebookLink = contactInfo.FacebookLink,
            InstagramLink = contactInfo.InstagramLink,
            LinkedInLink = contactInfo.LinkedInLink,
            YoutubeLink = contactInfo.YoutubeLink
        };

        return Response<ContactInfoGetDTO>.GetSuccessResponse(contactInfoGetDTO, "Əlaqə məlumatları uğurla əldə edildi.");
    }
}

