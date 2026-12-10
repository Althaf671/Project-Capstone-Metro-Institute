using Handcraft.Api.Modules.Catalog.Contracts;
using Handcraft.Api.Modules.Catalog.Interfaces;
using Handcraft.Api.SharedKernel.Abstractions;

namespace Handcraft.Api.Modules.Catalog.Services;

internal sealed class ProductCategoryQueryService : IProductCategoryQueryService
{
    public Task<Result<ProductCategoryDetailResponse>> GetByIdAsync(
        string id, 
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<Result<ProductCategoryPublicDetailResponse>> GetBySlugAsync(
        string slug, 
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<Result<ProductCategoryLookupListResponse>> GetLookupListAsync(
        int page = 1, 
        int pageSize = 20, 
        CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }
}