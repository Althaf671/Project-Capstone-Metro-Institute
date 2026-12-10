

using Handcraft.Api.Infrastructures.Auditing;
using Handcraft.Api.Infrastructures.Outbox;
using Handcraft.Api.Infrastructures.Persistance.Exceptions;
using Handcraft.Api.SharedKernel.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Handcraft.Api.Infrastructures.Persistance;

internal static class ServiceCollectionExtensions
{
    public static IServiceCollection AddPersistance(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Default")
            ?? throw new ArgumentException("Database connection not found.");

        services.AddDbContext<IApplicationDbContext, ApplicationDbContext>((sp, options) =>
            options
                .UseNpgsql(connectionString)
                .AddInterceptors(new PostgresExceptionTranslatorInterceptor())
                .AddInterceptors(new OutboxSaveChangesInterceptor())
                .AddInterceptors(sp.GetRequiredService<AuditSaveChangesInterceptor>()));

        return services;
    }
}