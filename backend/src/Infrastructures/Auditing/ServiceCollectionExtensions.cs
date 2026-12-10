

using Handcraft.Api.SharedKernel.Interfaces;

namespace Handcraft.Api.Infrastructures.Auditing;

internal static class ServiceCollectionExtensions
{
    public static IServiceCollection AddAuditingInfrastructure(
        this IServiceCollection services)
    {
        services.AddScoped<IAuditLogger, AuditLogger>();
        services.AddScoped<AuditSaveChangesInterceptor>();

        return services;
    }
}