using Authorization;
using Entities;

namespace ApiServices;

public sealed class StockItemApiService(
    ApiService api,
    OperationAuthorization authorization,
    StockItemApiDefinition definition)
    : EntityApiService<StockItem, StockItemApiInput, StockItemApiRow>(api, authorization, definition)
{
    // Stok kaydı formuna özel depo rafı seçenekleri.
    public async Task<ShelfApiRow[]> GetShelvesAsync()
    {
        await Authorization.RequireAdministratorAsync();
        return await Api.GetAsync<ShelfApiRow[]>(definition.Route + "/shelves");
    }
}
