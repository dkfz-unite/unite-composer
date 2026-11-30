using System.Text.Json;

namespace Unite.Composer.Data.Criteria.Models;

public class CriteriaResult
{
    /// <summary>
    /// Generated criteria in the format of the search criteria.
    /// </summary>
    public JsonElement Criteria { get; set; }

    /// <summary>
    /// How the request was interpreted.
    /// </summary>
    public string Explanation { get; set; }

    /// <summary>
    /// Parts of the request which could not be applied.
    /// </summary>
    public string[] Unsupported { get; set; }
}
