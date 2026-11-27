using Unite.Indices.Search.Services.Filters.Criteria;

using IndicesCnvCriteria = Unite.Indices.Search.Services.Filters.Base.Variants.Criteria.CnvCriteria;

namespace Unite.Composer.Web.Models.Search.Base.Variants;

public record CnvCriteria : VariantCriteria
{
    public ValuesCriteria<string> Type { get; set; }
    public BoolCriteria Loh { get; set; }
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
