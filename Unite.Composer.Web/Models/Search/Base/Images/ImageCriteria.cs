using System.ComponentModel;
using Unite.Indices.Search.Services.Filters.Criteria;

using IndicesImageCriteria = Unite.Indices.Search.Services.Filters.Base.Images.Criteria.ImageCriteria;

namespace Unite.Composer.Web.Models.Search.Base.Images;

public record ImageCriteria
{
    [Description("Internal UNITE image ID.")]
    public ValuesCriteria<int> Id { get; set; }

    [Description("External image ID supplied with the submission, such as I01.")]
    public ValuesCriteria<string> ReferenceId { get; set; }


    protected TCriteria MapImageFilters<TCriteria>() where TCriteria : IndicesImageCriteria, new()
    {
        return new TCriteria
        {
            Id = Id,
            ReferenceId = ReferenceId
        };
    }
}
