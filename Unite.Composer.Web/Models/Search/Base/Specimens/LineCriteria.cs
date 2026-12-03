using System.ComponentModel;
using Unite.Indices.Search.Services.Filters.Criteria;

using IndicesLineCriteria = Unite.Indices.Search.Services.Filters.Base.Specimens.Criteria.LineCriteria;

namespace Unite.Composer.Web.Models.Search.Base.Specimens;

public record LineCriteria : SpecimenCriteria
{
    [Description("Species of the cells. Values are Human and Mouse.")]
    public ValuesCriteria<string> CellsSpecies { get; set; }

    [Description("Cell type. Values are Stem Cell and Differentiated.")]
    public ValuesCriteria<string> CellsType { get; set; }

    [Description("Culture method. Values are Suspension, Adherent, and Both.")]
    public ValuesCriteria<string> CellsCultureType { get; set; }

    [Description("Cell line name, such as A549.")]
    public ValuesCriteria<string> Name { get; set; }

    [Description("Type of intervention recorded for the specimen.")]
    public ValuesCriteria<string> Intervention { get; set; }

    [Description("Name of a drug tested in the specimen's drug screening, such as Temozolomide.")]
    public ValuesCriteria<string> Drug { get; set; }

    [Description("Drug sensitivity score in a screening entry. Drug and score filters may match different entries for the specimen.")]
    public RangeCriteria<double?> Dss { get; set; }

    [Description("Selective drug sensitivity score, the difference between sample and control scores in a screening entry.")]
    public RangeCriteria<double?> DssSelective { get; set; }


    internal IndicesLineCriteria ToIndicesLineCriteria()
    {
        var criteria = MapSpecimenFilters<IndicesLineCriteria>();

        criteria.CellsSpecies = CellsSpecies;
        criteria.CellsType = CellsType;
        criteria.CultureType = CellsCultureType;
        criteria.Name = Name;
        criteria.Intervention = Intervention;
        criteria.Drug = Drug;
        criteria.Dss = Dss;
        criteria.DssS = DssSelective;

        return criteria;
    }
}
