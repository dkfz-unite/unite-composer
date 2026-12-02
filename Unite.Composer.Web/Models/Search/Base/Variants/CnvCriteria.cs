using System.ComponentModel;
using Unite.Indices.Search.Services.Filters.Criteria;

using IndicesCnvCriteria = Unite.Indices.Search.Services.Filters.Base.Variants.Criteria.CnvCriteria;

namespace Unite.Composer.Web.Models.Search.Base.Variants;

public record CnvCriteria : VariantCriteria
{
    [Description("Copy number variant type. Values are Gain, Loss, Neutral, and Undetermined.")]
    public ValuesCriteria<string> Type { get; set; }

    [Description("Whether the CNV has loss of heterozygosity (LOH).")]
    public BoolCriteria Loh { get; set; }

    [Description("Whether the CNV is a homozygous deletion.")]
    public BoolCriteria Del { get; set; }


    internal IndicesCnvCriteria ToIndicesCriteria()
    {
        var criteria = new IndicesCnvCriteria
        {
            Type = Type,
            Loh = Loh,
            Del = Del
        };

        MapVariantFilters(criteria);

        return criteria;
    }
}
