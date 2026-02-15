namespace RateScope.Core;

public sealed class CompiledRuleSet
{
    public CompiledRuleSet(IReadOnlyList<CompiledRule> rules)
    {
        Rules = rules ?? throw new ArgumentNullException(nameof(rules));
    }

    public IReadOnlyList<CompiledRule> Rules { get; }
}
public sealed class CompiledRule
{
    public string PathName { get; init; } = default!;
    public string Path { get; init; } = default!;
    public List<CompiledRateScopeLimit> Limits { get; init; } = new();
}

public sealed class CompiledRateScopeLimit
{
    public string Rate { get; init; } = default!;
    public string Window { get; init; } = default!;
    public string Scope { get; init; } = default!; // e.g., "Ip"
}
