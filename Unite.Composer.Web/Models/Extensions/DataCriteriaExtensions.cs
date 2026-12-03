using Unite.Composer.Web.Models.Search.Base;
using Unite.Indices.Search.Services.Filters.Base;

namespace Unite.Composer.Web.Models.Extensions;

public static class DataCriteriaExtensions
{
    public static void MapToIndicesCriteria(this IDataCriteria source, DataCriteria target)
    {
        target.HasExp = source.HasExp;
        target.HasExpSc = source.HasExpSc;
        target.HasSms = source.HasSms;
        target.HasCnvs = source.HasCnvs;
        target.HasCnvps = source.HasCnvps;
        target.HasSvs = source.HasSvs;
        target.HasMeth = source.HasMeth;
        target.HasProt = source.HasProt;
    }
}
