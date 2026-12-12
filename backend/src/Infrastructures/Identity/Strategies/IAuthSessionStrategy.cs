using Handcraft.Api.SharedKernel.Abstractions;

namespace Handcraft.Api.Infrastructures.Identity.Strategies;

public enum AuthSchemeKind
{
    AuthTicket = 0,
    JwtBearer = 1
}

public sealed record AuthSessionResponse
{
    public AuthSchemeKind Scheme { get; init; }
    public string Message { get; init; } = string.Empty;
    public string? AccessToken { get; init; }
    public DateTimeOffset? AccessTokenExpiresAt { get; init; }
    public string? RefreshToken { get; init; }
    public DateTimeOffset? RefreshTokenExpiresAt { get; init; }
}

internal interface IAuthSessionStrategy
{
    AuthSchemeKind Scheme { get; }

    Task<Result<AuthSessionResponse>> SignInAsync(
        ApplicationUser user,
        bool isPersistent,
        CancellationToken cancellationToken);

    Task<Result<AuthSessionResponse>> RefreshAsync(
        string? refreshToken,
        CancellationToken cancellationToken);

    Task<Result> SignOutAsync(
        string? refreshToken,
        CancellationToken cancellationToken);
}

internal interface IAuthSessionStrategyResolver
{
    IAuthSessionStrategy Resolve(AuthSchemeKind scheme);
}
