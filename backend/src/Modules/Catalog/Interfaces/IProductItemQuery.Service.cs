using Handcraft.Api.Modules.Catalog.Contracts;
using Handcraft.Api.SharedKernel.Abstractions;

namespace Handcraft.Api.Modules.Catalog.Interfaces;

internal interface IProductItemQueryService
{
    public Task<Result<ProductItemDetailResponse>> GetByIdAsync(
        string id,
        CancellationToken cancellationToken);

    public Task<Result<ProductItemPublicDetailResponse>> GetBySlugAsync(
        string slug,
        CancellationToken cancellationToken);

    public Task<Result<ProductItemLookupListResponse>> GetLookupListAsync(
        int page = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default);

    public Task<Result<ProductItemLookupListResponse>> GetLookupListByCategoryIdAsync(
        string categoryId,
        int page = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default);
}