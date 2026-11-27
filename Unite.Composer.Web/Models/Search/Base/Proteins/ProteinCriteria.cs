using Unite.Indices.Search.Services.Filters.Criteria;

using IndicesProteinCriteria = Unite.Indices.Search.Services.Filters.Base.Proteins.Criteria.ProteinCriteria;

namespace Unite.Composer.Web.Models.Search.Base.Proteins;

public record ProteinCriteria : ProteinNavCriteria
{
    public ValuesCriteria<string> Symbol { get; set; }
    public ValuesCriteria<string> Accession { get; set; }
    public ValuesCriteria<string> Chromosome { get; set; }
    public RangeCriteria<double?> Position { get; set; }

    public RangeCriteria<double?> Expression { get; set; }


    internal override IndicesProteinCriteria ToIndicesCriteria()
    {
        var criteria = base.ToIndicesCriteria();

        criteria.Symbol = Symbol;
        criteria.Accession = Accession;
        criteria.Chromosome = Chromosome;
        criteria.Position = Position;

        criteria.Expression = Expression;

        return criteria;
    }
}
