

using Handcraft.Api.Modules.Portfolios.Domain.Entities;
using Handcraft.Api.SharedKernel.Constants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Handcraft.Api.Infrastructures.Persistance.Configurations;

internal sealed class PortfolioItemConfiguration : IEntityTypeConfiguration<PortfolioItem>
{
    public void Configure(EntityTypeBuilder<PortfolioItem> builder)
    {
        builder.ToTable("portfolio_item");
        builder.HasKey(x => x.Id);

        builder.HasIndex(x => x.PortfolioCategoryId)
            .HasFilter("\"is_deleted\" = false");

        builder.HasIndex(x => x.Slug)
            .IsUnique()
            .HasFilter("\"is_deleted\" = false"); ;

        builder.Property(x => x.Id)
            .HasColumnName("portfolio_item_id")
            .HasMaxLength(EntityConstant.UlidAbsoluteLength)
            .ValueGeneratedNever();

        builder.Property(x => x.Title)
            .HasColumnName("title")
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(x => x.Slug)
            .HasColumnName("slug")
            .HasMaxLength(180)
            .IsRequired();

        builder.Property(x => x.Description)
            .HasColumnName("description")
            .HasMaxLength(2000)
            .IsRequired();

        builder.OwnsOne(x => x.Image, image =>
        {
            image.Property(p => p.Url)
                .HasColumnName("portfolio_item_image_url")
                .HasConversion(u => u.ToString(), s => new Uri(s))
                .HasMaxLength(2056)
                .IsRequired();

            image.Property(p => p.PublicId)
                .HasColumnName("portfolio_item_image_public_id")
                .HasMaxLength(FileMetadataConstant.MaxPublicIdLength)
                .IsRequired();
        });
        builder.Navigation(x => x.Image).IsRequired();

        builder.Property(x => x.IsPublished)
            .HasColumnName("is_published")
            .IsRequired();

        builder.Property(x => x.DisplayOrder)
            .HasColumnName("display_order")
            .IsRequired();

        builder.Property(x => x.ViewCount)
            .HasColumnName("view_count")
            .IsRequired();

        builder.Property(x => x.PortfolioCategoryId)
            .HasColumnName("gallery_category_id")
            .HasMaxLength(EntityConstant.UlidAbsoluteLength)
            .IsRequired();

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

        builder.HasOne<PortfolioCategory>()
            .WithMany()
            .HasForeignKey(x => x.PortfolioCategoryId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);
    }
}