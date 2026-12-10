

using Handcraft.Api.SharedKernel.Interfaces;
using Handcraft.Api.SharedKernel.Models.Storages;

namespace Handcraft.Api.Infrastructures.Documents.Generator;

internal sealed class PdfDocumentGenerator : IDocumentGenerator<PdfDocumentGenerator>
{
    public Task<GeneratedDocumentResponse> GenerateAsync(
        PdfDocumentGenerator request,
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}