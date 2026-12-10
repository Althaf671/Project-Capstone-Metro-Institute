

using Handcraft.Api.SharedKernel.Interfaces;
using Handcraft.Api.SharedKernel.Models.Storages;

namespace Handcraft.Api.Infrastructures.Documents.Generator;

internal sealed class CsvDocumentGenerator : IDocumentGenerator<CsvDocumentGenerator>
{
    public Task<GeneratedDocumentResponse> GenerateAsync(
        CsvDocumentGenerator request,
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}