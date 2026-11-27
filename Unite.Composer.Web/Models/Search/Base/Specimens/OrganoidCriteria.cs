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
        var criteria = MapSpecimenFilters<IndicesOrganoidCriteria>();

        criteria.Medium = Medium;
        criteria.Tumorigenicity = Tumorigenicity;
        criteria.Intervention = Intervention;
        criteria.Drug = Drug;
        criteria.Dss = Dss;
        criteria.DssS = DssSelective;

        return criteria;
    }
}
