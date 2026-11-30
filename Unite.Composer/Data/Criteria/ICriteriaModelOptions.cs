namespace Unite.Composer.Data.Criteria;

public interface ICriteriaModelOptions
{
    /// <summary>
    /// Model provider: "claude" or "ollama".
    /// </summary>
    string Provider { get; }

    /// <summary>
    /// Provider host (Ollama only).
    /// </summary>
    string Host { get; }

    /// <summary>
    /// Provider API key (Claude only).
    /// </summary>
    string ApiKey { get; }

    /// <summary>
    /// Model name.
    /// </summary>
    string Model { get; }
}
