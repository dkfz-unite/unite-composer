using System.Text.Json;

namespace Unite.Composer.Data.Criteria.Clients;

public interface ICriteriaModelClient
{
    /// <summary>
    /// Sends the prompt to the model and returns its JSON answer, matching the given schema.
    /// </summary>
    /// <returns>JSON answer or null, if the model did not complete the answer.</returns>
    Task<string> Complete(string system, string user, Dictionary<string, JsonElement> schema);
}
