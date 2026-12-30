using Entities;

namespace ApiServices;

public sealed class ShelfApiDefinition : EntityApiDefinition<Shelf, ShelfApiInput, ShelfApiRow>
{
    public const string RoutePath = "api/shelves";
    public override string Route => RoutePath;
    public override string GetProcedure => "Warehouse.Sp_Get_Shelves";
    public override string SetProcedure => "Warehouse.Sp_Set_Shelves";
    public override string SearchField => nameof(Shelf.Name);
    public override IReadOnlyList<string> Fields { get; } = [nameof(Shelf.Id), nameof(Shelf.Name)];

    public override ShelfApiInput Input(Shelf entity) => new() { Name = entity.Name };

    public override Shelf Entity(ShelfApiInput input) => new() { Name = input.Name };

    public override Shelf EntityFromRow(ShelfApiRow row) => new()
    {
        Id = row.Id,
        Name = row.Name,
        CreatedBy = row.CreatedBy,
        CreatedDateTime = row.CreatedDateTime
    };

    public override ShelfApiRow Row(Shelf entity) => new()
    {
        Id = entity.Id,
        Name = entity.Name,
        CreatedBy = entity.CreatedBy,
        CreatedDateTime = entity.CreatedDateTime
    };
}
