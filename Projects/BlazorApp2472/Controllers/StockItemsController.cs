using ApiServices;
using DbProviders;
using Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Controllers;

[Authorize]
[ApiController, Route(StockItemApiDefinition.RoutePath)]
public sealed class StockItemsController(
    IDbProvider<StockItem> provider,
    IDbProvider<Shelf> shelves,
    StockItemApiDefinition definition,
    IHostEnvironment environment)
    : EntityApiController<StockItem, StockItemApiInput, StockItemApiRow>(provider, definition, environment)
{
    [HttpGet("shelves")]
    public async Task<ActionResult<ShelfApiRow[]>> Shelves()
    {
        try
        {
            var rows = await DbReader.ReadAllAsync(shelves, "Warehouse.Sp_Get_Shelves");
            return Ok(rows.Select(row => new ShelfApiRow(row.Id, row.Name)).ToArray());
        }
        catch (InvalidOperationException)
        {
            return Problem("Depo rafları okunamadı.");
        }
    }
}
