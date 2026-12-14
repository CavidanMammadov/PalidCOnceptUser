using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PalidArt.Core.Entities.Common;

public class AuditableEntity : BaseEntity
{
    public string? CreatedBy { get; set; } = null!;
    public DateTime CreatedAt { get; set; }

    public string? LastModifiedBy { get; set; }
    public DateTime? LastModifiedAt { get; set; }

    public string? DeletedBy { get; set; }
    public DateTime? DeletedAt { get; set; }

    public bool IsDeleted { get; set; }
}
