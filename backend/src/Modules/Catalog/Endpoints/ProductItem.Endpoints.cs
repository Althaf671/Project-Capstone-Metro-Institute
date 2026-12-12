using Handcraft.Api.Infrastructures.RateLimiting;
using Handcraft.Api.Modules.Catalog.Contracts;
using Handcraft.Api.Modules.Catalog.Interfaces;
using Handcraft.Api.SharedKernel.Extensions;
using Microsoft.AspNetCore.Mvc;

namespace Handcraft.Api.Modules.Catalog.Endpoints;

internal static class ProductItemEndpoints
{
    public static IEndpointRouteBuilder MapProductItemEndpoints(
        this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints
            .MapGroup("/product-item")
            .WithTags("Product Items")
            .WithSummary("Endpoint item produk")
            .WithDescription("Kumpulan endpoint untuk mengelola dan mengambil data item produk pada katalog.")
            .RequireCors();

        group.MapGet("/", GetLookupListAsync)
            .WithName("GetProductItemLookupList")
            .WithSummary("Ambil daftar item produk")
            .WithDescription("Mengambil daftar item produk dengan paginasi untuk keperluan lookup atau tampilan katalog.")
            .Produces<ProductItemLookupListResponse>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status429TooManyRequests)
            .ProducesProblem(StatusCodes.Status500InternalServerError)
            .RequireRateLimiting(RateLimitingPolicies.LowRateResource);

        group.MapGet("/category/{categoryId}", GetLookupListByCategoryIdAsync)
            .WithName("GetProductItemLookupListByCategoryId")
            .WithSummary("Ambil daftar item produk berdasarkan kategori")
            .WithDescription("Mengambil daftar item produk dengan paginasi berdasarkan ID kategori produk.")
            .Produces<ProductItemLookupListResponse>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status429TooManyRequests)
            .ProducesProblem(StatusCodes.Status500InternalServerError)
            .RequireRateLimiting(RateLimitingPolicies.LowRateResource);

        group.MapGet("/{id}", GetByIdAsync)
            .WithName("GetProductItemById")
            .WithSummary("Ambil detail item produk berdasarkan ID")
            .WithDescription("Mengambil informasi detail item produk berdasarkan ID unik (ULID).")
            .RequireAuthorization()
            .Produces<ProductItemDetailResponse>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status429TooManyRequests)
            .ProducesProblem(StatusCodes.Status500InternalServerError)
            .RequireRateLimiting(RateLimitingPolicies.LowRateResource);

        group.MapGet("/slug/{slug}", GetBySlugAsync)
            .WithName("GetProductItemBySlug")
            .WithSummary("Ambil detail publik item produk berdasarkan slug")
            .WithDescription("Mengambil informasi detail item produk untuk publik berdasarkan slug URL.")
            .Produces<ProductItemPublicDetailResponse>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status429TooManyRequests)
            .ProducesProblem(StatusCodes.Status500InternalServerError)
            .RequireRateLimiting(RateLimitingPolicies.LowRateResource);

        group.MapPost("/", CreateAsync)
            .WithName("CreateProductItem")
            .WithSummary("Buat item produk baru")
            .WithDescription("Menambahkan item produk baru ke dalam katalog dan mengembalikan ID item yang dibuat.")
            .RequireAuthorization()
            .Produces<string>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status409Conflict)
            .ProducesProblem(StatusCodes.Status429TooManyRequests)
            .ProducesProblem(StatusCodes.Status500InternalServerError)
            .RequireRateLimiting(RateLimitingPolicies.LowRateResource);

        group.MapPut("/{id}", EditByIdAsync)
            .WithName("EditProductItemById")
            .WithSummary("Ubah item produk berdasarkan ID")
            .WithDescription("Memperbarui data item produk yang sudah ada berdasarkan ID.")
            .RequireAuthorization()
            .Produces<string>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict)
            .ProducesProblem(StatusCodes.Status429TooManyRequests)
            .ProducesProblem(StatusCodes.Status500InternalServerError)
            .RequireRateLimiting(RateLimitingPolicies.LowRateResource);

        group.MapDelete("/{id}", DeleteByIdAsync)
            .WithName("DeleteProductItemById")
            .WithSummary("Hapus item produk berdasarkan ID")
            .WithDescription("Menghapus (soft delete) item produk dari katalog berdasarkan ID.")
            .RequireAuthorization()
            .Produces(StatusCodes.Status204NoContent)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status429TooManyRequests)
            .ProducesProblem(StatusCodes.Status500InternalServerError)
            .RequireRateLimiting(RateLimitingPolicies.LowRateResource);

        return endpoints;
    }

    private static async Task<IResult> GetLookupListAsync(
        [FromQuery] int page,
        [FromQuery] int pageSize,
        IProductItemQueryService service,
        HttpContext httpContext,
        CancellationToken cancellationToken)
    {
        var res = await service.GetLookupListAsync(
            page <= 0 ? 1 : page,
            pageSize <= 0 ? 20 : pageSize,
            cancellationToken);

        return res.ToHttpResult(httpContext);
    }

    private static async Task<IResult> GetLookupListByCategoryIdAsync(
        [FromRoute] string categoryId,
        [FromQuery] int page,
        [FromQuery] int pageSize,
        IProductItemQueryService service,
        HttpContext httpContext,
        CancellationToken cancellationToken)
    {
        var res = await service.GetLookupListByCategoryIdAsync(
            categoryId,
            page <= 0 ? 1 : page,
            pageSize <= 0 ? 20 : pageSize,
            cancellationToken);

        return res.ToHttpResult(httpContext);
    }

    private static async Task<IResult> GetByIdAsync(
        [FromRoute] string id,
        IProductItemQueryService service,
        HttpContext httpContext,
        CancellationToken cancellationToken)
    {
        var res = await service.GetByIdAsync(id, cancellationToken);
        return res.ToHttpResult(httpContext);
    }

    private static async Task<IResult> GetBySlugAsync(
        [FromRoute] string slug,
        IProductItemQueryService service,
        HttpContext httpContext,
        CancellationToken cancellationToken)
    {
        var res = await service.GetBySlugAsync(slug, cancellationToken);
        return res.ToHttpResult(httpContext);
    }

    private static async Task<IResult> CreateAsync(
        [FromBody] CreateProductItemRequest request,
        IProductItemCommandService service,
        HttpContext httpContext,
        CancellationToken cancellationToken)
    {
        var res = await service.CreateAsync(request, cancellationToken);
        return res.ToHttpResult(httpContext);
    }

    private static async Task<IResult> EditByIdAsync(
        [FromRoute] string id,
        [FromBody] EditProductItemRequest request,
        IProductItemCommandService service,
        HttpContext httpContext,
        CancellationToken cancellationToken)
    {
        var res = await service.EditByIdAsync(id, request, cancellationToken);
        return res.ToHttpResult(httpContext);
    }

    private static async Task<IResult> DeleteByIdAsync(
        [FromRoute] string id,
        IProductItemCommandService service,
        HttpContext httpContext,
        CancellationToken cancellationToken)
    {
        var res = await service.DeleteByIdAsync(id, cancellationToken);
        return res.ToHttpResult(httpContext);
    }
}
