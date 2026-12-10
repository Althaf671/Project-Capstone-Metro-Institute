

namespace Handcraft.Api.Infrastructures.Identity;

public static class AppRoles
{
    public const string Admin = nameof(Admin);
    public const string Auditor = nameof(Auditor);

    public static readonly string[] AllAdmin =
    [
        Admin,
        Auditor,
    ];
}