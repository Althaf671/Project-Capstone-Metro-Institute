using Handcraft.Api.SharedKernel.Abstractions;
using Handcraft.Api.SharedKernel.Events;
using Handcraft.Api.SharedKernel.Extensions;
using Handcraft.Api.SharedKernel.ValueObjects;

namespace Handcraft.Api.Modules.Catalog.Domain;

internal sealed class ProductItem : EntityBase
{
    // Item information
    public string Name { get; private set; } = string.Empty;
    public string Slug { get; private set; } = string.Empty;
    public string Tagline { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public int RevisionLimit { get; private set; }
    public string Deliverables { get; private set; } = string.Empty;
    public string TermsAndCondition { get; private set; } = string.Empty;
    public Sku Sku { get; private set; } = null!;
    public Money Price { get; private set;} = null!;

    // Item configuration
    public bool IsFeatured { get; private set; } 
    public int DisplayOrder { get; private set; }
    public bool RequiresPreOrder { get; private set; }
    public bool IsActive { get; private set; }
    public string DeliveryEstimate { get; private set; } = string.Empty;

    // Item SEO
    public string MetaTitle { get; private set; } = string.Empty;
    public string MetaDescription { get; private set; } = string.Empty;

    // Item misc
    public FileMetadata ThumbnailImage { get; private set; } = null!;
    public string ProductCategoryId { get; private set; } = string.Empty;
    
    private ProductItem() {}

    private ProductItem(
        string id,
        string name,
        string slug,
        string tagline,
        string description,
        int revisionLimit,
        string deliverables,
        string termsAndCondition,
        Sku sku,
        Money price,
        bool isFeatured,
        int displayOrder,
        bool requiresPreOrder,
        bool isActive,
        string deliveryEstimate,
        string metaTitle,
        string metaDescription,
        FileMetadata thumbnailImage,
        string productCategoryId) : base(id)
    {
        Name = name;
        Slug = slug;
        Tagline = tagline;
        Description = description;
        RevisionLimit = revisionLimit;
        Deliverables = deliverables;
        TermsAndCondition = termsAndCondition;
        Sku = sku;
        Price = price;
        IsFeatured = isFeatured;
        DisplayOrder = displayOrder;
        RequiresPreOrder = requiresPreOrder;
        IsActive = isActive;
        DeliveryEstimate = deliveryEstimate;
        MetaTitle = metaTitle;
        MetaDescription = metaDescription;
        ThumbnailImage = thumbnailImage;
        ProductCategoryId = productCategoryId;
    }

    public static Result<ProductItem> Create(
        string name,
        string slug,
        string tagline,
        string description,
        int revisionLimit,
        string deliverables,
        string termsAndCondition,
        Sku sku,
        Money price,
        bool isFeatured,
        int displayOrder,
        bool requiresPreOrder,
        bool isActive,
        string deliveryEstimate,
        string metaTitle,
        string metaDescription,
        FileMetadata thumbnailImage,
        string productCategoryId)
    {
        var validated = Validate();
        if (validated.IsFailure)
            return Result<ProductItem>.Failure(validated.Error);

        return Result<ProductItem>.Success(
            new ProductItem(
                id: Ulid.NewUlid().ToString(),
                name: name.Trim().ToPascalCaseWithSpaces(),
                slug: slug.Trim().ToSlug(),
                tagline: tagline.Trim(),
                description: description.Trim(),
                revisionLimit: revisionLimit,
                deliverables: deliverables.Trim(),
                termsAndCondition: termsAndCondition,
                sku: sku,
                price: price,
                isFeatured: isFeatured,
                displayOrder: displayOrder,
                requiresPreOrder: requiresPreOrder,
                isActive: isActive,
                deliveryEstimate: deliveryEstimate.Trim(),
                metaTitle: metaTitle.Trim(),
                metaDescription: metaDescription.Trim(),
                thumbnailImage: thumbnailImage,
                productCategoryId: productCategoryId));
    }

    public Result Rename(string name)
    {
        name = name.Trim().ToPascalCaseWithSpaces();

        if (string.Equals(Name, name))
            return Result.Idempotance;

        Name = name;

        MarkAsUpdated();

        return Result.Success;
    }

    public Result ChangeSlug(string slug)
    {
        slug = slug.Trim().ToPascalCaseWithSpaces();

        if (string.Equals(Slug, slug))
            return Result.Idempotance;

        Slug = slug;

        MarkAsUpdated();

        return Result.Success;
    }

    public Result UpdateDescription(string description)
    {
        description = description.Trim();

        if (string.Equals(Description, description))
            return Result.Idempotance;

        Description = description;

        MarkAsUpdated();

        return Result.Success;
    }

    public Result ChangeTagline(string tagline)
    {
        tagline = tagline.Trim();

        if (string.Equals(Tagline, tagline))
            return Result.Idempotance;

        MarkAsUpdated();

        return Result.Success;
    }

    public Result ChangeRevisionLimit(int revisionLimit)
    {
        if (RevisionLimit == revisionLimit)
            return Result.Idempotance;

        RevisionLimit = revisionLimit;

        MarkAsUpdated();
        
        return Result.Success;
    }

    public Result UpdateDeliverables(string deliverables)
    {
        deliverables = deliverables.Trim();

        if (string.Equals(Deliverables, deliverables))
            return Result.Idempotance;

        Deliverables = deliverables;

        MarkAsUpdated();

        return Result.Success;
    }

    public Result UpdateTermsAndCondition(string termsAndCondition)
    {
        termsAndCondition = termsAndCondition.Trim();

        if (string.Equals(TermsAndCondition, termsAndCondition))
            return Result.Idempotance;

        TermsAndCondition = termsAndCondition;

        MarkAsUpdated();

        return Result.Success;
    }

    public Result UpdateSku(Sku sku)
    {
        if (Sku.Equals(sku))
            return Result.Idempotance;

        Sku = sku;

        MarkAsUpdated();

        return Result.Success;
    }

    public Result UpdatePrice(Money price)
    {
        if (Price.Equals(price))
            return Result.Idempotance;

        Price = price;

        MarkAsUpdated();

        return Result.Success;
    }

    public Result Feature()
    {
        if (IsFeatured)
            return Result.Idempotance;

        IsFeatured = true;

        MarkAsUpdated();

        return Result.Success;
    }

    public Result Unfeature()
    {
        if (!IsFeatured)
            return Result.Idempotance;

        IsFeatured = false;

        MarkAsUpdated();

        return Result.Success;
    }

    public Result RequirePreOrder()
    {
        if (RequiresPreOrder)
            return Result.Idempotance;

        RequiresPreOrder = true;

        MarkAsUpdated();

        return Result.Success;
    }

    public Result UnrequirePreOrder()
    {
        if (!RequiresPreOrder)
            return Result.Idempotance;

        RequiresPreOrder = false;

        MarkAsUpdated();

        return Result.Success;
    }

    public Result ChangeDeliveryEstimate(string estimate)
    {
        estimate = estimate.Trim();

        if (string.Equals(DeliveryEstimate, estimate))
            return Result.Idempotance;

        DeliveryEstimate = estimate;

        MarkAsUpdated();

        return Result.Success;
    }

    public Result Reorder(int displayOrder)
    {
        if (DisplayOrder == displayOrder)
            return Result.Idempotance;

        DisplayOrder = displayOrder;

        MarkAsUpdated();

        return Result.Success;
    }

    public Result Activate()
    {
        if (IsActive)
            return Result.Idempotance;

        IsActive = true;

        MarkAsUpdated();

        return Result.Success;
    }

    public Result Deactivate()
    {
        if (!IsActive)
            return Result.Idempotance;

        IsActive = false;

        MarkAsUpdated();

        return Result.Success;
    }

    public Result ChangeMetaTitle(string metaTitle)
    {
        metaTitle = metaTitle.Trim();

        if (string.Equals(MetaTitle, metaTitle))
            return Result.Idempotance;

        MetaTitle = metaTitle;

        MarkAsUpdated();

        return Result.Success;
    }

    public Result ChangeMetaDescription(string metaDescription)
    {
        metaDescription = metaDescription.Trim();

        if (string.Equals(MetaDescription, metaDescription))
            return Result.Idempotance;

        MetaDescription = metaDescription;

        MarkAsUpdated();

        return Result.Success;
    }

    public Result ChangeThumbnailImage(FileMetadata image)
    {
        if (ThumbnailImage.Equals(image))
            return Result.Idempotance;

        RaiseEvent(new FileMarkedForDeletionEvent(ThumbnailImage.PublicId));
        ThumbnailImage = image;

        MarkAsUpdated();

        return Result.Success;
    }

    public Result MoveToCategory(string productCategoryId)
    {
        if (string.Equals(ProductCategoryId, productCategoryId))
            return Result.Idempotance;

        ProductCategoryId = productCategoryId;

        MarkAsUpdated();

        return Result.Success;
    }

    public Result Delete()
    {
        if (IsDeleted && DeletedAt is not null) 
            return Result.Idempotance;

        MarkAsDeleted();
        RaiseEvent(new FileMarkedForDeletionEvent(ThumbnailImage.PublicId));

        return Result.Success;
    }

    private static Result Validate()
    {
        return Result.Success;
    }
}