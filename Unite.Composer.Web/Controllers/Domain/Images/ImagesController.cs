using System.ComponentModel;
using System.IO.Compression;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ModelContextProtocol.Server;
using Unite.Composer.Admin.Services;
using Unite.Composer.Download.Models;
using Unite.Composer.Download.Services.Tsv;
using Unite.Composer.Web.Extensions;
using Unite.Composer.Web.Mcp;
using Unite.Composer.Web.Models;
using Unite.Composer.Web.Models.Search;
using Unite.Composer.Web.Resources.Domain.Images;
using Unite.Indices.Entities;
using Unite.Indices.Entities.Images;
using Unite.Indices.Search.Engine.Queries;
using Unite.Indices.Search.Services;

using PersonalSearchCriteria = Unite.Indices.Search.Services.Filters.Criteria.PersonalSearchCriteria;

namespace Unite.Composer.Web.Controllers.Domain.Images;

[Route("api/[controller]")]
[ApiController]
[Authorize]
[McpServerToolType]
public class ImagesController : DomainController
{
    private readonly ISearchService<ImageIndex> _searchService;
    private readonly ImagesDownloadService _tsvDownloadService;
    private readonly TaskStatsService _taskStatsService;


    public ImagesController(
        ISearchService<ImageIndex> searchService,
        ImagesDownloadService tsvDownloadService,
        TaskStatsService taskStatsService)
    {
        _searchService = searchService;
        _tsvDownloadService = tsvDownloadService;
        _taskStatsService = taskStatsService;
    }


    [HttpPost("mr")]
    public Task<SearchResult<ImageResource>> SearchMrImages([FromBody] MrImagesSearchCriteria searchCriteria)
        => Search(searchCriteria ?? new MrImagesSearchCriteria());

    // [HttpPost("ct")]
    // public Task<SearchResult<ImageResource>> SearchCtImages([FromBody] CtImagesSearchCriteria searchCriteria)
    //     => Search(searchCriteria ?? new CtImagesSearchCriteria());

    [NonAction]
    [McpServerTool(Name = "mr_search", ReadOnly = true, Idempotent = true, UseStructuredContent = true)]
    [Description(ImagesMcpDescription.Search)]
    public Task<SearchResult<ImageResource>> SearchMrImages(
        IHttpContextAccessor http,
        [Description(SearchCriteriaDescription.Usage)]
        MrImagesSearchCriteria criteria = null)
    {
        UseHttpContext(http);

        return SearchMrImages(criteria);
    }


    [HttpPost("mr/stats")]
    public Task<ImageDataResource> GetMrImagesStats([FromBody] MrImagesSearchCriteria searchCriteria)
        => Stats(searchCriteria ?? new MrImagesSearchCriteria());

    [NonAction]
    [McpServerTool(Name = "mr_stats", ReadOnly = true, Idempotent = true, UseStructuredContent = true)]
    [Description(ImagesMcpDescription.Stats)]
    public Task<ImageDataResource> GetMrImagesStats(
        IHttpContextAccessor http,
        [Description(SearchCriteriaDescription.Usage)]
        MrImagesSearchCriteria criteria = null)
    {
        UseHttpContext(http);

        return GetMrImagesStats(criteria);
    }


    [HttpPost("mr/data")]
    public Task<IActionResult> DownloadMrImages([FromBody] BulkDownloadModel<MrImagesSearchCriteria> model)
        => Data(model.Criteria ?? new MrImagesSearchCriteria(), model.Data);

    [HttpGet("{type}/status")]
    [McpServerTool(Name = "mr_status", ReadOnly = true, Idempotent = true)]
    [Description(ImagesMcpDescription.Status)]
    public Task<bool> Status()
    {
        return _taskStatsService.GetStatus(Unite.Data.Entities.Tasks.Enums.IndexingTaskType.Image);
    }


    private async Task<SearchResult<ImageResource>> Search(ImagesSearchCriteria searchCriteria)
    {
        var criteria = searchCriteria.ToIndicesCriteria();
        var result = await _searchService.Search(new PersonalSearchCriteria(User.GetUserId(), User.GetIsRoot(), criteria));

        return From(result);
    }

    private async Task<ImageDataResource> Stats(ImagesSearchCriteria searchCriteria)
    {
        var stats = await GetStats(searchCriteria);

        return new ImageDataResource(stats);
    }

    private async Task<IActionResult> Data(ImagesSearchCriteria searchCriteria, DataTypesCriteria data)
    {
        Response.Headers.Append("Content-Disposition", "attachment; filename=\"data.zip\"");
        Response.ContentType = "application/zip";

        var stats = await GetStats(searchCriteria);
        var originalIds = stats.Keys.Cast<int>().ToArray();

        using var stream = Response.BodyWriter.AsStream();
        using var archive = new ZipArchive(stream, ZipArchiveMode.Create, leaveOpen: true);
        await _tsvDownloadService.Download(originalIds, data, archive);

        return new EmptyResult();
    }

    private Task<IReadOnlyDictionary<object, DataIndex>> GetStats(ImagesSearchCriteria searchCriteria)
    {
        var criteria = searchCriteria.ToIndicesCriteria();
        var personalCriteria = new PersonalSearchCriteria(User.GetUserId(), User.GetIsRoot(), criteria);

        return _searchService.Stats(personalCriteria);
    }

    private static SearchResult<ImageResource> From(SearchResult<ImageIndex> searchResult)
    {
        return new SearchResult<ImageResource>()
        {
            Total = searchResult.Total,
            Rows = searchResult.Rows.Select(index => new ImageResource(index)).ToArray()
        };
    }
}
