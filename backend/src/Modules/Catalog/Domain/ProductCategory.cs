using Handcraft.Api.SharedKernel.Abstractions;
using Handcraft.Api.SharedKernel.Events;
using Handcraft.Api.SharedKernel.Extensions;
using Handcraft.Api.SharedKernel.ValueObjects;

namespace Handcraft.Api.Modules.Catalog.Domain;

internal sealed class ProductCategory : EntityBase
{
    // Category information
    public string Name { get; private set; } = string.Empty;
    public string Slug { get; private set; } = string.Empty;
    public string Description { get ; private set; } = string.Empty;
    public string TagLine { get; private set; } = string.Empty;

    // Category configuration
    public bool IsFeatured { get; private set; } 
    public int DisplayOrder { get; private set; }
    public bool IsActive { get; private set; }

    // Category SEO
    public string MetaTitle { get; private set; } = string.Empty;
    public string MetaDescription { get; private set; } = string.Empty;

    // Category misc
    public FileMetadata Image { get; private set; } = null!;

    private ProductCategory() { }

    private ProductCategory(
        string id,
        string name,
        string slug,
        string description,
        string tagline,
        bool isFeatured,
        int displayOrder,
        bool isActive,
        string metaTitle,
        string metaDescription,
        FileMetadata image) : base(id)
    {
        Name = name;
        Slug = slug;
        Description = description;
        TagLine = tagline;
        IsFeatured = isFeatured;
        DisplayOrder = displayOrder;
        IsActive = isActive;
        MetaTitle = metaTitle;
        MetaDescription = metaDescription;
        Image = image;
    }

    public static Result<ProductCategory> Create(
        string name,
        string slug,
        string description,
        string tagline,
        bool isFeatured,
        int displayOrder,
        string metaTitle,
        string metaDescription,
        FileMetadata image)
    {
        var validated = Validate();
        if (validated.IsFailure)
            return Result<ProductCategory>.Failure(validated.Error);
        
        return Result<ProductCategory>.Success(
            new ProductCategory(
                id: Ulid.NewUlid().ToString(),
                name: name.Trim().ToPascalCaseWithSpaces(),
                slug: slug.Trim().ToSlug(),
                description: description.Trim(),
                tagline: tagline.Trim(),
                isFeatured: isFeatured,
                displayOrder: displayOrder,
                isActive: true,
                metaTitle: metaTitle.Trim(),
                metaDescription: metaDescription.Trim(),
                image: image));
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

        if (string.Equals(TagLine, tagline))
            return Result.Idempotance;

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

    public Result ChangeImage(FileMetadata image)
    {
        if (Image.Equals(image))
            return Result.Idempotance;

        RaiseEvent(new FileMarkedForDeletionEvent(Image.PublicId));
        Image = image;

        MarkAsUpdated();

        return Result.Success;
    }

    public Result Delete()
    {
        if (IsDeleted && DeletedAt is not null) 
            return Result.Idempotance;

        MarkAsDeleted();
        RaiseEvent(new FileMarkedForDeletionEvent(Image.PublicId));

        return Result.Success;
    }

    private static Result Validate()
    {
        return Result.Success;
    }
}