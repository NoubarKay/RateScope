namespace RateScope.Core;

public sealed class RateScopeLimit
{
    public string Rate { get; init; } = default!;
    public string Window { get; init; } = default!;
    public string Scope { get; init; } = default!; // e.g., "Ip"
}
