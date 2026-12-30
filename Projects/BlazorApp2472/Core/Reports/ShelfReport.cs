using System.Globalization;
using Entities;

namespace Reports;

public sealed class ShelfReport(ReportRenderer renderer) : Report<Shelf>(renderer)
{
    public override string Title => "Seçilen depo rafları";
    public override IReadOnlyList<ReportColumn<Shelf>> Columns { get; } =
    [
        new("Id", row => row.Id.ToString(CultureInfo.InvariantCulture), 35),
        new("Depo rafı", row => row.Name)
    ];
}
