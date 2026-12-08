using System.Text.Json.Serialization;
using Unite.Essentials.Extensions;

namespace Unite.Composer.Data.Omics.Ranges.Models.Profile;

public class CnvpsData : RangeData
{
    /// <summary>
    /// CNV profile entry of a chromosome arm.
    /// </summary>
    [JsonPropertyName("e")]
    public Cnvp Profile { get; set; }

    public CnvpsData(int[] range, Unite.Data.Entities.Omics.Analysis.Dna.Cnv.Profile profile) : base(range)
    {
        Profile = new Cnvp(profile);
    }
}

public class Cnvp
{
    public string Arm { get; set; }
    public double Gain { get; set; }
    public double Loss { get; set; }
    public double Neutral { get; set; }

    public Cnvp(Unite.Data.Entities.Omics.Analysis.Dna.Cnv.Profile profile)
    {
        Arm = $"{profile.ChromosomeId.ToDefinitionString()}{profile.ChromosomeArmId?.ToDefinitionString().ToLower()}";
        Gain = Math.Round(profile.Gain, 3);
        Loss = Math.Round(profile.Loss, 3);
        Neutral = Math.Round(profile.Neutral, 3);
    }
}
