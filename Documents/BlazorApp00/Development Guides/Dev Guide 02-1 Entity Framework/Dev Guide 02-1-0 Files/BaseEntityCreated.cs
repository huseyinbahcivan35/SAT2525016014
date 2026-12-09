using System.ComponentModel.DataAnnotations;

namespace Entities;

public abstract class BaseEntityCreated : IBaseEntityCreated
{
    // Özellikler
    [Display(Name = "Oluşturan")]
    public virtual string? CreatedBy { get; set; } = "aaa";

    [Display(Name = "Oluşturulma zamanı")]
    public virtual DateTime CreatedDateTime { get; set; } = DateTime.Now;
}
