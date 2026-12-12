using Handcraft.Api.Modules.Catalog.Common.Errors;
using Handcraft.Api.Modules.Catalog.Contracts;
using Handcraft.Api.Modules.Catalog.Interfaces;
using Handcraft.Api.SharedKernel.Abstractions;
using Handcraft.Api.SharedKernel.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Handcraft.Api.Modules.Catalog.Services;

internal sealed class ProductItemQueryService : IProductItemQueryService
{
    private readonly IApplicationDbContext _dbContext;

    public ProductItemQueryService(IApplicationDbContext dbContext)
        => _dbContext = dbContext;

    public async Task<Result<ProductItemDetailResponse>> GetByIdAsync(
        string id, 
        CancellationToken cancellationToken)
    {
        var res = await (
            from item in _dbContext.ProductItems.AsNoTracking()
            where item.Id == id
            select new ProductItemDetailResponse
            {
                
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (res is null) 
            return Result<ProductItemDetailResponse>.Failure(ProductItemErrors.NotFound);
            
        return Result<ProductItemDetailResponse>.Success(res);
    }

    public async Task<Result<ProductItemPublicDetailResponse>> GetBySlugAsync(
        string slug, 
        CancellationToken cancellationToken)
    {
        var res = await (
            from item in _dbContext.ProductItems.AsNoTracking()
            where 
                item.Slug == slug
                && item.IsActive
            select new ProductItemPublicDetailResponse
            {
                
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (res is null) 
            return Result<ProductItemPublicDetailResponse>.Failure(ProductItemErrors.NotFound);
            
        return Result<ProductItemPublicDetailResponse>.Success(res);
    }

    public Task<Result<ProductItemLookupListResponse>> GetLookupListAsync(
        int page = 1, 
        int pageSize = 20, 
        CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task<Result<ProductItemLookupListResponse>> GetLookupListByCategoryIdAsync(
        string categoryId, 
        int page = 1, 
        int pageSize = 20, 
        CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }
}