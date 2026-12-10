using Handcraft.Api.Modules.Catalog.Common.Constants;
using Handcraft.Api.Modules.Catalog.Domain;
using Handcraft.Api.SharedKernel.Constants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Handcraft.Api.Infrastructures.Persistance.Configurations;

internal sealed class ProductImageConfiguration : IEntityTypeConfiguration<ProductImage>
{
    public void Configure(EntityTypeBuilder<ProductImage> builder)
    {
        builder.ToTable("product_image", t =>
        {
            t.HasCheckConstraint(
                "ck_product_image_display_order_non_negative",
                $"\"display_order\" >= {ProductImageConstant.DisplayOrderMin}");
        });

        builder.HasKey(x => x.Id);

        builder.HasIndex(x => x.ProductItemId);

        builder.Property(x => x.Id)
            .HasColumnName("product_image_id")
            .HasMaxLength(EntityConstant.UlidAbsoluteLength)
            .ValueGeneratedNever();

        builder.Property(x => x.Name)
            .HasColumnName("name")
            .HasMaxLength(ProductImageConstant.NameMaxLength)
            .IsRequired();

        builder.OwnsOne(x => x.Image, image =>
        {
            image.Property(p => p.Url)
                .HasColumnName("product_image_url")
                .HasConversion(u => u.ToString(), s => new Uri(s))
                .HasMaxLength(2056)
                .IsRequired();

            image.Property(p => p.PublicId)
                .HasColumnName("product_image_public_id")
                .HasMaxLength(FileMetadataConstant.MaxPublicIdLength)
                .IsRequired();
        });
        builder.Navigation(x => x.Image).IsRequired();

        builder.Property(x => x.Description)
            .HasColumnName("description")
            .HasMaxLength(ProductImageConstant.DescriptionMaxLength)
            .IsRequired();

        builder.Property(x => x.DisplayOrder)
            .HasColumnName("display_order")
            .IsRequired();

        builder.Property(x => x.ProductItemId)
            .HasColumnName("product_item_id")
            .HasMaxLength(EntityConstant.UlidAbsoluteLength)
            .IsRequired();

        builder.HasOne<ProductItem>()
            .WithMany()
            .HasForeignKey(x => x.ProductItemId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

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
