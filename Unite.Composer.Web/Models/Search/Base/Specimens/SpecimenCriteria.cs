using Unite.Indices.Search.Services.Filters.Criteria;

using IndicesSpecimenCriteria = Unite.Indices.Search.Services.Filters.Base.Specimens.Criteria.SpecimenCriteria;

namespace Unite.Composer.Web.Models.Search.Base.Specimens;

public record SpecimenCriteria : SpecimenNavCriteria
{
    public ValuesCriteria<string> Category { get; set; }
    public ValuesCriteria<string> TumorType { get; set; }
    public RangeCriteria<double?> TumorGrade { get; set; }
    public ValuesCriteria<string> TumorSuperfamily { get; set; }
    public ValuesCriteria<string> TumorFamily { get; set; }
    public ValuesCriteria<string> TumorClass { get; set; }
    public ValuesCriteria<string> TumorSubClass { get; set; }
    public BoolCriteria MgmtStatus { get; set; }
    public BoolCriteria IdhStatus { get; set; }
    public ValuesCriteria<string> IdhMutation { get; set; }
    public BoolCriteria TertStatus { get; set; }
    public ValuesCriteria<string> TertMutation { get; set; }
    public ValuesCriteria<string> ExpressionSubtype { get; set; }
    public ValuesCriteria<string> MethylationSubtype { get; set; }
    public BoolCriteria GcimpMethylation { get; set; }
    public ValuesCriteria<string> GeneKnockout { get; set; }


    protected void MapSpecimenFilters(IndicesSpecimenCriteria criteria)
    {
        criteria.Category = Category;
        criteria.TumorType = TumorType;
        criteria.TumorGrade = TumorGrade;
        criteria.TumorSuperfamily = TumorSuperfamily;
        criteria.TumorFamily = TumorFamily;
        criteria.TumorClass = TumorClass;
        criteria.TumorSubClass = TumorSubClass;
        criteria.MgmtStatus = MgmtStatus;
        criteria.IdhStatus = IdhStatus;
        criteria.IdhMutation = IdhMutation;
        criteria.TertStatus = TertStatus;
        criteria.TertMutation = TertMutation;
        criteria.ExpressionSubtype = ExpressionSubtype;
        criteria.MethylationSubtype = MethylationSubtype;
        criteria.GcimpMethylation = GcimpMethylation;
        criteria.GeneKnockout = GeneKnockout;
    }
}
