using System.ComponentModel;
using Unite.Composer.Web.Models.Extensions;
using Unite.Indices.Search.Services.Filters.Criteria;

using IndicesSpecimensCriteria = Unite.Indices.Search.Services.Filters.Base.Specimens.Criteria.SpecimensCriteria;

namespace Unite.Composer.Web.Models.Search.Base.Specimens;

// Specimens of all types share the same index collection, so searching for specific specimen types requires type filtering.
public record SpecimenNavCriteria
{
    public ValuesCriteria<int> Id { get; init; }
    public ValuesCriteria<string> ReferenceId { get; init; }

    [Description("Filter by specimen type. Supported values are \"Material\", \"Line\", \"Organoid\", and \"Xenograft\".")]
    public ValuesCriteria<string> SpecimenType { get; set; }


    internal IndicesSpecimensCriteria ToIndicesSpecimenCriteria()
    {
        var criteria = new IndicesSpecimensCriteria
        {
            Id = Id,
            ReferenceId = ReferenceId,
            SpecimenType = SpecimenType
        };

        if (this is IDataCriteria data)
            data.MapToIndicesCriteria(criteria);

        return criteria;
    }
}
