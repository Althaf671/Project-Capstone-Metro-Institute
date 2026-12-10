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
}