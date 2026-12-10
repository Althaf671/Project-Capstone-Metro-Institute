

using System.ComponentModel.DataAnnotations;

namespace Handcraft.Api.Infrastructures.Identity.Options;

internal sealed class AdminAccountCredential
{
    [Required(ErrorMessage = "AdminCredentials:Username wajib diisi.")]
    public string Username { get; init; } = string.Empty;

    [Required(ErrorMessage = "AdminCredentials:Email wajib diisi.")]
    [EmailAddress(ErrorMessage = "AdminCredentials:Email tidak valid.")]
    public string Email { get; init; } = string.Empty;

    [Required(ErrorMessage = "AdminCredentials:Password wajib diisi.")]
    public string Password { get; init; } = string.Empty;

    [Required(ErrorMessage = "AdminCredentials:PhoneNumber wajib diisi.")]
    public string PhoneNumber { get; init; } = string.Empty;
}

internal sealed class AdminCredentialsOptions
{
    public const string SectionName = "AdminCredentials";

    [Required(ErrorMessage = "AdminCredentials:Admin wajib diisi.")]
    public AdminAccountCredential Admin { get; init; } = new();

    [Required(ErrorMessage = "AdminCredentials:Auditor wajib diisi.")]
    public AdminAccountCredential Auditor { get; init; } = new();

    public IReadOnlyDictionary<string, AdminAccountCredential> ByRole =>
        new Dictionary<string, AdminAccountCredential>
        {
            [AppRoles.Admin] = Admin,
            [AppRoles.Auditor] = Auditor,
        };
}
