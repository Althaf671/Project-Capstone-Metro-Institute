

using Microsoft.AspNetCore.Authorization;

namespace Handcraft.Api.Infrastructures.Identity;

internal static class AppPolicies
{
    public const string AdminOnly = nameof(AdminOnly);

    public static void Configure(AuthorizationOptions options)
    {
        options.AddPolicy(AdminOnly, p => p.RequireRole(AppRoles.Admin));
    }
}