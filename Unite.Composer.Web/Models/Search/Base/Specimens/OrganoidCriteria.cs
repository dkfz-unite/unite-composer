using Unite.Indices.Search.Services.Filters.Criteria;

using IndicesOrganoidCriteria = Unite.Indices.Search.Services.Filters.Base.Specimens.Criteria.OrganoidCriteria;

namespace Unite.Composer.Web.Models.Search.Base.Specimens;

public record OrganoidCriteria : SpecimenCriteria
{
    public ValuesCriteria<string> Medium { get; set; }
    public BoolCriteria Tumorigenicity { get; set; }

    public ValuesCriteria<string> Intervention { get; set; }

    public ValuesCriteria<string> Drug { get; set; }
    public RangeCriteria<double?> Dss { get; set; }
    public RangeCriteria<double?> DssSelective { get; set; }


    internal IndicesOrganoidCriteria ToIndicesOrganoidCriteria()
    {
        var criteria = new IndicesOrganoidCriteria
        {
            Id = Id,
            ReferenceId = ReferenceId,
            Medium = Medium,
            Tumorigenicity = Tumorigenicity,
            Intervention = Intervention,
            Drug = Drug,
            Dss = Dss,
            DssS = DssSelective
        };

        MapSpecimenFilters(criteria);

        return criteria;
    }
}
