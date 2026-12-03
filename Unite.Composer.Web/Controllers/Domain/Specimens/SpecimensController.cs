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
using Unite.Composer.Web.Resources.Domain.Specimens;
using Unite.Indices.Entities;
using Unite.Indices.Entities.Basic.Specimens.Constants;
using Unite.Indices.Entities.Specimens;
using Unite.Indices.Search.Engine.Queries;
using Unite.Indices.Search.Services;

using PersonalSearchCriteria = Unite.Indices.Search.Services.Filters.Criteria.PersonalSearchCriteria;

namespace Unite.Composer.Web.Controllers.Domain.Specimens;

[Route("api/[controller]")]
[ApiController]
[Authorize]
[McpServerToolType]
public class SpecimensController : DomainController
{
    private readonly ISearchService<SpecimenIndex> _searchService;
    private readonly SpecimensDownloadService _tsvDownloadService;
    private readonly TaskStatsService _taskStatsService;


    public SpecimensController(
        ISearchService<SpecimenIndex> searchService, 
        SpecimensDownloadService tsvDownloadService,
        TaskStatsService taskStatsService)
    {
        _searchService = searchService;
        _tsvDownloadService = tsvDownloadService;
        _taskStatsService = taskStatsService;
    }


    [HttpPost("material")]
    public Task<SearchResult<SpecimenResource>> SearchMaterials([FromBody] MaterialsSearchCriteria searchCriteria)
        => Search(searchCriteria ?? new MaterialsSearchCriteria());

    [HttpPost("line")]
    public Task<SearchResult<SpecimenResource>> SearchLines([FromBody] LinesSearchCriteria searchCriteria)
        => Search(searchCriteria ?? new LinesSearchCriteria());

    [HttpPost("organoid")]
    public Task<SearchResult<SpecimenResource>> SearchOrganoids([FromBody] OrganoidsSearchCriteria searchCriteria)
        => Search(searchCriteria ?? new OrganoidsSearchCriteria());

    [HttpPost("xenograft")]
    public Task<SearchResult<SpecimenResource>> SearchXenografts([FromBody] XenograftsSearchCriteria searchCriteria)
        => Search(searchCriteria ?? new XenograftsSearchCriteria());

    [NonAction]
    [McpServerTool(Name = "materials_search", ReadOnly = true, Idempotent = true, UseStructuredContent = true)]
    [Description(SpecimensMcpDescription.MaterialsSearch)]
    public Task<SearchResult<SpecimenResource>> SearchMaterials(
        IHttpContextAccessor http,
        [Description(SearchCriteriaDescription.Usage)]
        MaterialsSearchCriteria criteria = null)
    {
        UseHttpContext(http);

        return SearchMaterials(criteria);
    }

    [NonAction]
    [McpServerTool(Name = "lines_search", ReadOnly = true, Idempotent = true, UseStructuredContent = true)]
    [Description(SpecimensMcpDescription.LinesSearch)]
    public Task<SearchResult<SpecimenResource>> SearchLines(
        IHttpContextAccessor http,
        [Description(SearchCriteriaDescription.Usage)]
        LinesSearchCriteria criteria = null)
    {
        UseHttpContext(http);

        return SearchLines(criteria);
    }

    [NonAction]
    [McpServerTool(Name = "organoids_search", ReadOnly = true, Idempotent = true, UseStructuredContent = true)]
    [Description(SpecimensMcpDescription.OrganoidsSearch)]
    public Task<SearchResult<SpecimenResource>> SearchOrganoids(
        IHttpContextAccessor http,
        [Description(SearchCriteriaDescription.Usage)]
        OrganoidsSearchCriteria criteria = null)
    {
        UseHttpContext(http);

        return SearchOrganoids(criteria);
    }

    [NonAction]
    [McpServerTool(Name = "xenografts_search", ReadOnly = true, Idempotent = true, UseStructuredContent = true)]
    [Description(SpecimensMcpDescription.XenograftsSearch)]
    public Task<SearchResult<SpecimenResource>> SearchXenografts(
        IHttpContextAccessor http,
        [Description(SearchCriteriaDescription.Usage)]
        XenograftsSearchCriteria criteria = null)
    {
        UseHttpContext(http);

        return SearchXenografts(criteria);
    }


    [HttpPost("material/stats")]
    public Task<SpecimenDataResource> GetMaterialsStats([FromBody] MaterialsSearchCriteria searchCriteria)
        => Stats(searchCriteria ?? new MaterialsSearchCriteria(), SpecimenType.Material);

    [HttpPost("line/stats")]
    public Task<SpecimenDataResource> GetLinesStats([FromBody] LinesSearchCriteria searchCriteria)
        => Stats(searchCriteria ?? new LinesSearchCriteria(), SpecimenType.Line);

    [HttpPost("organoid/stats")]
    public Task<SpecimenDataResource> GetOrganoidsStats([FromBody] OrganoidsSearchCriteria searchCriteria)
        => Stats(searchCriteria ?? new OrganoidsSearchCriteria(), SpecimenType.Organoid);

    [HttpPost("xenograft/stats")]
    public Task<SpecimenDataResource> GetXenograftsStats([FromBody] XenograftsSearchCriteria searchCriteria)
        => Stats(searchCriteria ?? new XenograftsSearchCriteria(), SpecimenType.Xenograft);


    [NonAction]
    [McpServerTool(Name = "materials_stats", ReadOnly = true, Idempotent = true, UseStructuredContent = true)]
    [Description(SpecimensMcpDescription.MaterialsStats)]
    public Task<SpecimenDataResource> GetMaterialsStats(
        IHttpContextAccessor http,
        [Description(SearchCriteriaDescription.Usage)]
        MaterialsSearchCriteria criteria = null)
    {
        UseHttpContext(http);

        return GetMaterialsStats(criteria);
    }

    [NonAction]
    [McpServerTool(Name = "lines_stats", ReadOnly = true, Idempotent = true, UseStructuredContent = true)]
    [Description(SpecimensMcpDescription.LinesStats)]
    public Task<SpecimenDataResource> GetLinesStats(
        IHttpContextAccessor http,
        [Description(SearchCriteriaDescription.Usage)]
        LinesSearchCriteria criteria = null)
    {
        UseHttpContext(http);

        return GetLinesStats(criteria);
    }

    [NonAction]
    [McpServerTool(Name = "organoids_stats", ReadOnly = true, Idempotent = true, UseStructuredContent = true)]
    [Description(SpecimensMcpDescription.OrganoidsStats)]
    public Task<SpecimenDataResource> GetOrganoidsStats(
        IHttpContextAccessor http,
        [Description(SearchCriteriaDescription.Usage)]
        OrganoidsSearchCriteria criteria = null)
    {
        UseHttpContext(http);

        return GetOrganoidsStats(criteria);
    }

    [NonAction]
    [McpServerTool(Name = "xenografts_stats", ReadOnly = true, Idempotent = true, UseStructuredContent = true)]
    [Description(SpecimensMcpDescription.XenograftsStats)]
    public Task<SpecimenDataResource> GetXenograftsStats(
        IHttpContextAccessor http,
        [Description(SearchCriteriaDescription.Usage)]
        XenograftsSearchCriteria criteria = null)
    {
        UseHttpContext(http);

        return GetXenograftsStats(criteria);
    }


    [HttpPost("material/data")]
    public Task<ActionResult> DownloadMaterials([FromBody] BulkDownloadModel<MaterialsSearchCriteria> model)
        => Data(model.Criteria ?? new MaterialsSearchCriteria(), model.Data);

    [HttpPost("line/data")]
    public Task<ActionResult> DownloadLines([FromBody] BulkDownloadModel<LinesSearchCriteria> model)
        => Data(model.Criteria ?? new LinesSearchCriteria(), model.Data);

    [HttpPost("organoid/data")]
    public Task<ActionResult> DownloadOrganoids([FromBody] BulkDownloadModel<OrganoidsSearchCriteria> model)
        => Data(model.Criteria ?? new OrganoidsSearchCriteria(), model.Data);

    [HttpPost("xenograft/data")]
    public Task<ActionResult> DownloadXenografts([FromBody] BulkDownloadModel<XenograftsSearchCriteria> model)
        => Data(model.Criteria ?? new XenograftsSearchCriteria(), model.Data);


    [HttpGet("{type}/status")]
    [McpServerTool(Name = "specimens_status", ReadOnly = true, Idempotent = true)]
    [Description(SpecimensMcpDescription.Status)]
    public Task<bool> Status()
    {
        return _taskStatsService.GetStatus(Unite.Data.Entities.Tasks.Enums.IndexingTaskType.Specimen);
    }


    private async Task<SearchResult<SpecimenResource>> Search(SpecimensSearchCriteria searchCriteria)
    {
        var criteria = searchCriteria.ToIndicesCriteria();
        var result = await _searchService.Search(new PersonalSearchCriteria(User.GetUserId(), User.GetIsRoot(), criteria));

        return From(result);
    }

    private async Task<SpecimenDataResource> Stats(SpecimensSearchCriteria searchCriteria, string type)
    {
        var stats = await GetStats(searchCriteria);

        return new SpecimenDataResource(stats, type);
    }

    private async Task<ActionResult> Data(SpecimensSearchCriteria searchCriteria, DataTypesCriteria data)
    {
        Response.Headers.Append("Content-Disposition", "attachment; filename=\"data.zip\"");
        Response.ContentType = "application/zip";

        var stats = await GetStats(searchCriteria);
        var originalIds = stats.Keys.Cast<int>().ToArray();

        var stream = Response.BodyWriter.AsStream();
        using var archive = new ZipArchive(stream, ZipArchiveMode.Create, leaveOpen: true);
        await _tsvDownloadService.Download(originalIds, data, archive);

        return new EmptyResult();
    }

    private Task<IReadOnlyDictionary<object, DataIndex>> GetStats(SpecimensSearchCriteria searchCriteria)
    {
        var criteria = searchCriteria.ToIndicesCriteria();
        var personalCriteria = new PersonalSearchCriteria(User.GetUserId(), User.GetIsRoot(), criteria);

        return _searchService.Stats(personalCriteria);
    }

    private static SearchResult<SpecimenResource> From(SearchResult<SpecimenIndex> searchResult)
    {
        return new SearchResult<SpecimenResource>()
        {
            Total = searchResult.Total,
            Rows = searchResult.Rows.Select(index => new SpecimenResource(index)).ToArray()
        };
    }
}
