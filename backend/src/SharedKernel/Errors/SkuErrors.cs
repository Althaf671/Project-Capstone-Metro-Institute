using Handcraft.Api.SharedKernel.Enums;
using Handcraft.Api.SharedKernel.ValueObjects;

namespace Handcraft.Api.SharedKernel.Errors;

internal static class SkuErrors
{
    private const string Domain = nameof(Sku);

    public static readonly Error InvalidFormat = 
        Error.Create(
            ErrorType.BadRequest,
            $"{Domain}.InvalidFormat",
            "Kode SKU tidak valid.",
            Domain);

    public static readonly Error Required = 
        Error.Create(
            ErrorType.BadRequest,
            $"{Domain}.Required",
            "Kode SKU tidak boleh kosong.",
            Domain); 
}