using Handcraft.Api.Modules.Catalog.Common.Errors;
using Handcraft.Api.Modules.Catalog.Contracts;
using Handcraft.Api.Modules.Catalog.Domain;
using Handcraft.Api.Modules.Catalog.Interfaces;
using Handcraft.Api.SharedKernel.Abstractions;
using Handcraft.Api.SharedKernel.Constants;
using Handcraft.Api.SharedKernel.Enums;
using Handcraft.Api.SharedKernel.Extensions;
using Handcraft.Api.SharedKernel.Interfaces;
using Handcraft.Api.SharedKernel.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace Handcraft.Api.Modules.Catalog.Services;

internal sealed class ProductItemCommandService : IProductItemCommandService
{
    private readonly IApplicationDbContext _dbContext;
    private readonly IStorageService _storageService;

    public ProductItemCommandService(
        IApplicationDbContext dbContext,
        IStorageService storageService)
    {
        _dbContext = dbContext;
        _storageService = storageService;
    }

    public async Task<Result<string>> CreateAsync(
        CreateProductItemRequest request, 
        CancellationToken cancellationToken)
    {
        var categories = _dbContext.ProductCategories;
        var items = _dbContext.ProductItems;

        var name = request.Name.Trim().ToPascalCaseWithSpaces();
        var slug = request.Slug.Trim().ToSlug();

        var existedCat = await categories
            .Where(x => x.Id == request.ProductCategoryId)
            .AnyAsync(cancellationToken);
        if (!existedCat)
            return Result<string>.Failure(ProductItemErrors.SelectedCategoryDoesntExist);

        var nameDuplicated = await items
            .Where(x => x.Name == name)
            .AnyAsync(cancellationToken);
        if (nameDuplicated)
            return Result<string>.Failure(ProductItemErrors.NameDuplicated);

        var slugDuplicated = await items
            .Where(x => x.Slug == slug)
            .AnyAsync(cancellationToken);
        if (slugDuplicated)
            return Result<string>.Failure(ProductItemErrors.SlugDuplicated);

        var uploadRes = await _storageService.UploadAsync(
            request.ThumbnailImage,
            FileStorageConstant.Directory.PublicDisplay,
            cancellationToken);
        if (uploadRes.IsFailure)
            return Result<string>.Failure(uploadRes.Error);

        var imageMetadata = FileMetadata.Create(
            uploadRes.Value!.PublicId,
            new Uri(uploadRes.Value.Url));
        if (imageMetadata.IsFailure)
            return Result<string>.Failure(imageMetadata.Error);

        var skuRes = Sku.Create(request.Sku);
        if (skuRes.IsFailure)
            return Result<string>.Failure(skuRes.Error);

        if (!Enum.TryParse<Currency>(request.PriceCurrency, ignoreCase: true, out var currency))
            currency = Currency.IDR;

        var priceRes = Money.Create(request.PriceAmount, currency);
        if (priceRes.IsFailure)
            return Result<string>.Failure(priceRes.Error);

        var item = ProductItem.Create(
            name: request.Name,
            slug: request.Slug,
            tagline: request.Tagline,
            description: request.Description,
            revisionLimit: request.RevisionLimit,
            deliverables: request.Deliverables,
            termsAndCondition: request.TermsAndCondition,
            sku: skuRes.Value!,
            price: priceRes.Value!,
            isFeatured: request.IsFeatured,
            displayOrder: request.DisplayOrder,
            requiresPreOrder: request.RequiresPreOrder,
            isActive: request.IsActive,
            deliveryEstimate: request.DeliveryEstimate,
            metaTitle: request.MetaTitle,
            metaDescription: request.MetaDescription,
            thumbnailImage: imageMetadata.Value!,
            productCategoryId: request.ProductCategoryId);
        if (item.IsFailure)
            return Result<string>.Failure(item.Error);

        items.Add(item.Value!);

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<string>.Success(item.Value!.Id);
    }

    public async Task<Result> DeleteByIdAsync(
        string id, 
        CancellationToken cancellationToken)
    {
        var items = await _dbContext.ProductItems
            .Where(x => x.Id == id)
            .FirstOrDefaultAsync(cancellationToken);
        if (items is null)
            return Result.Failure(ProductItemErrors.NotFound);

        var deleted = items.Delete();
        if (deleted.IsFailure)
            return Result.Failure(deleted.Error);
        if (deleted.IsIdempotent)
            return Result.Idempotance;

        var catalogImages = await _dbContext.ProductImages
            .Where(x => x.ProductItemId == items.Id)
            .ToListAsync(cancellationToken);

        foreach (var image in catalogImages)
        {
            var deleteImageRes = image.Delete();
            if (deleteImageRes.IsFailure)
                return Result.Failure(deleteImageRes.Error);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result.Success;
    }

    public Task<Result<string>> EditByIdAsync(
        string id, 
        EditProductItemRequest request, 
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}