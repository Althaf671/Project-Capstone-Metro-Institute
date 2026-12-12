using Handcraft.Api.Infrastructures.RateLimiting;
using Handcraft.Api.Modules.Catalog.Contracts;
using Handcraft.Api.Modules.Catalog.Interfaces;
using Handcraft.Api.SharedKernel.Extensions;
using Microsoft.AspNetCore.Mvc;

namespace Handcraft.Api.Modules.Catalog.Endpoints;

internal static class ProductCategoryEndpoints
{
    public static IEndpointRouteBuilder MapProductCategoryEndpoints(
        this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints
            .MapGroup("/product-category")
            .WithTags("Product Categories")
            .WithSummary("Endpoint kategori produk")
            .WithDescription("Kumpulan endpoint untuk mengelola dan mengambil data kategori produk pada katalog.")
            .RequireCors();

        group.MapGet("/", GetLookupListAsync)
            .WithName("GetProductCategoryLookupList")
            .WithSummary("Ambil daftar kategori produk")
            .WithDescription("Mengambil daftar kategori produk dengan paginasi untuk keperluan lookup atau tampilan katalog.")
            .Produces<ProductCategoryLookupListResponse>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status429TooManyRequests)
            .ProducesProblem(StatusCodes.Status500InternalServerError)
            .RequireRateLimiting(RateLimitingPolicies.LowRateResource);

        group.MapGet("/detail/{id}", GetByIdAsync)
            .WithName("GetProductCategoryById")
            .WithSummary("Ambil detail kategori produk berdasarkan ID")
            .WithDescription("Mengambil informasi detail kategori produk berdasarkan ID unik (ULID).")
            .RequireAuthorization()
            .Produces<ProductCategoryDetailResponse>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status429TooManyRequests)
            .ProducesProblem(StatusCodes.Status500InternalServerError)
            .RequireRateLimiting(RateLimitingPolicies.LowRateResource);

        group.MapGet("/{slug}", GetBySlugAsync)
            .WithName("GetProductCategoryBySlug")
            .WithSummary("Ambil detail publik kategori produk berdasarkan slug")
            .WithDescription("Mengambil informasi detail kategori produk untuk publik berdasarkan slug URL.")
            .Produces<ProductCategoryPublicDetailResponse>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status429TooManyRequests)
            .ProducesProblem(StatusCodes.Status500InternalServerError)
            .RequireRateLimiting(RateLimitingPolicies.LowRateResource);

        group.MapPost("/", CreateAsync)
            .WithName("CreateProductCategory")
            .WithSummary("Buat kategori produk baru")
            .WithDescription("Menambahkan kategori produk baru ke dalam katalog dan mengembalikan ID kategori yang dibuat.")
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
            .WithName("EditProductCategoryById")
            .WithSummary("Ubah kategori produk berdasarkan ID")
            .WithDescription("Memperbarui data kategori produk yang sudah ada berdasarkan ID.")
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
            .WithName("DeleteProductCategoryById")
            .WithSummary("Hapus kategori produk berdasarkan ID")
            .WithDescription("Menghapus (soft delete) kategori produk dari katalog berdasarkan ID.")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status429TooManyRequests)
            .ProducesProblem(StatusCodes.Status500InternalServerError)
            .RequireRateLimiting(RateLimitingPolicies.LowRateResource)
            .RequireAuthorization();

        return endpoints;
    }

    private static async Task<IResult> GetLookupListAsync(
        [FromQuery] int page,
        [FromQuery] int pageSize,
        IProductCategoryQueryService service,
        HttpContext httpContext,
        CancellationToken cancellationToken)
    {
        var res = await service.GetLookupListAsync(
            page <= 0 ? 1 : page,
            pageSize <= 0 ? 20 : pageSize,
            cancellationToken);

        return res.ToHttpResult(httpContext);
    }

    private static async Task<IResult> GetByIdAsync(
        [FromRoute] string id,
        IProductCategoryQueryService service,
        HttpContext httpContext,
        CancellationToken cancellationToken)
    {
        var res = await service.GetByIdAsync(id, cancellationToken);
        return res.ToHttpResult(httpContext);
    }

    private static async Task<IResult> GetBySlugAsync(
        [FromRoute] string slug,
        IProductCategoryQueryService service,
        HttpContext httpContext,
        CancellationToken cancellationToken)
    {
        var res = await service.GetBySlugAsync(slug, cancellationToken);
        return res.ToHttpResult(httpContext);
    }

    private static async Task<IResult> CreateAsync(
        [FromBody] CreateProductCategoryRequest request,
        IProductCategoryCommandService service,
        HttpContext httpContext,
        CancellationToken cancellationToken)
    {
        var res = await service.CreateAsync(request, cancellationToken);
        return res.ToHttpResult(httpContext);
    }

    private static async Task<IResult> EditByIdAsync(
        [FromRoute] string id,
        [FromBody] EditProductCategoryRequest request,
        IProductCategoryCommandService service,
        HttpContext httpContext,
        CancellationToken cancellationToken)
    {
        var res = await service.EditByIdAsync(id, request, cancellationToken);
        return res.ToHttpResult(httpContext);
    }

    private static async Task<IResult> DeleteByIdAsync(
        [FromRoute] string id,
        IProductCategoryCommandService service,
        HttpContext httpContext,
        CancellationToken cancellationToken)
    {
        var res = await service.DeleteByIdAsync(id, cancellationToken);
        return res.ToHttpResult(httpContext);
    }
}
