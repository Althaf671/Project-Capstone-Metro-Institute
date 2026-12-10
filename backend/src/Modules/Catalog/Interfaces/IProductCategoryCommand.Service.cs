using Handcraft.Api.Modules.Catalog.Contracts;
using Handcraft.Api.SharedKernel.Abstractions;

namespace Handcraft.Api.Modules.Catalog.Interfaces;

internal interface IProductCategoryCommandService
{
    public Task<Result<string>> CreateAsync(
        CreateProductCategoryRequest request,
        CancellationToken cancellationToken);

    public Task<Result<string>> EditByIdAsync(
        string id,
        EditProductCategoryRequest request,
        CancellationToken cancellationToken);

    public Task<Result> DeleteByIdAsync(
        string id,
        CancellationToken cancellationToken);
}