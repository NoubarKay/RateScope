namespace RateScope.Core.Bootsrapper;

public static class RuleBootstrapper
{
    public static async Task<CompiledRuleSet> Build(string configPath)
    {
        var loader = new FileRuleLoader();
        var validator = new RuleFileValidator();

        var config = await loader.LoadAsync(configPath);

        validator.Validate(config);

        // Compile the config file into a runtime rule set
        var compiledRules = config.Rules
            .Select(r => new CompiledRule
            {
                PathName = r.PathName,
                Path = r.Path,
                Limits = r.Limits
                    .Select(l => new CompiledRateScopeLimit
                    {
                        Rate = l.Rate,
                        Window = l.Window,
                        Scope = l.Scope
                    })
                    .ToList()
            })
            .ToList();

        var ruleSet = new CompiledRuleSet(compiledRules);
        return ruleSet;
    }
}