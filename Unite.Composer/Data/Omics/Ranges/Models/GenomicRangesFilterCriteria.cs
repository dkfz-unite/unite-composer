namespace Unite.Composer.Data.Omics.Ranges.Models;

public record GenomicRangesFilterCriteria
{
    private int _startChr;
    private int _endChr;
    private bool _male = true;

    public int StartChr { get => GetStartChr(); set => _startChr = value; }
    /// <summary>
    /// Start position on the start chromosome; 0 or less means the chromosome start.
    /// </summary>
    public int Start { get; set; }
    public int EndChr { get => GetEndChr(); set => _endChr = value; }
    /// <summary>
    /// End position on the end chromosome; 0 or less means the chromosome end.
    /// </summary>
    public int End { get; set; }
    /// <summary>
    /// Requested number of bins (512, 1024 or 2048).
    /// </summary>
    public int Density { get; set; }
    public bool Male { get => _male; set => _male = value; }


    private int GetStartChr()
    {
        return _startChr > 24 ? 24
             : _startChr > 0 ? _startChr
             : 1;
    }

    private int GetEndChr()
    {
        var lastChr = Male ? 24 : 23;

        return _endChr > lastChr ? lastChr
             : _endChr > 0 ? _endChr
             : lastChr;
    }
}
