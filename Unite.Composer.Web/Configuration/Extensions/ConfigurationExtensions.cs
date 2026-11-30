using Unite.Cache.Configuration.Options;
using Unite.Composer.Admin.Services;
using Unite.Composer.Clients.DonorFeed;
using Unite.Composer.Clients.Ensembl.Configuration.Options;
using Unite.Composer.Clients.Identity;
using Unite.Composer.Data;
using Unite.Composer.Data.Criteria;
using Unite.Composer.Data.Datasets;
using Unite.Composer.Data.Omics;
using Unite.Composer.Data.Omics.Ranges;
using Unite.Composer.Data.Projects;
using Unite.Composer.Data.Specimens;
using Unite.Composer.Download.Configuration.Extensions;
using Unite.Composer.Visualization.Lolliplot;
using Unite.Composer.Web.Configuration.Options;
using Unite.Data.Context.Configuration.Extensions;
using Unite.Data.Context.Configuration.Options;
using Unite.Indices.Context.Configuration.Options;
using Unite.Indices.Search.Configuration.Extensions;
using SubmissionsService = Unite.Composer.Data.Submissions.SubmissionsService;


namespace Unite.Composer.Web.Configuration.Extensions;

public static class ConfigurationExtensions
{
    public static void AddServices(this IServiceCollection services)
    {
        var sqlOptions = new SqlOptions();

        services.AddOptions();
        services.AddDatabase();
        services.AddDatabaseFactory(sqlOptions);
        services.AddSearchEngine();
        services.AddSearchServices();
        services.AddValidation();

        services.AddTransient<Admin.Services.TaskStatsService>();
        services.AddTransient<Admin.Services.SubmissionsService>();

        services.AddTransient<DrugScreeningService>();
        services.AddTransient<GeneDataService>();
        services.AddTransient<SmDataService>();
        services.AddTransient<SubmissionsService>();
        services.AddTransient<CriteriaGenerationService>();
        services.AddTransient<DatasetsService>();
        services.AddTransient<DatasetService>();
        services.AddTransient<ProjectService>();
        services.AddTransient<DataUserService>();
        services.AddTransient<DonorFeedApiClient>();
        services.AddTransient<IdentityServiceApiClient>();

        services.AddTsvDownload();

        services.AddTransient<GenomicProfileService>();
        services.AddTransient<ProteinPlotDataService>();
    }

    private static void AddOptions(this IServiceCollection services)
    {
        services.AddTransient<ApiOptions>();
        services.AddTransient<IElasticOptions, ElasticOptions>();
        services.AddTransient<ISqlOptions, SqlOptions>();
        services.AddTransient<IMongoOptions, MongoOptions>();
        services.AddTransient<IEnsemblOptions, EnsemblOptions>();
        services.AddTransient<IDonorFeedOptions, DonorFeedOptions>();
        services.AddTransient<IIdentityServiceOptions, IdentityServiceOptions>();
        services.AddTransient<ICriteriaModelOptions, CriteriaModelOptions>();
    }

    private static void AddValidation(this IServiceCollection services)
    {

    }
}
