using System.ComponentModel;
using Unite.Indices.Search.Services.Filters.Criteria;

using IndicesOrganoidCriteria = Unite.Indices.Search.Services.Filters.Base.Specimens.Criteria.OrganoidCriteria;

namespace Unite.Composer.Web.Models.Search.Base.Specimens;

public record OrganoidCriteria : SpecimenCriteria
{
    [Description("Organoid culture medium, such as StemCult.")]
    public ValuesCriteria<string> Medium { get; set; }

    [Description("Whether the organoid gives rise to progressively growing tumors.")]
    public BoolCriteria Tumorigenicity { get; set; }

    [Description("Type of intervention recorded for the specimen.")]
    public ValuesCriteria<string> Intervention { get; set; }

    [Description("Name of a drug tested in the specimen's drug screening, such as Temozolomide.")]
    public ValuesCriteria<string> Drug { get; set; }

    [Description("Drug sensitivity score in a screening entry. Drug and score filters may match different entries for the specimen.")]
    public RangeCriteria<double?> Dss { get; set; }

    [Description("Selective drug sensitivity score, the difference between sample and control scores in a screening entry.")]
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
