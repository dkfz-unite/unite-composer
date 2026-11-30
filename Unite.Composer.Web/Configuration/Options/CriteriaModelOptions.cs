using Unite.Composer.Data.Criteria;

namespace Unite.Composer.Web.Configuration.Options;

public class CriteriaModelOptions : ICriteriaModelOptions
{
    public string Provider => Environment.GetEnvironmentVariable("UNITE_AI_PROVIDER")?.ToLower();
    public string Host => Environment.GetEnvironmentVariable("UNITE_AI_HOST");
    public string ApiKey => Environment.GetEnvironmentVariable("UNITE_AI_API_KEY");
    public string Model => Environment.GetEnvironmentVariable("UNITE_AI_MODEL");
}
