using Handcraft.Api.Modules.Catalog.Contracts;
using Handcraft.Api.Modules.Catalog.Interfaces;
using Handcraft.Api.SharedKernel.Abstractions;

namespace Handcraft.Api.Modules.Catalog.Services;

internal sealed class ProductItemQueryService : IProductItemQueryService
{
    public Task<Result<ProductItemDetailResponse>> GetByIdAsync(
        string id, CancellationToken 
        cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<Result<ProductItemPublicDetailResponse>> GetBySlugAsync(
        string slug, 
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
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