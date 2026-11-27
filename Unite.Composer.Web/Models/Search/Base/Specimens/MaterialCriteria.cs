using Unite.Indices.Search.Services.Filters.Criteria;

using IndicesMaterialCriteria = Unite.Indices.Search.Services.Filters.Base.Specimens.Criteria.MaterialCriteria;

namespace Unite.Composer.Web.Models.Search.Base.Specimens;

public record MaterialCriteria : SpecimenCriteria
{
    public ValuesCriteria<string> FixationType { get; set; }
    public ValuesCriteria<string> Source { get; set; }


    internal IndicesMaterialCriteria ToIndicesMaterialCriteria()
    {
        var criteria = MapSpecimenFilters<IndicesMaterialCriteria>();

        criteria.FixationType = FixationType;
        criteria.Source = Source;

        return criteria;
    }
}
