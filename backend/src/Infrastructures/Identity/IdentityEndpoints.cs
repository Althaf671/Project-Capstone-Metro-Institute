using Handcraft.Api.Infrastructures.Identity.Strategies;
using Handcraft.Api.Infrastructures.RateLimiting;
using Handcraft.Api.SharedKernel.Abstractions;
using Handcraft.Api.SharedKernel.Errors;
using Handcraft.Api.SharedKernel.Extensions;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Handcraft.Api.Infrastructures.Identity;

public sealed record AuthLoginRequest(
    string Email,
    string Password,
    AuthSchemeKind Scheme = AuthSchemeKind.JwtBearer,
    bool IsPersistent = false);

public sealed record AuthRefreshRequest(
    string? RefreshToken,
    AuthSchemeKind Scheme = AuthSchemeKind.JwtBearer);

public sealed record AuthLogoutRequest(
    string? RefreshToken,
    AuthSchemeKind Scheme = AuthSchemeKind.JwtBearer);

public sealed record CsrfTokenResponse(
    string HeaderName,
    string Token);

internal static class IdentityEndpoints
{
    public static IEndpointRouteBuilder MapIdentityEndpoints(
        this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints
            .MapGroup("/identity")
            .WithTags("Identity")
            .WithSummary("Endpoint autentikasi")
            .WithDescription("Kumpulan endpoint autentikasi yang mendukung ASP.NET Core Identity Auth Ticket dan JWT Bearer.")
            .RequireCors();

        group.MapPost("/login", LoginAsync)
            .WithName("IdentityLogin")
            .WithSummary("Masuk ke akun")
            .WithDescription("Memverifikasi kredensial pengguna dan menerbitkan sesi sesuai skema yang dipilih (AuthTicket atau JwtBearer).")
            .Produces<AuthSessionResponse>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status423Locked)
            .ProducesProblem(StatusCodes.Status429TooManyRequests)
            .RequireRateLimiting(RateLimitingPolicies.LowRateResource)
            .DisableAntiforgery();

        group.MapPost("/refresh", RefreshAsync)
            .WithName("IdentityRefresh")
            .WithSummary("Perbarui sesi atau token")
            .WithDescription("Memperbarui JWT Access/Refresh Token (token rotation) atau menyegarkan Auth Ticket.")
            .Produces<AuthSessionResponse>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status429TooManyRequests)
            .RequireRateLimiting(RateLimitingPolicies.LowRateResource)
            .DisableAntiforgery();

        group.MapPost("/logout", LogoutAsync)
            .WithName("IdentityLogout")
            .WithSummary("Keluar dari akun")
            .WithDescription("Mencabut Refresh Token (JwtBearer) atau menghapus sesi Auth Ticket.")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .DisableAntiforgery();

        group.MapGet("/csrf-token", GetCsrfToken)
            .WithName("IdentityCsrfToken")
            .WithSummary("Ambil token Anti-Forgery (CSRF)")
            .WithDescription("Mengembalikan token CSRF untuk dikirim oleh SPA melalui header X-CSRF-TOKEN.")
            .Produces<CsrfTokenResponse>(StatusCodes.Status200OK);

        return endpoints;
    }

    private static async Task<IResult> LoginAsync(
        [FromBody] AuthLoginRequest request,
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        IAuthSessionStrategyResolver strategyResolver,
        HttpContext httpContext,
        CancellationToken cancellationToken)
    {
        var user = await userManager.FindByEmailAsync(request.Email);
        if (user is null)
        {
            userManager.PasswordHasher.HashPassword(null!, request.Password);
            return Result.Failure(AuthenticationErrors.InvalidCredentials).ToHttpResult(httpContext);
        }

        var checkRes = await signInManager.CheckPasswordSignInAsync(
            user,
            request.Password,
            lockoutOnFailure: true);

        if (checkRes.IsLockedOut)
            return Result.Failure(AuthenticationErrors.AccountLocked).ToHttpResult(httpContext);

        if (checkRes.RequiresTwoFactor)
            return Result.Failure(AuthenticationErrors.RequiresTwoFactor).ToHttpResult(httpContext);

        if (checkRes.IsNotAllowed)
            return Result.Failure(AuthenticationErrors.UserNotAllowed).ToHttpResult(httpContext);

        if (!checkRes.Succeeded)
            return Result.Failure(AuthenticationErrors.InvalidCredentials).ToHttpResult(httpContext);

        var strategy = strategyResolver.Resolve(request.Scheme);
        var sessionRes = await strategy.SignInAsync(user, request.IsPersistent, cancellationToken);
        return sessionRes.ToHttpResult(httpContext);
    }

    private static async Task<IResult> RefreshAsync(
        [FromBody] AuthRefreshRequest request,
        IAuthSessionStrategyResolver strategyResolver,
        HttpContext httpContext,
        CancellationToken cancellationToken)
    {
        var strategy = strategyResolver.Resolve(request.Scheme);
        var res = await strategy.RefreshAsync(request.RefreshToken, cancellationToken);
        return res.ToHttpResult(httpContext);
    }

    private static async Task<IResult> LogoutAsync(
        [FromBody] AuthLogoutRequest request,
        IAuthSessionStrategyResolver strategyResolver,
        HttpContext httpContext,
        CancellationToken cancellationToken)
    {
        var strategy = strategyResolver.Resolve(request.Scheme);
        var res = await strategy.SignOutAsync(request.RefreshToken, cancellationToken);
        return res.ToHttpResult(httpContext);
    }

    private static IResult GetCsrfToken(
        IAntiforgery antiforgery,
        HttpContext httpContext)
    {
        var tokens = antiforgery.GetAndStoreTokens(httpContext);
        return Results.Ok(new CsrfTokenResponse(
            HeaderName: tokens.HeaderName ?? "X-CSRF-TOKEN",
            Token: tokens.RequestToken ?? string.Empty));
    }
}
