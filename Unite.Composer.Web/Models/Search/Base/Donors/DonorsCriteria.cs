using Unite.Composer.Web.Models.Extensions;
using Unite.Indices.Search.Services.Filters.Criteria;

using IndicesDonorCriteria = Unite.Indices.Search.Services.Filters.Base.Donors.Criteria.DonorCriteria;

namespace Unite.Composer.Web.Models.Search.Base.Donors;

public record DonorsCriteria : DonorCriteria, IDataCriteria
{
    public BoolCriteria HasExp { get; set; }
    public BoolCriteria HasExpSc { get; set; }
    public BoolCriteria HasSms { get; set; }
    public BoolCriteria HasCnvs { get; set; }
    public BoolCriteria HasCnvps { get; set; }
    public BoolCriteria HasSvs { get; set; }
    public BoolCriteria HasMeth { get; set; }
    public BoolCriteria HasProt { get; set; }


    internal override IndicesDonorCriteria ToIndicesCriteria()
    {
        var criteria = base.ToIndicesCriteria();

        this.MapToIndicesCriteria(criteria);

        return criteria;
    }
}
