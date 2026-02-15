namespace RateScope.Core.Abstractions;

public interface IRateScopeRuntimeOptions
{
    string AppName { get; }
    string ConfigFile { get; }
}
