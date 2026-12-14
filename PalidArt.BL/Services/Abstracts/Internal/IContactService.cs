using PalidArt.BL.DTOs.Contact;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PalidArt.BL.Services.Abstracts.Internal;
public interface IContactService
{
    Task<bool> CreateContactAsync(CreateContactDTO dto, CancellationToken cancellationToken = default);
}