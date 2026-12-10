

using Handcraft.Api.SharedKernel.Abstractions;
using Handcraft.Api.SharedKernel.Errors;
using Handcraft.Api.SharedKernel.Interfaces;
using Handcraft.Api.SharedKernel.Models.Documents;
using Handcraft.Api.SharedKernel.Validators;
using CloudinaryDotNet;
using CloudinaryDotNet.Actions;

namespace Handcraft.Api.Infrastructures.Storage.Services;

internal sealed class CloudinaryStorageService : IStorageService
{
    private readonly Cloudinary _cloudinary;
    private readonly ILogger<CloudinaryStorageService> _logger;

    public CloudinaryStorageService(
        Cloudinary cloudinary,
        ILogger<CloudinaryStorageService> logger)
    {
        _cloudinary = cloudinary;
        _logger = logger;
    }

    private static readonly string[] DefaultImageMimeTypes =
        ["image/jpeg", "image/png", "image/webp"];

    public Task<Result<FileUploadResponse>> UploadAsync(
        IFormFile file,
        string directory,
        CancellationToken cancellationToken) =>
        UploadAsync(file, directory, DefaultImageMimeTypes, cancellationToken);

    public async Task<Result<FileUploadResponse>> UploadAsync(
        IFormFile file,
        string directory,
        IEnumerable<string> allowedMimeTypes,
        CancellationToken cancellationToken)
    {
        var fileResult = await FileMimeValidator.ValidateAsync(
            file,
            allowedMimeTypes: allowedMimeTypes,
            cancellationToken);
        if (fileResult.IsFailure)
        {
            var error = fileResult.Error with { Field = file.Name };
            _logger.LogWarning("{Code} - {Message}", error.Code, error.Description);
            return Result<FileUploadResponse>.Failure(error);
        }

        if (file is null)
        {
            return Result<FileUploadResponse>.Failure(StorageError.FileRequired);
        }

        if (file.Length == 0)
        {
            return Result<FileUploadResponse>.Failure(StorageError.FileEmpty);
        }

        if (string.IsNullOrWhiteSpace(directory))
        {
            return Result<FileUploadResponse>.Failure(StorageError.DirectoryRequired);
        }

        try
        {
            await using var stream = file.OpenReadStream();

            var isImage = file.ContentType.Trim().StartsWith("image/", StringComparison.OrdinalIgnoreCase);

            _logger.LogInformation(
                "Uploading file ({ContentType}) ke Cloudinary directory {Directory}.",
                file.ContentType,
                directory);

            UploadResult result = isImage
                ? await _cloudinary.UploadAsync(
                    new ImageUploadParams
                    {
                        File = new FileDescription(file.FileName, stream),
                        AssetFolder = directory
                    },
                    cancellationToken)
                : await _cloudinary.UploadAsync(
                    new RawUploadParams
                    {
                        File = new FileDescription(file.FileName, stream),
                        AssetFolder = directory
                    },
                    "raw",
                    cancellationToken);
            if (result.Error is not null)
            {
                var error = StorageError.UploadFailed;
                _logger.LogError("Cloudinary gambar upload gagal: {Code} - {Error}", error.Code, result.Error.Message);
                return Result<FileUploadResponse>.Failure(error);
            }

            if (string.IsNullOrWhiteSpace(result.PublicId)
                || result.SecureUrl is null)
            {
                var error = StorageError.InvalidUploadResponse;
                _logger.LogError("{Code} - {Message}", error.Code, error.Description);
                return Result<FileUploadResponse>.Failure(error);
            }

            _logger.LogInformation("Image uploaded sukses. PublicId: {PublicId}.", result.PublicId);

            return Result<FileUploadResponse>.Success(
                new FileUploadResponse
                {
                    Url = result.SecureUrl.ToString(),
                    PublicId = result.PublicId
                });
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception exception)
        {
            _logger.LogError(
                exception,
                "An exception occurred while uploading an image to Cloudinary.");

            return Result<FileUploadResponse>.Failure(StorageError.UploadFailed);
        }
    }

    public async Task<Result> DeleteAsync(
        string publicId,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(publicId))
        {
            return Result.Failure(StorageError.PublicIdRequired);
        }

        try
        {
            var deleteParams = new DeletionParams(publicId)
            {
                ResourceType = ResourceType.Image
            };

            var result = await _cloudinary.DestroyAsync(deleteParams);
            if (result.Result == "ok")
            {
                _logger.LogInformation(
                    "Cloudinary image deleted successfully. PublicId: {PublicId}.",
                    publicId);

                return Result.Success;
            }

            if (result.Result == "not found")
            {
                _logger.LogInformation(
                    "Cloudinary image was already absent. PublicId: {PublicId}.",
                    publicId);

                return Result.Success;
            }

            _logger.LogWarning(
                "Cloudinary image deletion failed. PublicId: {PublicId}, Result: {Result}.",
                publicId,
                result.Result);

            return Result.Failure(StorageError.DeleteFailed);
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception exception)
        {
            _logger.LogError(
                exception,
                "An exception occurred while deleting an image from Cloudinary. PublicId: {PublicId}.",
                publicId);

            return Result.Failure(StorageError.DeleteFailed);
        }
    }
}