using Handcraft.Api.Infrastructures.Identity.Tokens;
using Handcraft.Api.SharedKernel.Abstractions;
using Handcraft.Api.SharedKernel.Errors;
using Handcraft.Api.SharedKernel.Extensions;
using Handcraft.Api.SharedKernel.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Handcraft.Api.Infrastructures.Identity.Strategies;

internal sealed class JwtBearerSessionStrategy : IAuthSessionStrategy
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ITokenService _tokenService;
    private readonly IApplicationDbContext _dbContext;

    public AuthSchemeKind Scheme => AuthSchemeKind.JwtBearer;

    public JwtBearerSessionStrategy(
        UserManager<ApplicationUser> userManager,
        ITokenService tokenService,
        IApplicationDbContext dbContext)
    {
        _userManager = userManager;
        _tokenService = tokenService;
        _dbContext = dbContext;
    }

    public async Task<Result<AuthSessionResponse>> SignInAsync(
        ApplicationUser user,
        bool isPersistent,
        CancellationToken cancellationToken)
    {
        var roles = await _userManager.GetRolesAsync(user);
        var accessToken = _tokenService.GenerateAccessToken(user, roles);
        var refreshToken = _tokenService.GenerateRefreshToken();

        var refreshTokenEntity = RefreshToken.Create(
            user.Id,
            refreshToken.TokenHash,
            refreshToken.ExpiresAt);

        _dbContext.RefreshTokens.Add(refreshTokenEntity);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<AuthSessionResponse>.Success(new AuthSessionResponse
        {
            Scheme = AuthSchemeKind.JwtBearer,
            Message = $"Selamat datang kembali {user.UserName?.ToProblemTitle() ?? "unknown"}.",
            AccessToken = accessToken.Token,
            AccessTokenExpiresAt = accessToken.ExpiresAt,
            RefreshToken = refreshToken.PlainToken,
            RefreshTokenExpiresAt = refreshToken.ExpiresAt
        });
    }

    public async Task<Result<AuthSessionResponse>> RefreshAsync(
        string? refreshToken,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(refreshToken))
            return Result<AuthSessionResponse>.Failure(AuthenticationErrors.Unauthorized);

        var tokenHash = _tokenService.HashRefreshToken(refreshToken);

        var existingToken = await _dbContext.RefreshTokens
            .FirstOrDefaultAsync(x => x.TokenHash == tokenHash, cancellationToken);

        if (existingToken is null)
            return Result<AuthSessionResponse>.Failure(AuthenticationErrors.Unauthorized);

        if (existingToken.IsRevoked)
        {
            // Deteksi token reuse: revoke semua refresh token aktif milik user ini
            var activeTokens = await _dbContext.RefreshTokens
                .Where(x => x.UserId == existingToken.UserId && x.RevokedAt == null)
                .ToListAsync(cancellationToken);

            foreach (var token in activeTokens)
                token.Revoke();

            await _dbContext.SaveChangesAsync(cancellationToken);
            return Result<AuthSessionResponse>.Failure(AuthenticationErrors.Unauthorized);
        }

        if (existingToken.IsExpired)
            return Result<AuthSessionResponse>.Failure(AuthenticationErrors.Unauthorized);

        var user = await _userManager.FindByIdAsync(existingToken.UserId);
        if (user is null)
            return Result<AuthSessionResponse>.Failure(AuthenticationErrors.UserNotFound);

        var roles = await _userManager.GetRolesAsync(user);
        var newAccessToken = _tokenService.GenerateAccessToken(user, roles);
        var newRefreshToken = _tokenService.GenerateRefreshToken();

        existingToken.Revoke(replacedByTokenHash: newRefreshToken.TokenHash);

        var newRefreshEntity = RefreshToken.Create(
            user.Id,
            newRefreshToken.TokenHash,
            newRefreshToken.ExpiresAt);

        _dbContext.RefreshTokens.Add(newRefreshEntity);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<AuthSessionResponse>.Success(new AuthSessionResponse
        {
            Scheme = AuthSchemeKind.JwtBearer,
            Message = "Token berhasil diperbarui.",
            AccessToken = newAccessToken.Token,
            AccessTokenExpiresAt = newAccessToken.ExpiresAt,
            RefreshToken = newRefreshToken.PlainToken,
            RefreshTokenExpiresAt = newRefreshToken.ExpiresAt
        });
    }

    public async Task<Result> SignOutAsync(
        string? refreshToken,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(refreshToken))
            return Result.Idempotance;

        var tokenHash = _tokenService.HashRefreshToken(refreshToken);

        var existingToken = await _dbContext.RefreshTokens
            .FirstOrDefaultAsync(x => x.TokenHash == tokenHash, cancellationToken);

        if (existingToken is null || existingToken.IsRevoked)
            return Result.Idempotance;

        existingToken.Revoke();
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result.Success;
    }
}
