using Unite.Indices.Search.Services.Filters.Criteria;

using IndicesXenograftCriteria = Unite.Indices.Search.Services.Filters.Base.Specimens.Criteria.XenograftCriteria;

namespace Unite.Composer.Web.Models.Search.Base.Specimens;

public record XenograftCriteria : SpecimenCriteria
{
    public ValuesCriteria<string> MouseStrain { get; set; }
    public RangeCriteria<double?> SurvivalDays { get; set; }
    public BoolCriteria Tumorigenicity { get; set; }
    public ValuesCriteria<string> TumorGrowthForm { get; set; }

    public ValuesCriteria<string> Intervention { get; set; }

    public ValuesCriteria<string> Drug { get; set; }
    public RangeCriteria<double?> Dss { get; set; }
    public RangeCriteria<double?> DssSelective { get; set; }


    internal IndicesXenograftCriteria ToIndicesXenograftCriteria()
    {
        var criteria = new IndicesXenograftCriteria
        {
            Id = Id,
            ReferenceId = ReferenceId,
            MouseStrain = MouseStrain,
            SurvivalDays = SurvivalDays,
            Tumorigenicity = Tumorigenicity,
            TumorGrowthForm = TumorGrowthForm,
            Intervention = Intervention,
            Drug = Drug,
            Dss = Dss,
            DssS = DssSelective
        };

        MapSpecimenFilters(criteria);

        return criteria;
    }
}
