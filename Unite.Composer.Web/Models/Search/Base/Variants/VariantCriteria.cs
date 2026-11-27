using Unite.Indices.Search.Services.Filters.Criteria;

using IndicesVariantCriteria = Unite.Indices.Search.Services.Filters.Base.Variants.Criteria.VariantCriteria;

namespace Unite.Composer.Web.Models.Search.Base.Variants;

public record VariantCriteria
{
    public ValuesCriteria<int> Id { get; set; }

    public ValuesCriteria<string> Chromosome { get; set; }
    public RangeCriteria<double?> Position { get; set; }
    public RangeCriteria<int?> Length { get; set; }

    public ValuesCriteria<string> Gene { get; set; }
    public ValuesCriteria<string> Impact { get; set; }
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
