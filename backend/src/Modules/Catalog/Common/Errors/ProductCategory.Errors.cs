using Handcraft.Api.Modules.Catalog.Domain;
using Handcraft.Api.SharedKernel.Enums;
using Handcraft.Api.SharedKernel.Errors;

namespace Handcraft.Api.Modules.Catalog.Common.Errors;

internal static class ProductCategoryErrors
{
    private const string Domain = nameof(ProductCategory);

    public static readonly Error NotFound = 
        Error.Create(
            ErrorType.NotFound,
            $"{Domain}.NotFound",
            "Kategori produk ini tidak ditemukan.",
            Domain);

    public static readonly Error NameDuplicated =
        Error.Create(
            ErrorType.Conflict,
            $"{Domain}.NameDuplicated",
            "Nama kategori produk sudah digunakan.",
            Domain);

    public static readonly Error SlugDuplicated =
        Error.Create(
            ErrorType.Conflict,
            $"{Domain}.SlugDuplicated",
            "Slug kategori produk sudah digunakan.",
            Domain);

    public static readonly Error CurrentlyInUse =
        Error.Create(
            ErrorType.Conflict,
            $"{Domain}.CurrentlyInUse",
            "Kategori produk sedang digunakan oleh item produk dan tidak dapat dihapus.",
            Domain);
}