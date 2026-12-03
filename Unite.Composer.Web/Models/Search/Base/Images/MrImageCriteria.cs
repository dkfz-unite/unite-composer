using System.ComponentModel;
using Unite.Indices.Search.Services.Filters.Criteria;

using IndicesMrImageCriteria = Unite.Indices.Search.Services.Filters.Base.Images.Criteria.MrImageCriteria;

namespace Unite.Composer.Web.Models.Search.Base.Images;

public record MrImageCriteria : ImageCriteria
{
    [Description("Whole tumor volume in cm³.")]
    public RangeCriteria<double?> WholeTumor { get; set; }

    [Description("Volume of the contrast-enhancing tumor in cm³.")]
    public RangeCriteria<double?> ContrastEnhancing { get; set; }

    [Description("Volume of the non-contrast-enhancing tumor in cm³.")]
    public RangeCriteria<double?> NonContrastEnhancing { get; set; }


    internal IndicesMrImageCriteria ToIndicesMrCriteria()
    {
        var criteria = MapImageFilters<IndicesMrImageCriteria>();

        criteria.WholeTumor = WholeTumor;
        criteria.ContrastEnhancing = ContrastEnhancing;
        criteria.NonContrastEnhancing = NonContrastEnhancing;

        return criteria;
    }
}
