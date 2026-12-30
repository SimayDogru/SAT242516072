using Authorization;
using Entities;

namespace ApiServices;

public sealed class ShelfApiService(
    ApiService api,
    OperationAuthorization authorization,
    ShelfApiDefinition definition)
    : EntityApiService<Shelf, ShelfApiInput, ShelfApiRow>(api, authorization, definition);
