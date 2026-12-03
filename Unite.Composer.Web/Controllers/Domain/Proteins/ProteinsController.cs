using System.ComponentModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ModelContextProtocol.Server;
using Unite.Composer.Admin.Services;
using Unite.Composer.Web.Extensions;
using Unite.Composer.Web.Mcp;
using Unite.Composer.Web.Resources.Domain.Proteins;
using Unite.Indices.Entities.Proteins;
using Unite.Indices.Search.Engine.Queries;
using Unite.Indices.Search.Services;
using Unite.Indices.Search.Services.Filters.Criteria;

namespace Unite.Composer.Web.Controllers.Domain.Proteins;

[Route("api/[controller]")]
[ApiController]
[Authorize]
[McpServerToolType]
public class ProteinsController : DomainController
{
    private readonly ISearchService<ProteinIndex> _searchService;
    private readonly TaskStatsService _taskStatsService;


    public ProteinsController(
        ISearchService<ProteinIndex> searchService,
        TaskStatsService taskStatsService)
    {
        _searchService = searchService;
        _taskStatsService = taskStatsService;
    }


    [HttpPost("")]
    public async Task<SearchResult<ProteinResource>> Proteins([FromBody] SearchCriteria searchCriteria)
    {
        var result = await _searchService.Search(new PersonalSearchCriteria(User.GetUserId(), User.GetIsRoot(), searchCriteria));

        return From(result);
    }

    [NonAction]
    [McpServerTool(Name = "proteins_search", ReadOnly = true, Idempotent = true, UseStructuredContent = true)]
    [Description(ProteinsMcpDescription.Search)]
    public Task<SearchResult<ProteinResource>> Proteins(
        IHttpContextAccessor http,
        [Description(SearchCriteriaDescription.Usage)]
        Models.Search.ProteinsSearchCriteria criteria = null)
    {
        UseHttpContext(http);

        var searchCriteria = (criteria ?? new Models.Search.ProteinsSearchCriteria()).ToIndicesCriteria();

        return Proteins(searchCriteria);
    }

    [HttpPost("stats")]
    public async Task<ProteinDataResource> Stats([FromBody] SearchCriteria searchCriteria)
    {
        var stats = await _searchService.Stats(new PersonalSearchCriteria(User.GetUserId(), User.GetIsRoot(), searchCriteria));

        return new ProteinDataResource(stats);
    }

    [NonAction]
    [McpServerTool(Name = "proteins_stats", ReadOnly = true, Idempotent = true, UseStructuredContent = true)]
    [Description(ProteinsMcpDescription.Stats)]
    public Task<ProteinDataResource> Stats(
        IHttpContextAccessor http,
        [Description(SearchCriteriaDescription.Usage)]
        Models.Search.ProteinsSearchCriteria criteria = null)
    {
        UseHttpContext(http);

        var searchCriteria = (criteria ?? new Models.Search.ProteinsSearchCriteria()).ToIndicesCriteria();

        return Stats(searchCriteria);
    }

    [HttpGet("status")]
    [McpServerTool(Name = "proteins_status", ReadOnly = true, Idempotent = true)]
    [Description(ProteinsMcpDescription.Status)]
    public Task<bool> Status()
    {
        return _taskStatsService.GetStatus(Unite.Data.Entities.Tasks.Enums.IndexingTaskType.Protein);
    }


    private static SearchResult<ProteinResource> From(SearchResult<ProteinIndex> searchResult)
    {
        return new SearchResult<ProteinResource>()
        {
            Total = searchResult.Total,
            Rows = searchResult.Rows.Select(index => new ProteinResource(index)).ToArray()
        };
    }
}
