

namespace Handcraft.Api.SharedKernel.Models.Storages;

public sealed record GeneratedDocumentResponse
{
    public Stream Content { get; set; } = null!;
    public string FileName { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
}