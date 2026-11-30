using System.Text.Json;

namespace Unite.Composer.Web.Models;

public record GenerateCriteriaModel
{
    /// <summary>
    /// Portal page the user searches on, e.g. "donors" or "sms".
    /// </summary>
    public string Domain { get; init; }

    /// <summary>
    /// Natural-language request.
    /// </summary>
    public string Text { get; init; }

    /// <summary>
    /// Current criteria to refine, if any.
    /// </summary>
    public JsonElement? Criteria { get; init; }
}
