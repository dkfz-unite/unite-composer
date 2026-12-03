using System.ComponentModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ModelContextProtocol.Server;
using Unite.Composer.Admin.Services;
using Unite.Composer.Web.Extensions;
using Unite.Composer.Web.Mcp;
using Unite.Composer.Web.Resources.Domain.Variants;
using Unite.Data.Entities.Tasks.Enums;
using Unite.Indices.Entities.Variants;
using Unite.Indices.Search.Engine.Queries;
using Unite.Indices.Search.Services;
using Unite.Indices.Search.Services.Filters.Criteria;

namespace Unite.Composer.Web.Controllers.Domain.Variants;

[Route("api/[controller]")]
[ApiController]
[Authorize]
[McpServerToolType]
public class CnvsController : DomainController
{
    private readonly ISearchService<CnvIndex> _searchService;
    private readonly TaskStatsService _taskStatsService;


    public CnvsController(
        ISearchService<CnvIndex> searchService,
        TaskStatsService taskStatsService)
    {
        _searchService = searchService;
        _taskStatsService = taskStatsService;
    }


    [HttpPost("")]
    public async Task<SearchResult<CnvResource>> Search([FromBody] SearchCriteria searchCriteria)
    {
        var criteria = searchCriteria ?? new SearchCriteria();

        var result = await _searchService.Search(new PersonalSearchCriteria(User.GetUserId(), User.GetIsRoot(), criteria));

        return From(result);
    }

    [NonAction]
    [McpServerTool(Name = "cnvs_search", ReadOnly = true, Idempotent = true, UseStructuredContent = true)]
    [Description(VariantsMcpDescription.CnvsSearch)]
    public Task<SearchResult<CnvResource>> Search(
        IHttpContextAccessor http,
        [Description(SearchCriteriaDescription.Usage)]
        Models.Search.CnvsSearchCriteria criteria = null)
    {
        UseHttpContext(http);

        var searchCriteria = (criteria ?? new Models.Search.CnvsSearchCriteria()).ToIndicesCriteria();

        return Search(searchCriteria);
    }

    [HttpPost("stats")]
    public async Task<VariantDataResource> Stats([FromBody] SearchCriteria searchCriteria)
    {
        var criteria = searchCriteria ?? new SearchCriteria();

        var stats = await _searchService.Stats(new PersonalSearchCriteria(User.GetUserId(), User.GetIsRoot(), criteria));

        return new VariantDataResource(stats);
    }

    [NonAction]
    [McpServerTool(Name = "cnvs_stats", ReadOnly = true, Idempotent = true, UseStructuredContent = true)]
    [Description(VariantsMcpDescription.CnvsStats)]
    public Task<VariantDataResource> Stats(
        IHttpContextAccessor http,
        [Description(SearchCriteriaDescription.Usage)]
        Models.Search.CnvsSearchCriteria criteria = null)
    {
        UseHttpContext(http);

        var searchCriteria = (criteria ?? new Models.Search.CnvsSearchCriteria()).ToIndicesCriteria();

        return Stats(searchCriteria);
    }

    [HttpGet("status")]
    [McpServerTool(Name = "cnvs_status", ReadOnly = true, Idempotent = true)]
    [Description(VariantsMcpDescription.CnvsStatus)]
    public Task<bool> Status()
    {
        return _taskStatsService.GetStatus(IndexingTaskType.CNV);
    }

    
    private static SearchResult<CnvResource> From(SearchResult<CnvIndex> searchResult)
    {
        return new SearchResult<CnvResource>()
        {
            Total = searchResult.Total,
            Rows = searchResult.Rows.Select(index => new CnvResource(index)).ToArray()
        };
    }
}
