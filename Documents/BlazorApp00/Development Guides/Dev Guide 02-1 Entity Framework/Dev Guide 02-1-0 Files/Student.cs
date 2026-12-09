using System.ComponentModel.DataAnnotations;

namespace Entities;

public class Student : BaseEntityCreated, IBaseEntity, IBaseEntityFirstAndLastName
{
    // Skaler özellikler
    public int Id { get; set; }

    [Required(ErrorMessage = "Öğrenci adı zorunludur.")]
    [StringLength(50, MinimumLength = 1, ErrorMessage = "Öğrenci adı 1-50 karakter olmalıdır.")]
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public byte Gender { get; set; }

    [Required(ErrorMessage = "Bölüm seçimi zorunludur.")]
    public int? DepartmentId { get; set; }

    [Display(Name = "Resim"), DataType(DataType.ImageUrl), Editable(false), StringLength(1024)]
    public string? ImagePath { get; set; }

    // Gezinme özellikleri
    public Department? Department { get; set; }

}
