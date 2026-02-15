namespace RateScope.Core;

public sealed class RateScopeConfig
{
    public List<RateScopeRule> Rules { get; init; } = new();
}
