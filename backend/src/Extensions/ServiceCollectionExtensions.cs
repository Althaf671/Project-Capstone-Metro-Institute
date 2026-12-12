using System.Net;
using Handcraft.Api.Infrastructures.Auditing;
using Handcraft.Api.Infrastructures.Documents;
using Handcraft.Api.Infrastructures.Identity;
using Handcraft.Api.Infrastructures.Observability;
using Handcraft.Api.Infrastructures.Outbox;
using Handcraft.Api.Infrastructures.Persistance;
using Handcraft.Api.Infrastructures.RateLimiting;
using Handcraft.Api.Infrastructures.Storage;
using Handcraft.Api.Modules.Catalog;
using Microsoft.AspNetCore.HttpOverrides;

namespace Handcraft.Api.Extensions;

internal static class ServiceCollectionExtensions
{
    public static IServiceCollection AddWebServices(
        this IServiceCollection services,
        IConfiguration configuration,
        IWebHostEnvironment environment)
    {
        // OpenAPI
        services.AddOpenApi();

        // Antiforgery (cross-site ready untuk React di Vercel)
        services.AddAntiforgery(options =>
        {
            options.HeaderName = "X-CSRF-TOKEN";
            options.Cookie.HttpOnly = true;
            options.Cookie.SameSite = environment.IsDevelopment()
                ? SameSiteMode.Lax
                : SameSiteMode.None;
            options.Cookie.Name = environment.IsDevelopment()
                ? "DevAntiForgery"
                : "__AntiForgery";
            options.Cookie.SecurePolicy = environment.IsDevelopment()
                ? CookieSecurePolicy.SameAsRequest
                : CookieSecurePolicy.Always;
        });

        // CORS
        var corsOptions = configuration
            .GetSection(CorsOptions.SectionName)
            .Get<CorsOptions>() ?? new CorsOptions();

        services.AddCors(options =>
        {
            options.AddPolicy(CorsOptions.PolicyName, policy =>
            {
                policy
                    .WithOrigins(corsOptions.AllowedOrigins)
                    .AllowAnyHeader()
                    .AllowAnyMethod()
                    .AllowCredentials();
            });
        });

        // Rate Limiting
        services.AddRateLimiting(configuration);

        // Reverse proxy
        services.Configure<ForwardedHeadersOptions>(options =>
        {
            options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
            options.ForwardLimit = 1;

            options.KnownIPNetworks.Clear();
            options.KnownProxies.Clear();
            options.KnownIPNetworks.Add(new System.Net.IPNetwork(IPAddress.Parse("172.29.0.0"), 16));
        });

        // Health check
        services.AddHealthChecks();

        return services;
    }

    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services,
        IConfiguration configuration,
        IWebHostEnvironment environment)
    {
        services.AddAuditingInfrastructure();
        services.AddPersistance(configuration);
        services.AddIdentityInfrastructure(configuration, environment);
        services.AddOutboxInfrastructure(configuration);
        services.AddStorage(configuration);
        services.AddDocumentService(configuration);
        services.AddObservability(configuration);

        return services;
    }

    public static IServiceCollection AddBusinessModules(
        this IServiceCollection services)
    {
        services.AddModuleCatalog();

        return services;
    }
}
