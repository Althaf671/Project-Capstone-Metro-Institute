

namespace Handcraft.Api.Configurations;

internal sealed class FeatureManagementOptions
{
    public const string SectionName = "FeatureManagement";

    public bool TwoFactor { get; init; }
    public bool AccountSettings { get; init; }
    public bool ChangePassword { get; init; }
}