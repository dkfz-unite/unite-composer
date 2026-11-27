using Unite.Indices.Search.Services.Filters.Criteria;

using IndicesGeneCriteria = Unite.Indices.Search.Services.Filters.Base.Genes.Criteria.GeneCriteria;

namespace Unite.Composer.Web.Models.Search.Base.Genes;

public record GeneNavCriteria
{
    public ValuesCriteria<int> Id { get; set; }


    internal virtual IndicesGeneCriteria ToIndicesCriteria()
    {
        return new IndicesGeneCriteria
        {
            Id = Id
        };
    }
}
