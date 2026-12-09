using System.ComponentModel.DataAnnotations;

namespace Entities;

public class Department : BaseEntityCreated, IBaseEntity, IBaseEntityName
{
    // Skaler özellikler
    public int Id { get; set; }

    [Required(ErrorMessage = "Bölüm adı zorunludur.")]
    [StringLength(100, MinimumLength = 1, ErrorMessage = "Bölüm adı 1-100 karakter olmalıdır.")]
    public string? Name { get; set; }

    // Gezinme özellikleri
    public List<Student> Students { get; set; } = [];


    // Metotlar
    public override string ToString() => $"{Id} - {Name}";

}
