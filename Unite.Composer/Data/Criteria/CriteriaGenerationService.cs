using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.Extensions.Logging;
using Unite.Composer.Data.Criteria.Clients;
using Unite.Composer.Data.Criteria.Models;
using Unite.Indices.Search.Services.Filters.Criteria;

namespace Unite.Composer.Data.Criteria;

/// <summary>
/// Experimental: translates a natural-language request into search criteria with a language model.
/// </summary>
public class CriteriaGenerationService
{
    private const string PromptResource = "Unite.Composer.Data.Criteria.Prompts.system.md";

    private static readonly string[] _groups =
    [
        "donor", "mr", "material", "line", "organoid", "xenograft",
        "gene", "protein", "sm", "cnv", "sv", "cnvProfile"
    ];

    private static readonly string _systemPrompt = LoadPrompt();
    private static readonly JsonSerializerOptions _jsonOptions = new(JsonSerializerDefaults.Web)
    {
        UnmappedMemberHandling = System.Text.Json.Serialization.JsonUnmappedMemberHandling.Disallow
    };

    private readonly ICriteriaModelOptions _options;
    private readonly ICriteriaModelClient _client;
    private readonly ILogger _logger;


    public CriteriaGenerationService(ICriteriaModelOptions options, ILogger<CriteriaGenerationService> logger)
    {
        _options = options;
        _logger = logger;

        _client = options.Provider switch
        {
            "claude" => new ClaudeClient(options, logger),
            "ollama" => new OllamaClient(options, logger),
            _ => null
        };
    }


    public bool IsConfigured => _client != null && (_options.Provider != "claude" || !string.IsNullOrWhiteSpace(_options.ApiKey));

    /// <summary>
    /// Generates criteria for the given request.
    /// </summary>
    /// <param name="domain">Portal page the user searches on (search target).</param>
    /// <param name="text">Natural-language request.</param>
    /// <param name="criteria">Current criteria (JSON) to refine, if any.</param>
    /// <returns>Generated criteria or null, if the model could not produce valid criteria.</returns>
    public async Task<CriteriaResult> Generate(string domain, string text, string criteria)
    {
        var message = CreateUserMessage(domain, text, criteria);
        var output = await _client.Complete(_systemPrompt, message, GetResultSchema());
        var (answer, error) = Read(output);

        if (error != null)
        {
            // One retry with the error, smaller models often fix their answer.
            _logger.LogInformation("Generated criteria are not valid, retrying: {error}", error);

            output = await _client.Complete(_systemPrompt, CreateRetryMessage(message, output, error), GetResultSchema());
            (answer, error) = Read(output);
        }

        if (answer == null)
        {
            _logger.LogWarning("Could not generate criteria: {error}; {output}", error, output);
            return null;
        }

        if (error != null)
        {
            // Keeps what is valid, the user sees what was ignored.
            _logger.LogWarning("Generated criteria are partially valid: {output}", output);

            var ignored = RemoveInvalidCriteria(answer.Criteria);
            Normalize(answer.Criteria);
            answer.Unsupported.AddRange(ignored.Select(path => $"criterion '{path}'"));
        }

        return new CriteriaResult
        {
            Criteria = JsonSerializer.SerializeToElement(answer.Criteria),
            Explanation = answer.Explanation,
            Unsupported = answer.Unsupported.ToArray()
        };
    }


    private static string CreateUserMessage(string domain, string text, string criteria)
    {
        var current = string.IsNullOrWhiteSpace(criteria) ? "{}" : criteria;

        return $"""
            Search target (portal page): {domain}

            Current criteria:
            {current}

            Request:
            {text}
            """;
    }

    private static string CreateRetryMessage(string message, string output, string error)
    {
        return $"""
            {message}

            Your previous answer was not valid: {error}
            Previous answer:
            {output}

            Answer again with valid criteria.
            """;
    }

    /// <summary>
    /// Reads the answer of the model.
    /// </summary>
    /// <returns>Answer (null, if it can not be read) and validation error of its criteria, if any.</returns>
    private static (Answer Answer, string Error) Read(string output)
    {
        if (string.IsNullOrWhiteSpace(output))
            return (null, "The answer is empty.");

        try
        {
            var root = JsonNode.Parse(output).AsObject();
            var criteriaNode = root["criteria"];
            var explanation = root["explanation"]?.GetValue<string>();
            var unsupported = root["unsupported"] is JsonArray array
                ? array.Select(item => item?.GetValue<string>()).Where(item => !string.IsNullOrWhiteSpace(item)).ToList()
                : [];

            // Claude returns the criteria as a JSON string, other models as an object.
            if (criteriaNode is JsonValue value && value.TryGetValue<string>(out var criteriaJson))
                criteriaNode = string.IsNullOrWhiteSpace(criteriaJson) ? new JsonObject() : JsonNode.Parse(criteriaJson);

            var answer = new Answer { Criteria = Normalize(criteriaNode?.AsObject() ?? new JsonObject()), Explanation = explanation, Unsupported = unsupported };
            var invalidPath = FindInvalidCriterion(answer.Criteria);

            var error = invalidPath == null ? null
                : $"'{invalidPath}' is not a valid criterion there. Check the group each criterion belongs to and its value format "
                + "(tumor characteristics such as IDH, MGMT or grade belong to \"material\", not to \"donor\").";

            return (answer, error);
        }
        catch (Exception exception) when (exception is JsonException or InvalidOperationException)
        {
            return (null, exception.Message);
        }
    }

    /// <summary>
    /// Fixes common structural mistakes of smaller models: moves groups nested into other groups
    /// (e.g. "material.cnv") to the top level and removes criteria without values and empty groups.
    /// </summary>
    private static JsonObject Normalize(JsonObject criteria)
    {
        foreach (var (name, node) in criteria.ToArray())
        {
            if (node is not JsonObject group)
                continue;

            // Criteria like "sm.gene" share names with groups, but criteria always have a value, groups never do.
            foreach (var nestedName in _groups.Where(nestedName => group[nestedName] is JsonObject nested && !nested.ContainsKey("value")))
            {
                var nested = group[nestedName].AsObject();
                group.Remove(nestedName);

                if (criteria[nestedName] is not JsonObject target)
                    criteria[nestedName] = target = new JsonObject();

                foreach (var (key, value) in nested.ToArray())
                {
                    nested.Remove(key);
                    target.TryAdd(key, value);
                }
            }
        }

        foreach (var (name, node) in criteria.ToArray())
        {
            if (node is not JsonObject group)
                continue;

            // Criteria without a value do not filter anything.
            foreach (var (criterionName, criterion) in group.ToArray())
            {
                if (criterion is JsonObject criterionObject && criterionObject["value"] == null)
                    group.Remove(criterionName);
            }

            if (group.Count == 0)
                criteria.Remove(name);
        }

        return criteria;
    }

    /// <summary>
    /// Validates the criteria against the search criteria model.
    /// </summary>
    /// <returns>Path of the first invalid criterion or null, if criteria are valid.</returns>
    private static string FindInvalidCriterion(JsonObject criteria)
    {
        try
        {
            criteria.Deserialize<SearchCriteria>(_jsonOptions);
            return null;
        }
        catch (JsonException exception)
        {
            var path = exception.Path?.TrimStart('$', '.') ?? "";
            var index = path.IndexOf('[');
            return index < 0 ? path : path[..index];
        }
    }

    /// <summary>
    /// Removes invalid criteria one by one.
    /// </summary>
    /// <returns>Paths of the removed criteria.</returns>
    private static List<string> RemoveInvalidCriteria(JsonObject criteria)
    {
        var removed = new List<string>();

        for (var path = FindInvalidCriterion(criteria); path != null; path = FindInvalidCriterion(criteria))
        {
            var segments = path.Split('.', StringSplitOptions.RemoveEmptyEntries);

            if (segments.Length == 0 || removed.Count >= 20)
            {
                // Nothing left to remove, the whole criteria are invalid.
                criteria.Clear();
                break;
            }

            var parent = segments[..^1].Aggregate((JsonNode)criteria, (node, segment) => node?[segment]) as JsonObject;

            if (parent == null || !parent.Remove(segments[^1]))
            {
                criteria.Remove(segments[0]);
                removed.Add(segments[0]);
            }
            else
            {
                removed.Add(path);
            }
        }

        return removed;
    }

    /// <summary>
    /// Claude structured outputs do not allow free-form objects, so there the criteria are a JSON string.
    /// </summary>
    private Dictionary<string, JsonElement> GetResultSchema()
    {
        object criteriaSchema = _options.Provider == "claude"
            ? new { type = "string", description = "Search criteria JSON" }
            : new { type = "object" };

        return new()
        {
            ["type"] = JsonSerializer.SerializeToElement("object"),
            ["properties"] = JsonSerializer.SerializeToElement(new
            {
                criteria = criteriaSchema,
                explanation = new { type = "string" },
                unsupported = new { type = "array", items = new { type = "string" } }
            }),
            ["required"] = JsonSerializer.SerializeToElement(new[] { "criteria", "explanation", "unsupported" }),
            ["additionalProperties"] = JsonSerializer.SerializeToElement(false)
        };
    }

    private static string LoadPrompt()
    {
        using var stream = typeof(CriteriaGenerationService).Assembly.GetManifestResourceStream(PromptResource);
        using var reader = new StreamReader(stream);

        return reader.ReadToEnd();
    }


    private class Answer
    {
        public JsonObject Criteria { get; set; }
        public string Explanation { get; set; }
        public List<string> Unsupported { get; set; }
    }
}
