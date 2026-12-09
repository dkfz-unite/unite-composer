using Unite.Composer.Data.Omics.Ranges.Models;
using Unite.Data.Entities.Omics.Enums;

namespace Unite.Composer.Data.Omics.Ranges;

/// <summary>
/// Groups entries by the ranges they overlap, finding each entry's ranges by binary search
/// instead of checking every range against every entry.
/// </summary>
public static class RangeEntries
{
    /// <summary>
    /// Groups entries by the ranges they overlap.
    /// An entry with start after end (e.g. an SV whose other breakpoint lies before its end) only
    /// overlaps the ranges containing its start and end.
    /// </summary>
    /// <param name="ranges">Ranges ordered by chromosome and position, as returned by <see cref="GenomicRangesFilterService"/></param>
    /// <param name="entries">Entries to group</param>
    /// <param name="getLocation">Chromosome, start and end of an entry; entries with missing values are skipped</param>
    /// <returns>Entries overlapping each range, by range position, in the order of <paramref name="entries"/>.</returns>
    public static List<T>[] Group<T>(GenomicRange[] ranges, IEnumerable<T> entries, Func<T, (Chromosome? Chr, int? Start, int? End)> getLocation)
    {
        var groups = ranges.Select(_ => new List<T>()).ToArray();
        var chromosomes = GetChromosomeRanges(ranges);

        foreach (var entry in entries)
        {
            var (chr, start, end) = getLocation(entry);

            if (chr == null || start == null || end == null)
                continue;

            if (!chromosomes.TryGetValue((int)chr.Value, out var chromosome))
                continue;

            if (start <= end)
            {
                for (var index = FindFirst(ranges, chromosome, start.Value); index <= chromosome.Last && ranges[index].Start <= end; index++)
                    groups[index].Add(entry);
            }
            else
            {
                var endIndex = FindContaining(ranges, chromosome, end.Value);
                var startIndex = FindContaining(ranges, chromosome, start.Value);

                if (endIndex != null)
                    groups[endIndex.Value].Add(entry);

                if (startIndex != null && startIndex != endIndex)
                    groups[startIndex.Value].Add(entry);
            }
        }

        return groups;
    }


    /// <summary>
    /// Positions of the first and last range of each chromosome.
    /// </summary>
    private static Dictionary<int, (int First, int Last)> GetChromosomeRanges(GenomicRange[] ranges)
    {
        var chromosomes = new Dictionary<int, (int First, int Last)>();

        for (var index = 0; index < ranges.Length; index++)
        {
            var chr = ranges[index].Chr;

            if (chromosomes.TryGetValue(chr, out var chromosome))
                chromosomes[chr] = (chromosome.First, index);
            else
                chromosomes[chr] = (index, index);
        }

        return chromosomes;
    }

    /// <summary>
    /// Position of the first range of the chromosome that ends at or after the position,
    /// or after the chromosome's last range if there is none.
    /// </summary>
    private static int FindFirst(GenomicRange[] ranges, (int First, int Last) chromosome, int position)
    {
        var low = chromosome.First;
        var high = chromosome.Last + 1;

        while (low < high)
        {
            var middle = low + (high - low) / 2;

            if (ranges[middle].End < position)
                low = middle + 1;
            else
                high = middle;
        }

        return low;
    }

    /// <summary>
    /// Position of the range of the chromosome containing the position, if any.
    /// </summary>
    private static int? FindContaining(GenomicRange[] ranges, (int First, int Last) chromosome, int position)
    {
        var index = FindFirst(ranges, chromosome, position);

        if (index <= chromosome.Last && ranges[index].Start <= position)
            return index;

        return null;
    }
}
