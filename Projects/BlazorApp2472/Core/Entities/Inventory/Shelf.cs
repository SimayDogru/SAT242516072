using System.ComponentModel.DataAnnotations;

namespace Entities;

public class Shelf : BaseEntityCreated, IBaseEntityName
 
{

    // Özellikler
 
    [Required(ErrorMessage = "Raf adı zorunludur.")]
    [StringLength(100, MinimumLength = 1, ErrorMessage = "Raf adı 1-100 karakter olmalıdır.")]
    public string? Name { get; set; }

    // Gezinme Özellikleri
 
    public ICollection<StockItem> StockItems { get; set; } = [];

    public override string ToString() => $"{Id} - {Name}";
 
}
