using System.Text.Json;

namespace RateScope.Core.Bootsrapper;

public sealed class FileRuleLoader
{
    public async Task<RateScopeConfig> LoadAsync(string path)
    {
        if (!File.Exists(path))
            throw new Exception($"RateScope config file not found at '{path}'");
        
        var json = await File.ReadAllTextAsync(path);

        var config = JsonSerializer.Deserialize<RateScopeConfig>(
            json,
            new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                ReadCommentHandling = JsonCommentHandling.Skip,
                AllowTrailingCommas = true
            });

        if (config is null)
            throw new Exception("Failed to deserialize ratescope.json");

        return config;
    }
}