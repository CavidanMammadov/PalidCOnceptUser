using PalidArt.BL.Common.Wrappers;
using PalidArt.BL.DTOs.ContactInfo;

namespace PalidArt.BL.Services.Abstracts.Internal;
public interface IContactInfoService
{
    Task<Response<ContactInfoGetDTO>> GetContactInfoAsync();

}