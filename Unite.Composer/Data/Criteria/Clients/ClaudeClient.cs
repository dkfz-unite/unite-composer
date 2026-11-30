using System.Text.Json;
using Anthropic;
using Anthropic.Models.Beta.Messages;
using Microsoft.Extensions.Logging;

namespace Unite.Composer.Data.Criteria.Clients;

public class ClaudeClient : ICriteriaModelClient
{
    private const string DefaultModel = "claude-opus-5-5";

    private readonly ICriteriaModelOptions _options;
    private readonly ILogger _logger;


    public ClaudeClient(ICriteriaModelOptions options, ILogger logger)
    {
        _options = options;
        _logger = logger;
    }


    public async Task<string> Complete(string system, string user, Dictionary<string, JsonElement> schema)
    {
        var client = new AnthropicClient { ApiKey = _options.ApiKey };

        var response = await client.Beta.Messages.Create(new MessageCreateParams
        {
            Model = _options.Model ?? DefaultModel,
            MaxTokens = 16000,
            Betas = ["server-side-fallback-2026-07-01"],
            Fallbacks = new Default(),
            OutputConfig = new BetaOutputConfig
            {
                Effort = "medium",
                Format = new BetaJsonOutputFormat { Schema = schema }
            },
            System = system,
            Messages = [new BetaUserMessageParam { Content = user }]
        });

        if (response.StopReason != BetaStopReason.EndTurn)
        {
            _logger.LogWarning("Claude stopped with reason '{reason}'", response.StopReason);
            return null;
        }

        return string.Concat(response.Content.Select(block => block.Value).OfType<BetaTextBlock>().Select(block => block.Text));
    }
}
