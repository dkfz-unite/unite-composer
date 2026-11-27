using Unite.Indices.Search.Services.Filters.Criteria;

using IndicesMrImageCriteria = Unite.Indices.Search.Services.Filters.Base.Images.Criteria.MrImageCriteria;

namespace Unite.Composer.Web.Models.Search.Base.Images;

public record MrImageCriteria : ImageCriteria
{
    public RangeCriteria<double?> WholeTumor { get; set; }
    public RangeCriteria<double?> ContrastEnhancing { get; set; }
    public RangeCriteria<double?> NonContrastEnhancing { get; set; }


    internal IndicesMrImageCriteria ToIndicesMrCriteria()
    {
        return new IndicesMrImageCriteria
        {
            Id = Id,
            ReferenceId = ReferenceId,
            WholeTumor = WholeTumor,
            ContrastEnhancing = ContrastEnhancing,
            NonContrastEnhancing = NonContrastEnhancing
        };
    }
}
