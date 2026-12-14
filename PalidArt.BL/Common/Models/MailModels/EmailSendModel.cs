using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PalidArt.BL.Common.Models.MailModels;

public class EmailSendModel
{
    public string ToEmail { get; set; } = null!;
    public string Subject { get; set; } = null!;

    public string Body { get; set; } = null!;
    public string? PlainTextBody { get; set; }
    public IFormFile? Attachment { get; set; } = null!;
}
