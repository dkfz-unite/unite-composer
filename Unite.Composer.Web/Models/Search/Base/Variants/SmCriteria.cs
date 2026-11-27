using Unite.Indices.Search.Services.Filters.Criteria;

using IndicesSmCriteria = Unite.Indices.Search.Services.Filters.Base.Variants.Criteria.SmCriteria;

namespace Unite.Composer.Web.Models.Search.Base.Variants;

public record SmCriteria : VariantCriteria
{
    public ValuesCriteria<string> Type { get; set; }


    internal IndicesSmCriteria ToIndicesCriteria()
    {
        var criteria = new IndicesSmCriteria
        {
            Type = Type
        };

        MapVariantFilters(criteria);

        return criteria;
    }
}
