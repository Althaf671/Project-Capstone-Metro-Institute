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
}