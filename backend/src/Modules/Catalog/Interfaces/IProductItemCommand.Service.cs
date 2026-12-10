using Handcraft.Api.Modules.Catalog.Contracts;
using Handcraft.Api.SharedKernel.Abstractions;

namespace Handcraft.Api.Modules.Catalog.Interfaces;

internal interface IProductItemCommandService
{
    public Task<Result<string>> CreateAsync(
        CreateProductItemRequest request,
        CancellationToken cancellationToken);

    public Task<Result<string>> EditByIdAsync(
        string id,
        EditProductItemRequest request,
        CancellationToken cancellationToken);

    public Task<Result> DeleteByIdAsync(
        string id,
        CancellationToken cancellationToken);
}