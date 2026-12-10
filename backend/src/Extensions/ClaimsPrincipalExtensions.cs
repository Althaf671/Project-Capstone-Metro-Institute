

using System.Security.Claims;
using Handcraft.Api.Infrastructures.Identity;

namespace Handcraft.Api.Extensions;

internal static class ClaimsPrincipalExtensions
{
    public static bool IsAdmin(this ClaimsPrincipal user) =>
        user.IsInRole(AppRoles.Admin);

    public static bool HasPermissions(
        this ClaimsPrincipal user,
        string permission)
    {
        if (user.IsInRole(AppRoles.Admin))
            return true;

        return user.HasClaim(AppPermissions.ClaimType, permission);
    }
}