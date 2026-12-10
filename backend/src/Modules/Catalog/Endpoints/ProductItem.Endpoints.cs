using Handcraft.Api.Modules.Catalog.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Handcraft.Api.Modules.Catalog.Endpoints;

internal static class ProductItemEndpoints
{
    public static IEndpointRouteBuilder MapProductItemEndpoints(
        this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints
            .MapGroup("/product-item")
            .WithDescription("Endpoint untuk fitur yang memerlukan API item produk.")
            .WithTags("ProductItem");

        group.MapGet("/", GetAsync);

        return endpoints;
    }

    private static async Task<IResult> GetAsync(
        [FromQuery] string id,
        IProductItemQueryService service,
        CancellationToken cancellationToken)
    {
        var res = await service.GetByIdAsync(id, cancellationToken);
        return Results.Ok();
    }
}