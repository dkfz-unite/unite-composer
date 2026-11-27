using Unite.Indices.Search.Services.Filters.Criteria;

using IndicesDonorCriteria = Unite.Indices.Search.Services.Filters.Base.Donors.Criteria.DonorCriteria;

namespace Unite.Composer.Web.Models.Search.Base.Donors;

public record DonorNavCriteria
{
    public ValuesCriteria<int> Id { get; set; }
    public ValuesCriteria<string> ReferenceId { get; set; }


    internal virtual IndicesDonorCriteria ToIndicesCriteria()
    {
        return new IndicesDonorCriteria
        {
            Id = Id,
            ReferenceId = ReferenceId
        };
    }
}
