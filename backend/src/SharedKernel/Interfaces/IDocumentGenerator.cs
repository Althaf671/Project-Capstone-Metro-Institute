

using Handcraft.Api.SharedKernel.Models.Storages;

namespace Handcraft.Api.SharedKernel.Interfaces;

public interface IDocumentGenerator<in TRequest>
{
    public Task<GeneratedDocumentResponse> GenerateAsync(
        TRequest request,
        CancellationToken cancellationToken);
}
