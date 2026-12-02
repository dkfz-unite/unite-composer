using System.ComponentModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ModelContextProtocol.Server;
using Unite.Composer.Admin.Services;
using Unite.Composer.Web.Extensions;
using Unite.Composer.Web.Mcp;
using Unite.Composer.Web.Resources.Domain.Genes;
using Unite.Indices.Entities.Genes;
using Unite.Indices.Search.Engine.Queries;
using Unite.Indices.Search.Services;
using Unite.Indices.Search.Services.Filters.Criteria;

namespace Unite.Composer.Web.Controllers.Domain.Genes;

[Route("api/[controller]")]
[ApiController]
[Authorize]
[McpServerToolType]
public class GenesController : DomainController
{
    private readonly ISearchService<GeneIndex> _searchService;
    private readonly TaskStatsService _taskStatsService;


    public GenesController(
        ISearchService<GeneIndex> searchService, 
        TaskStatsService taskStatsService)
    {
        _searchService = searchService;
        _taskStatsService = taskStatsService;
    }


    [HttpPost("")]
    public async Task<SearchResult<GeneResource>> Genes([FromBody] SearchCriteria searchCriteria)
    {
        var result = await _searchService.Search(new PersonalSearchCriteria(User.GetUserId(), User.GetIsRoot(), searchCriteria));

        return From(result);
    }

    [NonAction]
    [McpServerTool(Name = "genes_search", ReadOnly = true, Idempotent = true, UseStructuredContent = true)]
    [Description(GenesMcpDescription.Search)]
    public Task<SearchResult<GeneResource>> Genes(
        IHttpContextAccessor http,
        [Description(SearchCriteriaDescription.Usage)]
        Models.Search.GenesSearchCriteria criteria = null)
    {
        UseHttpContext(http);

        var searchCriteria = (criteria ?? new Models.Search.GenesSearchCriteria()).ToIndicesCriteria();

        return Genes(searchCriteria);
    }

    [HttpPost("stats")]
    public async Task<GeneDataResource> Stats([FromBody] SearchCriteria searchCriteria)
    {
        var stats = await _searchService.Stats(new PersonalSearchCriteria(User.GetUserId(), User.GetIsRoot(), searchCriteria));

        return new GeneDataResource(stats);
    }

    [NonAction]
    [McpServerTool(Name = "genes_stats", ReadOnly = true, Idempotent = true, UseStructuredContent = true)]
    [Description(GenesMcpDescription.Stats)]
    public Task<GeneDataResource> Stats(
        IHttpContextAccessor http,
        [Description(SearchCriteriaDescription.Usage)]
        Models.Search.GenesSearchCriteria criteria = null)
    {
        UseHttpContext(http);

        var searchCriteria = (criteria ?? new Models.Search.GenesSearchCriteria()).ToIndicesCriteria();

        return Stats(searchCriteria);
    }

    [HttpGet("status")]
    [McpServerTool(Name = "genes_status", ReadOnly = true, Idempotent = true)]
    [Description(GenesMcpDescription.Status)]
    public Task<bool> Status()
    {
        return _taskStatsService.GetStatus(Unite.Data.Entities.Tasks.Enums.IndexingTaskType.Gene);
    }


    private static SearchResult<GeneResource> From(SearchResult<GeneIndex> searchResult)
    {
        return new SearchResult<GeneResource>()
        {
            Total = searchResult.Total,
            Rows = searchResult.Rows.Select(index => new GeneResource(index)).ToArray()
        };
    }
}
