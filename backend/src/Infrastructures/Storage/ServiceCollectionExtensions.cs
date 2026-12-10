

using Handcraft.Api.Infrastructures.Storage.Handlers;
using Handcraft.Api.Infrastructures.Storage.Services;
using Handcraft.Api.Infrastructures.Storage.Workers;
using Handcraft.Api.SharedKernel.Events;
using Handcraft.Api.SharedKernel.Interfaces;
using CloudinaryDotNet;
using Microsoft.Extensions.Options;
using static Handcraft.Api.Infrastructures.Storage.StorageOptions;

namespace Handcraft.Api.Infrastructures.Storage;

internal static class ServiceCollectionExtensions
{
    public static IServiceCollection AddStorage(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Options binding and validation
        services.AddOptions<StorageOptions>()
            .Bind(configuration.GetSection(StorageOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        // Options unwrapping
        services.AddSingleton(serviceProvider =>
            serviceProvider.GetRequiredService<IOptions<StorageOptions>>().Value);

        // Options mapping
        services.AddSingleton(serviceProvider =>
        {
            CloudinarySettings cloudinary = serviceProvider
                .GetRequiredService<IOptions<StorageOptions>>()
                .Value
                .Cloudinary;

            var account = new Account(
                cloud: cloudinary.CloudName,
                apiKey: cloudinary.ApiKey,
                apiSecret: cloudinary.ApiSecret);

            return new Cloudinary(account);
        });

        services.AddHostedService<FileRetentionWorker>();
        services.AddScoped<IDomainEventHandler<FileMarkedForDeletionEvent>, FileMarkedForDeletionHandler>();
        services.AddScoped<IStorageService, CloudinaryStorageService>();

        return services;
    }
}