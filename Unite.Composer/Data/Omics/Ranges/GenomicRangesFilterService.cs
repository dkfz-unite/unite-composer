using Unite.Composer.Data.Omics.Ranges.Models;

namespace Unite.Composer.Data.Omics.Ranges;

public class GenomicRangesFilterService
{
    private const int SHIFT = 1;


    /// <summary>
    /// Cuts the requested genome window into bins that never cross a chromosome boundary.
    /// </summary>
    /// <param name="filterCriteria">Requested window and density</param>
    /// <param name="chromosomes">Chromosomes of the installation's genome build, ordered by number</param>
    /// <returns>Bins of the window.</returns>
    public IEnumerable<GenomicRange> GetRanges(GenomicRangesFilterCriteria filterCriteria, ChromosomeData[] chromosomes)
    {
        var criteria = filterCriteria ?? new GenomicRangesFilterCriteria();

        var chromosomeRanges = chromosomes
            .Where(chromosome => chromosome.Chr >= criteria.StartChr && chromosome.Chr <= criteria.EndChr)
            .Select(chromosome => new GenomicRange(chromosome.Chr, 1, chromosome.Length))
            .ToArray();

        var firstRange = chromosomeRanges.First();
        var lastRange = chromosomeRanges.Last();

        firstRange.Start = GetStart(criteria.Start, firstRange.End);
        lastRange.End = GetEnd(criteria.End, lastRange.End);

        var length = chromosomeRanges.Sum(range => (long)range.Length);
        var density = GetDensity(criteria.Density, length);
        var slice = (int)Math.Floor((double)(length / density) + SHIFT);

        foreach (var chromosomeRange in chromosomeRanges)
        {
            var coveredLength = chromosomeRange.Start;

            do
            {
                var chr = chromosomeRange.Chr;
                var start = chromosomeRange.Start == coveredLength ? chromosomeRange.Start : coveredLength + 1;
                var end = start + slice < chromosomeRange.End ? start + slice : chromosomeRange.End;
                coveredLength = end;

                yield return new GenomicRange(chr, start, end);
            }
            while (coveredLength < chromosomeRange.End);
        }
    }


    private static int GetStart(int start, int chromosomeLength)
    {
        return start > chromosomeLength ? chromosomeLength
             : start > 0 ? start
             : 1;
    }

    private static int GetEnd(int end, int chromosomeLength)
    {
        return end > chromosomeLength ? chromosomeLength
             : end > 0 ? end
             : chromosomeLength;
    }

    private static int GetDensity(int density, long length)
    {
        return density >= length ? (int)length
             : density >= 2048 ? 2048
             : density >= 1024 ? 1024
             : 512;
    }
}
