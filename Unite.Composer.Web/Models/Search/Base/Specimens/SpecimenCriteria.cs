using Unite.Indices.Search.Services.Filters.Criteria;

using IndicesSpecimenCriteria = Unite.Indices.Search.Services.Filters.Base.Specimens.Criteria.SpecimenCriteria;

namespace Unite.Composer.Web.Models.Search.Base.Specimens;

public record SpecimenCriteria
{
    public ValuesCriteria<int> Id { get; set; }
    public ValuesCriteria<string> ReferenceId { get; set; }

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


    protected TCriteria MapSpecimenFilters<TCriteria>() where TCriteria : IndicesSpecimenCriteria, new()
    {
        return new TCriteria
        {
            Id = Id,
            ReferenceId = ReferenceId,

            Category = Category,
            TumorType = TumorType,
            TumorGrade = TumorGrade,
            TumorSuperfamily = TumorSuperfamily,
            TumorFamily = TumorFamily,
            TumorClass = TumorClass,
            TumorSubClass = TumorSubClass,
            MgmtStatus = MgmtStatus,
            IdhStatus = IdhStatus,
            IdhMutation = IdhMutation,
            TertStatus = TertStatus,
            TertMutation = TertMutation,
            ExpressionSubtype = ExpressionSubtype,
            MethylationSubtype = MethylationSubtype,
            GcimpMethylation = GcimpMethylation,
            GeneKnockout = GeneKnockout
        };
    }
}
