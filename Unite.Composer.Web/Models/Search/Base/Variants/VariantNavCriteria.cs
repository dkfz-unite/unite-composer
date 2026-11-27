using Unite.Indices.Search.Services.Filters.Criteria;

namespace Unite.Composer.Web.Models.Search.Base.Variants;

public record VariantNavCriteria
{
    public ValuesCriteria<int> Id { get; set; }
}
