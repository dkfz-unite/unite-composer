using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Unite.Composer.Data.Criteria;
using Unite.Composer.Web.Models;

namespace Unite.Composer.Web.Controllers.Data.Criteria;

/// <summary>
/// Experimental: generates search criteria from a natural-language request.
/// </summary>
[Route("api/[controller]")]
[ApiController]
[Authorize]
public class CriteriaController : Controller
{
    private const int MaxTextLength = 2000;

    private static readonly string[] _domains =
    [
        "projects", "donors", "mrs", "materials", "lines", "organoids", "xenografts",
        "genes", "proteins", "sms", "cnvs", "svs"
    ];

    private readonly CriteriaGenerationService _criteriaGenerationService;


    public CriteriaController(CriteriaGenerationService criteriaGenerationService)
    {
        _criteriaGenerationService = criteriaGenerationService;
    }


    [HttpPost("generate")]
    public async Task<IActionResult> Generate([FromBody] GenerateCriteriaModel model)
    {
        if (!_criteriaGenerationService.IsConfigured)
            return StatusCode(StatusCodes.Status503ServiceUnavailable, "Criteria generation is not configured.");

        if (!_domains.Contains(model.Domain?.ToLower()))
            return BadRequest("Unknown domain.");

        if (string.IsNullOrWhiteSpace(model.Text) || model.Text.Length > MaxTextLength)
            return BadRequest($"Text is required and has to be at most {MaxTextLength} characters long.");

        var result = await _criteriaGenerationService.Generate(model.Domain.ToLower(), model.Text, model.Criteria?.GetRawText());

        if (result == null)
            return UnprocessableEntity("Could not generate criteria for this request.");

        return Ok(result);
    }
}
