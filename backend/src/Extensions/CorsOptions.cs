namespace Handcraft.Api.Extensions;

internal sealed class CorsOptions
{
    public const string SectionName = "Cors";
    public const string PolicyName = "HandcraftCorsPolicy";

    public string[] AllowedOrigins { get; init; } = ["http://localhost:5173"];
}
