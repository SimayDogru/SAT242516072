namespace Reports;

public sealed class StockItemReportRow
{
    public string? ImagePath { get; set; }
    public int Id { get; set; }
    public string? Name { get; set; }
    public string? Sku { get; set; }
    public int Quantity { get; set; }
    public int? CountedQuantity { get; set; }
    public int MinimumQuantity { get; set; }
    public string? ShelfName { get; set; }
}
