using System.Text.RegularExpressions;

namespace Handcraft.Api.SharedKernel.Constants;

internal static partial class SkuConstant
{
    [GeneratedRegex(@"^[A-Z0-9]+(?:-[A-Z0-9]+)*$", RegexOptions.CultureInvariant)]
    public static partial Regex ValidSkuPattern();
    public const int MaxLength = 32;
}