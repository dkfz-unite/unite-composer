using Unite.Indices.Search.Services.Filters.Criteria;

using IndicesImageCriteria = Unite.Indices.Search.Services.Filters.Base.Images.Criteria.ImageCriteria;

namespace Unite.Composer.Web.Models.Search.Base.Images;

public record ImageCriteria
{
    public ValuesCriteria<int> Id { get; set; }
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
