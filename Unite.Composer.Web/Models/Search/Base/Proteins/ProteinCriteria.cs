using System.ComponentModel;
using Unite.Indices.Search.Services.Filters.Criteria;

using IndicesProteinCriteria = Unite.Indices.Search.Services.Filters.Base.Proteins.Criteria.ProteinCriteria;

namespace Unite.Composer.Web.Models.Search.Base.Proteins;

public record ProteinCriteria
{
    [Description("Internal UNITE protein ID.")]
    public ValuesCriteria<int> Id { get; set; }

    [Description("Protein symbol, such as TP53.")]
    public ValuesCriteria<string> Symbol { get; set; }

    [Description("Protein accession, such as the UniProt accession P04637.")]
    public ValuesCriteria<string> Accession { get; set; }

    [Description("Chromosome of the protein-coding region. Use strings 1 through 22, X, Y, or MT.")]
    public ValuesCriteria<string> Chromosome { get; set; }

    [Description("Genomic range in base pairs. Matches protein-coding regions with a start or end in the range.")]
    public RangeCriteria<double?> Position { get; set; }

    [Description("Normalized protein expression in a specimen. Applied in donor, image, specimen, and variant searches.")]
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
