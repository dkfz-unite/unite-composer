using Unite.Indices.Search.Services.Filters.Criteria;

using IndicesGeneCriteria = Unite.Indices.Search.Services.Filters.Base.Genes.Criteria.GeneCriteria;

namespace Unite.Composer.Web.Models.Search.Base.Genes;

public record GeneCriteria : GeneNavCriteria
{
    public ValuesCriteria<string> Symbol { get; set; }
    public ValuesCriteria<string> Biotype { get; set; }
    public ValuesCriteria<string> Chromosome { get; set; }
    public RangeCriteria<double?> Position { get; set; }

    public RangeCriteria<double?> Expression { get; set; }


    internal override IndicesGeneCriteria ToIndicesCriteria()
    {
        var criteria = base.ToIndicesCriteria();

        criteria.Symbol = Symbol;
        criteria.Biotype = Biotype;
        criteria.Chromosome = Chromosome;
        criteria.Position = Position;

        criteria.Expression = Expression;

        return criteria;
    }
}
