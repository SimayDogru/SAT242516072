using Entities;

namespace ApiServices;

public sealed class StockItemApiDefinition : EntityApiDefinition<StockItem, StockItemApiInput, StockItemApiRow>
{
    public const string RoutePath = "api/stock-items";
    public override string Route => RoutePath;
    public override string GetProcedure => "Warehouse.Sp_Get_StockItems";
    public override string SetProcedure => "Warehouse.Sp_Set_StockItems";
    public override string SearchField => nameof(StockItem.Name);
    public override IReadOnlyList<string> Fields { get; } =
        [nameof(StockItem.Id), nameof(StockItem.Name), nameof(StockItem.Sku), nameof(StockItem.Quantity), nameof(StockItem.CountedQuantity), nameof(StockItem.MinimumQuantity), nameof(StockItem.CountStatus), nameof(StockItem.ShelfId)];

    public override StockItemApiInput Input(StockItem entity) => new()
    {
        Name = entity.Name,
        Sku = entity.Sku,
        Quantity = entity.Quantity,
        CountedQuantity = entity.CountedQuantity,
        MinimumQuantity = entity.MinimumQuantity,
        CountStatus = entity.CountStatus,
        ShelfId = entity.ShelfId
    };

    public override StockItem Entity(StockItemApiInput input) => new()
    {
        Name = input.Name,
        Sku = input.Sku,
        Quantity = input.Quantity,
        CountedQuantity = input.CountedQuantity,
        MinimumQuantity = input.MinimumQuantity,
        CountStatus = input.CountStatus,
        ShelfId = input.ShelfId
    };

    public override StockItem EntityFromRow(StockItemApiRow row) => new()
    {
        Id = row.Id,
        Name = row.Name,
        Sku = row.Sku,
        Quantity = row.Quantity,
        CountedQuantity = row.CountedQuantity,
        MinimumQuantity = row.MinimumQuantity,
        CountStatus = row.CountStatus,
        ShelfId = row.ShelfId,
        ImagePath = row.ImagePath,
        CreatedBy = row.CreatedBy,
        CreatedDateTime = row.CreatedDateTime
    };

    public override StockItemApiRow Row(StockItem entity) => new()
    {
        Id = entity.Id,
        Name = entity.Name,
        Sku = entity.Sku,
        Quantity = entity.Quantity,
        CountedQuantity = entity.CountedQuantity,
        MinimumQuantity = entity.MinimumQuantity,
        CountStatus = entity.CountStatus,
        ShelfId = entity.ShelfId,
        ImagePath = entity.ImagePath,
        CreatedBy = entity.CreatedBy,
        CreatedDateTime = entity.CreatedDateTime
    };
}
