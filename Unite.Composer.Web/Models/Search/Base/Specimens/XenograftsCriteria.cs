using System.ComponentModel;
using Unite.Indices.Search.Services.Filters.Criteria;

namespace Unite.Composer.Web.Models.Search.Base.Specimens;

public record XenograftsCriteria : XenograftCriteria, IDataCriteria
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
}
