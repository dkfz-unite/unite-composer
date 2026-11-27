using Unite.Indices.Search.Services.Filters.Criteria;

using IndicesSvCriteria = Unite.Indices.Search.Services.Filters.Base.Variants.Criteria.SvCriteria;

namespace Unite.Composer.Web.Models.Search.Base.Variants;

public record SvCriteria : VariantCriteria
{
    public ValuesCriteria<string> Type { get; set; }
    public BoolCriteria Inverted { get; set; }


    internal IndicesSvCriteria ToIndicesCriteria()
    {
        var criteria = new IndicesSvCriteria
        {
            Type = Type,
            Inverted = Inverted
        };

        MapVariantFilters(criteria);

        return criteria;
    }
}
