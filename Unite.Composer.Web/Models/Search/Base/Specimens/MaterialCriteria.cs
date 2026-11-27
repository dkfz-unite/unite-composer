using Unite.Indices.Search.Services.Filters.Criteria;

using IndicesMaterialCriteria = Unite.Indices.Search.Services.Filters.Base.Specimens.Criteria.MaterialCriteria;

namespace Unite.Composer.Web.Models.Search.Base.Specimens;

public record MaterialCriteria : SpecimenCriteria
{
    public ValuesCriteria<string> FixationType { get; set; }
    public ValuesCriteria<string> Source { get; set; }


    internal IndicesMaterialCriteria ToIndicesMaterialCriteria()
    {
        var criteria = new IndicesMaterialCriteria
        {
            Id = Id,
            ReferenceId = ReferenceId,
            FixationType = FixationType,
            Source = Source
        };

        MapSpecimenFilters(criteria);

        return criteria;
    }
}
