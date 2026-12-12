namespace Handcraft.Api.Infrastructures.Identity.Tokens;

internal sealed record GeneratedAccessToken(
    string Token,
    DateTimeOffset ExpiresAt);

internal sealed record GeneratedRefreshToken(
    string PlainToken,
    string TokenHash,
    DateTimeOffset ExpiresAt);

internal interface ITokenService
{
    GeneratedAccessToken GenerateAccessToken(
        ApplicationUser user,
        IList<string> roles);

    GeneratedRefreshToken GenerateRefreshToken();

    string HashRefreshToken(string plainToken);
}
