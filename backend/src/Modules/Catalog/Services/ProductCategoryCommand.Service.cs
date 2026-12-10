using Handcraft.Api.Modules.Catalog.Contracts;
using Handcraft.Api.Modules.Catalog.Interfaces;
using Handcraft.Api.SharedKernel.Abstractions;

namespace Handcraft.Api.Modules.Catalog.Services;

internal sealed class ProductCategoryCommandService : IProductCategoryCommandService
{
    public Task<Result<string>> CreateAsync(
        CreateProductCategoryRequest request, 
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<Result> DeleteByIdAsync(
        string id, 
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<Result<string>> EditByIdAsync(
        string id, 
        EditProductCategoryRequest request, 
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}