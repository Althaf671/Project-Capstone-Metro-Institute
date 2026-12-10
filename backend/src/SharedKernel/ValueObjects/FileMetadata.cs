

using Handcraft.Api.SharedKernel.Abstractions;
using Handcraft.Api.SharedKernel.Constants;
using Handcraft.Api.SharedKernel.Errors;

namespace Handcraft.Api.SharedKernel.ValueObjects;

/// <summary>
/// Value Object yang merepresentasikan metadata file media yang tersimpan di object storage secara immutable.
/// </summary>
public sealed class FileMetadata : ValueObjectBase
{
    /// <summary>Identifier unik file pada storage provider (digunakan untuk operasi hapus dan retention).</summary>
    public string PublicId { get; private set; } = null!;

    /// <summary>URL publik absolut untuk mengakses file.</summary>
    public Uri Url { get; private set; } = null!;

    private FileMetadata() { }

    private FileMetadata(string publicId, Uri url)
    {
        PublicId = publicId;
        Url = url;
    }

    public static Result<FileMetadata> Create(string publicId, Uri url)
    {
        var normalizedPublicId = publicId?.Trim() ?? string.Empty;

        var validation = Validate(normalizedPublicId, url);
        if (validation.IsFailure)
            return Result<FileMetadata>.Failure(validation.Error);

        return Result<FileMetadata>.Success(new FileMetadata(normalizedPublicId, url));
    }

    private static Result Validate(string publicId, Uri url)
    {
        if (string.IsNullOrWhiteSpace(publicId))
            return Result.Failure(FileMetadataError.PublicIdRequired);

        if (publicId.Length is < FileMetadataConstant.MinPublicIdLength)
            return Result.Failure(FileMetadataError.PublicIdTooShort);

        if (publicId.Length is > FileMetadataConstant.MaxPublicIdLength)
            return Result.Failure(FileMetadataError.PublicIdTooLong);

        if (url is null)
            return Result.Failure(FileMetadataError.UrlRequired);

        if (!url.IsAbsoluteUri)
            return Result.Failure(FileMetadataError.InvalidUrl);

        bool isDomainAllowed = FileMetadataConstant.AllowedDomains.Any(domain =>
            url.Host.EndsWith(domain, StringComparison.OrdinalIgnoreCase));
        if (!isDomainAllowed)
            return Result.Failure(FileMetadataError.UnauthorizedUrlDomain);

        return Result.Success;
    }

    public override IEnumerable<object> GetAtomicValue()
    {
        yield return PublicId;
        yield return Url;
    }
}
