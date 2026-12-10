

using Handcraft.Api.Modules.Billing.Domain.Entities;
using Handcraft.Api.Modules.StudioServices.Domain.Entities;
using Handcraft.Api.SharedKernel.Constants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Handcraft.Api.Infrastructures.Persistance.Configurations;

internal sealed class InvoiceItemConfiguration : IEntityTypeConfiguration<InvoiceItem>
{
    public void Configure(EntityTypeBuilder<InvoiceItem> builder)
    {
        builder.ToTable("invoice_item");
        builder.HasKey(x => x.Id);

        builder.HasIndex(x => x.InvoiceId);

        builder.Property(x => x.Id)
            .HasColumnName("invoice_item_id")
            .HasMaxLength(EntityConstant.UlidAbsoluteLength)
            .ValueGeneratedNever();

        builder.Property(x => x.InvoiceId)
            .HasColumnName("invoice_id")
            .HasMaxLength(EntityConstant.UlidAbsoluteLength)
            .IsRequired();

        builder.Property(x => x.StudioPackageId)
            .HasColumnName("studio_package_id")
            .HasMaxLength(EntityConstant.UlidAbsoluteLength)
            .IsRequired(false);

        builder.Property(x => x.ServiceName)
            .HasColumnName("service_name")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.PackageName)
            .HasColumnName("package_name")
            .HasMaxLength(150)
            .IsRequired();

        builder.OwnsOne(x => x.UnitPrice, unitPrice =>
        {
            unitPrice.Property(p => p.Amount)
                .HasColumnName("invoice_item_unit_price_amount")
                .HasColumnType("numeric(18,2)")
                .IsRequired();

            unitPrice.Property(p => p.Currency)
                .HasColumnName("invoice_item_unit_price_currency")
                .HasConversion<string>()
                .HasMaxLength(10)
                .IsRequired();
        });
        builder.Navigation(x => x.UnitPrice).IsRequired();

        builder.Property(x => x.Quantity)
            .HasColumnName("quantity")
            .IsRequired();

        builder.Property(x => x.DurationInMinutes)
            .HasColumnName("duration_in_minutes")
            .IsRequired(false);

        builder.OwnsOne(x => x.Subtotal, subtotal =>
        {
            subtotal.Property(p => p.Amount)
                .HasColumnName("invoice_item_subtotal_amount")
                .HasColumnType("numeric(18,2)")
                .IsRequired();

            subtotal.Property(p => p.Currency)
                .HasColumnName("invoice_item_subtotal_currency")
                .HasConversion<string>()
                .HasMaxLength(10)
                .IsRequired();
        });
        builder.Navigation(x => x.Subtotal).IsRequired();

        builder.HasOne<Invoice>()
            .WithMany()
            .HasForeignKey(x => x.InvoiceId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<StudioPackage>()
            .WithMany()
            .HasForeignKey(x => x.StudioPackageId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
