namespace RateScope.Core;

public sealed class RateScopeRule
{
    public string PathName { get; init; } = default!;
    public string Path { get; init; } = default!;
    public List<RateScopeLimit> Limits { get; init; } = new();
}
