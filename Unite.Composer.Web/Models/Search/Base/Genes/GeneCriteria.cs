using System.ComponentModel;
using Unite.Indices.Search.Services.Filters.Criteria;

using IndicesGeneCriteria = Unite.Indices.Search.Services.Filters.Base.Genes.Criteria.GeneCriteria;

namespace Unite.Composer.Web.Models.Search.Base.Genes;

public record GeneCriteria
{
    [Description("Internal UNITE gene ID.")]
    public ValuesCriteria<int> Id { get; set; }

    [Description("Gene symbol, such as TP53.")]
    public ValuesCriteria<string> Symbol { get; set; }

    [Description("Ensembl gene biotype, such as protein_coding or miRNA.")]
    public ValuesCriteria<string> Biotype { get; set; }

    [Description("Chromosome of the gene. Use strings 1 through 22, X, Y, or MT.")]
    public ValuesCriteria<string> Chromosome { get; set; }

    [Description("Genomic range in base pairs. Matches genes with a start or end in the range.")]
    public RangeCriteria<double?> Position { get; set; }

    [Description("Normalized bulk gene expression in a specimen. Applied in donor, image, specimen, and variant searches.")]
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
