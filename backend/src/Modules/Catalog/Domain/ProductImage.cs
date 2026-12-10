using Handcraft.Api.SharedKernel.Abstractions;
using Handcraft.Api.SharedKernel.Events;
using Handcraft.Api.SharedKernel.Extensions;
using Handcraft.Api.SharedKernel.ValueObjects;

namespace Handcraft.Api.Modules.Catalog.Domain;

internal sealed class ProductImage : EntityBase
{
    public string Name { get; private set; } = string.Empty;
    public FileMetadata Image { get; private set; } = null!;
    public string Description { get; private set; } = string.Empty;
    public int DisplayOrder { get; private set; }
    public string ProductItemId { get; private set; } = string.Empty;

    private ProductImage() { }

    private ProductImage(
        string id,
        string name,
        FileMetadata image,
        string description,
        int displayOrder,
        string productItemId) : base(id)
    {
        Image = image;
        Description = description;
        DisplayOrder = displayOrder;
        ProductItemId = productItemId;
    }

    public static Result<ProductImage> Add(
        string name,
        FileMetadata image,
        string description,
        int displayOrder,
        string productItemId)
    {
        var validated = Validate();
        if (validated.IsFailure)
            return Result<ProductImage>.Failure(validated.Error);

        return Result<ProductImage>.Success(
            new ProductImage(
                id: Ulid.NewUlid().ToString(),
                name: name.Trim().ToPascalCaseWithSpaces(),
                image: image,
                description: description.Trim(),
                displayOrder: displayOrder,
                productItemId: productItemId));
    }

    public Result Reorder(int displayOrder)
    {
        if (DisplayOrder == displayOrder)
            return Result.Idempotance;

        DisplayOrder = displayOrder;

        MarkAsUpdated();

        return Result.Success;
    }

    public Result ChangeDescription(string description)
    {
        description = description.Trim();

        if (string.Equals(Description, description))
            return Result.Idempotance;

        Description = description;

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