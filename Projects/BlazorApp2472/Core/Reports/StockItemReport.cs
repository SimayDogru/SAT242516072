using System.Globalization;

namespace Reports;

public sealed class StockItemReport(ReportRenderer renderer) : Report<StockItemReportRow>(renderer)
{
    public override string Title => "Seçilen stok kayıtları";
    public override IReadOnlyList<ReportColumn<StockItemReportRow>> Columns { get; } =
    [
        new("Resim", row => row.ImagePath, 56, IsImage: true),
        new("Id", row => row.Id.ToString(CultureInfo.InvariantCulture), 35),
        new("Ürün adı", row => row.Name),
        new("Stok kodu", row => row.Sku),
        new("Mevcut miktar", row => row.Quantity.ToString(CultureInfo.InvariantCulture)),
        new("Sayılan miktar", row => row.CountedQuantity?.ToString(CultureInfo.InvariantCulture) ?? "-"),
        new("Kritik stok sınırı", row => row.MinimumQuantity.ToString(CultureInfo.InvariantCulture)),
        new("Depo rafı", row => row.ShelfName)
    ];
}
