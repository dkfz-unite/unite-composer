using System.Text.Json.Serialization;
using Unite.Data.Entities.Omics.Enums;

namespace Unite.Composer.Clients.Ensembl.Resources;

public record ChromosomeResource
{
    [JsonPropertyName("name")]
    public Chromosome Name { get; set; }

    [JsonPropertyName("length")]
    public int Length { get; set; }

    [JsonPropertyName("centromere")]
    public CentromereResource Centromere { get; set; }
}

public record CentromereResource
{
    [JsonPropertyName("start")]
    public int Start { get; set; }

    [JsonPropertyName("end")]
    public int End { get; set; }
}
