using Handcraft.Api.Modules.Catalog.Contracts;
using Handcraft.Api.Modules.Catalog.Interfaces;
using Handcraft.Api.SharedKernel.Abstractions;

namespace Handcraft.Api.Modules.Catalog.Services;

internal sealed class ProductItemCommandService : IProductItemCommandService
{
    public Task<Result<string>> CreateAsync(
        CreateProductItemRequest request, 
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
        EditProductItemRequest request, 
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}