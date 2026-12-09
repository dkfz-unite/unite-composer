using System.Text.Json.Serialization;

namespace Unite.Composer.Data.Omics.Ranges.Models.Profile;

public class ProteinExpressionData : RangeData
{
    /// <summary>
    /// Protein entry, set when the range has one protein.
    /// </summary>
    [JsonPropertyName("e")]
    public ProteinExpression Expression { get; set; }

    /// <summary>
    /// Array of protein intensity stats in format [Raw, Log2(Raw + 1)].
    /// Unlike the stored normalized value, it is not centered on the sample median and is never negative.
    /// </summary> 
    public double[] Intensity { get; set; }


    public ProteinExpressionData(int[] range, Unite.Data.Entities.Omics.Analysis.Prot.ProteinExpression expression) : base(range)
    {
        Expression = new ProteinExpression(expression);

        var raw = Math.Round(expression.Raw);
        var log2 = Math.Round(Math.Log2(expression.Raw + 1), 3);

        Intensity = [raw, log2];
    }

    public ProteinExpressionData(int[] range, IEnumerable<Unite.Data.Entities.Omics.Analysis.Prot.ProteinExpression> expressions) : base(range)
    {
        var raw = Math.Round(expressions.Average(expression => expression.Raw));
        var log2 = Math.Round(expressions.Average(expression => Math.Log2(expression.Raw + 1)), 3);

        Intensity = [raw, log2];
    }
}

public class ProteinExpression
{
    public string Protein { get; set; }
    public string Gene { get; set; }

    public ProteinExpression(Unite.Data.Entities.Omics.Analysis.Prot.ProteinExpression expression)
    {
        Protein = expression.Entity.AccessionId;
        Gene = expression.Entity.Transcript.Gene.Symbol;
    }
}
