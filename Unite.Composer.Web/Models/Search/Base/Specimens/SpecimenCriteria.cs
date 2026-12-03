using System.ComponentModel;
using Unite.Indices.Search.Services.Filters.Criteria;

using IndicesSpecimenCriteria = Unite.Indices.Search.Services.Filters.Base.Specimens.Criteria.SpecimenCriteria;

namespace Unite.Composer.Web.Models.Search.Base.Specimens;

public record SpecimenCriteria
{
    [Description("Internal UNITE specimen ID.")]
    public ValuesCriteria<int> Id { get; set; }

    [Description("External specimen ID supplied with the submission, such as S01.")]
    public ValuesCriteria<string> ReferenceId { get; set; }

    [Description("Specimen category. Values are Normal and Tumor.")]
    public ValuesCriteria<string> Category { get; set; }

    [Description("Tumor type. Values are Primary, Metastasis, and Recurrent.")]
    public ValuesCriteria<string> TumorType { get; set; }

    [Description("Tumor grade, such as 3 or 4.")]
    public RangeCriteria<double?> TumorGrade { get; set; }

    [Description("Tumor superfamily in the specimen's tumor classification. Use the exact name.")]
    public ValuesCriteria<string> TumorSuperfamily { get; set; }

    [Description("Tumor family in the specimen's tumor classification. Use the exact name.")]
    public ValuesCriteria<string> TumorFamily { get; set; }

    [Description("Tumor class in the specimen's tumor classification. Use the exact name.")]
    public ValuesCriteria<string> TumorClass { get; set; }

    [Description("Tumor subclass in the specimen's tumor classification. Use the exact name.")]
    public ValuesCriteria<string> TumorSubClass { get; set; }

    [Description("MGMT promoter methylation. Use true for methylated or false for unmethylated.")]
    public BoolCriteria MgmtStatus { get; set; }

    [Description("IDH mutation status. Use true for mutated or false for wild type.")]
    public BoolCriteria IdhStatus { get; set; }

    [Description("IDH mutation. Values are IDH1 R132H, IDH1 R132C, IDH1 R132G, IDH1 R132L, IDH1 R132S, IDH2 R172G, IDH2 R172W, IDH2 R172K, IDH2 R172T, IDH2 R172M, and IDH2 R172S.")]
    public ValuesCriteria<string> IdhMutation { get; set; }

    [Description("TERT mutation status. Use true for mutated or false for wild type.")]
    public BoolCriteria TertStatus { get; set; }

    [Description("TERT promoter mutation. Values are C228T and C250T.")]
    public ValuesCriteria<string> TertMutation { get; set; }

    [Description("Gene expression subtype. Values are Classical, Mesenchymal, and Proneural.")]
    public ValuesCriteria<string> ExpressionSubtype { get; set; }

    [Description("DNA methylation subtype. Values are H3-K27, H3-G34, RTKI, RTKII, and Mesenchymal.")]
    public ValuesCriteria<string> MethylationSubtype { get; set; }

    [Description("Whether the specimen has the G-CIMP DNA methylation phenotype.")]
    public BoolCriteria GcimpMethylation { get; set; }

    [Description("Symbol of a knocked-out gene, such as TP53. Applies to cell lines, organoids, and xenografts.")]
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
