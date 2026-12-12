using Handcraft.Api.Modules.Catalog.Common.Errors;
using Handcraft.Api.Modules.Catalog.Contracts;
using Handcraft.Api.Modules.Catalog.Interfaces;
using Handcraft.Api.SharedKernel.Abstractions;
using Handcraft.Api.SharedKernel.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Handcraft.Api.Modules.Catalog.Services;

internal sealed class ProductCategoryQueryService : IProductCategoryQueryService
{
    private readonly IApplicationDbContext _dbContext;

    public ProductCategoryQueryService(IApplicationDbContext dbContext) 
        => _dbContext = dbContext;

    public async Task<Result<ProductCategoryDetailResponse>> GetByIdAsync(
        string id, 
        CancellationToken cancellationToken)
    {
        var res = await (
            from cat in _dbContext.ProductCategories.AsNoTracking()
            where cat.Id == id
            select new ProductCategoryDetailResponse
            {
                
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (res is null)
            return Result<ProductCategoryDetailResponse>
                .Failure(ProductCategoryErrors.NotFound);

        return Result<ProductCategoryDetailResponse>.Success(res);
    }

    public async Task<Result<ProductCategoryPublicDetailResponse>> GetBySlugAsync(
        string slug, 
        CancellationToken cancellationToken)
    {
        var res = await (
            from cat in _dbContext.ProductCategories.AsNoTracking()
            where 
                cat.Slug == slug
                && cat.IsActive
            select new ProductCategoryPublicDetailResponse
            {
                
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (res is null)
            return Result<ProductCategoryPublicDetailResponse>
                .Failure(ProductCategoryErrors.NotFound);

        return Result<ProductCategoryPublicDetailResponse>.Success(res);
    }

    public Task<Result<ProductCategoryLookupListResponse>> GetLookupListAsync(
        int page = 1, 
        int pageSize = 20, 
        CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }
}