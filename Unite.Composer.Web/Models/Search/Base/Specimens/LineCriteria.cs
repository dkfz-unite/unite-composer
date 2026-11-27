using Unite.Indices.Search.Services.Filters.Criteria;

using IndicesLineCriteria = Unite.Indices.Search.Services.Filters.Base.Specimens.Criteria.LineCriteria;

namespace Unite.Composer.Web.Models.Search.Base.Specimens;

public record LineCriteria : SpecimenCriteria
{
    public ValuesCriteria<string> CellsSpecies { get; set; }
    public ValuesCriteria<string> CellsType { get; set; }
    public ValuesCriteria<string> CellsCultureType { get; set; }

    public ValuesCriteria<string> Name { get; set; }

    public ValuesCriteria<string> Intervention { get; set; }

    public ValuesCriteria<string> Drug { get; set; }
    public RangeCriteria<double?> Dss { get; set; }
    public RangeCriteria<double?> DssSelective { get; set; }


    internal IndicesLineCriteria ToIndicesLineCriteria()
    {
        var criteria = new IndicesLineCriteria
        {
            Id = Id,
            ReferenceId = ReferenceId,
            CellsSpecies = CellsSpecies,
            CellsType = CellsType,
            CultureType = CellsCultureType,
            Name = Name,
            Intervention = Intervention,
            Drug = Drug,
            Dss = Dss,
            DssS = DssSelective
        };

        MapSpecimenFilters(criteria);

        return criteria;
    }
}
