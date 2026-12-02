using System.ComponentModel;
using Unite.Indices.Search.Services.Filters.Criteria;

using IndicesCnvProfileCriteria = Unite.Indices.Search.Services.Filters.Base.Variants.Criteria.CnvProfileCriteria;

namespace Unite.Composer.Web.Models.Search.Base.Variants;

public record CnvpCriteria
{
    [Description("Internal UNITE ID of the specimen with the CNV profile.")]
    public ValuesCriteria<int> SpecimenId { get; set; }

    [Description("Chromosome of the copy number profile. Use strings 1 through 22, X, Y, or MT.")]
    public ValuesCriteria<string> Chromosome { get; set; }

    [Description("Chromosome arm. Use P for the short arm or Q for the long arm.")]
    public ValuesCriteria<string> ChromosomeArm { get; set; }

    [Description("Fraction of the chromosome arm with copy number gain, on a scale from 0 to 1.")]
    public RangeCriteria<float?> Gain { get; set; }

    [Description("Fraction of the chromosome arm with copy number loss, on a scale from 0 to 1.")]
    public RangeCriteria<float?> Loss { get; set; }

    [Description("Fraction of the chromosome arm with unchanged copy number, on a scale from 0 to 1.")]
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
