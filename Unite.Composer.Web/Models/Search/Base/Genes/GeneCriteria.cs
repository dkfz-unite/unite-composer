using Unite.Indices.Search.Services.Filters.Criteria;

using IndicesGeneCriteria = Unite.Indices.Search.Services.Filters.Base.Genes.Criteria.GeneCriteria;

namespace Unite.Composer.Web.Models.Search.Base.Genes;

public record GeneCriteria
{
    public ValuesCriteria<int> Id { get; set; }

    public ValuesCriteria<string> Symbol { get; set; }
    public ValuesCriteria<string> Biotype { get; set; }
    public ValuesCriteria<string> Chromosome { get; set; }
    public RangeCriteria<double?> Position { get; set; }

    public RangeCriteria<double?> Expression { get; set; }


    internal virtual IndicesGeneCriteria ToIndicesCriteria()
    {
        return new IndicesGeneCriteria
        {
            Id = Id,

            Symbol = Symbol,
            Biotype = Biotype,
            Chromosome = Chromosome,
            Position = Position,

            Expression = Expression
        };
    }
}
