using Unite.Indices.Search.Services.Filters.Criteria;

namespace Unite.Composer.Web.Models.Search.Base;

public interface IDataCriteria
{
    BoolCriteria HasExp { get; set; }
    BoolCriteria HasExpSc { get; set; }
    BoolCriteria HasSms { get; set; }
    BoolCriteria HasCnvs { get; set; }
    BoolCriteria HasCnvps { get; set; }
    BoolCriteria HasSvs { get; set; }
    BoolCriteria HasMeth { get; set; }
    BoolCriteria HasProt { get; set; }
}
