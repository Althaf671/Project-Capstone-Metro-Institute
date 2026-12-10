using Handcraft.Api.Modules.Catalog.Common.Constants;
using Handcraft.Api.Modules.Catalog.Domain;
using Handcraft.Api.SharedKernel.Constants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Handcraft.Api.Infrastructures.Persistance.Configurations;

internal sealed class ProductItemConfiguration : IEntityTypeConfiguration<ProductItem>
{
    public void Configure(EntityTypeBuilder<ProductItem> builder)
    {
        builder.ToTable("product_item", t =>
        {
            t.HasCheckConstraint(
                "ck_product_item_display_order_non_negative",
                $"\"display_order\" >= {ProductItemConstant.DisplayOrderMin}");

            t.HasCheckConstraint(
                "ck_product_item_revision_limit_non_negative",
                $"\"revision_limit\" >= {ProductItemConstant.RevisionLimitMin}");
        });

        builder.HasKey(x => x.Id);

        builder.HasIndex(x => x.Name)
            .IsUnique()
            .HasFilter("\"is_deleted\" = false");

        builder.HasIndex(x => x.Slug)
            .IsUnique()
            .HasFilter("\"is_deleted\" = false");

        builder.Property(x => x.Id)
            .HasColumnName("product_item_id")
            .HasMaxLength(EntityConstant.UlidAbsoluteLength)
            .ValueGeneratedNever();

        builder.Property(x => x.Name)
            .HasColumnName("name")
            .HasMaxLength(ProductItemConstant.NameMaxLength)
            .IsRequired();

        builder.Property(x => x.Slug)
            .HasColumnName("slug")
            .HasMaxLength(ProductItemConstant.SlugMaxLength)
            .IsRequired();

        builder.Property(x => x.Tagline)
            .HasColumnName("tagline")
            .HasMaxLength(ProductItemConstant.TaglineMaxLength)
            .IsRequired();

        builder.Property(x => x.Description)
            .HasColumnName("description")
            .HasColumnType("text")
            .IsRequired();

        builder.Property(x => x.RevisionLimit)
            .HasColumnName("revision_limit")
            .IsRequired();

        builder.Property(x => x.Deliverables)
            .HasColumnName("deliverables")
            .HasColumnType("text")
            .HasMaxLength(ProductItemConstant.DeliverablesMaxLength)
            .IsRequired();

        builder.Property(x => x.TermsAndCondition)
            .HasColumnName("terms_and_condition")
            .HasColumnType("text")
            .HasMaxLength(ProductItemConstant.TermsAndConditionMaxLength)
            .IsRequired();

        builder.OwnsOne(x => x.Sku, sku =>
        {
            sku.Property(p => p.Value)
                .HasColumnName("sku")
                .HasMaxLength(SkuConstant.MaxLength)
                .IsRequired();

            sku.HasIndex(p => p.Value)
                .IsUnique()
                .HasFilter("\"is_deleted\" = false");
        });
        builder.Navigation(x => x.Sku).IsRequired();

        builder.OwnsOne(x => x.Price, price =>
        {
            price.Property(p => p.Amount)
                .HasColumnName("price_amount")
                .HasColumnType("numeric(18,2)")
                .IsRequired();

            price.Property(p => p.Currency)
                .HasColumnName("price_currency")
                .HasConversion<string>()
                .HasMaxLength(10)
                .IsRequired();
        });
        builder.Navigation(x => x.Price).IsRequired();

        builder.Property(x => x.IsFeatured)
            .HasColumnName("is_featured")
            .HasDefaultValue(false)
            .IsRequired();

        builder.Property(x => x.DisplayOrder)
            .HasColumnName("display_order")
            .IsRequired();

        builder.Property(x => x.RequiresPreOrder)
            .HasColumnName("requires_pre_order")
            .HasDefaultValue(false)
            .IsRequired();

        builder.Property(x => x.IsActive)
            .HasColumnName("is_active")
            .HasDefaultValue(true)
            .IsRequired();

        builder.Property(x => x.DeliveryEstimate)
            .HasColumnName("delivery_estimate")
            .HasMaxLength(ProductItemConstant.DeliveryEstimateMaxLength)
            .IsRequired();

        builder.Property(x => x.MetaTitle)
            .HasColumnName("meta_title")
            .HasMaxLength(ProductItemConstant.MetaTitleMaxLength)
            .IsRequired();

        builder.Property(x => x.MetaDescription)
            .HasColumnName("meta_description")
            .HasMaxLength(ProductItemConstant.MetaDescriptionMaxLength)
            .IsRequired();

        builder.OwnsOne(x => x.ThumbnailImage, image =>
        {
            image.Property(p => p.Url)
                .HasColumnName("thumbnail_image_url")
                .HasConversion(u => u.ToString(), s => new Uri(s))
                .HasMaxLength(2056)
                .IsRequired();

            image.Property(p => p.PublicId)
                .HasColumnName("thumbnail_image_public_id")
                .HasMaxLength(FileMetadataConstant.MaxPublicIdLength)
                .IsRequired();
        });
        builder.Navigation(x => x.ThumbnailImage).IsRequired();

        builder.Property(x => x.CreatedAt)
            .HasColumnName("created_at")
            .HasColumnType("timestamptz")
            .IsRequired();

        builder.Property(x => x.UpdatedAt)
            .HasColumnName("updated_at")
            .HasColumnType("timestamptz")
            .IsRequired(false);

        builder.Property(x => x.IsDeleted)
            .HasColumnName("is_deleted")
            .HasDefaultValue(false)
            .IsRequired();

        builder.Property(x => x.DeletedAt)
            .HasColumnName("deleted_at")
            .HasColumnType("timestamptz")
            .IsRequired(false);

        builder.Property(x => x.RowVersion)
            .HasColumnName("xmin")
            .HasColumnType("xid")
            .ValueGeneratedOnAddOrUpdate()
            .IsConcurrencyToken();

        builder.Ignore(x => x.DomainEvents);
    }
}
