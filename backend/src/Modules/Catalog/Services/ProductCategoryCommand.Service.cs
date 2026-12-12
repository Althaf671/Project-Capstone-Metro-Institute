using Handcraft.Api.Modules.Catalog.Common.Errors;
using Handcraft.Api.Modules.Catalog.Contracts;
using Handcraft.Api.Modules.Catalog.Domain;
using Handcraft.Api.Modules.Catalog.Interfaces;
using Handcraft.Api.SharedKernel.Abstractions;
using Handcraft.Api.SharedKernel.Constants;
using Handcraft.Api.SharedKernel.Extensions;
using Handcraft.Api.SharedKernel.Interfaces;
using Handcraft.Api.SharedKernel.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace Handcraft.Api.Modules.Catalog.Services;

internal sealed class ProductCategoryCommandService : IProductCategoryCommandService
{
    private readonly IApplicationDbContext _dbContext;
    private readonly IStorageService _storageService;

    public ProductCategoryCommandService(
        IApplicationDbContext dbContext,
        IStorageService storageService)
    {
        _dbContext = dbContext;
        _storageService = storageService;
    }

    public async Task<Result<string>> CreateAsync(
        CreateProductCategoryRequest request, 
        CancellationToken cancellationToken)
    {
        var categories = _dbContext.ProductCategories;

        var name = request.Name.Trim().ToPascalCaseWithSpaces();
        var slug = request.Slug.Trim().ToSlug();

        var nameDuplicated = await categories
            .Where(x => x.Name == name)
            .AnyAsync(cancellationToken);
        if (nameDuplicated)
            return Result<string>.Failure(ProductCategoryErrors.NameDuplicated);

        var slugDuplicated = await categories
            .Where(x => x.Slug == slug)
            .AnyAsync(cancellationToken);
        if (slugDuplicated)
            return Result<string>.Failure(ProductCategoryErrors.SlugDuplicated);

        var uploadRes = await _storageService.UploadAsync(
            request.Image,
            FileStorageConstant.Directory.PublicDisplay,
            cancellationToken);
        if (uploadRes.IsFailure)
            return Result<string>.Failure(uploadRes.Error);

        var imageMetadata = FileMetadata.Create(
            uploadRes.Value!.PublicId, 
            new Uri(uploadRes.Value.Url));
        if (imageMetadata.IsFailure)
            return Result<string>.Failure(imageMetadata.Error);

        var cat = ProductCategory.Create(
            name: name,
            slug: slug,
            description: request.Description,
            tagline: request.TagLine,
            isFeatured: request.IsFeatured,
            displayOrder: request.DisplayOrder,
            metaTitle: request.MetaTitle,
            metaDescription: request.MetaDescription,
            image: imageMetadata.Value!);
        if (cat.IsFailure)
            return Result<string>.Failure(cat.Error);

        categories.Add(cat.Value!);

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<string>.Success(cat.Value!.Id);
    }

    public async Task<Result> DeleteByIdAsync(
        string id, 
        CancellationToken cancellationToken)
    {
        var categories = _dbContext.ProductCategories;
        var items = _dbContext.ProductItems.AsNoTracking();

        var existing = await categories
            .Where(x => x.Id == id)
            .FirstOrDefaultAsync(cancellationToken);
        if (existing is null)
            return Result.Failure(ProductCategoryErrors.NotFound);

        var inUse = await items
            .Where(x => x.ProductCategoryId == id)
            .AnyAsync(cancellationToken);
        if (inUse)
            return Result.Failure(ProductCategoryErrors.CurrentlyInUse);

        var deleted = existing.Delete();
        if (deleted.IsFailure)
            return Result.Failure(deleted.Error);
        if (deleted.IsIdempotent)
            return Result.Idempotance;

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result.Success;
    }

    public async Task<Result<string>> EditByIdAsync(
        string id,
        EditProductCategoryRequest request,
        CancellationToken cancellationToken)
    {
        var categories = _dbContext.ProductCategories;

        var name = request.Name.Trim().ToPascalCaseWithSpaces();
        var slug = request.Slug.Trim().ToSlug();

        var existing = await categories
            .Where(x => x.Id == id)
            .FirstOrDefaultAsync(cancellationToken);
        if (existing is null)
            return Result<string>.Failure(ProductCategoryErrors.NotFound);

        var nameDuplicated = await categories
            .Where(x => x.Name == name && x.Id != id)
            .AnyAsync(cancellationToken);
        if (nameDuplicated)
            return Result<string>.Failure(ProductCategoryErrors.NameDuplicated);

        var slugDuplicated = await categories
            .Where(x => x.Slug == slug && x.Id != id)
            .AnyAsync(cancellationToken);
        if (slugDuplicated)
            return Result<string>.Failure(ProductCategoryErrors.SlugDuplicated);

        var result = existing.Rename(request.Name)
            .Bind(() => existing.ChangeSlug(request.Slug))
            .Bind(() => existing.UpdateDescription(request.Description))
            .Bind(() => existing.ChangeTagline(request.TagLine))
            .Bind(() => existing.Reorder(request.DisplayOrder))
            .Bind(() => existing.ChangeMetaTitle(request.MetaTitle))
            .Bind(() => existing.ChangeMetaDescription(request.MetaDescription))
            .BindIf(request.IsActive is true, existing.Activate)
            .BindIf(request.IsActive is false, existing.Deactivate)
            .BindIf(request.IsFeatured is true, existing.Feature)
            .BindIf(request.IsFeatured is false, existing.Unfeature);

        if (result.IsFailure)
            return Result<string>.Failure(result.Error);

        if (request.Image is not null)
        {
            var uploadRes = await _storageService.UploadAsync(
                request.Image,
                FileStorageConstant.Directory.PublicDisplay,
                cancellationToken);
            if (uploadRes.IsFailure)
                return Result<string>.Failure(uploadRes.Error);

            var imageMetadata = FileMetadata.Create(
                uploadRes.Value!.PublicId, 
                new Uri(uploadRes.Value.Url));
            if (imageMetadata.IsFailure)
                return Result<string>.Failure(imageMetadata.Error);    

            result = result.Bind(() => existing.ChangeImage(imageMetadata.Value!));
            if (result.IsFailure)
                return Result<string>.Failure(result.Error);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<string>.Success(existing.Id);
    }
}