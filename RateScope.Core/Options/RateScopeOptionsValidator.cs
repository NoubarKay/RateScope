namespace RateScope.Core.Options;

public static class RateScopeOptionsValidator
{
    public static void Validate(RateScopeOptions options)
    {
        if (string.IsNullOrWhiteSpace(options.AppName))
        {
            throw new ArgumentException("AppName is required and cannot be null or whitespace.", nameof(options.AppName));
        }
        
        if (string.IsNullOrWhiteSpace(options.ConfigFile))
        {
            throw new ArgumentException("ConfigFile is required and cannot be null or whitespace.", nameof(options.ConfigFile));
        }
    }
}
