using System.ComponentModel;
using System.IO.Compression;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ModelContextProtocol.Server;
using Unite.Composer.Admin.Services;
using Unite.Composer.Download.Services.Tsv;
using Unite.Composer.Web.Extensions;
using Unite.Composer.Web.Mcp;
using Unite.Composer.Web.Models;
using Unite.Composer.Web.Models.Search;
using Unite.Composer.Web.Resources.Domain.Basic;
using Unite.Composer.Web.Resources.Domain.Donors;
using Unite.Indices.Entities;
using Unite.Indices.Entities.Donors;
using Unite.Indices.Search.Engine.Queries;
using Unite.Indices.Search.Services;

using PersonalSearchCriteria = Unite.Indices.Search.Services.Filters.Criteria.PersonalSearchCriteria;

namespace Unite.Composer.Web.Controllers.Domain.Donors;

[Route("api/[controller]")]
[ApiController]
[Authorize]
[McpServerToolType]
public class DonorsController : DomainController
{
    private readonly ISearchService<DonorIndex> _searchService;
    private readonly DonorsDownloadService _tsvDownloadService;
    private readonly TaskStatsService _taskStatsService;


    public DonorsController(
        ISearchService<DonorIndex> searchService, 
        DonorsDownloadService tsvDownloadService,
        TaskStatsService taskStatsService)
    {
        _searchService = searchService;
        _tsvDownloadService = tsvDownloadService;
        _taskStatsService = taskStatsService;
    }


    [HttpPost("")]
    public async Task<SearchResult<DonorResource>> Search([FromBody] DonorsSearchCriteria searchCriteria)
    {
        var criteria = (searchCriteria ?? new DonorsSearchCriteria()).ToIndicesCriteria();
        var personalCriteria = new PersonalSearchCriteria(User.GetUserId(), User.GetIsRoot(), criteria);

        var result = await _searchService.Search(personalCriteria);

        return From(result);
    }

    [NonAction]
    [McpServerTool(Name = "search_donors", ReadOnly = true, Idempotent = true, UseStructuredContent = true)]
    [Description(DonorsMcpDescription.Search)]
    public Task<SearchResult<DonorResource>> Search(
        IHttpContextAccessor http,
        [Description(SearchCriteriaDescription.Usage)]
        DonorsSearchCriteria criteria = null)
    {
        UseHttpContext(http);

        return Search(criteria);
    }

    [HttpPost("stats")]
    public async Task<DataResource> Stats([FromBody] DonorsSearchCriteria searchCriteria)
    {
        var stats = await GetStats(searchCriteria);

        return new DataResource(stats);
    }

    [NonAction]
    [McpServerTool(Name = "donors_stats", ReadOnly = true, Idempotent = true, UseStructuredContent = true)]
    [Description(DonorsMcpDescription.Stats)]
    public Task<DataResource> Stats(
        IHttpContextAccessor http,
        [Description(SearchCriteriaDescription.Usage)]
        DonorsSearchCriteria criteria = null)
    {
        UseHttpContext(http);

        return Stats(criteria);
    }

    [HttpPost("data")]
    public async Task<IActionResult> Data([FromBody] BulkDownloadModel<DonorsSearchCriteria> model)
    {
        Response.Headers.Append("Content-Disposition", "attachment; filename=\"data.zip\"");
        Response.ContentType = "application/zip";

        var stats = await GetStats(model.Criteria);
        var originalIds = stats.Keys.Cast<int>().ToArray();

        using var stream = Response.BodyWriter.AsStream();
        using var archive = new ZipArchive(stream, ZipArchiveMode.Create, leaveOpen: true);
        await _tsvDownloadService.Download(originalIds, model.Data, archive);

        return new EmptyResult();
    }

    [HttpGet("status")]
    [McpServerTool(Name = "donors_status", ReadOnly = true, Idempotent = true)]
    [Description(DonorsMcpDescription.Status)]
    public Task<bool> Status()
    {
        return _taskStatsService.GetStatus(Unite.Data.Entities.Tasks.Enums.IndexingTaskType.Donor);
    }


    private Task<IReadOnlyDictionary<object, DataIndex>> GetStats(DonorsSearchCriteria searchCriteria)
    {
        var criteria = (searchCriteria ?? new DonorsSearchCriteria()).ToIndicesCriteria();
        var personalCriteria = new PersonalSearchCriteria(User.GetUserId(), User.GetIsRoot(), criteria);

        return _searchService.Stats(personalCriteria);
    }

    private static SearchResult<DonorResource> From(SearchResult<DonorIndex> searchResult)
    {
        return new SearchResult<DonorResource>()
        {
            Total = searchResult.Total,
            Rows = searchResult.Rows.Select(index => new DonorResource(index)).ToArray()
        };
    }
}
