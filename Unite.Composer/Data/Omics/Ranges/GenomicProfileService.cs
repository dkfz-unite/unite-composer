using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Unite.Composer.Clients.Ensembl.Configuration.Options;
using Unite.Composer.Data.Omics.Ranges.Models;
using Unite.Data.Context;
using Unite.Data.Entities.Omics;
using Unite.Data.Entities.Omics.Enums;
using Unite.Data.Entities.Omics.Analysis.Prot;
using Unite.Data.Entities.Omics.Analysis.Rna;
using Unite.Essentials.Extensions;

using SM = Unite.Data.Entities.Omics.Analysis.Dna.Sm;
using CNV = Unite.Data.Entities.Omics.Analysis.Dna.Cnv;
using SV = Unite.Data.Entities.Omics.Analysis.Dna.Sv;

namespace Unite.Composer.Data.Omics.Ranges;

public class GenomicProfileService
{
    /// <summary>
    /// Part of a chromosome arm (gain + loss + neutral) a CNV profile has to cover to be shown.
    /// </summary>
    private const double MinCnvProfileCoverage = 0.9;

    private readonly ChromosomesService _chromosomesService;
    private readonly GenomicRangesFilterService _rangesService;
    private readonly IMemoryCache _memoryCache;
    private readonly IDbContextFactory<DomainDbContext> _dbContextFactory;

    public GenomicProfileService(IDbContextFactory<DomainDbContext> dbContextFactory, IMemoryCache memoryCache, IEnsemblOptions ensemblOptions)
    {
        _chromosomesService = new ChromosomesService(ensemblOptions, memoryCache);
        _rangesService = new GenomicRangesFilterService();
        _dbContextFactory = dbContextFactory;
        _memoryCache = memoryCache;
    }

    public async Task<GenomicRangesData> GetProfile(int specimenId, GenomicRangesFilterCriteria filterCriteria)
    {
        // TODO: Use memory cache to store genes and proteins data.
        // TODO: User memory cache to store gene expressions and protein expressions data for shorter time.
        var chromosomes = await _chromosomesService.GetAll();
        var ranges = _rangesService.GetRanges(filterCriteria, chromosomes).ToArray();
        
        var startChr = ranges.Min(range => range.Chr);
        var start = ranges.Where(range => range.Chr == startChr).Min(range => range.Start);
        var endChr = ranges.Max(range => range.Chr);
        var end = ranges.Where(range => range.Chr == endChr).Max(range => range.End);
        var index = 0;

        ranges.ForEach(range => range.Index = index++);

        var hasCnvs = HasCnvs(specimenId);

        var profile = new GenomicRangesData(ranges)
        {
            Chromosomes = chromosomes.Where(chromosome => chromosome.Chr >= startChr && chromosome.Chr <= endChr).ToArray(),
            HasSms = HasSms(specimenId),
            HasCnvs = hasCnvs,
            HasCnvps = !hasCnvs && HasCnvProfiles(specimenId),
            HasSvs = HasSvs(specimenId),
            HasExps = HasGeneExpressions(specimenId),
            HasPexps = HasProteinExpressions(specimenId)
        };

        await Task.WhenAll(
            LoadGenes(startChr, start, endChr, end, ranges[0].Length).ContinueWith(task => profile.Genes = GetGenesData(task.Result, ref ranges)),
            LoadProteins(startChr, start, endChr, end, ranges[0].Length).ContinueWith(task => profile.Prots = GetProteinsData(task.Result, ref ranges)),
            LoadSms(specimenId, startChr, start, endChr, end).ContinueWith(task => profile.Sms = GetSmsData(task.Result, ref ranges)),
            LoadCnvsOrProfiles(profile, specimenId, startChr, start, endChr, end, ranges),
            LoadSvs(specimenId, startChr, start, endChr, end).ContinueWith(task => profile.Svs = GetSvsData(task.Result, ref ranges)),
            LoadGeneExpressions(specimenId, startChr, start, endChr, end).ContinueWith(task => profile.Exps = GetGeneExpressionsData(task.Result, ref ranges)),
            LoadProteinExpressions(specimenId, startChr, start, endChr, end).ContinueWith(task => profile.Pexps = GetProteinExpressionsData(task.Result, ref ranges))
        );

        return profile;
    }


    private static Models.Profile.GenesData[] GetGenesData(in Gene[] genes, ref GenomicRange[] ranges)
    {
        var data = new Dictionary<int, Models.Profile.GenesData>();
        
        foreach (var range in ranges)
        {
            var rangeGenes = genes.Where(gene =>
                gene.ChromosomeId == (Chromosome)range.Chr &&
                ((gene.End >= range.Start && gene.End <= range.End) ||
                (gene.Start >= range.Start && gene.Start <= range.End) ||
                (gene.Start >= range.Start && gene.End <= range.End) ||
                (gene.Start <= range.Start && gene.End >= range.End))
            );

            var gene = rangeGenes.FirstOrDefault();

            if (gene != null)
            {
                var exists = data.TryGetValue(gene.Id, out var geneData);
                
                if (!exists)
                {
                    geneData = new Models.Profile.GenesData([range.Index, range.Index], gene);

                    data.Add(gene.Id, geneData);
                }
                else
                {
                    geneData.Range[1] = range.Index;
                }
            }
        }
    
        return data.Values.ToArrayOrNull();
    }

    private static Models.Profile.ProteinsData[] GetProteinsData(in Protein[] proteins, ref GenomicRange[] ranges)
    {
        var data = new Dictionary<int, Models.Profile.ProteinsData>();
        
        foreach (var range in ranges)
        {
            var rangeProteins = proteins.Where(protein =>
                protein.ChromosomeId == (Chromosome)range.Chr &&
                ((protein.End >= range.Start && protein.End <= range.End) ||
                (protein.Start >= range.Start && protein.Start <= range.End) ||
                (protein.Start >= range.Start && protein.End <= range.End) ||
                (protein.Start <= range.Start && protein.End >= range.End))
            );

            var protein = rangeProteins.FirstOrDefault();

            if (protein != null)
            {
                var exists = data.TryGetValue(protein.Id, out var protData);
                
                if (!exists)
                {
                    protData = new Models.Profile.ProteinsData([range.Index, range.Index], protein);

                    data.Add(protein.Id, protData);
                }
                else
                {
                    protData.Range[1] = range.Index;
                }
            }
        }
    
        return data.Values.ToArrayOrNull();
    }

    private static Models.Profile.SmsData[] GetSmsData(in SM.Variant[] variants, ref GenomicRange[] ranges)
    {
        var data = new List<Models.Profile.SmsData>();
        
        foreach (var range in ranges)
        {
            var rangeVariants = variants.Where(variant =>
                variant.ChromosomeId == (Chromosome)range.Chr &&
                ((variant.End >= range.Start && variant.End <= range.End) ||
                (variant.Start >= range.Start && variant.Start <= range.End) ||
                (variant.Start <= range.Start && variant.End >= range.End))
            ).ToArray();

            if (rangeVariants.Length > 1)
                data.Add(new Models.Profile.SmsData([range.Index, range.Index], rangeVariants));
            else if (rangeVariants.Length == 1)
                data.Add(new Models.Profile.SmsData([range.Index, range.Index], rangeVariants[0]));
        }

        return data.ToArrayOrNull();
    }

    public static Models.Profile.CnvsData[] GetCnvsData(in CNV.Variant[] variants, ref GenomicRange[] ranges)
    {
        var data = new Dictionary<int, Models.Profile.CnvsData>();

        foreach (var range in ranges)
        {
            var rangeVariants = variants.Where(variant =>
                variant.ChromosomeId == (Chromosome)range.Chr &&
                ((variant.End >= range.Start && variant.End <= range.End) ||
                (variant.Start >= range.Start && variant.Start <= range.End) ||
                (variant.Start <= range.Start && variant.End >= range.End))
            );

            var variant = rangeVariants.FirstOrDefault(variant => variant.TypeId == CNV.Enums.CnvType.Loss) ??
                          rangeVariants.FirstOrDefault(variant => variant.TypeId == CNV.Enums.CnvType.Gain) ??
                          rangeVariants.FirstOrDefault(variant => variant.TypeId == CNV.Enums.CnvType.Neutral) ??
                          rangeVariants.FirstOrDefault();

            if (variant != null)
            {
                var exists = data.TryGetValue(variant.Id, out var cnvData);

                if (!exists)
                {
                    cnvData = new Models.Profile.CnvsData([range.Index, range.Index], variant);

                    data.Add(variant.Id, cnvData);
                }
                else
                {
                    cnvData.Range[1] = range.Index;
                }
            }
        }

        return data.Values.ToArrayOrNull();
    }

    /// <summary>
    /// Fills each range with the CNV profile of the chromosome arm containing the range's middle.
    /// Ranges in the centromere have no arm.
    /// </summary>
    private static Models.Profile.CnvpsData[] GetCnvProfilesData(in CNV.Profile[] profiles, IEnumerable<ChromosomeData> chromosomes, ref GenomicRange[] ranges)
    {
        var data = new Dictionary<int, Models.Profile.CnvpsData>();

        foreach (var range in ranges)
        {
            var chromosome = chromosomes.FirstOrDefault(chromosome => chromosome.Chr == range.Chr);
            var arm = GetArm(chromosome, range);

            if (arm == null)
                continue;

            var profile = profiles.FirstOrDefault(profile =>
                profile.ChromosomeId == (Chromosome)range.Chr &&
                profile.ChromosomeArmId == arm
            );

            if (profile != null)
            {
                var exists = data.TryGetValue(profile.Id, out var cnvpData);

                if (!exists)
                {
                    cnvpData = new Models.Profile.CnvpsData([range.Index, range.Index], profile);

                    data.Add(profile.Id, cnvpData);
                }
                else
                {
                    cnvpData.Range[1] = range.Index;
                }
            }
        }

        return data.Values.ToArrayOrNull();
    }

    private static ChromosomeArm? GetArm(ChromosomeData chromosome, GenomicRange range)
    {
        if (chromosome?.Centromere == null)
            return null;

        var middle = range.Start + (range.End - range.Start) / 2;

        if (middle < chromosome.Centromere[0])
            return ChromosomeArm.P;

        if (middle > chromosome.Centromere[1])
            return ChromosomeArm.Q;

        return null;
    }

    private static Models.Profile.SvsData[] GetSvsData(in SV.Variant[] variants, ref GenomicRange[] ranges)
    {
        var data = new Dictionary<int, Models.Profile.SvsData>();

        foreach (var range in ranges)
        {
            var rangeVariants = variants.Where(variant =>
                variant.ChromosomeId == (Chromosome)range.Chr &&
                ((variant.End >= range.Start && variant.End <= range.End) ||
                (variant.OtherStart >= range.Start && variant.OtherStart <= range.End) ||
                (variant.End <= range.Start && variant.OtherStart >= range.End))
            );

            var variant = rangeVariants.FirstOrDefault(variant => variant.TypeId == SV.Enums.SvType.ITX) ??
                          rangeVariants.FirstOrDefault(variant => variant.TypeId == SV.Enums.SvType.CTX) ??
                          rangeVariants.FirstOrDefault(variant => variant.TypeId == SV.Enums.SvType.DEL) ??
                          rangeVariants.FirstOrDefault(variant => variant.TypeId == SV.Enums.SvType.DUP) ??
                          rangeVariants.FirstOrDefault(variant => variant.TypeId == SV.Enums.SvType.TDUP) ??
                          rangeVariants.FirstOrDefault(variant => variant.TypeId == SV.Enums.SvType.INS) ??
                          rangeVariants.FirstOrDefault();

            if (variant != null)
            {
                var exists = data.TryGetValue(variant.Id, out var svData);

                if (!exists)
                {
                    svData = new Models.Profile.SvsData([range.Index, range.Index], variant);

                    data.Add(variant.Id, svData);
                }
                else
                {
                    if (variant.TypeId != SV.Enums.SvType.ITX && variant.TypeId != SV.Enums.SvType.CTX)
                        svData.Range[1] = range.Index;
                }
            }
        }

        return data.Values.ToArrayOrNull();
    }

    private static Models.Profile.GeneExpressionData[] GetGeneExpressionsData(in GeneExpression[] expressions, ref GenomicRange[] ranges)
    {
        var data = new List<Models.Profile.GeneExpressionData>();

        foreach (var range in ranges)
        {
            var rangeExpressions = expressions.Where(expression =>
                expression.Entity.ChromosomeId == (Chromosome)range.Chr &&
                ((expression.Entity.End >= range.Start && expression.Entity.End <= range.End) ||
                (expression.Entity.Start >= range.Start && expression.Entity.Start <= range.End) ||
                (expression.Entity.Start >= range.Start && expression.Entity.End <= range.End) ||
                (expression.Entity.Start <= range.Start && expression.Entity.End >= range.End))
            ).ToArray();

            if (rangeExpressions.Length > 1)
                data.Add(new Models.Profile.GeneExpressionData([range.Index, range.Index], rangeExpressions));
            else if (rangeExpressions.Length == 1)
                data.Add(new Models.Profile.GeneExpressionData([range.Index, range.Index], rangeExpressions[0]));
        }

        return data.ToArrayOrNull();
    }

    private static Models.Profile.ProteinExpressionData[] GetProteinExpressionsData(in ProteinExpression[] expressions, ref GenomicRange[] ranges)
    {
        var data = new List<Models.Profile.ProteinExpressionData>();

        foreach (var range in ranges)
        {
            var rangeExpressions = expressions.Where(expression =>
                expression.Entity.ChromosomeId == (Chromosome)range.Chr &&
                ((expression.Entity.End >= range.Start && expression.Entity.End <= range.End) ||
                (expression.Entity.Start >= range.Start && expression.Entity.Start <= range.End) ||
                (expression.Entity.Start >= range.Start && expression.Entity.End <= range.End) ||
                (expression.Entity.Start <= range.Start && expression.Entity.End >= range.End))
            ).ToArray();

            if (rangeExpressions.Length > 1)
                data.Add(new Models.Profile.ProteinExpressionData([range.Index, range.Index], rangeExpressions));
            else if (rangeExpressions.Length == 1)
                data.Add(new Models.Profile.ProteinExpressionData([range.Index, range.Index], rangeExpressions[0]));
        }

        return data.ToArrayOrNull();
    }

    private async Task<Gene[]> LoadGenes(int startChr, int start, int endChr, int end, int length)
    {
        using var dbContext = _dbContextFactory.CreateDbContext();

        var genes = _memoryCache.Get<Gene[]>("genes");

        if (genes == null)
        {
            genes = await dbContext.Set<Gene>().AsNoTracking().ToArrayAsync();
            _memoryCache.Set("genes", genes, TimeSpan.FromMinutes(5));
        }

        return genes
            .Where(gene => (int)gene.ChromosomeId >= startChr && (int)gene.ChromosomeId <= endChr)
            .Where(gene => gene.End - gene.Start + 1 >= length)
            .ToArray();

        // return await dbContext.Set<Gene>()
        //     .AsNoTracking()
        //     .Where(gene => (int)gene.ChromosomeId >= startChr && (int)gene.ChromosomeId <= endChr)
        //     .Where(gene => gene.End - gene.Start + 1 >= length)
        //     .ToArrayAsync();
    }

    private async Task<Protein[]> LoadProteins(int startChr, int start, int endChr, int end, int length)
    {
        var proteins = _memoryCache.Get<Protein[]>("proteins");

        if (proteins == null)
        {
            proteins = await LoadGeneProteins();
            _memoryCache.Set("proteins", proteins, TimeSpan.FromMinutes(5));
        }

        return proteins
            .Where(protein => (int)protein.ChromosomeId >= startChr && (int)protein.ChromosomeId <= endChr)
            .Where(protein => protein.End - protein.Start + 1 >= length)
            .ToArray();
    }

    /// <summary>
    /// Loads one protein per gene: the protein of the gene's canonical transcript, otherwise the first one.
    /// </summary>
    private async Task<Protein[]> LoadGeneProteins()
    {
        using var dbContext = _dbContextFactory.CreateDbContext();

        var proteins = await dbContext.Set<Protein>()
            .AsNoTracking()
            .Include(protein => protein.Transcript.Gene)
            .Where(protein => protein.Transcript.GeneId != null)
            .ToArrayAsync();

        return proteins
            .GroupBy(protein => protein.Transcript.GeneId)
            .Select(gene => gene.FirstOrDefault(protein => protein.Transcript.IsCanonical == true) ?? gene.MinBy(protein => protein.Id))
            .ToArray();
    }

    private async Task<SM.Variant[]> LoadSms(int specimenId, int startChr, int start, int endChr, int end)
    {
        using var dbContext = _dbContextFactory.CreateDbContext();

        return await dbContext.Set<SM.VariantEntry>().AsNoTracking()
            .Include(entry => entry.Entity.AffectedTranscripts)
                .ThenInclude(transcript => transcript.Feature)
            .Where(entry => entry.Sample.SpecimenId == specimenId)
            .Where(entry => entry.Entity.AffectedTranscripts.Any())
            .Where(entry => (int)entry.Entity.ChromosomeId >= startChr && (int)entry.Entity.ChromosomeId <= endChr)
            .Select(entry => entry.Entity)
            .ToArrayAsync();
    }

    private async Task<CNV.Variant[]> LoadCnvs(int specimenId, int startChr, int start, int endChr, int end)
    {
        using var dbContext = _dbContextFactory.CreateDbContext();

        return await dbContext.Set<CNV.VariantEntry>()
            .AsNoTracking()
            .Include(entry => entry.Entity.AffectedTranscripts)
                .ThenInclude(transcript => transcript.Feature)
            .Where(entry => entry.Sample.SpecimenId == specimenId)
            .Where(entry => (int)entry.Entity.ChromosomeId >= startChr && (int)entry.Entity.ChromosomeId <= endChr)
            .Select(entry => entry.Entity)
            .ToArrayAsync();
    }

    private async Task LoadCnvsOrProfiles(GenomicRangesData profile, int specimenId, int startChr, int start, int endChr, int end, GenomicRange[] ranges)
    {
        if (profile.HasCnvs)
        {
            var variants = await LoadCnvs(specimenId, startChr, start, endChr, end);
            profile.Cnvs = GetCnvsData(variants, ref ranges);
        }
        else if (profile.HasCnvps)
        {
            var profiles = await LoadCnvProfiles(specimenId, startChr, endChr);
            profile.Cnvps = GetCnvProfilesData(profiles, profile.Chromosomes, ref ranges);
        }
    }

    private async Task<CNV.Profile[]> LoadCnvProfiles(int specimenId, int startChr, int endChr)
    {
        using var dbContext = _dbContextFactory.CreateDbContext();

        return await dbContext.Set<CNV.Profile>()
            .AsNoTracking()
            .Where(profile => profile.Sample.SpecimenId == specimenId)
            .Where(profile => (int)profile.ChromosomeId >= startChr && (int)profile.ChromosomeId <= endChr)
            .Where(profile => profile.Gain + profile.Loss + profile.Neutral >= MinCnvProfileCoverage)
            .ToArrayAsync();
    }

    private async Task<SV.Variant[]> LoadSvs(int specimenId, int startChr, int start, int endChr, int end)
    {
        using var dbContext = _dbContextFactory.CreateDbContext();

        return await dbContext.Set<SV.VariantEntry>()
            .AsNoTracking()
            .Include(entry => entry.Entity.AffectedTranscripts)
                .ThenInclude(transcript => transcript.Feature)
            .Where(entry => entry.Sample.SpecimenId == specimenId)
            // .Where(entry => entry.Entity.TypeId != SV.Enums.SvType.ITX && entry.Entity.TypeId != SV.Enums.SvType.CTX)
            .Where(entry => ((int)entry.Entity.ChromosomeId >= startChr && (int)entry.Entity.ChromosomeId <= endChr) ||
                           ((int)entry.Entity.OtherChromosomeId >= startChr && (int)entry.Entity.OtherChromosomeId <= endChr))
            .Select(entry => entry.Entity)
            .ToArrayAsync();
    }

    private async Task<GeneExpression[]> LoadGeneExpressions(int specimenId, int startChr, int start, int endChr, int end)
    {
        using var dbContext = _dbContextFactory.CreateDbContext();

        return await dbContext.Set<GeneExpression>()
            .AsNoTracking()
            .Include(expression => expression.Entity)
            .Where(expression => expression.Sample.SpecimenId == specimenId)
            .Where(expression => (int)expression.Entity.ChromosomeId >= startChr && (int)expression.Entity.ChromosomeId <= endChr)
            .ToArrayAsync();
    }

    private async Task<ProteinExpression[]> LoadProteinExpressions(int specimenId, int startChr, int start, int endChr, int end)
    {
        using var dbContext = _dbContextFactory.CreateDbContext();

        return await dbContext.Set<ProteinExpression>()
            .AsNoTracking()
            .Include(expression => expression.Entity.Transcript.Gene)
            .Where(expression => expression.Sample.SpecimenId == specimenId)
            .Where(expression => (int)expression.Entity.ChromosomeId >= startChr && (int)expression.Entity.ChromosomeId <= endChr)
            .ToArrayAsync();
    }

    private bool HasSms(int specimenId)
    {
        using var dbContext = _dbContextFactory.CreateDbContext();

        return dbContext.Set<SM.VariantEntry>()
            .AsNoTracking()
            .Any(entry => entry.Sample.SpecimenId == specimenId);
    }

    private bool HasCnvs(int specimenId)
    {
        using var dbContext = _dbContextFactory.CreateDbContext();

        return dbContext.Set<CNV.VariantEntry>()
            .AsNoTracking()
            .Any(entry => entry.Sample.SpecimenId == specimenId);
    }

    private bool HasCnvProfiles(int specimenId)
    {
        using var dbContext = _dbContextFactory.CreateDbContext();

        return dbContext.Set<CNV.Profile>()
            .AsNoTracking()
            .Any(profile => profile.Sample.SpecimenId == specimenId);
    }

    private bool HasSvs(int specimenId)
    {
        using var dbContext = _dbContextFactory.CreateDbContext();

        return dbContext.Set<SV.VariantEntry>()
            .AsNoTracking()
            .Any(entry => entry.Sample.SpecimenId == specimenId);
    }

    private bool HasGeneExpressions(int specimenId)
    {
        using var dbContext = _dbContextFactory.CreateDbContext();

        return dbContext.Set<GeneExpression>()
            .AsNoTracking()
            .Any(expression => expression.Sample.SpecimenId == specimenId);
    }

    private bool HasProteinExpressions(int specimenId)
    {
        using var dbContext = _dbContextFactory.CreateDbContext();

        return dbContext.Set<ProteinExpression>()
            .AsNoTracking()
            .Any(expression => expression.Sample.SpecimenId == specimenId);
    }
}
