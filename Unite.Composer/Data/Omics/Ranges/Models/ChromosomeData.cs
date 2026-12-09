using System.Text.Json.Serialization;
using Unite.Composer.Clients.Ensembl.Resources;

namespace Unite.Composer.Data.Omics.Ranges.Models;

public record ChromosomeData
{
    /// <summary>
    /// Chromosome number (X is 23, Y is 24).
    /// </summary>
    [JsonPropertyName("c")]
    public int Chr { get; set; }

    /// <summary>
    /// Chromosome length.
    /// </summary>
    [JsonPropertyName("l")]
    public int Length { get; set; }

    /// <summary>
    /// Centromere start and end, separating the short (p) and long (q) arms.
    /// </summary>
    [JsonPropertyName("cen")]
    public int[] Centromere { get; set; }


    public ChromosomeData(ChromosomeResource resource)
    {
        Chr = (int)resource.Name;
        Length = resource.Length;
        Centromere = resource.Centromere != null ? [resource.Centromere.Start, resource.Centromere.End] : null;
    }
}
