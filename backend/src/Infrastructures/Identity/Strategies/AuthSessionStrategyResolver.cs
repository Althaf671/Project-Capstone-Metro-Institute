namespace Handcraft.Api.Infrastructures.Identity.Strategies;

internal sealed class AuthSessionStrategyResolver : IAuthSessionStrategyResolver
{
    private readonly IReadOnlyDictionary<AuthSchemeKind, IAuthSessionStrategy> _strategies;

    public AuthSessionStrategyResolver(IEnumerable<IAuthSessionStrategy> strategies)
    {
        _strategies = strategies.ToDictionary(s => s.Scheme);
    }

    public IAuthSessionStrategy Resolve(AuthSchemeKind scheme)
    {
        if (_strategies.TryGetValue(scheme, out var strategy))
            return strategy;

        throw new NotSupportedException($"Auth scheme '{scheme}' tidak didukung.");
    }
}
