using Handcraft.Api.Modules.Catalog.Domain;
using Handcraft.Api.SharedKernel.Enums;
using Handcraft.Api.SharedKernel.Errors;

namespace Handcraft.Api.Modules.Catalog.Common.Errors;

internal static class ProductItemErrors
{
    private const string Domain = nameof(ProductItem);

    public static readonly Error NotFound =
        Error.Create(
            ErrorType.NotFound,
            $"{Domain}.NotFound",
            "Produk tidak ditemukan.",
            Domain);

    public static readonly Error SelectedCategoryDoesntExist =
        Error.Create(
            ErrorType.NotFound,
            $"{Domain}.SelectedCategoryDoesntExist",
            "Kategori produk yang dipilih tidak ditemukan.",
            Domain);

    public static readonly Error NameDuplicated =
        Error.Create(
            ErrorType.Conflict,
            $"{Domain}.NameDuplicated",
            "Nama produk sudah digunakan.",
            Domain);

    public static readonly Error SlugDuplicated =
        Error.Create(
            ErrorType.Conflict,
            $"{Domain}.SlugDuplicated",
            "Slug produk sudah digunakan.",
            Domain);
}