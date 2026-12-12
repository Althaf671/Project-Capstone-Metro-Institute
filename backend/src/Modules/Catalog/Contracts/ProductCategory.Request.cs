using System.ComponentModel.DataAnnotations;
using Handcraft.Api.Modules.Catalog.Common.Constants;

namespace Handcraft.Api.Modules.Catalog.Contracts;

public sealed record CreateProductCategoryRequest
{
    [Required(ErrorMessage = "Nama kategori wajib diisi.")]
    [StringLength(ProductCategoryConstant.NameMaxLength, ErrorMessage = "Nama kategori maksimal {1} karakter.")]
    public string Name { get; init; } = string.Empty;

    [Required(ErrorMessage = "Slug wajib diisi.")]
    [StringLength(ProductCategoryConstant.SlugMaxLength, ErrorMessage = "Slug maksimal {1} karakter.")]
    public string Slug { get; init; } = string.Empty;

    [Required(ErrorMessage = "Deskripsi wajib diisi.")]
    [StringLength(ProductCategoryConstant.DescriptionMaxLength, ErrorMessage = "Deskripsi maksimal {1} karakter.")]
    public string Description { get; init; } = string.Empty;

    [Required(ErrorMessage = "Tagline wajib diisi.")]
    [StringLength(ProductCategoryConstant.TaglineMaxLength, ErrorMessage = "Tagline maksimal {1} karakter.")]
    public string TagLine { get; init; } = string.Empty;

    public bool IsFeatured { get; init; }

    [Range(ProductCategoryConstant.DisplayOrderMin, int.MaxValue, ErrorMessage = "Urutan tampil minimal {1}.")]
    public int DisplayOrder { get; init; }

    public bool IsActive { get; init; } = true;

    [Required(ErrorMessage = "Meta title wajib diisi.")]
    [StringLength(ProductCategoryConstant.MetaTitleMaxLength, ErrorMessage = "Meta title maksimal {1} karakter.")]
    public string MetaTitle { get; init; } = string.Empty;

    [Required(ErrorMessage = "Meta description wajib diisi.")]
    [StringLength(ProductCategoryConstant.MetaDescriptionMaxLength, ErrorMessage = "Meta description maksimal {1} karakter.")]
    public string MetaDescription { get; init; } = string.Empty;

    [Required(ErrorMessage = "Gambar kategori wajib diunggah.")]
    public IFormFile Image { get; init; } = null!;
}

public sealed record EditProductCategoryRequest
{
    [Required(ErrorMessage = "Nama kategori wajib diisi.")]
    [StringLength(ProductCategoryConstant.NameMaxLength, ErrorMessage = "Nama kategori maksimal {1} karakter.")]
    public string Name { get; init; } = string.Empty;

    [Required(ErrorMessage = "Slug wajib diisi.")]
    [StringLength(ProductCategoryConstant.SlugMaxLength, ErrorMessage = "Slug maksimal {1} karakter.")]
    public string Slug { get; init; } = string.Empty;

    [Required(ErrorMessage = "Deskripsi wajib diisi.")]
    [StringLength(ProductCategoryConstant.DescriptionMaxLength, ErrorMessage = "Deskripsi maksimal {1} karakter.")]
    public string Description { get; init; } = string.Empty;

    [Required(ErrorMessage = "Tagline wajib diisi.")]
    [StringLength(ProductCategoryConstant.TaglineMaxLength, ErrorMessage = "Tagline maksimal {1} karakter.")]
    public string TagLine { get; init; } = string.Empty;

    public bool IsFeatured { get; init; }

    [Range(ProductCategoryConstant.DisplayOrderMin, int.MaxValue, ErrorMessage = "Urutan tampil minimal {1}.")]
    public int DisplayOrder { get; init; }

    public bool IsActive { get; init; }

    [Required(ErrorMessage = "Meta title wajib diisi.")]
    [StringLength(ProductCategoryConstant.MetaTitleMaxLength, ErrorMessage = "Meta title maksimal {1} karakter.")]
    public string MetaTitle { get; init; } = string.Empty;

    [Required(ErrorMessage = "Meta description wajib diisi.")]
    [StringLength(ProductCategoryConstant.MetaDescriptionMaxLength, ErrorMessage = "Meta description maksimal {1} karakter.")]
    public string MetaDescription { get; init; } = string.Empty;

    public IFormFile? Image { get; init; }
}
