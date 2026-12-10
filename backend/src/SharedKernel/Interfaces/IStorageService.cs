

using Handcraft.Api.SharedKernel.Abstractions;
using Handcraft.Api.SharedKernel.Models.Documents;

namespace Handcraft.Api.SharedKernel.Interfaces;

public interface IStorageService
{
    public Task<Result<FileUploadResponse>> UploadAsync(
        IFormFile file,
        string directory,
        CancellationToken cancellationToken);

    public Task<Result<FileUploadResponse>> UploadAsync(
        IFormFile file,
        string directory,
        IEnumerable<string> allowedMimeTypes,
        CancellationToken cancellationToken);

    public Task<Result> DeleteAsync(
        string publicId,
        CancellationToken cancellationToken);
}