using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using RateScope.Core.Abstractions;
using RateScope.Core.Bootsrapper;
using RateScope.Core.Options;

namespace RateScope.Core.DependencyInjection;

public static class DependencyInjection
{
    public static async Task<IServiceCollection> AddRateScope(
        this IServiceCollection services,
        Action<RateScopeOptions> setupOptions)
    {
        if (services is null) throw new ArgumentNullException(nameof(services));
        if (setupOptions is null) throw new ArgumentNullException(nameof(setupOptions));

        var logger = CreateLogger(services);

        var compiledOptions = services.BuildRuntimeOptions(setupOptions);

        logger.LogInformation("RateScope initialized for app '{AppName}'", compiledOptions.AppName);
        logger.LogInformation("RateScope config file: '{ConfigFile}'", compiledOptions.ConfigFile);
        
        
        var rules = await RuleBootstrapper.Build(compiledOptions.ConfigFile);
        
        logger.LogInformation("RateScope loaded {Count} rate limit rules.",
            rules.Rules.Count);
        
        return services;
    }
    
    private static IRateScopeRuntimeOptions BuildRuntimeOptions(this IServiceCollection services,
        Action<RateScopeOptions> configure)
    {
        if (services is null) throw new ArgumentNullException(nameof(services));
        if (configure is null) throw new ArgumentNullException(nameof(configure));
        var options = new RateScopeOptions();
        configure(options);

        // Validate
        RateScopeOptionsValidator.Validate(options);

        // Compile to runtime model
        var compiledActions = RateScopeOptionsCompiler.Compile(options);
        services.AddSingleton(compiledActions);

        return compiledActions;
    }
    
    private static ILogger CreateLogger(IServiceCollection services)
    {
        var provider = services.BuildServiceProvider();
        var factory = provider.GetService<ILoggerFactory>();

        return factory?.CreateLogger("RateScope") 
               ?? NullLogger.Instance;
    }
}
