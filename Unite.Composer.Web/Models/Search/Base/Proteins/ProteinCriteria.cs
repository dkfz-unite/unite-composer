using Unite.Indices.Search.Services.Filters.Criteria;

using IndicesProteinCriteria = Unite.Indices.Search.Services.Filters.Base.Proteins.Criteria.ProteinCriteria;

namespace Unite.Composer.Web.Models.Search.Base.Proteins;

public record ProteinCriteria
{
    public ValuesCriteria<int> Id { get; set; }

    public ValuesCriteria<string> Symbol { get; set; }
    public ValuesCriteria<string> Accession { get; set; }
    public ValuesCriteria<string> Chromosome { get; set; }
    public RangeCriteria<double?> Position { get; set; }

    public RangeCriteria<double?> Expression { get; set; }


    internal virtual IndicesProteinCriteria ToIndicesCriteria()
    {
        return new IndicesProteinCriteria
        {
            Id = Id,

            Symbol = Symbol,
            Accession = Accession,
            Chromosome = Chromosome,
            Position = Position,

            Expression = Expression
        };
    }
}
