using System.ComponentModel.DataAnnotations;

namespace PalidArt.Core.Entities.Common;

public class BaseEntity<T> where T : struct
{
    [Key]
    public T Id { get; set; }
}

public class BaseEntity : BaseEntity<Guid>
{

}