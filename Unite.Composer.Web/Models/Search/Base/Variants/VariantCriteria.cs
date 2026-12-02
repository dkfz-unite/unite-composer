using System.ComponentModel;
using Unite.Indices.Search.Services.Filters.Criteria;

using IndicesVariantCriteria = Unite.Indices.Search.Services.Filters.Base.Variants.Criteria.VariantCriteria;

namespace Unite.Composer.Web.Models.Search.Base.Variants;

public record VariantCriteria
{
    [Description("Internal UNITE variant ID.")]
    public ValuesCriteria<int> Id { get; set; }

    [Description("Chromosome of the variant. Use strings 1 through 22, X, Y, or MT.")]
    public ValuesCriteria<string> Chromosome { get; set; }

    [Description("Genomic range in base pairs. Matches a variant start or end for SMs and CNVs, or a breakpoint for SVs.")]
    public RangeCriteria<double?> Position { get; set; }

    [Description("Variant length in base pairs.")]
    public RangeCriteria<int?> Length { get; set; }

    [Description("Symbol of a gene affected by the variant, such as TP53.")]
    public ValuesCriteria<string> Gene { get; set; }

    [Description("Impact of a variant consequence. Values are High, Moderate, Low, and Unknown.")]
    public ValuesCriteria<string> Impact { get; set; }

    [Description("Ensembl variant consequence term, such as missense_variant, frameshift_variant, or stop_gained.")]
    public ValuesCriteria<string> Effect { get; set; }


    protected void MapVariantFilters(IndicesVariantCriteria criteria)
    {
        criteria.Id = Id;

        criteria.Chromosome = Chromosome;
        criteria.Position = Position;
        criteria.Length = Length;

        criteria.Gene = Gene;
        criteria.Impact = Impact;
        criteria.Effect = Effect;
    }
}
