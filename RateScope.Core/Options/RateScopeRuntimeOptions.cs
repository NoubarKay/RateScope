using RateScope.Core.Abstractions;

namespace RateScope.Core.Options;

public sealed class RateScopeRuntimeOptions : IRateScopeRuntimeOptions
{
    public string AppName { get; init; } = default!;
    public string ConfigFile { get; init; } = default!;
}
