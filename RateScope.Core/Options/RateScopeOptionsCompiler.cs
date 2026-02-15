using RateScope.Core.Abstractions;

namespace RateScope.Core.Options;

public static class RateScopeOptionsCompiler
{
    public static IRateScopeRuntimeOptions Compile(RateScopeOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);

        // Options should be validated prior to compile, but keep this defensive
        var rawAppName = options.AppName ?? string.Empty;
        var rawFileName = options.ConfigFile ?? string.Empty;

        var appName = rawAppName.Trim().Replace(" ", "-").ToLowerInvariant();
        var fileName = rawFileName.Trim().Replace(" ", "-").ToLowerInvariant();
        return new RateScopeRuntimeOptions
        {
            AppName = appName,
            ConfigFile = fileName
        };
    }
}
