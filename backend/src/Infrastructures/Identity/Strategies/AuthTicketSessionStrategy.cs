using Handcraft.Api.SharedKernel.Abstractions;
using Handcraft.Api.SharedKernel.Errors;
using Handcraft.Api.SharedKernel.Extensions;
using Handcraft.Api.SharedKernel.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace Handcraft.Api.Infrastructures.Identity.Strategies;

internal sealed class AuthTicketSessionStrategy : IAuthSessionStrategy
{
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IUserContext _userContext;

    public AuthSchemeKind Scheme => AuthSchemeKind.AuthTicket;

    public AuthTicketSessionStrategy(
        SignInManager<ApplicationUser> signInManager,
        UserManager<ApplicationUser> userManager,
        IUserContext userContext)
    {
        _signInManager = signInManager;
        _userManager = userManager;
        _userContext = userContext;
    }

    public async Task<Result<AuthSessionResponse>> SignInAsync(
        ApplicationUser user,
        bool isPersistent,
        CancellationToken cancellationToken)
    {
        await _signInManager.SignInAsync(user, isPersistent);

        return Result<AuthSessionResponse>.Success(new AuthSessionResponse
        {
            Scheme = AuthSchemeKind.AuthTicket,
            Message = $"Selamat datang kembali {user.UserName?.ToProblemTitle() ?? "unknown"}."
        });
    }

    public async Task<Result<AuthSessionResponse>> RefreshAsync(
        string? refreshToken,
        CancellationToken cancellationToken)
    {
        var userId = _userContext.UserId;
        if (string.IsNullOrWhiteSpace(userId))
            return Result<AuthSessionResponse>.Failure(AuthenticationErrors.Unauthorized);

        var user = await _userManager.FindByIdAsync(userId);
        if (user is null)
            return Result<AuthSessionResponse>.Failure(AuthenticationErrors.UserNotFound);

        await _signInManager.RefreshSignInAsync(user);

        return Result<AuthSessionResponse>.Success(new AuthSessionResponse
        {
            Scheme = AuthSchemeKind.AuthTicket,
            Message = "Sesi Auth Ticket berhasil diperbarui."
        });
    }

    public async Task<Result> SignOutAsync(
        string? refreshToken,
        CancellationToken cancellationToken)
    {
        await _signInManager.SignOutAsync();
        return Result.Success;
    }
}
