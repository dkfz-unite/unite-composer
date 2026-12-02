using System.IO.Compression;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Unite.Composer.Download.Services.Tsv;
using Unite.Composer.Web.Extensions;
using Unite.Composer.Web.Models;
using Unite.Composer.Web.Models.Search;
using Unite.Composer.Web.Resources.Domain.Donors;
using Unite.Composer.Web.Resources.Domain.Images;
using Unite.Composer.Web.Resources.Domain.Specimens;
using Unite.Indices.Search.Services;
using Unite.Indices.Search.Engine.Queries;
using Unite.Indices.Search.Services.Filters.Base.Donors.Criteria;
using Unite.Indices.Search.Services.Filters.Criteria;

using DonorIndex = Unite.Indices.Entities.Donors.DonorIndex;
using ImageIndex = Unite.Indices.Entities.Images.ImageIndex;
using IndicesSearchCriteria = Unite.Indices.Search.Services.Filters.Criteria.SearchCriteria;
using SpecimenIndex = Unite.Indices.Entities.Specimens.SpecimenIndex;

namespace Unite.Composer.Web.Controllers.Domain.Donors;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class DonorController : DomainController
{
    private readonly ISearchService<DonorIndex> _donorsSearchService;
    private readonly ISearchService<ImageIndex> _imagesSearchService;
    private readonly ISearchService<SpecimenIndex> _specimensSearchService;
    private readonly DonorsDownloadService _tsvDownloadService;


    public DonorController(
        ISearchService<DonorIndex> donorsSearchService,
        ISearchService<ImageIndex> imagesSearchService,
        ISearchService<SpecimenIndex> specimensSearchService,
        DonorsDownloadService tsvDownloadService)
    {
        _donorsSearchService = donorsSearchService;
        _imagesSearchService = imagesSearchService;
        _specimensSearchService = specimensSearchService;
        _tsvDownloadService = tsvDownloadService;
    }


    [HttpGet("{id}")]
    public async Task<IActionResult> Donor(int id)
    {
        var key = id.ToString();

        var result = await _donorsSearchService.Get(new PersonalGetCriteria(key, new UserClaims(User.GetUserId(), User.GetIsRoot())));

        return Ok(From(result));
    }

    [HttpPost("{id}/images")]
    public async Task<IActionResult> Images(int id)
    {
        var criteria = new IndicesSearchCriteria();
        var result = await SearchRelated(id, criteria, _imagesSearchService);

        return Ok(From(result));
    }

    [HttpPost("{id}/images/mr")]
    public Task<IActionResult> SearchMrImages(int id, [FromBody] MrImagesNestedSearchCriteria searchCriteria)
        => SearchImages(id, searchCriteria ?? new MrImagesNestedSearchCriteria());


    [HttpPost("{id}/specimens")]
    public async Task<IActionResult> Specimens(int id)
    {
        var criteria = new IndicesSearchCriteria { Size = 1000 };
        var result = await SearchRelated(id, criteria, _specimensSearchService);

        return Ok(From(result));
    }

    [HttpPost("{id}/specimens/material")]
    public Task<IActionResult> SearchMaterials(int id, [FromBody] MaterialsNestedSearchCriteria searchCriteria)
        => SearchSpecimens(id, searchCriteria ?? new MaterialsNestedSearchCriteria());

    [HttpPost("{id}/specimens/line")]
    public Task<IActionResult> SearchLines(int id, [FromBody] LinesNestedSearchCriteria searchCriteria)
        => SearchSpecimens(id, searchCriteria ?? new LinesNestedSearchCriteria());

    [HttpPost("{id}/specimens/organoid")]
    public Task<IActionResult> SearchOrganoids(int id, [FromBody] OrganoidsNestedSearchCriteria searchCriteria)
        => SearchSpecimens(id, searchCriteria ?? new OrganoidsNestedSearchCriteria());

    [HttpPost("{id}/specimens/xenograft")]
    public Task<IActionResult> SearchXenografts(int id, [FromBody] XenograftsNestedSearchCriteria searchCriteria)
        => SearchSpecimens(id, searchCriteria ?? new XenograftsNestedSearchCriteria());


    [HttpPost("{id}/data")]
    public async Task<IActionResult> Data(int id, [FromBody] SingleDownloadModel model)
    {
        var entity = await _donorsSearchService.Get(new PersonalGetCriteria(id.ToString(), new UserClaims(User.GetUserId(), User.GetIsRoot())));
        if (entity == null)
            return NotFound();

        Response.ContentType = "application/octet-stream";
        Response.Headers.Append("Content-Disposition", "attachment; filename=data.zip");

        using var stream = Response.BodyWriter.AsStream();
        using var archive = new ZipArchive(stream, ZipArchiveMode.Create, leaveOpen: true);
        await _tsvDownloadService.Download([id], model.Data, archive);

        return new EmptyResult();
    }


    private async Task<IActionResult> SearchImages(int id, Models.Search.SearchCriteria searchCriteria)
    {
        var criteria = searchCriteria.ToIndicesCriteria();
        var result = await SearchRelated(id, criteria, _imagesSearchService);

        return Ok(From(result));
    }

    private async Task<IActionResult> SearchSpecimens(int id, Models.Search.SearchCriteria searchCriteria)
    {
        var criteria = searchCriteria.ToIndicesCriteria();
        var result = await SearchRelated(id, criteria, _specimensSearchService);

        return Ok(From(result));
    }

    private Task<SearchResult<T>> SearchRelated<T>(int id, IndicesSearchCriteria criteria, ISearchService<T> searchService) where T : class
    {
        criteria.Donor = (criteria.Donor ?? new DonorCriteria()) with { Id = new ValuesCriteria<int>([id]) };
        var personalCriteria = new PersonalSearchCriteria(User.GetUserId(), User.GetIsRoot(), criteria);

        return searchService.Search(personalCriteria);
    }

    private static DonorResource From(DonorIndex index)
    {
        if (index == null)
        {
            return null;
        }

        return new DonorResource(index);
    }

    private static SearchResult<ImageResource> From(SearchResult<ImageIndex> searchResult)
    {
        return new SearchResult<ImageResource>()
        {
            Total = searchResult.Total,
            Rows = searchResult.Rows.Select(index => new ImageResource(index)).ToArray()
        };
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
