using Microsoft.Extensions.Caching.Memory;
using Unite.Composer.Clients.Ensembl;
using Unite.Composer.Clients.Ensembl.Configuration.Options;
using Unite.Composer.Data.Omics.Ranges.Models;
using Unite.Data.Entities.Omics.Enums;

namespace Unite.Composer.Data.Omics.Ranges;

public class ChromosomesService
{
    private const string CacheKey = "chromosomes";

    private readonly EnsemblApiClient _ensemblApiClient;
    private readonly IMemoryCache _memoryCache;


    public ChromosomesService(IEnsemblOptions ensemblOptions, IMemoryCache memoryCache)
    {
        _ensemblApiClient = new EnsemblApiClient(ensemblOptions);
        _memoryCache = memoryCache;
    }


    /// <summary>
    /// Gets chromosomes 1-22, X and Y of the installation's genome build, ordered by number.
    /// They are loaded from Ensembl Data once and kept in memory, because they do not change.
    /// </summary>
    /// <returns>Array of chromosomes.</returns>
    public async Task<ChromosomeData[]> GetAll()
    {
        if (_memoryCache.TryGetValue(CacheKey, out ChromosomeData[] chromosomes))
            return chromosomes;

        var resources = await _ensemblApiClient.GetChromosomes();

        chromosomes = resources
            .Where(resource => resource.Name <= Chromosome.ChrY)
            .OrderBy(resource => resource.Name)
            .Select(resource => new ChromosomeData(resource))
            .ToArray();

        if (chromosomes.Length != (int)Chromosome.ChrY)
            throw new InvalidOperationException($"Ensembl Data returned {chromosomes.Length} of {(int)Chromosome.ChrY} chromosomes.");

        _memoryCache.Set(CacheKey, chromosomes);

        return chromosomes;
    }
}
