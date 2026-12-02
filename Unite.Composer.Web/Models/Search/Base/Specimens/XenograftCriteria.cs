using System.ComponentModel;
using Unite.Indices.Search.Services.Filters.Criteria;

using IndicesXenograftCriteria = Unite.Indices.Search.Services.Filters.Base.Specimens.Criteria.XenograftCriteria;

namespace Unite.Composer.Web.Models.Search.Base.Specimens;

public record XenograftCriteria : SpecimenCriteria
{
    [Description("Strain of the mice used in the xenograft model, such as NOD/SCID.")]
    public ValuesCriteria<string> MouseStrain { get; set; }

    [Description("Survival of mice in the xenograft model in days.")]
    public RangeCriteria<double?> SurvivalDays { get; set; }

    [Description("Whether the xenograft gives rise to progressively growing tumors.")]
    public BoolCriteria Tumorigenicity { get; set; }

    [Description("Form of tumor growth. Values are Encapsulated and Invasive.")]
    public ValuesCriteria<string> TumorGrowthForm { get; set; }

    [Description("Type of intervention recorded for the specimen.")]
    public ValuesCriteria<string> Intervention { get; set; }

    [Description("Name of a drug tested in the specimen's drug screening, such as Temozolomide.")]
    public ValuesCriteria<string> Drug { get; set; }

    [Description("Drug sensitivity score in a screening entry. Drug and score filters may match different entries for the specimen.")]
    public RangeCriteria<double?> Dss { get; set; }

    [Description("Selective drug sensitivity score, the difference between sample and control scores in a screening entry.")]
    public RangeCriteria<double?> DssSelective { get; set; }


    internal IndicesXenograftCriteria ToIndicesXenograftCriteria()
    {
        var criteria = MapSpecimenFilters<IndicesXenograftCriteria>();

        criteria.MouseStrain = MouseStrain;
        criteria.SurvivalDays = SurvivalDays;
        criteria.Tumorigenicity = Tumorigenicity;
        criteria.TumorGrowthForm = TumorGrowthForm;
        criteria.Intervention = Intervention;
        criteria.Drug = Drug;
        criteria.Dss = Dss;
        criteria.DssS = DssSelective;

        return criteria;
    }
}
