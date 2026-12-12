using Ganss.Xss;

namespace Handcraft.Api.SharedKernel.Helpers;

public static class InputSanitizer
{
    private static readonly HtmlSanitizer PlainTextSanitizer = CreatePlainTextSanitizer();

    private static HtmlSanitizer CreatePlainTextSanitizer()
    {
        var sanitizer = new HtmlSanitizer();
        sanitizer.AllowedTags.Clear();
        sanitizer.AllowedAttributes.Clear();
        sanitizer.AllowedCssProperties.Clear();
        sanitizer.AllowedSchemes.Clear();
        return sanitizer;
    }

    public static string SanitizePlainText(this string? input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return string.Empty;

        return PlainTextSanitizer.Sanitize(input).Trim();
    }
}