using System.ComponentModel.DataAnnotations;

namespace ApiServices;

public class StockItemApiInput
{
    [Required, StringLength(100)]
    public string? Name { get; set; }

    [Required, StringLength(50)]
    public string? Sku { get; set; }

    [Range(0, int.MaxValue)]
    public int Quantity { get; set; }

    [Range(0, int.MaxValue)]
    public int? CountedQuantity { get; set; }

    [Range(0, int.MaxValue)]
    public int MinimumQuantity { get; set; }

    [Range(0, 2)]
    public byte CountStatus { get; set; }

    [Required, Range(1, int.MaxValue)]
    public int? ShelfId { get; set; }
}

public sealed class StockItemApiRow : StockItemApiInput
{
    public int Id { get; set; }
    public string? ImagePath { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime CreatedDateTime { get; set; }
}

