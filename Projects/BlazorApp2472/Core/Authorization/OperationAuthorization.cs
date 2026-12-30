using IdentityManagement;
using Microsoft.AspNetCore.Components.Authorization;
using Navigation;

namespace Authorization;

// API, dosya ve kayıt işlemleri aynı güncel rol kontrolünü kullanır.
public sealed class OperationAuthorization(
    AuthenticationStateProvider authentication,
    IHttpContextAccessor httpContextAccessor,
    UserAccessService access)
{
    public async Task RequireAdministratorAsync()
    {
        // Controllers use the request principal. Interactive components fall back to
        // Blazor's authentication state after the initial HTTP request has completed.
        var principal = httpContextAccessor.HttpContext?.User;
        if (principal?.Identity?.IsAuthenticated != true)
            principal = (await authentication.GetAuthenticationStateAsync()).User;

        var roles = await access.GetRolesAsync(principal);
        if (!NavMenuService.IsAdministrator(roles))
            throw new UnauthorizedAccessException("Yönetici yetkisi gerekir.");
    }
}
