using Handcraft.Api.Infrastructures.Identity;
using Handcraft.Api.Middlewares;
using Handcraft.Api.Modules.Catalog.Endpoints;
using Scalar.AspNetCore;

namespace Handcraft.Api.Extensions;

internal static class ApplicationBuilderExtensions
{
    public static WebApplication UseWebApplication(
        this WebApplication app)
    {
        // Reverse proxy
        app.UseForwardedHeaders();

        // Logging
        app.UseMiddleware<RequestLoggingMiddleware>();

        // Exception handling & HSTS
        if (app.Environment.IsDevelopment())
        {
            app.UseDeveloperExceptionPage();
        }
        else
        {
            app.UseExceptionHandler("/Error");
            app.UseHsts();
        }

        // HTTPS redirection
        app.UseHttpsRedirection();

        // CORS
        app.UseCors(CorsOptions.PolicyName);

        // Rate limiting
        app.UseRateLimiter();

        // Authentication
        app.UseAuthentication();

        // Authorization
        app.UseAuthorization();

        // Antiforgery
        app.UseAntiforgery();

        // Health check
        app.MapHealthChecks("/health");

        return app;
    }

    public static WebApplication MapWebEndpoints(
        this WebApplication app)
    {
        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
            app.MapScalarApiReference();
        }

        // Identity & Business modules
        app.MapIdentityEndpoints();
        app.MapProductCategoryEndpoints();
        app.MapProductItemEndpoints();

        return app;
    }
}
