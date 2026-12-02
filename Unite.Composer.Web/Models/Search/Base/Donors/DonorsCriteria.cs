using System.ComponentModel;
using Unite.Composer.Web.Models.Extensions;
using Unite.Indices.Search.Services.Filters.Criteria;

using IndicesDonorCriteria = Unite.Indices.Search.Services.Filters.Base.Donors.Criteria.DonorCriteria;

namespace Unite.Composer.Web.Models.Search.Base.Donors;

public record DonorsCriteria : DonorCriteria, IDataCriteria
{
    [Description(DataCriteriaDescription.HasExp)]
    public BoolCriteria HasExp { get; set; }

    [Description(DataCriteriaDescription.HasExpSc)]
    public BoolCriteria HasExpSc { get; set; }

    [Description(DataCriteriaDescription.HasSms)]
    public BoolCriteria HasSms { get; set; }

    [Description(DataCriteriaDescription.HasCnvs)]
    public BoolCriteria HasCnvs { get; set; }

    [Description(DataCriteriaDescription.HasCnvps)]
    public BoolCriteria HasCnvps { get; set; }

    [Description(DataCriteriaDescription.HasSvs)]
    public BoolCriteria HasSvs { get; set; }

    [Description(DataCriteriaDescription.HasMeth)]
    public BoolCriteria HasMeth { get; set; }

    [Description(DataCriteriaDescription.HasProt)]
    public BoolCriteria HasProt { get; set; }


    internal override IndicesDonorCriteria ToIndicesCriteria()
    {
        var criteria = base.ToIndicesCriteria();

        this.MapToIndicesCriteria(criteria);

        return criteria;
    }
}
