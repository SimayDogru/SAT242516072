using ApiServices;
using DbProviders;
using Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Controllers;

[Authorize]
[ApiController, Route(ShelfApiDefinition.RoutePath)]
public sealed class ShelvesController(
    IDbProvider<Shelf> provider,
    ShelfApiDefinition definition,
    IHostEnvironment environment)
    : EntityApiController<Shelf, ShelfApiInput, ShelfApiRow>(provider, definition, environment);
