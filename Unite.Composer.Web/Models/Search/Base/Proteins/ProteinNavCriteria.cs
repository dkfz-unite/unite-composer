using Unite.Indices.Search.Services.Filters.Criteria;

using IndicesProteinCriteria = Unite.Indices.Search.Services.Filters.Base.Proteins.Criteria.ProteinCriteria;

namespace Unite.Composer.Web.Models.Search.Base.Proteins;

public record ProteinNavCriteria
{
    public ValuesCriteria<int> Id { get; set; }


    internal virtual IndicesProteinCriteria ToIndicesCriteria()
    {
        return new IndicesProteinCriteria
        {
            Id = Id
        };
    }
}
