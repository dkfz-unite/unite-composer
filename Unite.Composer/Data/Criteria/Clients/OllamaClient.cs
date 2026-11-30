using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Logging;
using Unite.Composer.Clients;

namespace Unite.Composer.Data.Criteria.Clients;

/// <summary>
/// Client of a local Ollama server (native chat API, which allows to set the context size).
/// </summary>
public class OllamaClient : ICriteriaModelClient
{
    private const string DefaultHost = "http://localhost:11434";
    private const string DefaultModel = "qwen2.5:14b";
    private const int ContextSize = 16384;

    private readonly ICriteriaModelOptions _options;
    private readonly ILogger _logger;


    public OllamaClient(ICriteriaModelOptions options, ILogger logger)
    {
        _options = options;
        _logger = logger;
    }


    public async Task<string> Complete(string system, string user, Dictionary<string, JsonElement> schema)
    {
        using var httpClient = new JsonHttpClient(_options.Host ?? DefaultHost);

        var request = new
        {
            model = _options.Model ?? DefaultModel,
            stream = false,
            format = schema,
            options = new { temperature = 0, num_ctx = ContextSize },
            messages = new[]
            {
                new { role = "system", content = system },
                new { role = "user", content = user }
            }
        };

        var response = await httpClient.PostAsync<ChatResponse, object>("/api/chat", request);

        if (response.DoneReason != "stop")
        {
            _logger.LogWarning("Ollama stopped with reason '{reason}'", response.DoneReason);
            return null;
        }

        return response.Message?.Content;
    }


    private record ChatResponse
    {
        public ChatMessage Message { get; init; }

        [JsonPropertyName("done_reason")]
        public string DoneReason { get; init; }
    }

    private record ChatMessage
    {
        public string Content { get; init; }
    }
}
