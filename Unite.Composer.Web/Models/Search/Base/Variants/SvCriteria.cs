using System.ComponentModel;
using Unite.Indices.Search.Services.Filters.Criteria;

using IndicesSvCriteria = Unite.Indices.Search.Services.Filters.Base.Variants.Criteria.SvCriteria;

namespace Unite.Composer.Web.Models.Search.Base.Variants;

public record SvCriteria : VariantCriteria
{
    [Description("Structural variant type. Values are DUP, TDUP, INS, DEL, INV, ITX, CTX, and COM.")]
    public ValuesCriteria<string> Type { get; set; }

    [Description("Whether the structural variant is inverted.")]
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
