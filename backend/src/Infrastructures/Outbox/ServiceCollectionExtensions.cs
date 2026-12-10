

using Microsoft.Extensions.Options;

namespace Handcraft.Api.Infrastructures.Outbox;

internal static class ServiceCollectionExtensions
{
    public static IServiceCollection AddOutboxInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Options binding and validation
        services.AddOptions<OutboxOptions>()
            .Bind(configuration.GetSection(OutboxOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        // Options unwrapping
        services.AddSingleton(serviceProvider =>
            serviceProvider.GetRequiredService<IOptions<OutboxOptions>>().Value);

        services.AddHostedService<OutboxProcessorWorker>();
        services.AddHostedService<OutboxRetentionWorker>();

        return services;
    }
}