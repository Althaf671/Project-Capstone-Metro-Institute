using Handcraft.Api.Modules.Catalog.Interfaces;
using Handcraft.Api.Modules.Catalog.Services;

namespace Handcraft.Api.Modules.Catalog;

internal static class ServiceCollectionExtension
{
    public static IServiceCollection AddModuleCatalog(
        this IServiceCollection services)
    {
        services.AddScoped<IProductCategoryCommandService, ProductCategoryCommandService>();
        services.AddScoped<IProductCategoryQueryService, ProductCategoryQueryService>();

        services.AddScoped<IProductItemCommandService, ProductItemCommandService>();
        services.AddScoped<IProductItemQueryService, ProductItemQueryService>();

        return services;
    }
}