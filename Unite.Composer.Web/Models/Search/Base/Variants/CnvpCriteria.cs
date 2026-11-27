using Unite.Indices.Search.Services.Filters.Criteria;

using IndicesCnvProfileCriteria = Unite.Indices.Search.Services.Filters.Base.Variants.Criteria.CnvProfileCriteria;

namespace Unite.Composer.Web.Models.Search.Base.Variants;

public record CnvpCriteria
{
    public ValuesCriteria<int> SpecimenId { get; set; }
    public ValuesCriteria<string> Chromosome { get; set; }
    public ValuesCriteria<string> ChromosomeArm { get; set; }
    public RangeCriteria<float?> Gain { get; set; }
    public RangeCriteria<float?> Loss { get; set; }
    public RangeCriteria<float?> Neutral { get; set; }


    internal IndicesCnvProfileCriteria ToIndicesCriteria()
    {
        return new IndicesCnvProfileCriteria
        {
            SpecimenId = SpecimenId,
            Chromosome = Chromosome,
            ChromosomeArm = ChromosomeArm,
            Gain = Gain,
            Loss = Loss,
            Neutral = Neutral
        };
    }
}
