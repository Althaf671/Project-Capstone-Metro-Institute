using System.ComponentModel.DataAnnotations;

namespace Handcraft.Api.Infrastructures.Identity.Options;

internal sealed class JwtOptions
{
    public const string SectionName = "Jwt";

    [Required(ErrorMessage = "Jwt:Issuer wajib diisi.")]
    public string Issuer { get; init; } = "Handcraft.Api";

    [Required(ErrorMessage = "Jwt:Audience wajib diisi.")]
    public string Audience { get; init; } = "Handcraft.Client";

    [Required(ErrorMessage = "Jwt:SecretKey wajib diisi.")]
    [MinLength(32, ErrorMessage = "Jwt:SecretKey minimal 32 karakter.")]
    public string SecretKey { get; init; } = string.Empty;

    [Range(1, 1440, ErrorMessage = "Jwt:AccessTokenExpirationMinutes harus antara 1 sampai 1440 menit.")]
    public int AccessTokenExpirationMinutes { get; init; } = 15;

    [Range(1, 90, ErrorMessage = "Jwt:RefreshTokenExpirationDays harus antara 1 sampai 90 hari.")]
    public int RefreshTokenExpirationDays { get; init; } = 7;

    [Range(1, 30, ErrorMessage = "Jwt:TwoFactorTokenExpirationMinutes harus antara 1 sampai 30 menit.")]
    public int TwoFactorTokenExpirationMinutes { get; init; } = 5;
}
