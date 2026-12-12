using System.ComponentModel.DataAnnotations;
using Handcraft.Api.Modules.Catalog.Common.Constants;
using Handcraft.Api.SharedKernel.Constants;
using Microsoft.AspNetCore.Http;

namespace Handcraft.Api.Modules.Catalog.Contracts;

public sealed record CreateProductItemRequest
{
    [Required(ErrorMessage = "Nama item produk wajib diisi.")]
    [StringLength(ProductItemConstant.NameMaxLength, ErrorMessage = "Nama item produk maksimal {1} karakter.")]
    public string Name { get; init; } = string.Empty;

    [Required(ErrorMessage = "Slug wajib diisi.")]
    [StringLength(ProductItemConstant.SlugMaxLength, ErrorMessage = "Slug maksimal {1} karakter.")]
    public string Slug { get; init; } = string.Empty;

    [Required(ErrorMessage = "Tagline wajib diisi.")]
    [StringLength(ProductItemConstant.TaglineMaxLength, ErrorMessage = "Tagline maksimal {1} karakter.")]
    public string Tagline { get; init; } = string.Empty;

    [Required(ErrorMessage = "Deskripsi wajib diisi.")]
    [StringLength(ProductItemConstant.DescriptionMaxLength, ErrorMessage = "Deskripsi maksimal {1} karakter.")]
    public string Description { get; init; } = string.Empty;

    [Range(ProductItemConstant.RevisionLimitMin, int.MaxValue, ErrorMessage = "Batas revisi minimal {1}.")]
    public int RevisionLimit { get; init; }

    [Required(ErrorMessage = "Deliverables wajib diisi.")]
    [StringLength(ProductItemConstant.DeliverablesMaxLength, ErrorMessage = "Deliverables maksimal {1} karakter.")]
    public string Deliverables { get; init; } = string.Empty;

    [Required(ErrorMessage = "Syarat dan ketentuan wajib diisi.")]
    [StringLength(ProductItemConstant.TermsAndConditionMaxLength, ErrorMessage = "Syarat dan ketentuan maksimal {1} karakter.")]
    public string TermsAndCondition { get; init; } = string.Empty;

    [Required(ErrorMessage = "SKU wajib diisi.")]
    [StringLength(SkuConstant.MaxLength, ErrorMessage = "SKU maksimal {1} karakter.")]
    public string Sku { get; init; } = string.Empty;

    [Range(0, double.MaxValue, ErrorMessage = "Harga minimal {1}.")]
    public decimal PriceAmount { get; init; }

    [Required(ErrorMessage = "Mata uang wajib diisi.")]
    [StringLength(10, ErrorMessage = "Mata uang maksimal {1} karakter.")]
    public string PriceCurrency { get; init; } = "IDR";

    public bool IsFeatured { get; init; }

    [Range(ProductItemConstant.DisplayOrderMin, int.MaxValue, ErrorMessage = "Urutan tampil minimal {1}.")]
    public int DisplayOrder { get; init; }

    public bool RequiresPreOrder { get; init; }

    public bool IsActive { get; init; } = true;

    [Required(ErrorMessage = "Estimasi pengiriman wajib diisi.")]
    [StringLength(ProductItemConstant.DeliveryEstimateMaxLength, ErrorMessage = "Estimasi pengiriman maksimal {1} karakter.")]
    public string DeliveryEstimate { get; init; } = string.Empty;

    [Required(ErrorMessage = "Meta title wajib diisi.")]
    [StringLength(ProductItemConstant.MetaTitleMaxLength, ErrorMessage = "Meta title maksimal {1} karakter.")]
    public string MetaTitle { get; init; } = string.Empty;

    [Required(ErrorMessage = "Meta description wajib diisi.")]
    [StringLength(ProductItemConstant.MetaDescriptionMaxLength, ErrorMessage = "Meta description maksimal {1} karakter.")]
    public string MetaDescription { get; init; } = string.Empty;

    [Required(ErrorMessage = "Gambar thumbnail wajib diunggah.")]
    public IFormFile ThumbnailImage { get; init; } = null!;

    [Required(ErrorMessage = "ID kategori produk wajib diisi.")]
    [StringLength(EntityConstant.UlidAbsoluteLength, ErrorMessage = "ID kategori produk maksimal {1} karakter.")]
    public string ProductCategoryId { get; init; } = string.Empty;

    [Required(ErrorMessage = "Gambar produk wajib diunggah.")]
    [MinLength(1, ErrorMessage = "Minimal 1 gambar produk wajib diunggah.")]
    public IFormFile ProductImages { get; init; } = null!;
}

public sealed record EditProductItemRequest
{
    [Required(ErrorMessage = "Nama item produk wajib diisi.")]
    [StringLength(ProductItemConstant.NameMaxLength, ErrorMessage = "Nama item produk maksimal {1} karakter.")]
    public string Name { get; init; } = string.Empty;

    [Required(ErrorMessage = "Slug wajib diisi.")]
    [StringLength(ProductItemConstant.SlugMaxLength, ErrorMessage = "Slug maksimal {1} karakter.")]
    public string Slug { get; init; } = string.Empty;

    [Required(ErrorMessage = "Tagline wajib diisi.")]
    [StringLength(ProductItemConstant.TaglineMaxLength, ErrorMessage = "Tagline maksimal {1} karakter.")]
    public string Tagline { get; init; } = string.Empty;

    [Required(ErrorMessage = "Deskripsi wajib diisi.")]
    [StringLength(ProductItemConstant.DescriptionMaxLength, ErrorMessage = "Deskripsi maksimal {1} karakter.")]
    public string Description { get; init; } = string.Empty;

    [Range(ProductItemConstant.RevisionLimitMin, int.MaxValue, ErrorMessage = "Batas revisi minimal {1}.")]
    public int RevisionLimit { get; init; }

    [Required(ErrorMessage = "Deliverables wajib diisi.")]
    [StringLength(ProductItemConstant.DeliverablesMaxLength, ErrorMessage = "Deliverables maksimal {1} karakter.")]
    public string Deliverables { get; init; } = string.Empty;

    [Required(ErrorMessage = "Syarat dan ketentuan wajib diisi.")]
    [StringLength(ProductItemConstant.TermsAndConditionMaxLength, ErrorMessage = "Syarat dan ketentuan maksimal {1} karakter.")]
    public string TermsAndCondition { get; init; } = string.Empty;

    [Required(ErrorMessage = "SKU wajib diisi.")]
    [StringLength(SkuConstant.MaxLength, ErrorMessage = "SKU maksimal {1} karakter.")]
    public string Sku { get; init; } = string.Empty;

    [Range(0, double.MaxValue, ErrorMessage = "Harga minimal {1}.")]
    public decimal PriceAmount { get; init; }

    [Required(ErrorMessage = "Mata uang wajib diisi.")]
    [StringLength(10, ErrorMessage = "Mata uang maksimal {1} karakter.")]
    public string PriceCurrency { get; init; } = "IDR";

    public bool IsFeatured { get; init; }

    [Range(ProductItemConstant.DisplayOrderMin, int.MaxValue, ErrorMessage = "Urutan tampil minimal {1}.")]
    public int DisplayOrder { get; init; }

    public bool RequiresPreOrder { get; init; }

    public bool IsActive { get; init; }

    [Required(ErrorMessage = "Estimasi pengiriman wajib diisi.")]
    [StringLength(ProductItemConstant.DeliveryEstimateMaxLength, ErrorMessage = "Estimasi pengiriman maksimal {1} karakter.")]
    public string DeliveryEstimate { get; init; } = string.Empty;

    [Required(ErrorMessage = "Meta title wajib diisi.")]
    [StringLength(ProductItemConstant.MetaTitleMaxLength, ErrorMessage = "Meta title maksimal {1} karakter.")]
    public string MetaTitle { get; init; } = string.Empty;

    [Required(ErrorMessage = "Meta description wajib diisi.")]
    [StringLength(ProductItemConstant.MetaDescriptionMaxLength, ErrorMessage = "Meta description maksimal {1} karakter.")]
    public string MetaDescription { get; init; } = string.Empty;

    [Required(ErrorMessage = "Gambar thumbnail wajib diunggah.")]
    public IFormFile ThumbnailImage { get; init; } = null!;

    [Required(ErrorMessage = "ID kategori produk wajib diisi.")]
    [StringLength(EntityConstant.UlidAbsoluteLength, ErrorMessage = "ID kategori produk maksimal {1} karakter.")]
    public string ProductCategoryId { get; init; } = string.Empty;
}
