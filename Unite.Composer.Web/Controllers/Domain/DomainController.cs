using Microsoft.AspNetCore.Mvc;
using Unite.Indices.Entities.Basic.Images.Constants;
using Unite.Indices.Entities.Basic.Specimens.Constants;

namespace Unite.Composer.Web.Controllers.Domain;

public abstract class DomainController : Controller
{
    private static readonly StringComparison _comparison = StringComparison.InvariantCultureIgnoreCase;


    protected void UseHttpContext(IHttpContextAccessor http)
    {
        ControllerContext = new ControllerContext { HttpContext = http.HttpContext };
    }

    protected async Task<IActionResult> OkAsync<T>(T resource)
    {
        var responce = Ok(resource);

        return await Task.FromResult(responce);
    }


    protected static Unite.Data.Entities.Images.Enums.ImageType ConvertImageType(string type)
    {
        if (string.Equals(type, ImageType.MR, _comparison))
            return Unite.Data.Entities.Images.Enums.ImageType.MR;
        else if (string.Equals(type, ImageType.CT, _comparison))
            return Unite.Data.Entities.Images.Enums.ImageType.CT;
        else
            throw new NotSupportedException($"Image type {type} is not supported.");
    }

    protected static Unite.Data.Entities.Specimens.Enums.SpecimenType ConvertSpecimenType(string type)
    {
        if (string.Equals(type, SpecimenType.Material, _comparison))
            return Unite.Data.Entities.Specimens.Enums.SpecimenType.Material;
        else if (string.Equals(type, SpecimenType.Line, _comparison))
            return Unite.Data.Entities.Specimens.Enums.SpecimenType.Line;
        else if (string.Equals(type, SpecimenType.Organoid, _comparison))
            return Unite.Data.Entities.Specimens.Enums.SpecimenType.Organoid;
        else if (string.Equals(type, SpecimenType.Xenograft, _comparison))
            return Unite.Data.Entities.Specimens.Enums.SpecimenType.Xenograft;
        else
            throw new NotSupportedException($"Specimen type {type} is not supported.");
    }
}
