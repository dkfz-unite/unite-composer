using Unite.Indices.Search.Services.Filters.Criteria;

using IndicesProteinCriteria = Unite.Indices.Search.Services.Filters.Base.Proteins.Criteria.ProteinCriteria;

namespace Unite.Composer.Web.Models.Search.Base.Proteins;

public record ProteinsCriteria : ProteinCriteria
{
    public BoolCriteria HasSms { get; set; }
    public BoolCriteria HasCnvs { get; set; }
    public BoolCriteria HasCnvps { get; set; }
    public BoolCriteria HasSvs { get; set; }


    internal override IndicesProteinCriteria ToIndicesCriteria()
    {
        var criteria = base.ToIndicesCriteria();

        criteria.HasSms = HasSms;
        criteria.HasCnvs = HasCnvs;
        criteria.HasCnvps = HasCnvps;
        criteria.HasSvs = HasSvs;

        return criteria;
    }
}
