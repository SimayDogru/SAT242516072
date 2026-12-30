using Authorization;
using Entities;
using UnitOfWorks;

namespace FileStorage;

public sealed class StockItemImageService(IUnitOfWork uow, OperationAuthorization authorization)
    : EntityImageService<StockItem>(uow, authorization)
{
    protected override string SaveProcedure => "Warehouse.Sp_Set_StockItem_ImagePath";
    public override string? GetPath(StockItem entity) => entity.ImagePath;
    public override void SetPath(StockItem entity, string? path) => entity.ImagePath = path;
}
