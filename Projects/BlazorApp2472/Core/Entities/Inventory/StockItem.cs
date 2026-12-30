using System.ComponentModel.DataAnnotations;
using Enums;

namespace Entities;

public class StockItem : BaseEntityCreated, IBaseEntityName

{

    // Özellikler

    [Required(ErrorMessage = "Ürün adı zorunludur.")]
    [StringLength(100, MinimumLength = 1, ErrorMessage = "Ürün adı 1-100 karakter olmalıdır.")]
    public string? Name { get; set; }

    [Required(ErrorMessage = "Stok kodu zorunludur.")]
    [StringLength(50, MinimumLength = 1, ErrorMessage = "Stok kodu 1-50 karakter olmalıdır.")]
    public string? Sku { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Miktar sıfır veya daha büyük olmalıdır.")]
    public int Quantity { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Sayım miktarı sıfır veya daha büyük olmalıdır.")]
    public int? CountedQuantity { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Kritik stok miktarı sıfır veya daha büyük olmalıdır.")]
    public int MinimumQuantity { get; set; }

    [Range(0, 2)]
    public byte CountStatus { get; set; }

    [Required(ErrorMessage = "Depo rafı seçimi zorunludur.")]
    public int? ShelfId { get; set; }

    [Display(Name = "Resim"), DataType(DataType.ImageUrl), Editable(false), StringLength(1024)]
    public string? ImagePath { get; set; }

    // Gezinme Özellikleri

    public Shelf? Shelf { get; set; }

}
