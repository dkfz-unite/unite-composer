using System.ComponentModel;
using Unite.Indices.Search.Services.Filters.Criteria;

using IndicesMaterialCriteria = Unite.Indices.Search.Services.Filters.Base.Specimens.Criteria.MaterialCriteria;

namespace Unite.Composer.Web.Models.Search.Base.Specimens;

public record MaterialCriteria : SpecimenCriteria
{
    [Description("Material preservation method. Values are FFPE and Fresh Frozen.")]
    public ValuesCriteria<string> FixationType { get; set; }

    [Description("Type of source material, such as Solid tissue or Blood.")]
    public ValuesCriteria<string> Source { get; set; }


    internal IndicesMaterialCriteria ToIndicesMaterialCriteria()
    {
        var criteria = MapSpecimenFilters<IndicesMaterialCriteria>();

        criteria.FixationType = FixationType;
        criteria.Source = Source;

        return criteria;
    }
}
