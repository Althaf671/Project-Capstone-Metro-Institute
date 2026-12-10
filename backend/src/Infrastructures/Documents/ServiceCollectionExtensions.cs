

using Microsoft.Extensions.Options;

namespace Handcraft.Api.Infrastructures.Documents;

internal static class ServiceCollectionExtensions
{
    public static IServiceCollection AddDocumentService(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Options binding and validation
        services.AddOptions<DocumentOptions>()
            .Bind(configuration.GetSection(DocumentOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        // Options unwrapping
        services.AddSingleton(serviceProvider =>
            serviceProvider.GetRequiredService<IOptions<DocumentOptions>>().Value);

        return services;
    }
}