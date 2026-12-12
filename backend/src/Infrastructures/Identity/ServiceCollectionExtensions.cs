using System.Text;
using Handcraft.Api.Infrastructures.Identity.Options;
using Handcraft.Api.Infrastructures.Identity.Strategies;
using Handcraft.Api.Infrastructures.Identity.Tokens;
using Handcraft.Api.Infrastructures.Persistance;
using Handcraft.Api.SharedKernel.Abstractions;
using Handcraft.Api.SharedKernel.Errors;
using Handcraft.Api.SharedKernel.Extensions;
using Handcraft.Api.SharedKernel.Interfaces;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Handcraft.Api.Infrastructures.Identity;

internal static class ServiceCollectionExtensions
{
    private const string SmartAuthScheme = "SmartAuth";

    public static IServiceCollection AddIdentityInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration,
        IWebHostEnvironment environment)
    {
        // Options binding and validation
        services.AddOptions<AdminCredentialsOptions>()
            .Bind(configuration.GetSection(AdminCredentialsOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddOptions<AuthenticationCookieOptions>()
            .Bind(configuration.GetSection(AuthenticationCookieOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddOptions<IdentitySettingsOptions>()
            .Bind(configuration.GetSection(IdentitySettingsOptions.SectionName));

        services.AddOptions<JwtOptions>()
            .Bind(configuration.GetSection(JwtOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        // Options unwrapping
        services.AddSingleton(serviceProvider =>
            serviceProvider.GetRequiredService<IOptions<AdminCredentialsOptions>>().Value);

        services.AddSingleton(serviceProvider =>
            serviceProvider.GetRequiredService<IOptions<JwtOptions>>().Value);

        // ASP.NET Core Identity (mempertahankan Auth Ticket Cookie)
        services.AddIdentity<ApplicationUser, IdentityRole>()
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddDefaultTokenProviders();

        services.AddOptions<IdentityOptions>()
            .Configure<IOptions<IdentitySettingsOptions>>((options, settings) =>
            {
                IdentitySettingsOptions identity = settings.Value;

                options.Lockout.MaxFailedAccessAttempts = identity.Lockout.MaxFailedAccessAttempts;
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(identity.Lockout.DefaultLockoutTimeSpanInMinutes);
                options.Lockout.AllowedForNewUsers = identity.Lockout.AllowedForNewUsers;

                options.Password.RequiredLength = identity.Password.RequiredLength;
                options.Password.RequiredUniqueChars = identity.Password.RequiredUniqueChars;
                options.Password.RequireUppercase = identity.Password.RequireUppercase;
                options.Password.RequireLowercase = identity.Password.RequireLowercase;
                options.Password.RequireNonAlphanumeric = identity.Password.RequireNonAlphanumeric;
                options.Password.RequireDigit = identity.Password.RequireDigit;

                options.User.RequireUniqueEmail = identity.User.RequireUniqueEmail;

                options.SignIn.RequireConfirmedEmail = identity.SignIn.RequireConfirmedEmail;
                options.SignIn.RequireConfirmedPhoneNumber = identity.SignIn.RequireConfirmedPhoneNumber;
            });

        // Policy Scheme + JWT Bearer berdampingan dengan Identity Auth Ticket
        services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = SmartAuthScheme;
            options.DefaultChallengeScheme = SmartAuthScheme;
            options.DefaultScheme = SmartAuthScheme;
        })
        .AddPolicyScheme(SmartAuthScheme, "Smart Auth (JWT Bearer or Identity Auth Ticket)", options =>
        {
            options.ForwardDefaultSelector = context =>
            {
                var authorization = context.Request.Headers.Authorization.ToString();
                if (!string.IsNullOrEmpty(authorization) &&
                    authorization.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
                {
                    return JwtBearerDefaults.AuthenticationScheme;
                }

                return IdentityConstants.ApplicationScheme;
            };
        })
        .AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, _ => { });

        services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
            .Configure<IOptions<JwtOptions>>((options, jwtSettings) =>
            {
                var jwt = jwtSettings.Value;

                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = jwt.Issuer,
                    ValidateAudience = true,
                    ValidAudience = jwt.Audience,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.SecretKey)),
                    ClockSkew = TimeSpan.Zero
                };

                options.Events = new JwtBearerEvents
                {
                    OnChallenge = async context =>
                    {
                        context.HandleResponse();
                        var problem = Result.Failure(AuthenticationErrors.Unauthorized)
                            .ToProblemDetailsObject(context.HttpContext);
                        context.Response.StatusCode = problem.Status ?? StatusCodes.Status401Unauthorized;
                        context.Response.ContentType = "application/problem+json";
                        await context.Response.WriteAsJsonAsync(problem);
                    },
                    OnForbidden = async context =>
                    {
                        var problem = Result.Failure(AuthenticationErrors.Forbidden)
                            .ToProblemDetailsObject(context.HttpContext);
                        context.Response.StatusCode = problem.Status ?? StatusCodes.Status403Forbidden;
                        context.Response.ContentType = "application/problem+json";
                        await context.Response.WriteAsJsonAsync(problem);
                    }
                };
            });

        services.AddOptions<CookieAuthenticationOptions>(IdentityConstants.ApplicationScheme)
            .Configure<IOptions<AuthenticationCookieOptions>>((cookie, settings) =>
            {
                AuthenticationCookieOptions auth = settings.Value;

                cookie.Cookie.Name = auth.Name;
                cookie.Cookie.HttpOnly = true;
                cookie.Cookie.SameSite = environment.IsDevelopment()
                    ? SameSiteMode.Lax
                    : SameSiteMode.None;
                cookie.Cookie.SecurePolicy = environment.IsDevelopment()
                    ? CookieSecurePolicy.SameAsRequest
                    : CookieSecurePolicy.Always;

                cookie.LoginPath = auth.LoginPath;
                cookie.LogoutPath = auth.LogoutPath;
                cookie.AccessDeniedPath = auth.AccessDeniedPath;
                cookie.ExpireTimeSpan = TimeSpan.FromHours(auth.ExpireTimeSpanInHours);
                cookie.SlidingExpiration = auth.SlidingExpiration;

                cookie.Events = new CookieAuthenticationEvents
                {
                    OnRedirectToLogin = async context =>
                    {
                        var problem = Result.Failure(AuthenticationErrors.Unauthorized)
                            .ToProblemDetailsObject(context.HttpContext);
                        context.Response.StatusCode = problem.Status ?? StatusCodes.Status401Unauthorized;
                        context.Response.ContentType = "application/problem+json";
                        await context.Response.WriteAsJsonAsync(problem);
                    },
                    OnRedirectToAccessDenied = async context =>
                    {
                        var problem = Result.Failure(AuthenticationErrors.Forbidden)
                            .ToProblemDetailsObject(context.HttpContext);
                        context.Response.StatusCode = problem.Status ?? StatusCodes.Status403Forbidden;
                        context.Response.ContentType = "application/problem+json";
                        await context.Response.WriteAsJsonAsync(problem);
                    }
                };
            });

        services.AddSingleton<IAuthorizationHandler, PermissionHandler>();
        services.AddSingleton<IAuthorizationPolicyProvider, PermissionPolicyProvider>();
        services.AddAuthorization(AppPolicies.Configure);

        // Token & Auth Session Strategies
        services.AddSingleton<ITokenService, JwtTokenService>();
        services.AddScoped<IAuthSessionStrategy, AuthTicketSessionStrategy>();
        services.AddScoped<IAuthSessionStrategy, JwtBearerSessionStrategy>();
        services.AddScoped<IAuthSessionStrategyResolver, AuthSessionStrategyResolver>();

        services.AddScoped<IdentitySeeder>();
        services.AddScoped<IIdentityService, IdentityService>();
        services.AddScoped<IUserContext, UserContext>();

        return services;
    }
}
