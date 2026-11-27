using System.ComponentModel;
using Unite.Indices.Search.Services.Filters.Criteria;

using IndicesImagesCriteria = Unite.Indices.Search.Services.Filters.Base.Images.Criteria.ImagesCriteria;

namespace Unite.Composer.Web.Models.Search.Base.Images;

// Images of all types share the same index collection, so searching for MR images requires image type filtering.
public record ImageNavCriteria
{
    public ValuesCriteria<int> Id { get; set; }
    public ValuesCriteria<string> ReferenceId { get; set; }

    [Description("Filter by image type. The supported value is \"MR\" (magnetic resonance imaging).")]
    public ValuesCriteria<string> ImageType { get; set; }


    internal virtual IndicesImagesCriteria ToIndicesImageCriteria()
    {
        return new IndicesImagesCriteria
        {
            Id = Id,
            ReferenceId = ReferenceId,
            ImageType = ImageType
        };
    }
}
